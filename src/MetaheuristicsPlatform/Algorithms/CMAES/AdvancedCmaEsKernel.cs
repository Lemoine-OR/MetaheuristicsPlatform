using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.CMAES;

internal enum AdvancedCmaEsMode
{ // Group the supported values of AdvancedCmaEsMode.
    ActiveFullCovariance = 0,
    SeparableCovariance = 1
} // Close the set of named values used by this enumeration.

internal static class AdvancedCmaEsKernel
{ // Keep the implementation and owned state for AdvancedCmaEsKernel within this type.
    public static OptimizationResult<double[]> Optimize(
        MetaheuristicDescriptor descriptor, // Use the implementation descriptor supplied by the caller.
        AdvancedCmaEsMode mode,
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
                "Advanced CMA-ES requires ISpanContinuousOptimizationProblem.");
        } // Continue into the operation only when the guard permits it.

        int dimension = continuousProblem.SearchSpace.Dimension; // Read the representation dimension from the configured search space.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Advanced CMA-ES requires a positive search-space dimension.");
        } // Continue into the operation only when the guard permits it.

        int lambda =
            parameters.PopulationSize > 0 // Resolve lambda using the condition that selects the appropriate value.
                ? parameters.PopulationSize
                : 4 + (int)Math.Floor(3.0 * Math.Log(dimension));

        lambda = Math.Max(2, lambda);

        int mu =
            parameters.ParentCount > 0
                ? parameters.ParentCount
                : lambda / 2;

        if (mu <= 0 || mu > lambda)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(parameters.ParentCount),
                "Resolved CMA-ES parent count must lie in [1,lambda].");
        } // Continue into the operation only when the guard permits it.

        if (mode == AdvancedCmaEsMode.ActiveFullCovariance &&
            mu >= lambda)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(parameters.ParentCount),
                "Active CMA-ES requires at least one non-parent offspring.");
        } // Continue into the operation only when the guard permits it.

        double[] positiveWeights = BuildPositiveWeights(mu);
        double squaredWeightSum = 0.0;

        for (int i = 0; i < positiveWeights.Length; i++) // Visit each element of positiveWeights in index order.
        { // Process the current item selected by the i index.
            squaredWeightSum +=
                positiveWeights[i] *
                positiveWeights[i];
        } // Finish the current indexed update before advancing i.

        double muEffective =
            1.0 / squaredWeightSum;

        double n = dimension;

        double cSigma =
            mode == AdvancedCmaEsMode.SeparableCovariance // Resolve c sigma using the condition that selects the appropriate value.
                ? (muEffective + 2.0) /
                  (n + muEffective + 3.0)
                : (muEffective + 2.0) /
                  (n + muEffective + 5.0);

        double dSigma =
            1.0 +
            cSigma +
            (2.0 *
             Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                 0.0, // Use this as the first value in the max comparison.
                 Math.Sqrt( // Take the square root of the expression assembled below.
                     (muEffective - 1.0) /
                     (n + 1.0)) -
                 1.0));

        double cC =
            mode == AdvancedCmaEsMode.SeparableCovariance
                ? 4.0 / (n + 4.0)
                : (4.0 + (muEffective / n)) /
                  (n + 4.0 + ((2.0 * muEffective) / n));

        double c1 =
            2.0 /
            (Math.Pow(n + 1.3, 2.0) +
             muEffective);

        double cMu =
            Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                1.0 - c1, // Use this as the first value in the min comparison.
                (2.0 * // Compare against this second value before choosing the min.
                 (muEffective -
                  2.0 +
                  (1.0 / muEffective))) /
                (Math.Pow(n + 2.0, 2.0) +
                 muEffective));

        double cCovSeparable =
            ResolveSeparableCovarianceLearningRate( // Compute c cov separable from the inputs supplied in the following call.
                n,
                muEffective);

        double[] activeWeights =
            mode == AdvancedCmaEsMode.ActiveFullCovariance // Resolve active weights using the condition that selects the appropriate value.
                ? BuildActiveWeights(
                    lambda,
                    mu,
                    positiveWeights,
                    n,
                    muEffective,
                    c1,
                    cMu)
                : positiveWeights;

        double chiN =
            Math.Sqrt(n) *
            (1.0 -
             (1.0 / (4.0 * n)) +
             (1.0 / (21.0 * n * n)));

        double[] mean = // Compute the current mean once for the operations that follow.
            ResolveInitialMean( // Compute the current mean using the operation and inputs below.
                continuousProblem.SearchSpace, // Use the dimension and bounds from the checked continuous problem contract.
                parameters); // Pass the method-specific settings to ResolveInitialMean.

        double sigma =
            ResolveInitialStepSize( // Compute sigma from the inputs supplied in the following call.
                continuousProblem.SearchSpace, // Use the dimension and bounds from the checked continuous problem contract.
                parameters); // Pass the method-specific settings to ResolveInitialStepSize.

        double[] pSigma = new double[dimension];
        double[] pC = new double[dimension];

        double[] covariance =
            mode == AdvancedCmaEsMode.ActiveFullCovariance // Resolve covariance using the condition that selects the appropriate value.
                ? new double[dimension * dimension]
                : Array.Empty<double>();

        double[] eigenvectors =
            mode == AdvancedCmaEsMode.ActiveFullCovariance // Resolve eigenvectors using the condition that selects the appropriate value.
                ? new double[dimension * dimension]
                : Array.Empty<double>();

        double[] axisScales =
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        double[] variances =
            mode == AdvancedCmaEsMode.SeparableCovariance // Resolve variances using the condition that selects the appropriate value.
                ? new double[dimension]
                : Array.Empty<double>();

        for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
        { // Process the current item selected by the i index.
            axisScales[i] = 1.0; // Store this step's value in the selected entry of axisScales.

            if (mode == AdvancedCmaEsMode.ActiveFullCovariance)
            { // Keep the work that requires this condition separate from its alternative.
                covariance[(i * dimension) + i] = 1.0; // Store this step's value in the selected entry of covariance.
                eigenvectors[(i * dimension) + i] = 1.0; // Store this step's value in the selected entry of eigenvectors.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                variances[i] = 1.0; // Store this step's value in the selected entry of variances.
            } // Finish the alternative path before continuing.
        } // Finish the current indexed update before advancing i.

        double conditionNumber = 1.0;

        double[][] population = // Allocate storage for the parent population before filling its entries.
            new double[lambda][]; // Allocate the array that will hold the parent population.

        double[][] normalizedSteps =
            new double[lambda][]; // Reserve the ordered storage for normalized steps before its entries are used.

        double[] fitness = // Allocate storage for the fitness data before filling its entries.
            new double[lambda]; // Allocate the array that will hold the fitness data.

        int[] order =
            new int[lambda]; // Reserve the ordered storage for order before its entries are used.

        for (int k = 0; k < lambda; k++)
        { // Process the current item selected by the k index.
            population[k] = new double[dimension]; // Write the indexed entry from the parent population into its indexed slot.
            normalizedSteps[k] = new double[dimension]; // Store this step's value in the selected entry of normalizedSteps.
            order[k] = k; // Store this step's value in the selected entry of order.
        } // Finish the current indexed update before advancing k.

        double[] z = new double[dimension];
        double[] transformed = new double[dimension];
        double[] deltaMean = new double[dimension];
        double[] whitenedDelta = new double[dimension];
        double[] negativeWhitened = new double[dimension];
        double[] activeStepScale = new double[lambda];

        var gaussian =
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

        CmaEsState state =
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

            double[] oldMean =
                (double[])mean.Clone();

            double? generationBest = null;

            for (int k = 0; k < lambda; k++)
            { // Process the current item selected by the k index.
                gaussian.Fill(
                    context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                    z);

                if (mode == AdvancedCmaEsMode.ActiveFullCovariance)
                { // Keep the work that requires this condition separate from its alternative.
                    CmaEsSymmetricEigenSolver.Transform(
                        eigenvectors,
                        axisScales,
                        z,
                        transformed);
                } // Finish the selected case before the common continuation.
                else // Select the alternative path when the preceding guard does not hold.
                { // Handle the complementary case after the preceding condition failed.
                    for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
                    { // Process the current item selected by the i index.
                        transformed[i] = // Store this step's value in the selected entry of transformed.
                            axisScales[i] *
                            z[i];
                    } // Finish the current indexed update before advancing i.
                } // Finish the alternative path before continuing.

                double[] candidate = // Read the candidate solution from the relevant indexed position.
                    population[k];

                for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
                { // Process the current item selected by the i index.
                    candidate[i] = // Write the indexed entry from the candidate solution into its indexed slot.
                        oldMean[i] +
                        (sigma * transformed[i]);
                } // Finish the current indexed update before advancing i.

                continuousProblem.SearchSpace.Clamp(
                    candidate.AsSpan()); // Project this proposed value into the permitted interval.

                double[] step = // Read the size of the proposed update from the relevant indexed position.
                    normalizedSteps[k];

                for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
                { // Process the current item selected by the i index.
                    step[i] = // Write the indexed entry from the size of the proposed update into its indexed slot.
                        (candidate[i] -
                         oldMean[i]) /
                        sigma;
                } // Finish the current indexed update before advancing i.

                state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                    new CmaEsState(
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

                if (!double.IsFinite(objective))
                { // Reject values that fail the numeric validity check before further arithmetic.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "Advanced CMA-ES requires finite objective values.");
                } // Keep the validation failure inside the guard condition.

                fitness[k] = objective; // Write the indexed entry from the fitness data into its indexed slot.

                if (!generationBest.HasValue ||
                    problem.Sense.IsBetter(
                        objective, // Pass the objective value to IsBetter.
                        generationBest.Value))
                { // Enter the replacement path only for a better objective under the configured sense.
                    generationBest = objective;
                } // Keep the improvement update within the successful comparison branch.

                StoppingDecision partialStop =
                    context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

                if (partialStop.ShouldStop)
                { // Honor the current stop decision before attempting more search work.
                    // Never update the distribution from a partial generation.
                    return context.Complete( // Finalize the run using the stop decision and state supplied below.
                        partialStop,
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.
                } // Keep the termination handling within the positive stop branch.
            } // Finish the current indexed update before advancing k.

            Array.Sort(
                order,
                (left, right) =>
                    CompareFitness(
                        problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                        fitness[left], // Use the indexed entry from the fitness data as an input to the comparison.
                        fitness[right])); // Use the indexed entry from the fitness data as an input to the comparison.

            Array.Clear(
                mean, // Pass the current mean to Clear.
                0,
                mean.Length);

            for (int rank = 0; rank < mu; rank++)
            { // Process the current item selected by the rank index.
                int index = order[rank];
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
                    (mean[i] -
                     oldMean[i]) /
                    sigma;
            } // Finish the current indexed update before advancing i.

            if (mode == AdvancedCmaEsMode.ActiveFullCovariance)
            { // Keep the work that requires this condition separate from its alternative.
                CmaEsSymmetricEigenSolver.ApplyInverseSquareRoot(
                    eigenvectors,
                    axisScales,
                    deltaMean,
                    whitenedDelta);
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
                { // Process the current item selected by the i index.
                    whitenedDelta[i] = // Store this step's value in the selected entry of whitenedDelta.
                        deltaMean[i] /
                        axisScales[i];
                } // Finish the current indexed update before advancing i.
            } // Finish the alternative path before continuing.

            double sigmaPathScale =
                Math.Sqrt( // Take the square root of the expression assembled below.
                    cSigma *
                    (2.0 - cSigma) *
                    muEffective);

            for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
            { // Process the current item selected by the i index.
                pSigma[i] = // Store this step's value in the selected entry of pSigma.
                    ((1.0 - cSigma) *
                     pSigma[i]) +
                    (sigmaPathScale *
                     whitenedDelta[i]);
            } // Finish the current indexed update before advancing i.

            double pSigmaNorm =
                EuclideanNorm(pSigma);

            double decayCorrection =
                Math.Sqrt( // Take the square root of the expression assembled below.
                    1.0 -
                    Math.Pow( // Apply the specified exponent to the supplied base.
                        1.0 - cSigma,
                        2.0 * generation));

            double normalizedPath =
                pSigmaNorm /
                (decayCorrection * chiN);

            bool hSigma =
                normalizedPath <
                (1.4 +
                 (2.0 / (n + 1.0)));

            double covariancePathScale =
                hSigma // Resolve covariance path scale using the condition that selects the appropriate value.
                    ? Math.Sqrt(
                        cC *
                        (2.0 - cC) *
                        muEffective)
                    : 0.0;

            for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
            { // Process the current item selected by the i index.
                pC[i] = // Store this step's value in the selected entry of pC.
                    ((1.0 - cC) *
                     pC[i]) +
                    (covariancePathScale *
                     deltaMean[i]);
            } // Finish the current indexed update before advancing i.

            if (mode == AdvancedCmaEsMode.ActiveFullCovariance)
            { // Keep the work that requires this condition separate from its alternative.
                UpdateActiveFullCovariance(
                    covariance, // Carry the computed covariance into UpdateActiveFullCovariance.
                    eigenvectors, // Carry the computed eigenvectors into UpdateActiveFullCovariance.
                    axisScales, // Carry the computed axis scales into UpdateActiveFullCovariance.
                    normalizedSteps, // Carry the computed normalized steps into UpdateActiveFullCovariance.
                    order, // Carry the computed order into UpdateActiveFullCovariance.
                    activeWeights, // Carry the computed active weights into UpdateActiveFullCovariance.
                    activeStepScale, // Carry the computed active step scale into UpdateActiveFullCovariance.
                    negativeWhitened, // Carry the computed negative whitened into UpdateActiveFullCovariance.
                    dimension, // Pass the number of decision coordinates to UpdateActiveFullCovariance.
                    mu,
                    c1,
                    cMu, // Carry the computed c mu into UpdateActiveFullCovariance.
                    cC,
                    hSigma, // Carry the computed h sigma into UpdateActiveFullCovariance.
                    pC);

                conditionNumber =
                    CmaEsSymmetricEigenSolver.Decompose(
                        covariance,
                        dimension, // Pass the number of decision coordinates to Decompose.
                        parameters.MinimumCovarianceEigenvalue, // Use the configured minimum covariance eigenvalue for this operation.
                        eigenvectors,
                        axisScales);

                CmaEsSymmetricEigenSolver.ReconstructPositiveDefinite(
                    eigenvectors,
                    axisScales,
                    covariance);
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                conditionNumber =
                    UpdateSeparableCovariance(
                        variances, // Carry the computed variances into UpdateSeparableCovariance.
                        axisScales, // Carry the computed axis scales into UpdateSeparableCovariance.
                        normalizedSteps, // Carry the computed normalized steps into UpdateSeparableCovariance.
                        order, // Carry the computed order into UpdateSeparableCovariance.
                        positiveWeights, // Carry the computed positive weights into UpdateSeparableCovariance.
                        dimension, // Pass the number of decision coordinates to UpdateSeparableCovariance.
                        muEffective, // Carry the computed mu effective into UpdateSeparableCovariance.
                        cCovSeparable, // Carry the computed c cov separable into UpdateSeparableCovariance.
                        cC,
                        hSigma, // Carry the computed h sigma into UpdateSeparableCovariance.
                        pC,
                        parameters.MinimumCovarianceEigenvalue); // Use the configured minimum covariance eigenvalue for this operation.
            } // Finish the alternative path before continuing.

            sigma *=
                Math.Exp(
                    (cSigma / dSigma) *
                    ((pSigmaNorm / chiN) -
                     1.0));

            if (!double.IsFinite(sigma) ||
                sigma <= 0.0)
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Advanced CMA-ES step-size adaptation produced an invalid sigma.");
            } // Keep the validation failure inside the guard condition.

            if (!double.IsFinite(conditionNumber) ||
                conditionNumber <= 0.0)
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Advanced CMA-ES covariance condition estimate is invalid.");
            } // Keep the validation failure inside the guard condition.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new CmaEsState(
                    Generation: generation, // Capture the current generation index in the state snapshot.
                    PopulationSize: lambda, // Set the population size input explicitly for CmaEsState.
                    ParentCount: mu, // Set the parent count input explicitly for CmaEsState.
                    StepSize: sigma, // Set the step size input explicitly for CmaEsState.
                    ConditionNumberEstimate: conditionNumber, // Set the condition number estimate input explicitly for CmaEsState.
                    GenerationBestFitness: generationBest); // Set the generation best fitness input explicitly for CmaEsState.

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                generationBest,
                state); // Publish the algorithm-specific state after completing this iteration.

            StoppingDecision generationStop =
                context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

            if (generationStop.ShouldStop)
            { // Honor the current stop decision before attempting more search work.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    generationStop,
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Keep the termination handling within the positive stop branch.
        } // Finish the current indexed update before advancing generation.

        string criterion =
            mode == AdvancedCmaEsMode.ActiveFullCovariance // Resolve criterion using the condition that selects the appropriate value.
                ? "MaximumActiveCmaEsGenerations"
                : "MaximumSeparableCmaEsGenerations";

        string message =
            mode == AdvancedCmaEsMode.ActiveFullCovariance // Resolve message using the condition that selects the appropriate value.
                ? "The configured Active CMA-ES generation limit was reached."
                : "The configured sep-CMA-ES generation limit was reached.";

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                criterion,
                message),
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static void UpdateActiveFullCovariance(
        double[] covariance,
        double[] eigenvectors,
        double[] axisScales,
        double[][] normalizedSteps,
        int[] order,
        double[] activeWeights,
        double[] activeStepScale,
        double[] negativeWhitened,
        int dimension, // Use the coordinate count of the representation processed by this operation.
        int parentCount, // Use the caller's parent count to scope this operation.
        double c1,
        double cMu,
        double cC,
        bool hSigma,
        double[] pC)
    { // Keep the intermediate state for UpdateActiveFullCovariance local to this update.
        double weightSum = 0.0;

        for (int rank = 0; rank < activeWeights.Length; rank++) // Visit each element of activeWeights in index order.
        { // Process the current item selected by the rank index.
            weightSum += activeWeights[rank];
            activeStepScale[rank] = 1.0; // Store this step's value in the selected entry of activeStepScale.
        } // Finish the current indexed update before advancing rank.

        for (int rank = parentCount;
             rank < activeWeights.Length; // Keep this pass within the range ending at activeWeights.Length.
             rank++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the rank index.
            int index = order[rank];

            CmaEsSymmetricEigenSolver.ApplyInverseSquareRoot(
                eigenvectors,
                axisScales,
                normalizedSteps[index],
                negativeWhitened);

            double normSquared = 0.0;

            for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
            { // Process the current item selected by the i index.
                normSquared +=
                    negativeWhitened[i] *
                    negativeWhitened[i];
            } // Finish the current indexed update before advancing i.

            activeStepScale[rank] = // Store this step's value in the selected entry of activeStepScale.
                dimension /
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    double.Epsilon, // Use this as the first value in the max comparison.
                    normSquared); // Compare against this second value before choosing the max.
        } // Finish the current indexed update before advancing rank.

        double oldCovarianceFactor =
            1.0 -
            c1 -
            (cMu * weightSum) +
            (hSigma
                ? 0.0
                : c1 *
                  cC *
                  (2.0 - cC));

        for (int row = 0; row < dimension; row++) // Index this pass using the number of decision coordinates as its boundary.
        { // Process the current item selected by the row index.
            for (int column = 0; column <= row; column++)
            { // Process the current item selected by the column index.
                int rc =
                    (row * dimension) +
                    column;

                double updated =
                    oldCovarianceFactor *
                    covariance[rc];

                updated +=
                    c1 *
                    pC[row] *
                    pC[column];

                double rankUpdate = 0.0;

                for (int rank = 0;
                     rank < activeWeights.Length; // Keep this pass within the range ending at activeWeights.Length.
                     rank++) // Advance the traversal index only after processing the current entry.
                { // Process the current item selected by the rank index.
                    int index = order[rank];
                    double[] step = normalizedSteps[index]; // Read the size of the proposed update from the relevant indexed position.

                    rankUpdate +=
                        activeWeights[rank] *
                        activeStepScale[rank] *
                        step[row] * // Use the indexed entry from the size of the proposed update in the multiplicative term.
                        step[column]; // Use the indexed entry from the size of the proposed update in the multiplicative term.
                } // Finish the current indexed update before advancing rank.

                updated +=
                    cMu *
                    rankUpdate;

                if (!double.IsFinite(updated))
                { // Reject values that fail the numeric validity check before further arithmetic.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "Active CMA-ES covariance update became non-finite.");
                } // Keep the validation failure inside the guard condition.

                covariance[rc] = // Store this step's value in the selected entry of covariance.
                    updated;

                covariance[ // Store this step's value in the selected entry of covariance.
                    (column * dimension) +
                    row] =
                    updated;
            } // Finish the current indexed update before advancing column.
        } // Finish the current indexed update before advancing row.

    } // Finish the update before the next search step observes the resulting state.

    private static double UpdateSeparableCovariance(
        double[] variances,
        double[] axisScales,
        double[][] normalizedSteps,
        int[] order,
        double[] positiveWeights,
        int dimension, // Use the coordinate count of the representation processed by this operation.
        double muEffective,
        double cCov,
        double cC,
        bool hSigma,
        double[] pC,
        double minimumEigenvalue)
    { // Keep the intermediate state for UpdateSeparableCovariance local to this update.
        double minVariance =
            double.PositiveInfinity;

        double maxVariance =
            0.0;

        for (int coordinate = 0; // Index this pass using the number of decision coordinates as its boundary.
             coordinate < dimension; // Keep this pass within the range ending at dimension.
             coordinate++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the coordinate index.
            double rankMu = 0.0;

            for (int rank = 0;
                 rank < positiveWeights.Length; // Keep this pass within the range ending at positiveWeights.Length.
                 rank++) // Advance the traversal index only after processing the current entry.
            { // Process the current item selected by the rank index.
                double step = // Read the size of the proposed update from the relevant indexed position.
                    normalizedSteps[
                        order[rank]][coordinate];

                rankMu +=
                    positiveWeights[rank] *
                    step * // Use the size of the proposed update in the multiplicative term.
                    step; // Use the size of the proposed update in the multiplicative term.
            } // Finish the current indexed update before advancing rank.

            double retention =
                1.0 -
                cCov +
                (hSigma
                    ? 0.0
                    : (cCov / muEffective) *
                      cC *
                      (2.0 - cC));

            double updated =
                (retention *
                 variances[coordinate]) +
                ((cCov / muEffective) *
                 pC[coordinate] *
                 pC[coordinate]) +
                (cCov *
                 (1.0 - (1.0 / muEffective)) *
                 rankMu);

            if (!double.IsFinite(updated))
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "sep-CMA-ES diagonal covariance update became non-finite.");
            } // Keep the validation failure inside the guard condition.

            updated =
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    minimumEigenvalue, // Use this as the first value in the max comparison.
                    updated); // Compare against this second value before choosing the max.

            variances[coordinate] = // Store this step's value in the selected entry of variances.
                updated;

            axisScales[coordinate] = // Store this step's value in the selected entry of axisScales.
                Math.Sqrt(updated);

            minVariance =
                Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                    minVariance, // Use this as the first value in the min comparison.
                    updated); // Compare against this second value before choosing the min.

            maxVariance =
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    maxVariance, // Use this as the first value in the max comparison.
                    updated); // Compare against this second value before choosing the max.
        } // Finish the current indexed update before advancing coordinate.

        return
            maxVariance /
            minVariance;
    } // Finish the update before the next search step observes the resulting state.

    private static double[] BuildPositiveWeights(
        int parentCount) // Use the caller's parent count to scope this operation.
    { // Prepare the local state needed to produce the result of BuildPositiveWeights.
        double[] weights = // Allocate storage for the configured weight data before filling its entries.
            new double[parentCount]; // Allocate the array that will hold the configured weight data.

        double sum = 0.0; // Initialize the running sum before accumulating contributions.

        for (int rank = 0;
             rank < parentCount; // Keep this pass within the range ending at parentCount.
             rank++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the rank index.
            double weight =
                Math.Log( // Compute the configured weight data using the operation and inputs below.
                    parentCount + 0.5) -
                Math.Log(rank + 1.0); // Compute the configured weight data using the operation and inputs below.

            weights[rank] = weight; // Write the indexed entry from the configured weight data into its indexed slot.
            sum += weight; // Accumulate this contribution in the running sum.
        } // Finish the current indexed update before advancing rank.

        for (int rank = 0;
             rank < parentCount; // Keep this pass within the range ending at parentCount.
             rank++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the rank index.
            weights[rank] /= sum; // Normalize the indexed entry from the configured weight data by the supplied divisor.
        } // Finish the current indexed update before advancing rank.

        return weights; // Return the configured weight data to the caller.
    } // End BuildPositiveWeights after resolving its result or failure path.

    private static double[] BuildActiveWeights(
        int populationSize, // Use the number of active candidates rather than the allocated population capacity.
        int parentCount, // Use the caller's parent count to scope this operation.
        double[] positiveWeights,
        double dimension, // Use the number of decision coordinates supplied by the caller.
        double muEffectivePositive,
        double c1,
        double cMu)
    { // Prepare the local state needed to produce the result of BuildActiveWeights.
        if (cMu <= 0.0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(parentCount),
                "Active CMA-ES requires a parent configuration with positive rank-mu learning rate.");
        } // Continue into the operation only when the guard permits it.

        double[] weights = // Allocate storage for the configured weight data before filling its entries.
            new double[populationSize]; // Allocate the array that will hold the configured weight data.

        for (int i = 0; i < parentCount; i++)
        { // Process the current item selected by the i index.
            weights[i] = positiveWeights[i]; // Load the indexed entry from the configured weight data from the selected buffer position.
        } // Finish the current indexed update before advancing i.

        double negativeAbsoluteSum = 0.0;
        double negativeSquaredSum = 0.0;

        double zeroCrossing =
            (populationSize + 1.0) /
            2.0;

        for (int rank = parentCount; // Index this pass using the active population size as its boundary.
             rank < populationSize; // Keep this pass within the range ending at populationSize.
             rank++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the rank index.
            double rawWeight =
                Math.Log(zeroCrossing) -
                Math.Log(rank + 1.0);

            if (rawWeight >= 0.0)
            {
                // A custom parent count may stop before the canonical
                // positive-weight boundary. Such omitted positive ranks
                // contribute zero rather than being reinterpreted as
                // negative covariance information.
                weights[rank] = 0.0; // Write the indexed entry from the configured weight data into its indexed slot.
                continue; // Leave this entry out of the remaining work for the current pass.
            }

            double magnitude =
                -rawWeight;

            weights[rank] = // Write the indexed entry from the configured weight data into its indexed slot.
                rawWeight;

            negativeAbsoluteSum += magnitude;
            negativeSquaredSum +=
                magnitude *
                magnitude;
        } // Finish the current indexed update before advancing rank.

        if (negativeAbsoluteSum <= 0.0 ||
            negativeSquaredSum <= 0.0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(parentCount),
                "Active CMA-ES requires at least one strictly negative ranked covariance weight.");
        } // Continue into the operation only when the guard permits it.

        double muEffectiveNegative =
            (negativeAbsoluteSum *
             negativeAbsoluteSum) /
            negativeSquaredSum;

        double alphaMu =
            1.0 +
            (c1 / cMu);

        double alphaMuEffective =
            1.0 +
            ((2.0 * muEffectiveNegative) /
             (muEffectivePositive + 2.0));

        double alphaPositiveDefinite =
            (1.0 - c1 - cMu) /
            (dimension * cMu);

        double negativeMass =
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
                (weights[rank] /
                 negativeAbsoluteSum) *
                negativeMass;
        } // Finish the current indexed update before advancing rank.

        return weights; // Return the configured weight data to the caller.
    } // End BuildActiveWeights after resolving its result or failure path.

    private static double ResolveSeparableCovarianceLearningRate(
        double dimension, // Use the number of decision coordinates supplied by the caller.
        double muEffective)
    { // Resolve the requested value from the available inputs and state.
        double defaultRate =
            (1.0 / muEffective) *
            (2.0 /
             Math.Pow( // Apply the specified exponent to the supplied base.
                 dimension + Math.Sqrt(2.0), // Include the number of decision coordinates as an additive contribution.
                 2.0));

        defaultRate +=
            (1.0 - (1.0 / muEffective)) *
            Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                1.0, // Use this as the first value in the min comparison.
                ((2.0 * muEffective) - 1.0) / // Compare against this second value before choosing the min.
                (Math.Pow(dimension + 2.0, 2.0) +
                 muEffective));

        return
            Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                1.0, // Use this as the first value in the min comparison.
                ((dimension + 2.0) / 3.0) * // Compare against this second value before choosing the min.
                defaultRate);
    } // End the lookup after resolving the requested value or its failure path.

    private static double[] ResolveInitialMean(
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        CmaEsParameters parameters) // Use the method-specific settings supplied by the caller.
    { // Resolve the requested value from the available inputs and state.
        int dimension = searchSpace.Dimension;

        if (parameters.InitialMean is not null)
        { // Use the optional input only after verifying that it was supplied.
            if (parameters.InitialMean.Length != dimension)
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "InitialMean dimension does not match the search space.",
                    nameof(parameters));
            } // Continue into the operation only when the guard permits it.

            double[] mean =
                (double[])parameters.InitialMean.Clone();

            if (!searchSpace.Contains(mean))
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(parameters),
                    "InitialMean must belong to the bounded search space.");
            } // Continue into the operation only when the guard permits it.

            return mean; // Return the current mean to the caller.
        } // Rejoin the common path after processing the available optional input.

        double[] center =
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        ReadOnlySpan<double> lower =
            searchSpace.LowerBounds;

        ReadOnlySpan<double> upper =
            searchSpace.UpperBounds;

        for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
        { // Process the current item selected by the i index.
            center[i] = // Store this step's value in the selected entry of center.
                0.5 *
                (lower[i] + upper[i]);
        } // Finish the current indexed update before advancing i.

        return center; // Pass the resulting center back to the caller.
    } // End the lookup after resolving the requested value or its failure path.

    private static double ResolveInitialStepSize(
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        CmaEsParameters parameters) // Use the method-specific settings supplied by the caller.
    { // Resolve the requested value from the available inputs and state.
        if (parameters.InitialStepSize.HasValue)
        {
            return parameters.InitialStepSize.Value;
        }

        ReadOnlySpan<double> lower =
            searchSpace.LowerBounds;

        ReadOnlySpan<double> upper =
            searchSpace.UpperBounds;

        double squaredWidthSum = 0.0;

        for (int i = 0; i < searchSpace.Dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
        { // Process the current item selected by the i index.
            double width =
                upper[i] -
                lower[i]; // Use the indexed entry from the lower bound as the reference being subtracted.

            squaredWidthSum +=
                width *
                width;
        } // Finish the current indexed update before advancing i.

        double rmsWidth =
            Math.Sqrt( // Take the square root of the expression assembled below.
                squaredWidthSum /
                searchSpace.Dimension); // Use the number of decision coordinates as the normalization divisor.

        double sigma =
            0.3 *
            rmsWidth;

        if (!double.IsFinite(sigma) ||
            sigma <= 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Unable to derive a valid default Advanced CMA-ES initial step size.");
        } // Keep the validation failure inside the guard condition.

        return sigma; // Pass the resulting sigma back to the caller.
    } // End the lookup after resolving the requested value or its failure path.

    private static double EuclideanNorm(
        ReadOnlySpan<double> vector)
    { // Prepare the local state needed to produce the result of EuclideanNorm.
        double squared = 0.0;

        for (int i = 0; i < vector.Length; i++) // Visit each element of vector in index order.
        { // Process the current item selected by the i index.
            squared +=
                vector[i] *
                vector[i];
        } // Finish the current indexed update before advancing i.

        return Math.Sqrt(squared);
    } // End EuclideanNorm after resolving its result or failure path.

    private static int CompareFitness(
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        double left,
        double right)
    { // Prepare the local state needed to produce the result of CompareFitness.
        if (sense.IsBetter(left, right))
        { // Enter the replacement path only for a better objective under the configured sense.
            return -1;
        } // Keep the improvement update within the successful comparison branch.

        if (sense.IsBetter(right, left))
        { // Enter the replacement path only for a better objective under the configured sense.
            return 1;
        } // Keep the improvement update within the successful comparison branch.

        return 0;
    } // End CompareFitness after resolving its result or failure path.
} // End the scope of the members that make up AdvancedCmaEsKernel.
