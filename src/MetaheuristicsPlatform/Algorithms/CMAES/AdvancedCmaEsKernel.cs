using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.CMAES; // Keep the following types in the MetaheuristicsPlatform.Algorithms.CMAES namespace.

internal enum AdvancedCmaEsMode // Define the supported values carried by AdvancedCmaEsMode.
{ // Group the supported values of AdvancedCmaEsMode.
    ActiveFullCovariance = 0, // Represent the active full covariance case with this enum value.
    SeparableCovariance = 1 // Represent the separable covariance case with this enum value.
} // Close the set of named values used by this enumeration.

internal static class AdvancedCmaEsKernel // Keep the state and operations for AdvancedCmaEsKernel together.
{ // Keep the implementation and owned state for AdvancedCmaEsKernel within this type.
    public static OptimizationResult<double[]> Optimize( // Run the configured search using the objective, representation, and controls provided by the caller.
        MetaheuristicDescriptor descriptor, // Use the implementation descriptor supplied by the caller.
        AdvancedCmaEsMode mode, // Receive the mode through the AdvancedCmaEsMode contract.
        IOptimizationProblem<double[]> problem, // Use the problem definition supplied by the caller.
        CmaEsParameters parameters, // Use the method-specific settings supplied by the caller.
        ISolutionCloner<double[]> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        IStoppingCriterion stoppingCriterion, // Receive the policy that decides when to stop at a checkpoint.
        OptimizationOptions? options, // Use the configured execution controls supplied by the caller.
        IOptimizationCallback<double[]>? callback, // Use the progress observer supplied by the caller.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(descriptor); // Require the metadata record before resolving the catalog entry.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.
        ArgumentNullException.ThrowIfNull(stoppingCriterion); // Require the policy that controls termination at search checkpoints.

        parameters.Validate(); // Reject inconsistent search settings before using them.

        if (problem is not ISpanContinuousOptimizationProblem continuousProblem) // Require the bounded continuous span contract before using its representation-specific path.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new NotSupportedException( // Reject an operation outside the contract supported by this implementation.
                "Advanced CMA-ES requires ISpanContinuousOptimizationProblem."); // Supply this fixed value at argument 1 of NotSupportedException.
        } // Continue into the operation only when the guard permits it.

        int dimension = continuousProblem.SearchSpace.Dimension; // Read the representation dimension from the configured search space.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Advanced CMA-ES requires a positive search-space dimension."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        int lambda = // Keep the lambda local to the operation that uses it below.
            parameters.PopulationSize > 0 // Resolve lambda using the condition that selects the appropriate value.
                ? parameters.PopulationSize // Use this value when the preceding condition holds.
                : 4 + (int)Math.Floor(3.0 * Math.Log(dimension)); // Use this alternative when the preceding condition fails.

        lambda = Math.Max(2, lambda); // Replace the lambda with the value returned by Max.

        int mu = // Keep the mu local to the operation that uses it below.
            parameters.ParentCount > 0 // Provide the initial value for the mu.
                ? parameters.ParentCount // Use this value when the preceding condition holds.
                : lambda / 2; // Use this alternative when the preceding condition fails.

        if (mu <= 0 || mu > lambda) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(parameters.ParentCount), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                "Resolved CMA-ES parent count must lie in [1,lambda]."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (mode == AdvancedCmaEsMode.ActiveFullCovariance && // Reject the invalid input or state before the remaining operation can use it.
            mu >= lambda) // Require this additional predicate before entering the guarded branch.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(parameters.ParentCount), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                "Active CMA-ES requires at least one non-parent offspring."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        double[] positiveWeights = BuildPositiveWeights(mu); // Keep the positive weights local to the operation that uses it below.
        double squaredWeightSum = 0.0; // Keep the squared weight sum local to the operation that uses it below.

        for (int i = 0; i < positiveWeights.Length; i++) // Visit each element of positiveWeights in index order.
        { // Process the current item selected by the i index.
            squaredWeightSum += // Accumulate this contribution in the squared weight sum.
                positiveWeights[i] * // Use this value as a factor in the product.
                positiveWeights[i]; // Use this value as a factor in the product.
        } // Finish the current indexed update before advancing i.

        double muEffective = // Keep the mu effective local to the operation that uses it below.
            1.0 / squaredWeightSum; // Provide the initial value for the mu effective.

        double n = dimension; // Keep the n local to the operation that uses it below.

        double cSigma = // Keep the c sigma local to the operation that uses it below.
            mode == AdvancedCmaEsMode.SeparableCovariance // Resolve c sigma using the condition that selects the appropriate value.
                ? (muEffective + 2.0) / // Use this value when the preceding condition holds.
                  (n + muEffective + 3.0) // Use this denominator to scale the numerator.
                : (muEffective + 2.0) / // Use this alternative when the preceding condition fails.
                  (n + muEffective + 5.0); // Use this denominator to scale the numerator.

        double dSigma = // Keep the d sigma local to the operation that uses it below.
            1.0 + // Include this value in the accumulated sum.
            cSigma + // Include the c sigma in the accumulated sum.
            (2.0 * // Include this value in the accumulated sum.
             Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                 0.0, // Use this as the first value in the max comparison.
                 Math.Sqrt( // Take the square root of the expression assembled below.
                     (muEffective - 1.0) / // Use this value as the numerator.
                     (n + 1.0)) - // Use this denominator to scale the numerator.
                 1.0)); // Subtract this value from the first term.

        double cC = // Keep the c c local to the operation that uses it below.
            mode == AdvancedCmaEsMode.SeparableCovariance // Provide the initial value for the c c.
                ? 4.0 / (n + 4.0) // Use this value when the preceding condition holds.
                : (4.0 + (muEffective / n)) / // Use this alternative when the preceding condition fails.
                  (n + 4.0 + ((2.0 * muEffective) / n)); // Use this denominator to scale the numerator.

        double c1 = // Keep the c1 local to the operation that uses it below.
            2.0 / // Use this value as the numerator.
            (Math.Pow(n + 1.3, 2.0) + // Use this denominator to scale the numerator.
             muEffective); // Include the mu effective in the accumulated sum.

        double cMu = // Keep the c mu local to the operation that uses it below.
            Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                1.0 - c1, // Use this as the first value in the min comparison.
                (2.0 * // Compare against this second value before choosing the min.
                 (muEffective - // Use this value as a factor in the product.
                  2.0 + // Subtract this value from the first term.
                  (1.0 / muEffective))) / // Include this value in the accumulated sum.
                (Math.Pow(n + 2.0, 2.0) + // Use this denominator to scale the numerator.
                 muEffective)); // Include the mu effective in the accumulated sum.

        double cCovSeparable = // Keep the c cov separable local to the operation that uses it below.
            ResolveSeparableCovarianceLearningRate( // Compute c cov separable from the inputs supplied in the following call.
                n, // Supply n as input 1 to ResolveSeparableCovarianceLearningRate.
                muEffective); // Supply muEffective as input 2 to ResolveSeparableCovarianceLearningRate.

        double[] activeWeights = // Keep the active weights local to the operation that uses it below.
            mode == AdvancedCmaEsMode.ActiveFullCovariance // Resolve active weights using the condition that selects the appropriate value.
                ? BuildActiveWeights( // Use this value when the preceding condition holds.
                    lambda, // Supply lambda as input 1 to BuildActiveWeights.
                    mu, // Supply mu as input 2 to BuildActiveWeights.
                    positiveWeights, // Supply positiveWeights as input 3 to BuildActiveWeights.
                    n, // Supply n as input 4 to BuildActiveWeights.
                    muEffective, // Supply muEffective as input 5 to BuildActiveWeights.
                    c1, // Supply c1 as input 6 to BuildActiveWeights.
                    cMu) // Supply cMu as input 7 to BuildActiveWeights.
                : positiveWeights; // Use this alternative when the preceding condition fails.

        double chiN = // Keep the chi n local to the operation that uses it below.
            Math.Sqrt(n) * // Take the square root after computing the supplied expression.
            (1.0 - // Use this value as a factor in the product.
             (1.0 / (4.0 * n)) + // Subtract this value from the first term.
             (1.0 / (21.0 * n * n))); // Include this value in the accumulated sum.

        double[] mean = // Compute the current mean once for the operations that follow.
            ResolveInitialMean( // Compute the current mean using the operation and inputs below.
                continuousProblem.SearchSpace, // Use the dimension and bounds from the checked continuous problem contract.
                parameters); // Pass the method-specific settings to ResolveInitialMean.

        double sigma = // Keep the sigma local to the operation that uses it below.
            ResolveInitialStepSize( // Compute sigma from the inputs supplied in the following call.
                continuousProblem.SearchSpace, // Use the dimension and bounds from the checked continuous problem contract.
                parameters); // Pass the method-specific settings to ResolveInitialStepSize.

        double[] pSigma = new double[dimension]; // Keep the p sigma local to the operation that uses it below.
        double[] pC = new double[dimension]; // Keep the p c local to the operation that uses it below.

        double[] covariance = // Keep the covariance local to the operation that uses it below.
            mode == AdvancedCmaEsMode.ActiveFullCovariance // Resolve covariance using the condition that selects the appropriate value.
                ? new double[dimension * dimension] // Use this value when the preceding condition holds.
                : Array.Empty<double>(); // Use this alternative when the preceding condition fails.

        double[] eigenvectors = // Keep the eigenvectors local to the operation that uses it below.
            mode == AdvancedCmaEsMode.ActiveFullCovariance // Resolve eigenvectors using the condition that selects the appropriate value.
                ? new double[dimension * dimension] // Use this value when the preceding condition holds.
                : Array.Empty<double>(); // Use this alternative when the preceding condition fails.

        double[] axisScales = // Keep the axis scales local to the operation that uses it below.
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        double[] variances = // Keep the variances local to the operation that uses it below.
            mode == AdvancedCmaEsMode.SeparableCovariance // Resolve variances using the condition that selects the appropriate value.
                ? new double[dimension] // Use this value when the preceding condition holds.
                : Array.Empty<double>(); // Use this alternative when the preceding condition fails.

        for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
        { // Process the current item selected by the i index.
            axisScales[i] = 1.0; // Store this step's value in the selected entry of axisScales.

            if (mode == AdvancedCmaEsMode.ActiveFullCovariance) // Apply the case that requires these values to match.
            { // Keep the work that requires this condition separate from its alternative.
                covariance[(i * dimension) + i] = 1.0; // Store this step's value in the selected entry of covariance.
                eigenvectors[(i * dimension) + i] = 1.0; // Store this step's value in the selected entry of eigenvectors.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                variances[i] = 1.0; // Store this step's value in the selected entry of variances.
            } // Finish the alternative path before continuing.
        } // Finish the current indexed update before advancing i.

        double conditionNumber = 1.0; // Keep the condition number local to the operation that uses it below.

        double[][] population = // Allocate storage for the parent population before filling its entries.
            new double[lambda][]; // Allocate the array that will hold the parent population.

        double[][] normalizedSteps = // Keep the normalized steps local to the operation that uses it below.
            new double[lambda][]; // Reserve the ordered storage for normalized steps before its entries are used.

        double[] fitness = // Allocate storage for the fitness data before filling its entries.
            new double[lambda]; // Allocate the array that will hold the fitness data.

        int[] order = // Keep the order local to the operation that uses it below.
            new int[lambda]; // Reserve the ordered storage for order before its entries are used.

        for (int k = 0; k < lambda; k++) // Process the indexed range using k to select the current entry.
        { // Process the current item selected by the k index.
            population[k] = new double[dimension]; // Write the indexed entry from the parent population into its indexed slot.
            normalizedSteps[k] = new double[dimension]; // Store this step's value in the selected entry of normalizedSteps.
            order[k] = k; // Store this step's value in the selected entry of order.
        } // Finish the current indexed update before advancing k.

        double[] z = new double[dimension]; // Keep the z local to the operation that uses it below.
        double[] transformed = new double[dimension]; // Keep the transformed local to the operation that uses it below.
        double[] deltaMean = new double[dimension]; // Keep the delta mean local to the operation that uses it below.
        double[] whitenedDelta = new double[dimension]; // Keep the whitened delta local to the operation that uses it below.
        double[] negativeWhitened = new double[dimension]; // Keep the negative whitened local to the operation that uses it below.
        double[] activeStepScale = new double[lambda]; // Keep the active step scale local to the operation that uses it below.

        var gaussian = // Keep the gaussian local to the operation that uses it below.
            new CmaEsGaussianSampler(); // Construct the value used for gaussian before invoking its consumers.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<double[]>( // Create shared evaluation, stopping, and progress accounting for continuous vectors.
                descriptor, // Pass the implementation descriptor to OptimizationContext<double[]>.
                problem, // Pass the problem definition to OptimizationContext<double[]>.
                solutionCloner, // Pass the solution snapshot policy to OptimizationContext<double[]>.
                stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<double[]>.
                options, // Pass the configured execution controls to OptimizationContext<double[]>.
                callback, // Pass the progress observer to OptimizationContext<double[]>.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        CmaEsState state = // Keep the state local to the operation that uses it below.
            new( // Construct the value that holds the current algorithm state.
                Generation: 0, // Set the generation input explicitly for the target-typed constructor.
                PopulationSize: lambda, // Set the population size input explicitly for the target-typed constructor.
                ParentCount: mu, // Set the parent count input explicitly for the target-typed constructor.
                StepSize: sigma, // Set the step size input explicitly for the target-typed constructor.
                ConditionNumberEstimate: conditionNumber, // Set the condition number estimate input explicitly for the target-typed constructor.
                GenerationBestFitness: null); // Set the generation best fitness input explicitly for the target-typed constructor.

        context.Start(state); // Publish the initial state before advancing the search.

        for (int generation = 1; // Index this pass using the configured generation limit as its boundary.
             generation <= parameters.MaximumGenerations; // Keep this pass within the range ending at parameters.MaximumGenerations.
             generation++) // Advance the current generation index after accounting for the current item.
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            double[] oldMean = // Keep the old mean local to the operation that uses it below.
                (double[])mean.Clone(); // Provide the initial value for the old mean.

            double? generationBest = null; // Keep the generation best local to the operation that uses it below.

            for (int k = 0; k < lambda; k++) // Process the indexed range using k to select the current entry.
            { // Process the current item selected by the k index.
                gaussian.Fill( // Initialize the selected region with a uniform value.
                    context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                    z); // Supply z as input 2 to Fill.

                if (mode == AdvancedCmaEsMode.ActiveFullCovariance) // Apply the case that requires these values to match.
                { // Keep the work that requires this condition separate from its alternative.
                    CmaEsSymmetricEigenSolver.Transform( // Perform the transform operation before continuing with this path.
                        eigenvectors, // Supply eigenvectors as input 1 to Transform.
                        axisScales, // Supply axisScales as input 2 to Transform.
                        z, // Supply z as input 3 to Transform.
                        transformed); // Supply transformed as input 4 to Transform.
                } // Finish the selected case before the common continuation.
                else // Select the alternative path when the preceding guard does not hold.
                { // Handle the complementary case after the preceding condition failed.
                    for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
                    { // Process the current item selected by the i index.
                        transformed[i] = // Store this step's value in the selected entry of transformed.
                            axisScales[i] * // Use this value as a factor in the product.
                            z[i]; // Use this value as a factor in the product.
                    } // Finish the current indexed update before advancing i.
                } // Finish the alternative path before continuing.

                double[] candidate = // Read the candidate solution from the relevant indexed position.
                    population[k]; // Provide the initial value for the candidate.

                for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
                { // Process the current item selected by the i index.
                    candidate[i] = // Write the indexed entry from the candidate solution into its indexed slot.
                        oldMean[i] + // Include this value in the accumulated sum.
                        (sigma * transformed[i]); // Include this value in the accumulated sum.
                } // Finish the current indexed update before advancing i.

                continuousProblem.SearchSpace.Clamp( // Perform the clamp operation before continuing with this path.
                    candidate.AsSpan()); // Project this proposed value into the permitted interval.

                double[] step = // Read the size of the proposed update from the relevant indexed position.
                    normalizedSteps[k]; // Provide the initial value for the step.

                for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
                { // Process the current item selected by the i index.
                    step[i] = // Write the indexed entry from the size of the proposed update into its indexed slot.
                        (candidate[i] - // Use this value as the numerator.
                         oldMean[i]) / // Subtract this value from the first term.
                        sigma; // Use this denominator to scale the numerator.
                } // Finish the current indexed update before advancing i.

                state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                    new CmaEsState( // Use this value for the state update.
                        Generation: generation - 1, // Set the generation input explicitly for CmaEsState.
                        PopulationSize: lambda, // Set the population size input explicitly for CmaEsState.
                        ParentCount: mu, // Set the parent count input explicitly for CmaEsState.
                        StepSize: sigma, // Set the step size input explicitly for CmaEsState.
                        ConditionNumberEstimate: conditionNumber, // Set the condition number estimate input explicitly for CmaEsState.
                        GenerationBestFitness: generationBest); // Set the generation best fitness input explicitly for CmaEsState.

                double objective = // Keep the candidate's scalar objective for the comparison or update below.
                    context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                        candidate, // Evaluate the proposed candidate through the run's accounting context.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                if (!double.IsFinite(objective)) // Reject the invalid input or state before the remaining operation can use it.
                { // Reject values that fail the numeric validity check before further arithmetic.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "Advanced CMA-ES requires finite objective values."); // Supply this fixed value at argument 1 of InvalidOperationException.
                } // Keep the validation failure inside the guard condition.

                fitness[k] = objective; // Write the indexed entry from the fitness data into its indexed slot.

                if (!generationBest.HasValue || // Take this branch when any of the stated alternatives holds.
                    problem.Sense.IsBetter( // Allow this alternative condition to satisfy the check.
                        objective, // Pass the objective value to IsBetter.
                        generationBest.Value)) // Use generationBest's value as an input to IsBetter.
                { // Enter the replacement path only for a better objective under the configured sense.
                    generationBest = objective; // Set the generation best for later work on this path.
                } // Keep the improvement update within the successful comparison branch.

                StoppingDecision partialStop = // Keep the partial stop local to the operation that uses it below.
                    context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

                if (partialStop.ShouldStop) // Use the configured stopping decision before performing more search work.
                { // Honor the current stop decision before attempting more search work.
                    // Never update the distribution from a partial generation.
                    return context.Complete( // Finalize the run using the stop decision and state supplied below.
                        partialStop, // Supply partialStop as input 1 to Complete.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.
                } // Keep the termination handling within the positive stop branch.
            } // Finish the current indexed update before advancing k.

            Array.Sort( // Order the supplied entries before the next selection or lookup.
                order, // Supply order as input 1 to Sort.
                (left, right) => // Supply a callback that the enclosing operation invokes with its current input.
                    CompareFitness( // Supply the final input to CompareFitness before using its outcome.
                        problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                        fitness[left], // Use the indexed entry from the fitness data as an input to the comparison.
                        fitness[right])); // Use the indexed entry from the fitness data as an input to the comparison.

            Array.Clear( // Discard the previous contents before this storage is reused.
                mean, // Pass the current mean to Clear.
                0, // Use this fixed numeric input at argument 2 of Clear.
                mean.Length); // Use mean's length as an input to Clear.

            for (int rank = 0; rank < mu; rank++) // Process the indexed range using rank to select the current entry.
            { // Process the current item selected by the rank index.
                int index = order[rank]; // Keep the index local to the operation that uses it below.
                double weight = positiveWeights[rank]; // Read the configured weight data from the relevant indexed position.
                double[] candidate = population[index]; // Read the candidate solution from the relevant indexed position.

                for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
                { // Process the current item selected by the i index.
                    mean[i] += // Accumulate this contribution in the indexed entry from the current mean.
                        weight * // Use the configured weight data in the multiplicative term.
                        candidate[i]; // Use the indexed entry from the candidate solution in the multiplicative term.
                } // Finish the current indexed update before advancing i.
            } // Finish the current indexed update before advancing rank.

            for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
            { // Process the current item selected by the i index.
                deltaMean[i] = // Store this step's value in the selected entry of deltaMean.
                    (mean[i] - // Use this value as the numerator.
                     oldMean[i]) / // Subtract this value from the first term.
                    sigma; // Use this denominator to scale the numerator.
            } // Finish the current indexed update before advancing i.

            if (mode == AdvancedCmaEsMode.ActiveFullCovariance) // Apply the case that requires these values to match.
            { // Keep the work that requires this condition separate from its alternative.
                CmaEsSymmetricEigenSolver.ApplyInverseSquareRoot( // Apply the prepared operation through ApplyInverseSquareRoot at this point.
                    eigenvectors, // Supply eigenvectors as input 1 to ApplyInverseSquareRoot.
                    axisScales, // Supply axisScales as input 2 to ApplyInverseSquareRoot.
                    deltaMean, // Supply deltaMean as input 3 to ApplyInverseSquareRoot.
                    whitenedDelta); // Supply whitenedDelta as input 4 to ApplyInverseSquareRoot.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
                { // Process the current item selected by the i index.
                    whitenedDelta[i] = // Store this step's value in the selected entry of whitenedDelta.
                        deltaMean[i] / // Use this value as the numerator.
                        axisScales[i]; // Use this denominator to scale the numerator.
                } // Finish the current indexed update before advancing i.
            } // Finish the alternative path before continuing.

            double sigmaPathScale = // Keep the sigma path scale local to the operation that uses it below.
                Math.Sqrt( // Take the square root of the expression assembled below.
                    cSigma * // Use the c sigma as a factor in the product.
                    (2.0 - cSigma) * // Use this value as a factor in the product.
                    muEffective); // Use the mu effective as a factor in the product.

            for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
            { // Process the current item selected by the i index.
                pSigma[i] = // Store this step's value in the selected entry of pSigma.
                    ((1.0 - cSigma) * // Include this value in the accumulated sum.
                     pSigma[i]) + // Use this value as a factor in the product.
                    (sigmaPathScale * // Include this value in the accumulated sum.
                     whitenedDelta[i]); // Use this value as a factor in the product.
            } // Finish the current indexed update before advancing i.

            double pSigmaNorm = // Keep the p sigma norm local to the operation that uses it below.
                EuclideanNorm(pSigma); // Use the result of EuclideanNorm as the p sigma norm for subsequent work.

            double decayCorrection = // Keep the decay correction local to the operation that uses it below.
                Math.Sqrt( // Take the square root of the expression assembled below.
                    1.0 - // Use this value as the starting value of the difference.
                    Math.Pow( // Apply the specified exponent to the supplied base.
                        1.0 - cSigma, // Pass the difference of these values to Pow.
                        2.0 * generation)); // Use the scaled result as input 2 to Pow.

            double normalizedPath = // Keep the normalized path local to the operation that uses it below.
                pSigmaNorm / // Use the p sigma norm as the numerator.
                (decayCorrection * chiN); // Use this denominator to scale the numerator.

            bool hSigma = // Keep the h sigma local to the operation that uses it below.
                normalizedPath < // Use the normalized path on the left side of the range comparison.
                (1.4 + // Use this value on the right side of the range comparison.
                 (2.0 / (n + 1.0))); // Include this value in the accumulated sum.

            double covariancePathScale = // Keep the covariance path scale local to the operation that uses it below.
                hSigma // Resolve covariance path scale using the condition that selects the appropriate value.
                    ? Math.Sqrt( // Use this value when the preceding condition holds.
                        cC * // Use this value as a factor in the product.
                        (2.0 - cC) * // Use this value as a factor in the product.
                        muEffective) // Use the mu effective as a factor in the product.
                    : 0.0; // Use this alternative when the preceding condition fails.

            for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
            { // Process the current item selected by the i index.
                pC[i] = // Store this step's value in the selected entry of pC.
                    ((1.0 - cC) * // Include this value in the accumulated sum.
                     pC[i]) + // Use this value as a factor in the product.
                    (covariancePathScale * // Include this value in the accumulated sum.
                     deltaMean[i]); // Use this value as a factor in the product.
            } // Finish the current indexed update before advancing i.

            if (mode == AdvancedCmaEsMode.ActiveFullCovariance) // Apply the case that requires these values to match.
            { // Keep the work that requires this condition separate from its alternative.
                UpdateActiveFullCovariance( // Apply the change through UpdateActiveFullCovariance before the following search work.
                    covariance, // Carry the computed covariance into UpdateActiveFullCovariance.
                    eigenvectors, // Carry the computed eigenvectors into UpdateActiveFullCovariance.
                    axisScales, // Carry the computed axis scales into UpdateActiveFullCovariance.
                    normalizedSteps, // Carry the computed normalized steps into UpdateActiveFullCovariance.
                    order, // Carry the computed order into UpdateActiveFullCovariance.
                    activeWeights, // Carry the computed active weights into UpdateActiveFullCovariance.
                    activeStepScale, // Carry the computed active step scale into UpdateActiveFullCovariance.
                    negativeWhitened, // Carry the computed negative whitened into UpdateActiveFullCovariance.
                    dimension, // Pass the number of decision coordinates to UpdateActiveFullCovariance.
                    mu, // Supply mu as input 10 to UpdateActiveFullCovariance.
                    c1, // Supply c1 as input 11 to UpdateActiveFullCovariance.
                    cMu, // Carry the computed c mu into UpdateActiveFullCovariance.
                    cC, // Supply cC as input 13 to UpdateActiveFullCovariance.
                    hSigma, // Carry the computed h sigma into UpdateActiveFullCovariance.
                    pC); // Supply pC as input 15 to UpdateActiveFullCovariance.

                conditionNumber = // Replace the condition number with the value returned by Decompose.
                    CmaEsSymmetricEigenSolver.Decompose( // Use the result of Decompose to refresh the condition number.
                        covariance, // Supply covariance as input 1 to Decompose.
                        dimension, // Pass the number of decision coordinates to Decompose.
                        parameters.MinimumCovarianceEigenvalue, // Use the configured minimum covariance eigenvalue for this operation.
                        eigenvectors, // Supply eigenvectors as input 4 to Decompose.
                        axisScales); // Supply axisScales as input 5 to Decompose.

                CmaEsSymmetricEigenSolver.ReconstructPositiveDefinite( // Perform the reconstruct positive definite operation before continuing with this path.
                    eigenvectors, // Supply eigenvectors as input 1 to ReconstructPositiveDefinite.
                    axisScales, // Supply axisScales as input 2 to ReconstructPositiveDefinite.
                    covariance); // Supply covariance as input 3 to ReconstructPositiveDefinite.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                conditionNumber = // Replace the condition number with the value returned by UpdateSeparableCovariance.
                    UpdateSeparableCovariance( // Use the result of UpdateSeparableCovariance to refresh the condition number.
                        variances, // Carry the computed variances into UpdateSeparableCovariance.
                        axisScales, // Carry the computed axis scales into UpdateSeparableCovariance.
                        normalizedSteps, // Carry the computed normalized steps into UpdateSeparableCovariance.
                        order, // Carry the computed order into UpdateSeparableCovariance.
                        positiveWeights, // Carry the computed positive weights into UpdateSeparableCovariance.
                        dimension, // Pass the number of decision coordinates to UpdateSeparableCovariance.
                        muEffective, // Carry the computed mu effective into UpdateSeparableCovariance.
                        cCovSeparable, // Carry the computed c cov separable into UpdateSeparableCovariance.
                        cC, // Supply cC as input 9 to UpdateSeparableCovariance.
                        hSigma, // Carry the computed h sigma into UpdateSeparableCovariance.
                        pC, // Supply pC as input 11 to UpdateSeparableCovariance.
                        parameters.MinimumCovarianceEigenvalue); // Use the configured minimum covariance eigenvalue for this operation.
            } // Finish the alternative path before continuing.

            sigma *= // Scale the sigma before using it again.
                Math.Exp( // Use the result of Exp to refresh the sigma.
                    (cSigma / dSigma) * // Use this value as a factor in the product.
                    ((pSigmaNorm / chiN) - // Use this value as a factor in the product.
                     1.0)); // Subtract this value from the first term.

            if (!double.IsFinite(sigma) || // Reject the invalid input or state before the remaining operation can use it.
                sigma <= 0.0) // Allow this final alternative to satisfy the branch condition.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Advanced CMA-ES step-size adaptation produced an invalid sigma."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Keep the validation failure inside the guard condition.

            if (!double.IsFinite(conditionNumber) || // Reject the invalid input or state before the remaining operation can use it.
                conditionNumber <= 0.0) // Allow this final alternative to satisfy the branch condition.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Advanced CMA-ES covariance condition estimate is invalid."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Keep the validation failure inside the guard condition.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new CmaEsState( // Use this value for the state update.
                    Generation: generation, // Capture the current generation index in the state snapshot.
                    PopulationSize: lambda, // Set the population size input explicitly for CmaEsState.
                    ParentCount: mu, // Set the parent count input explicitly for CmaEsState.
                    StepSize: sigma, // Set the step size input explicitly for CmaEsState.
                    ConditionNumberEstimate: conditionNumber, // Set the condition number estimate input explicitly for CmaEsState.
                    GenerationBestFitness: generationBest); // Set the generation best fitness input explicitly for CmaEsState.

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                generationBest, // Supply generationBest as input 1 to CompleteIteration.
                state); // Publish the algorithm-specific state after completing this iteration.

            StoppingDecision generationStop = // Keep the generation stop local to the operation that uses it below.
                context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

            if (generationStop.ShouldStop) // Use the configured stopping decision before performing more search work.
            { // Honor the current stop decision before attempting more search work.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    generationStop, // Supply generationStop as input 1 to Complete.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Keep the termination handling within the positive stop branch.
        } // Finish the current indexed update before advancing generation.

        string criterion = // Keep the criterion local to the operation that uses it below.
            mode == AdvancedCmaEsMode.ActiveFullCovariance // Resolve criterion using the condition that selects the appropriate value.
                ? "MaximumActiveCmaEsGenerations" // Use this value when the preceding condition holds.
                : "MaximumSeparableCmaEsGenerations"; // Use this alternative when the preceding condition fails.

        string message = // Keep the message local to the operation that uses it below.
            mode == AdvancedCmaEsMode.ActiveFullCovariance // Resolve message using the condition that selects the appropriate value.
                ? "The configured Active CMA-ES generation limit was reached." // Use this value when the preceding condition holds.
                : "The configured sep-CMA-ES generation limit was reached."; // Use this alternative when the preceding condition fails.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                criterion, // Supply criterion as input 1 to Stop.
                message), // Supply message as input 2 to Stop.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static void UpdateActiveFullCovariance( // Apply the next active full covariance update within this operation.
        double[] covariance, // Receive the covariance through the double[] contract.
        double[] eigenvectors, // Receive the eigenvectors through the double[] contract.
        double[] axisScales, // Receive the axis scales through the double[] contract.
        double[][] normalizedSteps, // Receive the normalized steps through the double[][] contract.
        int[] order, // Receive the order through the int[] contract.
        double[] activeWeights, // Receive the active weights through the double[] contract.
        double[] activeStepScale, // Receive the active step scale through the double[] contract.
        double[] negativeWhitened, // Receive the negative whitened through the double[] contract.
        int dimension, // Use the coordinate count of the representation processed by this operation.
        int parentCount, // Use the caller's parent count to scope this operation.
        double c1, // Perform update active full covariance using the supplied inputs.
        double cMu, // Receive the c mu through the double contract.
        double cC, // Perform update active full covariance using the supplied inputs.
        bool hSigma, // Receive the h sigma through the bool contract.
        double[] pC) // Perform update active full covariance using the supplied inputs.
    { // Keep the intermediate state for UpdateActiveFullCovariance local to this update.
        double weightSum = 0.0; // Keep the weight sum local to the operation that uses it below.

        for (int rank = 0; rank < activeWeights.Length; rank++) // Visit each element of activeWeights in index order.
        { // Process the current item selected by the rank index.
            weightSum += activeWeights[rank]; // Accumulate this contribution in the weight sum.
            activeStepScale[rank] = 1.0; // Store this step's value in the selected entry of activeStepScale.
        } // Finish the current indexed update before advancing rank.

        for (int rank = parentCount; // Process the indexed range using rank to select the current entry.
             rank < activeWeights.Length; // Keep this pass within the range ending at activeWeights.Length.
             rank++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the rank index.
            int index = order[rank]; // Keep the index local to the operation that uses it below.

            CmaEsSymmetricEigenSolver.ApplyInverseSquareRoot( // Apply the prepared operation through ApplyInverseSquareRoot at this point.
                eigenvectors, // Supply eigenvectors as input 1 to ApplyInverseSquareRoot.
                axisScales, // Supply axisScales as input 2 to ApplyInverseSquareRoot.
                normalizedSteps[index], // Pass the selected entry from normalizedSteps to ApplyInverseSquareRoot.
                negativeWhitened); // Supply negativeWhitened as input 4 to ApplyInverseSquareRoot.

            double normSquared = 0.0; // Keep the norm squared local to the operation that uses it below.

            for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
            { // Process the current item selected by the i index.
                normSquared += // Accumulate this contribution in the norm squared.
                    negativeWhitened[i] * // Use this value as a factor in the product.
                    negativeWhitened[i]; // Use this value as a factor in the product.
            } // Finish the current indexed update before advancing i.

            activeStepScale[rank] = // Store this step's value in the selected entry of activeStepScale.
                dimension / // Use the number of decision coordinates as the numerator.
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    double.Epsilon, // Use this as the first value in the max comparison.
                    normSquared); // Compare against this second value before choosing the max.
        } // Finish the current indexed update before advancing rank.

        double oldCovarianceFactor = // Keep the old covariance factor local to the operation that uses it below.
            1.0 - // Use this value as the starting value of the difference.
            c1 - // Subtract this value from the first term.
            (cMu * weightSum) + // Subtract this value from the first term.
            (hSigma // Include this value in the accumulated sum.
                ? 0.0 // Use this value when the preceding condition holds.
                : c1 * // Use this alternative when the preceding condition fails.
                  cC * // Use this value as a factor in the product.
                  (2.0 - cC)); // Use this value as a factor in the product.

        for (int row = 0; row < dimension; row++) // Index this pass using the number of decision coordinates as its boundary.
        { // Process the current item selected by the row index.
            for (int column = 0; column <= row; column++) // Process the indexed range using column to select the current entry.
            { // Process the current item selected by the column index.
                int rc = // Keep the rc local to the operation that uses it below.
                    (row * dimension) + // Include this value in the accumulated sum.
                    column; // Include the column in the accumulated sum.

                double updated = // Keep the updated local to the operation that uses it below.
                    oldCovarianceFactor * // Use the old covariance factor as a factor in the product.
                    covariance[rc]; // Use this value as a factor in the product.

                updated += // Accumulate this contribution in the updated.
                    c1 * // Use this value as a factor in the product.
                    pC[row] * // Use this value as a factor in the product.
                    pC[column]; // Use this value as a factor in the product.

                double rankUpdate = 0.0; // Keep the rank update local to the operation that uses it below.

                for (int rank = 0; // Process the indexed range using rank to select the current entry.
                     rank < activeWeights.Length; // Keep this pass within the range ending at activeWeights.Length.
                     rank++) // Advance the traversal index only after processing the current entry.
                { // Process the current item selected by the rank index.
                    int index = order[rank]; // Keep the index local to the operation that uses it below.
                    double[] step = normalizedSteps[index]; // Read the size of the proposed update from the relevant indexed position.

                    rankUpdate += // Accumulate this contribution in the rank update.
                        activeWeights[rank] * // Use this value as a factor in the product.
                        activeStepScale[rank] * // Use this value as a factor in the product.
                        step[row] * // Use the indexed entry from the size of the proposed update in the multiplicative term.
                        step[column]; // Use the indexed entry from the size of the proposed update in the multiplicative term.
                } // Finish the current indexed update before advancing rank.

                updated += // Accumulate this contribution in the updated.
                    cMu * // Use the c mu as a factor in the product.
                    rankUpdate; // Use the rank update as a factor in the product.

                if (!double.IsFinite(updated)) // Reject the invalid input or state before the remaining operation can use it.
                { // Reject values that fail the numeric validity check before further arithmetic.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "Active CMA-ES covariance update became non-finite."); // Supply this fixed value at argument 1 of InvalidOperationException.
                } // Keep the validation failure inside the guard condition.

                covariance[rc] = // Store this step's value in the selected entry of covariance.
                    updated; // Store the updated value for later work in this operation.

                covariance[ // Store this step's value in the selected entry of covariance.
                    (column * dimension) + // Include this value in the accumulated sum.
                    row] = // Include the row in the accumulated sum.
                    updated; // Store the updated value for later work in this operation.
            } // Finish the current indexed update before advancing column.
        } // Finish the current indexed update before advancing row.

    } // Finish the update before the next search step observes the resulting state.

    private static double UpdateSeparableCovariance( // Apply the next separable covariance update within this operation.
        double[] variances, // Receive the variances through the double[] contract.
        double[] axisScales, // Receive the axis scales through the double[] contract.
        double[][] normalizedSteps, // Receive the normalized steps through the double[][] contract.
        int[] order, // Receive the order through the int[] contract.
        double[] positiveWeights, // Receive the positive weights through the double[] contract.
        int dimension, // Use the coordinate count of the representation processed by this operation.
        double muEffective, // Receive the mu effective through the double contract.
        double cCov, // Receive the c cov through the double contract.
        double cC, // Expose the result of update separable covariance through the double contract.
        bool hSigma, // Receive the h sigma through the bool contract.
        double[] pC, // Expose the result of update separable covariance through the double contract.
        double minimumEigenvalue) // Receive the minimum eigenvalue through the double contract.
    { // Keep the intermediate state for UpdateSeparableCovariance local to this update.
        double minVariance = // Keep the min variance local to the operation that uses it below.
            double.PositiveInfinity; // Read the current positive infinity into the local min variance.

        double maxVariance = // Keep the max variance local to the operation that uses it below.
            0.0; // Provide the initial value for the max variance.

        for (int coordinate = 0; // Index this pass using the number of decision coordinates as its boundary.
             coordinate < dimension; // Keep this pass within the range ending at dimension.
             coordinate++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the coordinate index.
            double rankMu = 0.0; // Keep the rank mu local to the operation that uses it below.

            for (int rank = 0; // Process the indexed range using rank to select the current entry.
                 rank < positiveWeights.Length; // Keep this pass within the range ending at positiveWeights.Length.
                 rank++) // Advance the traversal index only after processing the current entry.
            { // Process the current item selected by the rank index.
                double step = // Read the size of the proposed update from the relevant indexed position.
                    normalizedSteps[ // Provide the initial value for the step.
                        order[rank]][coordinate]; // Finish establishing the local step before using it below.

                rankMu += // Accumulate this contribution in the rank mu.
                    positiveWeights[rank] * // Use this value as a factor in the product.
                    step * // Use the size of the proposed update in the multiplicative term.
                    step; // Use the size of the proposed update in the multiplicative term.
            } // Finish the current indexed update before advancing rank.

            double retention = // Keep the retention local to the operation that uses it below.
                1.0 - // Use this value as the starting value of the difference.
                cCov + // Subtract the c cov from the first term.
                (hSigma // Include this value in the accumulated sum.
                    ? 0.0 // Use this value when the preceding condition holds.
                    : (cCov / muEffective) * // Use this alternative when the preceding condition fails.
                      cC * // Use this value as a factor in the product.
                      (2.0 - cC)); // Use this value as a factor in the product.

            double updated = // Keep the updated local to the operation that uses it below.
                (retention * // Include this value in the accumulated sum.
                 variances[coordinate]) + // Use this value as a factor in the product.
                ((cCov / muEffective) * // Include this value in the accumulated sum.
                 pC[coordinate] * // Use this value as a factor in the product.
                 pC[coordinate]) + // Use this value as a factor in the product.
                (cCov * // Include this value in the accumulated sum.
                 (1.0 - (1.0 / muEffective)) * // Use this value as a factor in the product.
                 rankMu); // Use the rank mu as a factor in the product.

            if (!double.IsFinite(updated)) // Reject the invalid input or state before the remaining operation can use it.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "sep-CMA-ES diagonal covariance update became non-finite."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Keep the validation failure inside the guard condition.

            updated = // Replace the updated with the value returned by Max.
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    minimumEigenvalue, // Use this as the first value in the max comparison.
                    updated); // Compare against this second value before choosing the max.

            variances[coordinate] = // Store this step's value in the selected entry of variances.
                updated; // Store the updated value for later work in this operation.

            axisScales[coordinate] = // Store this step's value in the selected entry of axisScales.
                Math.Sqrt(updated); // Take the square root after computing the supplied expression.

            minVariance = // Replace the min variance with the value returned by Min.
                Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                    minVariance, // Use this as the first value in the min comparison.
                    updated); // Compare against this second value before choosing the min.

            maxVariance = // Replace the max variance with the value returned by Max.
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    maxVariance, // Use this as the first value in the max comparison.
                    updated); // Compare against this second value before choosing the max.
        } // Finish the current indexed update before advancing coordinate.

        return // Return the computed value without retaining local intermediate state.
            maxVariance / // Use the max variance as the numerator.
            minVariance; // Use this denominator to scale the numerator.
    } // Finish the update before the next search step observes the resulting state.

    private static double[] BuildPositiveWeights( // Expose the result of build positive weights through the double[] contract.
        int parentCount) // Use the caller's parent count to scope this operation.
    { // Prepare the local state needed to produce the result of BuildPositiveWeights.
        double[] weights = // Allocate storage for the configured weight data before filling its entries.
            new double[parentCount]; // Allocate the array that will hold the configured weight data.

        double sum = 0.0; // Initialize the running sum before accumulating contributions.

        for (int rank = 0; // Process the indexed range using rank to select the current entry.
             rank < parentCount; // Keep this pass within the range ending at parentCount.
             rank++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the rank index.
            double weight = // Keep the weight local to the operation that uses it below.
                Math.Log( // Compute the configured weight data using the operation and inputs below.
                    parentCount + 0.5) - // Pass the sum of these contributions to Log.
                Math.Log(rank + 1.0); // Compute the configured weight data using the operation and inputs below.

            weights[rank] = weight; // Write the indexed entry from the configured weight data into its indexed slot.
            sum += weight; // Accumulate this contribution in the running sum.
        } // Finish the current indexed update before advancing rank.

        for (int rank = 0; // Process the indexed range using rank to select the current entry.
             rank < parentCount; // Keep this pass within the range ending at parentCount.
             rank++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the rank index.
            weights[rank] /= sum; // Normalize the indexed entry from the configured weight data by the supplied divisor.
        } // Finish the current indexed update before advancing rank.

        return weights; // Return the configured weight data to the caller.
    } // End BuildPositiveWeights after resolving its result or failure path.

    private static double[] BuildActiveWeights( // Expose the result of build active weights through the double[] contract.
        int populationSize, // Use the number of active candidates rather than the allocated population capacity.
        int parentCount, // Use the caller's parent count to scope this operation.
        double[] positiveWeights, // Receive the positive weights through the double[] contract.
        double dimension, // Use the number of decision coordinates supplied by the caller.
        double muEffectivePositive, // Receive the mu effective positive through the double contract.
        double c1, // Expose the result of build active weights through the double[] contract.
        double cMu) // Receive the c mu through the double contract.
    { // Prepare the local state needed to produce the result of BuildActiveWeights.
        if (cMu <= 0.0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(parentCount), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                "Active CMA-ES requires a parent configuration with positive rank-mu learning rate."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        double[] weights = // Allocate storage for the configured weight data before filling its entries.
            new double[populationSize]; // Allocate the array that will hold the configured weight data.

        for (int i = 0; i < parentCount; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            weights[i] = positiveWeights[i]; // Load the indexed entry from the configured weight data from the selected buffer position.
        } // Finish the current indexed update before advancing i.

        double negativeAbsoluteSum = 0.0; // Keep the negative absolute sum local to the operation that uses it below.
        double negativeSquaredSum = 0.0; // Keep the negative squared sum local to the operation that uses it below.

        double zeroCrossing = // Keep the zero crossing local to the operation that uses it below.
            (populationSize + 1.0) / // Use this value as the numerator.
            2.0; // Use this denominator to scale the numerator.

        for (int rank = parentCount; // Index this pass using the active population size as its boundary.
             rank < populationSize; // Keep this pass within the range ending at populationSize.
             rank++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the rank index.
            double rawWeight = // Keep the raw weight local to the operation that uses it below.
                Math.Log(zeroCrossing) - // Use this value as the starting value of the difference.
                Math.Log(rank + 1.0); // Subtract this value from the first term.

            if (rawWeight >= 0.0) // Enter this case when the value reaches the upper side of the comparison boundary.
            { // Keep the work that depends on this condition within the guarded path.
                // A custom parent count may stop before the canonical
                // positive-weight boundary. Such omitted positive ranks
                // contribute zero rather than being reinterpreted as
                // negative covariance information.
                weights[rank] = 0.0; // Write the indexed entry from the configured weight data into its indexed slot.
                continue; // Leave this entry out of the remaining work for the current pass.
            } // Rejoin the enclosing operation after handling this condition.

            double magnitude = // Keep the magnitude local to the operation that uses it below.
                -rawWeight; // Compute the initial magnitude with the indicated sign or logical test.

            weights[rank] = // Write the indexed entry from the configured weight data into its indexed slot.
                rawWeight; // Store the updated value for later work in this operation.

            negativeAbsoluteSum += magnitude; // Accumulate this contribution in the negative absolute sum.
            negativeSquaredSum += // Accumulate this contribution in the negative squared sum.
                magnitude * // Use the magnitude as a factor in the product.
                magnitude; // Use the magnitude as a factor in the product.
        } // Finish the current indexed update before advancing rank.

        if (negativeAbsoluteSum <= 0.0 || // Reject the invalid input or state before the remaining operation can use it.
            negativeSquaredSum <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(parentCount), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                "Active CMA-ES requires at least one strictly negative ranked covariance weight."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        double muEffectiveNegative = // Keep the mu effective negative local to the operation that uses it below.
            (negativeAbsoluteSum * // Use this value as the numerator.
             negativeAbsoluteSum) / // Use the negative absolute sum as a factor in the product.
            negativeSquaredSum; // Use this denominator to scale the numerator.

        double alphaMu = // Keep the alpha mu local to the operation that uses it below.
            1.0 + // Include this value in the accumulated sum.
            (c1 / cMu); // Include this value in the accumulated sum.

        double alphaMuEffective = // Keep the alpha mu effective local to the operation that uses it below.
            1.0 + // Include this value in the accumulated sum.
            ((2.0 * muEffectiveNegative) / // Include this value in the accumulated sum.
             (muEffectivePositive + 2.0)); // Use this denominator to scale the numerator.

        double alphaPositiveDefinite = // Keep the alpha positive definite local to the operation that uses it below.
            (1.0 - c1 - cMu) / // Use this value as the numerator.
            (dimension * cMu); // Use this denominator to scale the numerator.

        double negativeMass = // Keep the negative mass local to the operation that uses it below.
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                0.0, // Use this as the first value in the max comparison.
                Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                    alphaMu, // Use this as the first value in the min comparison.
                    Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                        alphaMuEffective, // Use this as the first value in the min comparison.
                        alphaPositiveDefinite))); // Compare against this second value before choosing the min.

        for (int rank = parentCount; // Index this pass using the active population size as its boundary.
             rank < populationSize; // Keep this pass within the range ending at populationSize.
             rank++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the rank index.
            weights[rank] = // Write the indexed entry from the configured weight data into its indexed slot.
                (weights[rank] / // Use this value as a factor in the product.
                 negativeAbsoluteSum) * // Use this denominator to scale the numerator.
                negativeMass; // Use the negative mass as a factor in the product.
        } // Finish the current indexed update before advancing rank.

        return weights; // Return the configured weight data to the caller.
    } // End BuildActiveWeights after resolving its result or failure path.

    private static double ResolveSeparableCovarianceLearningRate( // Expose the result of resolve separable covariance learning rate through the double contract.
        double dimension, // Use the number of decision coordinates supplied by the caller.
        double muEffective) // Receive the mu effective through the double contract.
    { // Resolve the requested value from the available inputs and state.
        double defaultRate = // Keep the default rate local to the operation that uses it below.
            (1.0 / muEffective) * // Use this value as a factor in the product.
            (2.0 / // Use this value as a factor in the product.
             Math.Pow( // Apply the specified exponent to the supplied base.
                 dimension + Math.Sqrt(2.0), // Include the number of decision coordinates as an additive contribution.
                 2.0)); // Use this fixed numeric input at argument 2 of Pow.

        defaultRate += // Accumulate this contribution in the default rate.
            (1.0 - (1.0 / muEffective)) * // Use this value as a factor in the product.
            Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                1.0, // Use this as the first value in the min comparison.
                ((2.0 * muEffective) - 1.0) / // Compare against this second value before choosing the min.
                (Math.Pow(dimension + 2.0, 2.0) + // Use this denominator to scale the numerator.
                 muEffective)); // Include the mu effective in the accumulated sum.

        return // Return the result produced by Min directly to the caller.
            Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                1.0, // Use this as the first value in the min comparison.
                ((dimension + 2.0) / 3.0) * // Compare against this second value before choosing the min.
                defaultRate); // Use the default rate as a factor in the product.
    } // End the lookup after resolving the requested value or its failure path.

    private static double[] ResolveInitialMean( // Expose the result of resolve initial mean through the double[] contract.
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        CmaEsParameters parameters) // Use the method-specific settings supplied by the caller.
    { // Resolve the requested value from the available inputs and state.
        int dimension = searchSpace.Dimension; // Use the representation's dimension to keep candidate storage aligned with the bounds.

        if (parameters.InitialMean is not null) // Use the completed condition to select whether this branch may proceed.
        { // Use the optional input only after verifying that it was supplied.
            if (parameters.InitialMean.Length != dimension) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "InitialMean dimension does not match the search space.", // Supply this fixed value at argument 1 of ArgumentException.
                    nameof(parameters)); // Use the value computed by nameof as an input to ArgumentException.
            } // Continue into the operation only when the guard permits it.

            double[] mean = // Keep the mean local to the operation that uses it below.
                (double[])parameters.InitialMean.Clone(); // Provide the initial value for the mean.

            if (!searchSpace.Contains(mean)) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(parameters), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                    "InitialMean must belong to the bounded search space."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
            } // Continue into the operation only when the guard permits it.

            return mean; // Return the current mean to the caller.
        } // Rejoin the common path after processing the available optional input.

        double[] center = // Keep the center local to the operation that uses it below.
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        ReadOnlySpan<double> lower = // Read the lower endpoints through a non-owning view of the configured bounds.
            searchSpace.LowerBounds; // Read the current lower bounds into the local lower.

        ReadOnlySpan<double> upper = // Read the upper endpoints through a non-owning view of the configured bounds.
            searchSpace.UpperBounds; // Read the current upper bounds into the local upper.

        for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
        { // Process the current item selected by the i index.
            center[i] = // Store this step's value in the selected entry of center.
                0.5 * // Use this value as a factor in the product.
                (lower[i] + upper[i]); // Use this value as a factor in the product.
        } // Finish the current indexed update before advancing i.

        return center; // Pass the resulting center back to the caller.
    } // End the lookup after resolving the requested value or its failure path.

    private static double ResolveInitialStepSize( // Expose the result of resolve initial step size through the double contract.
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        CmaEsParameters parameters) // Use the method-specific settings supplied by the caller.
    { // Resolve the requested value from the available inputs and state.
        if (parameters.InitialStepSize.HasValue) // Use the completed condition to select whether this branch may proceed.
        { // Resolve this case immediately instead of running the rest of the operation.
            return parameters.InitialStepSize.Value; // Expose the resulting value to the caller.
        } // Continue into the remaining work only when this early-return condition does not hold.

        ReadOnlySpan<double> lower = // Read the lower endpoints through a non-owning view of the configured bounds.
            searchSpace.LowerBounds; // Read the current lower bounds into the local lower.

        ReadOnlySpan<double> upper = // Read the upper endpoints through a non-owning view of the configured bounds.
            searchSpace.UpperBounds; // Read the current upper bounds into the local upper.

        double squaredWidthSum = 0.0; // Keep the squared width sum local to the operation that uses it below.

        for (int i = 0; i < searchSpace.Dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
        { // Process the current item selected by the i index.
            double width = // Keep the width local to the operation that uses it below.
                upper[i] - // Use the indexed entry from the upper bound as the starting value of the difference.
                lower[i]; // Use the indexed entry from the lower bound as the reference being subtracted.

            squaredWidthSum += // Accumulate this contribution in the squared width sum.
                width * // Use the width as a factor in the product.
                width; // Use the width as a factor in the product.
        } // Finish the current indexed update before advancing i.

        double rmsWidth = // Keep the rms width local to the operation that uses it below.
            Math.Sqrt( // Take the square root of the expression assembled below.
                squaredWidthSum / // Use the squared width sum as the numerator.
                searchSpace.Dimension); // Use the number of decision coordinates as the normalization divisor.

        double sigma = // Keep the sigma local to the operation that uses it below.
            0.3 * // Use this value as a factor in the product.
            rmsWidth; // Use the rms width as a factor in the product.

        if (!double.IsFinite(sigma) || // Reject the invalid input or state before the remaining operation can use it.
            sigma <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Unable to derive a valid default Advanced CMA-ES initial step size."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.

        return sigma; // Pass the resulting sigma back to the caller.
    } // End the lookup after resolving the requested value or its failure path.

    private static double EuclideanNorm( // Expose the result of euclidean norm through the double contract.
        ReadOnlySpan<double> vector) // Receive the vector through the ReadOnlySpan<double> contract.
    { // Prepare the local state needed to produce the result of EuclideanNorm.
        double squared = 0.0; // Keep the squared local to the operation that uses it below.

        for (int i = 0; i < vector.Length; i++) // Visit each element of vector in index order.
        { // Process the current item selected by the i index.
            squared += // Accumulate this contribution in the squared.
                vector[i] * // Use this value as a factor in the product.
                vector[i]; // Use this value as a factor in the product.
        } // Finish the current indexed update before advancing i.

        return Math.Sqrt(squared); // Return the result produced by Sqrt directly to the caller.
    } // End EuclideanNorm after resolving its result or failure path.

    private static int CompareFitness( // Expose the result of compare fitness through the int contract.
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        double left, // Receive the left through the double contract.
        double right) // Receive the right through the double contract.
    { // Prepare the local state needed to produce the result of CompareFitness.
        if (sense.IsBetter(left, right)) // Use the predicate's outcome to decide whether to enter the guarded work.
        { // Enter the replacement path only for a better objective under the configured sense.
            return -1; // Return the signed result selected by this branch.
        } // Keep the improvement update within the successful comparison branch.

        if (sense.IsBetter(right, left)) // Use the predicate's outcome to decide whether to enter the guarded work.
        { // Enter the replacement path only for a better objective under the configured sense.
            return 1; // Return the ordering result selected by the comparison above.
        } // Keep the improvement update within the successful comparison branch.

        return 0; // Return the ordering result selected by the comparison above.
    } // End CompareFitness after resolving its result or failure path.
} // End the scope of the members that make up AdvancedCmaEsKernel.
