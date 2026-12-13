using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.CMAES; // Keep the following types in the MetaheuristicsPlatform.Algorithms.CMAES namespace.

/// <summary>
/// Canonical full-covariance CMA-ES with positive logarithmic recombination,
/// rank-one/rank-mu covariance adaptation and cumulative step-size adaptation.
/// </summary>
public sealed class CmaEsOptimizer : // Keep the state and operations for CmaEsOptimizer together.
    IMetaheuristic<double[], CmaEsParameters> // Provide the IMetaheuristic<double[], CmaEsParameters> contract through this implementation.
{ // Keep the implementation and owned state for CmaEsOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.CmaEs, // Set the id for later work on this path.
            Name = "Covariance Matrix Adaptation Evolution Strategy", // Set the constructed object's name before using it.
            Acronym = "CMA-ES", // Set the constructed object's acronym before using it.
            SolutionModel = // Set the constructed object's solution model before using it.
                MetaheuristicSolutionModel.Population, // Use this value for the solution model update.
            Families = // Group the implementation under the scientific families listed below.
                MetaheuristicFamily.Evolutionary, // Use this value for the families update.
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.EvolutionaryOperators | // Compute the next mechanisms from the following expression.
                MetaheuristicMechanism.Adaptive | // Advertise the algorithm's adaptive update mechanism.
                MetaheuristicMechanism.MemoryBased, // Include this flag alongside the other capabilities described by the mask.
            SearchSpaces = // Declare the search-space representations supported by this catalog descriptor.
                SearchSpaceKind.Continuous, // Use this value for the search spaces update.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
            [ // Provide the following sequence in the order expected by its consumer.
                CmaEsReferences.HansenOstermeier2001, // Include this entry in the order expected by the collection's consumer.
                CmaEsReferences.HansenMullerKoumoutsakos2003 // Include this entry in the order expected by the collection's consumer.
            ] // Complete the sequence before passing its elements to the next operation.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public CmaEsParameters CreateDefaultParameters() => // Expose the default configuration separately from the active run.
        new(); // Start with a freshly constructed value using its default configuration.

    /// <summary>Runs this optimizer against the supplied problem using the configured search and stopping policies.</summary>
    /// <param name="problem">Problem that supplies the objective and its optimization direction.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="solutionCloner">Cloner used to capture independent solution snapshots.</param>
    /// <param name="stoppingCriterion">Criterion evaluated at the checkpoints defined by the implementation.</param>
    /// <param name="options">Optional run-wide settings such as the random seed.</param>
    /// <param name="callback">Optional observer of the optimization lifecycle.</param>
    /// <param name="cancellationToken">Token the run can observe when cancellation is requested.</param>
    /// <returns>The optimization result, including the best solution tracked by the run.</returns>
    public OptimizationResult<double[]> Optimize( // Start the platform lifecycle with the problem and policies chosen by the caller.
        IOptimizationProblem<double[]> problem, // Problem that supplies the objective and its optimization direction.
        CmaEsParameters parameters, // Algorithm-specific configuration for this run.
        ISolutionCloner<double[]> solutionCloner, // Cloner used to capture independent solution snapshots.
        IStoppingCriterion stoppingCriterion, // Receive the policy that decides when to stop at a checkpoint.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        IOptimizationCallback<double[]>? callback = null, // Optional observer of the optimization lifecycle.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.
        ArgumentNullException.ThrowIfNull(stoppingCriterion); // Require the policy that controls termination at search checkpoints.

        parameters.Validate(); // Reject inconsistent search settings before using them.

        if (problem is not // Reject the invalid input or state before the remaining operation can use it.
            ISpanContinuousOptimizationProblem continuousProblem) // Use the completed condition to select whether this branch may proceed.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new NotSupportedException( // Reject an operation outside the contract supported by this implementation.
                "CMA-ES requires ISpanContinuousOptimizationProblem."); // Supply this fixed value at argument 1 of NotSupportedException.
        } // Continue into the operation only when the guard permits it.

        int dimension = // Resolve the number of coordinates before allocating or traversing candidate storage.
            continuousProblem.SearchSpace.Dimension; // Read the current dimension into the local dimension.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "CMA-ES requires a positive search-space dimension."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        int lambda = // Keep the lambda local to the operation that uses it below.
            parameters.PopulationSize > 0 // Resolve lambda using the condition that selects the appropriate value.
                ? parameters.PopulationSize // Use this value when the preceding condition holds.
                : 4 + // Use this alternative when the preceding condition fails.
                  (int)Math.Floor( // Include this value in the accumulated sum.
                      3.0 * // Use this value as a factor in the product.
                      Math.Log(dimension)); // Use this value as a factor in the product.

        lambda = // Replace the lambda with the value returned by Max.
            Math.Max(2, lambda); // Use the result of Max to refresh the lambda.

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

        double[] weights = // Compute the configured weight data once for the operations that follow.
            BuildPositiveWeights(mu); // Compute the configured weight data using the operation and inputs below.

        double squaredWeightSum = 0.0; // Keep the squared weight sum local to the operation that uses it below.

        for (int i = 0; i < weights.Length; i++) // Visit each element of weights in index order.
        { // Process the current item selected by the i index.
            squaredWeightSum += // Accumulate this contribution in the squared weight sum.
                weights[i] * // Use the indexed entry from the configured weight data in the multiplicative term.
                weights[i]; // Use the indexed entry from the configured weight data in the multiplicative term.
        } // Finish the current indexed update before advancing i.

        double muEffective = // Keep the mu effective local to the operation that uses it below.
            1.0 / // Use this value as the numerator.
            squaredWeightSum; // Use this denominator to scale the numerator.

        double n = // Keep the n local to the operation that uses it below.
            dimension; // Keep dimension as the initial n for this operation.

        double cSigma = // Keep the c sigma local to the operation that uses it below.
            (muEffective + 2.0) / // Use this value as the numerator.
            (n + muEffective + 5.0); // Use this denominator to scale the numerator.

        double dSigma = // Keep the d sigma local to the operation that uses it below.
            1.0 + // Include this value in the accumulated sum.
            (2.0 * // Include this value in the accumulated sum.
             Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                 0.0, // Use this as the first value in the max comparison.
                 Math.Sqrt( // Take the square root of the expression assembled below.
                     (muEffective - 1.0) / // Use this value as the numerator.
                     (n + 1.0)) - // Use this denominator to scale the numerator.
                 1.0)) + // Subtract this value from the first term.
            cSigma; // Include the c sigma in the accumulated sum.

        double cC = // Keep the c c local to the operation that uses it below.
            (4.0 + (muEffective / n)) / // Use this value as the numerator.
            (n + 4.0 + // Use this denominator to scale the numerator.
             ((2.0 * muEffective) / n)); // Include this value in the accumulated sum.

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

        double[] covariance = // Keep the covariance local to the operation that uses it below.
            new double[dimension * dimension]; // Reserve the ordered storage for covariance before its entries are used.

        double[] eigenvectors = // Keep the eigenvectors local to the operation that uses it below.
            new double[dimension * dimension]; // Reserve the ordered storage for eigenvectors before its entries are used.

        double[] axisScales = // Keep the axis scales local to the operation that uses it below.
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
        { // Process the current item selected by the i index.
            covariance[(i * dimension) + i] = 1.0; // Store this step's value in the selected entry of covariance.
            eigenvectors[(i * dimension) + i] = 1.0; // Store this step's value in the selected entry of eigenvectors.
            axisScales[i] = 1.0; // Store this step's value in the selected entry of axisScales.
        } // Finish the current indexed update before advancing i.

        double conditionNumber = 1.0; // Keep the condition number local to the operation that uses it below.

        double[] pSigma = // Keep the p sigma local to the operation that uses it below.
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        double[] pC = // Keep the p c local to the operation that uses it below.
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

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
            population[k] = // Write the indexed entry from the parent population into its indexed slot.
                new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

            normalizedSteps[k] = // Store this step's value in the selected entry of normalizedSteps.
                new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

            order[k] = k; // Store this step's value in the selected entry of order.
        } // Finish the current indexed update before advancing k.

        double[] z = // Keep the z local to the operation that uses it below.
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        double[] transformed = // Keep the transformed local to the operation that uses it below.
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        double[] deltaMean = // Keep the delta mean local to the operation that uses it below.
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        double[] whitenedDelta = // Keep the whitened delta local to the operation that uses it below.
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        var gaussian = // Keep the gaussian local to the operation that uses it below.
            new CmaEsGaussianSampler(); // Construct the value used for gaussian before invoking its consumers.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<double[]>( // Create shared evaluation, stopping, and progress accounting for continuous vectors.
                Descriptor, // Supply Descriptor as input 1 to OptimizationContext<double[]>.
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

            double? generationBest = // Keep the generation best local to the operation that uses it below.
                null; // Provide the initial value for the generation best.

            for (int k = 0; k < lambda; k++) // Process the indexed range using k to select the current entry.
            { // Process the current item selected by the k index.
                gaussian.Fill( // Initialize the selected region with a uniform value.
                    context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                    z); // Supply z as input 2 to Fill.

                CmaEsSymmetricEigenSolver.Transform( // Perform the transform operation before continuing with this path.
                    eigenvectors, // Supply eigenvectors as input 1 to Transform.
                    axisScales, // Supply axisScales as input 2 to Transform.
                    z, // Supply z as input 3 to Transform.
                    transformed); // Supply transformed as input 4 to Transform.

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
                        "CMA-ES requires finite objective values."); // Supply this fixed value at argument 1 of InvalidOperationException.
                } // Keep the validation failure inside the guard condition.

                fitness[k] = // Write the indexed entry from the fitness data into its indexed slot.
                    objective; // Store the updated value for later work in this operation.

                if (!generationBest.HasValue || // Take this branch when any of the stated alternatives holds.
                    problem.Sense.IsBetter( // Allow this alternative condition to satisfy the check.
                        objective, // Pass the objective value to IsBetter.
                        generationBest.Value)) // Use generationBest's value as an input to IsBetter.
                { // Enter the replacement path only for a better objective under the configured sense.
                    generationBest = // Set the generation best for later work on this path.
                        objective; // Use this value for the generation best update.
                } // Keep the improvement update within the successful comparison branch.

                StoppingDecision partialStop = // Keep the partial stop local to the operation that uses it below.
                    context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

                if (partialStop.ShouldStop) // Use the configured stopping decision before performing more search work.
                { // Honor the current stop decision before attempting more search work.
                    // No covariance/mean update from a partial generation.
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
                int index = // Keep the index local to the operation that uses it below.
                    order[rank]; // Provide the initial value for the index.

                double weight = // Read the configured weight data from the relevant indexed position.
                    weights[rank]; // Provide the initial value for the weight.

                double[] candidate = // Read the candidate solution from the relevant indexed position.
                    population[index]; // Provide the initial value for the candidate.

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

            CmaEsSymmetricEigenSolver.ApplyInverseSquareRoot( // Apply the prepared operation through ApplyInverseSquareRoot at this point.
                eigenvectors, // Supply eigenvectors as input 1 to ApplyInverseSquareRoot.
                axisScales, // Supply axisScales as input 2 to ApplyInverseSquareRoot.
                deltaMean, // Supply deltaMean as input 3 to ApplyInverseSquareRoot.
                whitenedDelta); // Supply whitenedDelta as input 4 to ApplyInverseSquareRoot.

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

            double oldCovarianceFactor = // Keep the old covariance factor local to the operation that uses it below.
                1.0 - // Use this value as the starting value of the difference.
                c1 - // Subtract this value from the first term.
                cMu + // Subtract the c mu from the first term.
                (hSigma // Include this value in the accumulated sum.
                    ? 0.0 // Use this value when the preceding condition holds.
                    : c1 * // Use this alternative when the preceding condition fails.
                      cC * // Use this value as a factor in the product.
                      (2.0 - cC)); // Use this value as a factor in the product.

            for (int row = 0; // Index this pass using the number of decision coordinates as its boundary.
                 row < dimension; // Keep this pass within the range ending at dimension.
                 row++) // Advance the traversal index only after processing the current entry.
            { // Process the current item selected by the row index.
                for (int column = 0; // Process the indexed range using column to select the current entry.
                     column <= row; // Keep this pass within the range ending at row.
                     column++) // Advance the traversal index only after processing the current entry.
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

                    double rankMu = 0.0; // Keep the rank mu local to the operation that uses it below.

                    for (int rank = 0; // Process the indexed range using rank to select the current entry.
                         rank < mu; // Keep this pass within the range ending at mu.
                         rank++) // Advance the traversal index only after processing the current entry.
                    { // Process the current item selected by the rank index.
                        int index = // Keep the index local to the operation that uses it below.
                            order[rank]; // Provide the initial value for the index.

                        double[] step = // Read the size of the proposed update from the relevant indexed position.
                            normalizedSteps[index]; // Provide the initial value for the step.

                        rankMu += // Accumulate this contribution in the rank mu.
                            weights[rank] * // Use the indexed entry from the configured weight data in the multiplicative term.
                            step[row] * // Use the indexed entry from the size of the proposed update in the multiplicative term.
                            step[column]; // Use the indexed entry from the size of the proposed update in the multiplicative term.
                    } // Finish the current indexed update before advancing rank.

                    updated += // Accumulate this contribution in the updated.
                        cMu * // Use the c mu as a factor in the product.
                        rankMu; // Use the rank mu as a factor in the product.

                    if (!double.IsFinite(updated)) // Reject the invalid input or state before the remaining operation can use it.
                    { // Reject values that fail the numeric validity check before further arithmetic.
                        throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                            "CMA-ES covariance update became non-finite."); // Supply this fixed value at argument 1 of InvalidOperationException.
                    } // Keep the validation failure inside the guard condition.

                    covariance[rc] = // Store this step's value in the selected entry of covariance.
                        updated; // Store the updated value for later work in this operation.

                    covariance[ // Store this step's value in the selected entry of covariance.
                        (column * dimension) + // Include this value in the accumulated sum.
                        row] = // Include the row in the accumulated sum.
                        updated; // Store the updated value for later work in this operation.
                } // Finish the current indexed update before advancing column.
            } // Finish the current indexed update before advancing row.

            sigma *= // Scale the sigma before using it again.
                Math.Exp( // Use the result of Exp to refresh the sigma.
                    (cSigma / dSigma) * // Use this value as a factor in the product.
                    ((pSigmaNorm / chiN) - // Use this value as a factor in the product.
                     1.0)); // Subtract this value from the first term.

            if (!double.IsFinite(sigma) || // Reject the invalid input or state before the remaining operation can use it.
                sigma <= 0.0) // Allow this final alternative to satisfy the branch condition.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "CMA-ES step-size adaptation produced an invalid sigma."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Keep the validation failure inside the guard condition.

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

            if (!double.IsFinite(conditionNumber) || // Reject the invalid input or state before the remaining operation can use it.
                conditionNumber <= 0.0) // Allow this final alternative to satisfy the branch condition.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "CMA-ES covariance condition estimate is invalid."); // Supply this fixed value at argument 1 of InvalidOperationException.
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

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumCmaEsGenerations", // Supply the literal text used by Stop on this path.
                "The configured CMA-ES generation limit was reached."), // Supply the literal text used by Stop on this path.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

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

            weights[rank] = // Write the indexed entry from the configured weight data into its indexed slot.
                weight; // Store the updated value for later work in this operation.

            sum += // Accumulate this contribution in the running sum.
                weight; // Use this value for the sum update.
        } // Finish the current indexed update before advancing rank.

        for (int rank = 0; // Process the indexed range using rank to select the current entry.
             rank < parentCount; // Keep this pass within the range ending at parentCount.
             rank++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the rank index.
            weights[rank] /= // Normalize the indexed entry from the configured weight data by the supplied divisor.
                sum; // Store the updated value for later work in this operation.
        } // Finish the current indexed update before advancing rank.

        return weights; // Return the configured weight data to the caller.
    } // End BuildPositiveWeights after resolving its result or failure path.

    private static double[] ResolveInitialMean( // Expose the result of resolve initial mean through the double[] contract.
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        CmaEsParameters parameters) // Use the method-specific settings supplied by the caller.
    { // Resolve the requested value from the available inputs and state.
        int dimension = // Resolve the number of coordinates before allocating or traversing candidate storage.
            searchSpace.Dimension; // Read the current dimension into the local dimension.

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
                width * width; // Compute the next squared width sum from the following expression.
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
                "Unable to derive a valid default CMA-ES initial step size."); // Supply this fixed value at argument 1 of InvalidOperationException.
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
} // End the scope of the members that make up CmaEsOptimizer.
