using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.CMAES;

internal enum RestartCmaEsStrategy
{ // Group the supported values of RestartCmaEsStrategy.
    Ipop = 0,
    Bipop = 1
} // Close the set of named values used by this enumeration.

internal static class RestartCmaEsKernel
{ // Keep the implementation and owned state for RestartCmaEsKernel within this type.
    private readonly record struct RunPlan(
        int RestartIndex,
        RestartCmaEsRegime Regime,
        int PopulationSize,
        double InitialStepSize,
        double[] InitialMean);

    private readonly record struct RunOutcome(
        bool GlobalStop,
        StoppingDecision StopDecision,
        long EvaluationCount,
        int CompleteGenerations,
        double LastSigma,
        double LastConditionNumber);

    public static OptimizationResult<double[]> Optimize(
        MetaheuristicDescriptor descriptor,
        RestartCmaEsStrategy strategy,
        IOptimizationProblem<double[]> problem,
        RestartCmaEsParameters parameters,
        ISolutionCloner<double[]> solutionCloner,
        IStoppingCriterion stoppingCriterion, // Receive the policy that decides when to stop at a checkpoint.
        OptimizationOptions? options,
        IOptimizationCallback<double[]>? callback,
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
                "Restart CMA-ES requires ISpanContinuousOptimizationProblem.");
        } // Continue into the operation only when the guard permits it.

        IBoundedContinuousSearchSpace searchSpace =
            continuousProblem.SearchSpace;

        int dimension =
            searchSpace.Dimension;

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Restart CMA-ES requires a positive search-space dimension.");
        } // Continue into the operation only when the guard permits it.

        int lambda0 =
            parameters.InitialPopulationSize > 0
                ? parameters.InitialPopulationSize
                : Math.Max(
                    2,
                    4 +
                    (int)Math.Floor(
                        3.0 *
                        Math.Log(dimension)));

        double sigma0 =
            ResolveInitialStepSize(
                searchSpace, // Pass the search-space representation and bounds to ResolveInitialStepSize.
                parameters.InitialStepSize); // Use the configured initial step size for this operation.

        double[] firstMean =
            ResolveFirstMean(
                searchSpace, // Pass the search-space representation and bounds to ResolveFirstMean.
                parameters.InitialMean); // Use the configured initial mean for this operation.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<double[]>( // Create shared evaluation, stopping, and progress accounting for continuous vectors.
                descriptor, // Pass the implementation descriptor to OptimizationContext<double[]>.
                problem, // Pass the problem definition to OptimizationContext<double[]>.
                solutionCloner, // Pass the solution snapshot policy to OptimizationContext<double[]>.
                stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<double[]>.
                options, // Pass the configured execution controls to OptimizationContext<double[]>.
                callback, // Pass the progress observer to OptimizationContext<double[]>.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        long largeBudget = 0;
        long smallBudget = 0;
        int largeRestartIndex = 0; // Record the large restart index for later lookup or update.
        int totalRuns =
            parameters.MaximumRestarts + 1;

        RunPlan lastPlan =
            new(
                RestartIndex: 0,
                Regime: RestartCmaEsRegime.Initial,
                PopulationSize: lambda0,
                InitialStepSize: sigma0,
                InitialMean: firstMean);

        RunOutcome lastOutcome =
            new(
                GlobalStop: false,
                StopDecision:
                    StoppingDecision.Continue(
                        "NotStarted"),
                EvaluationCount: 0,
                CompleteGenerations: 0,
                LastSigma: sigma0,
                LastConditionNumber: 1.0);

        RestartCmaEsState initialState =
            new(
                RestartIndex: 0,
                Regime: RestartCmaEsRegime.Initial,
                GenerationInRestart: 0,
                PopulationSize: lambda0,
                ParentCount: Math.Max(1, lambda0 / 2),
                StepSize: sigma0,
                ConditionNumberEstimate: 1.0,
                LargePopulationEvaluationBudget: 0,
                SmallPopulationEvaluationBudget: 0,
                GenerationBestFitness: null);

        context.Start(initialState);

        for (int run = 0; run < totalRuns; run++)
        { // Process the current item selected by the run index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            RunPlan plan;

            if (run == 0)
            { // Keep the work that requires this condition separate from its alternative.
                plan =
                    new RunPlan(
                        RestartIndex: 0,
                        Regime: RestartCmaEsRegime.Initial,
                        PopulationSize: lambda0,
                        InitialStepSize: sigma0,
                        InitialMean: firstMean);
            } // Finish the selected case before the common continuation.
            else if (strategy == RestartCmaEsStrategy.Ipop)
            { // Keep the work that requires this condition separate from its alternative.
                largeRestartIndex++; // Advance the large restart index before processing the next candidate.

                plan =
                    new RunPlan(
                        RestartIndex: run,
                        Regime: RestartCmaEsRegime.LargePopulation,
                        PopulationSize:
                            ResolveLargePopulation(
                                lambda0,
                                largeRestartIndex,
                                parameters.PopulationMultiplier), // Use the configured population multiplier for this operation.
                        InitialStepSize: sigma0,
                        InitialMean:
                            SampleUniformMean(
                                searchSpace, // Use the search-space representation and bounds when determining the next selection.
                                context.Random)); // Use the run-owned random stream instead of drawing from unrelated state.
            } // Finish the selected case before the common continuation.
            else
            { // Handle the complementary case after the preceding condition failed.
                bool chooseLarge =
                    largeBudget <= smallBudget;

                if (chooseLarge)
                { // Keep the work that requires this condition separate from its alternative.
                    largeRestartIndex++; // Advance the large restart index before processing the next candidate.

                    plan =
                        new RunPlan(
                            RestartIndex: run,
                            Regime: RestartCmaEsRegime.LargePopulation,
                            PopulationSize:
                                ResolveLargePopulation(
                                    lambda0,
                                    largeRestartIndex,
                                    parameters.PopulationMultiplier), // Use the configured population multiplier for this operation.
                            InitialStepSize: sigma0,
                            InitialMean:
                                SampleUniformMean(
                                    searchSpace, // Use the search-space representation and bounds when determining the next selection.
                                    context.Random)); // Use the run-owned random stream instead of drawing from unrelated state.
                } // Finish the selected case before the common continuation.
                else
                { // Handle the complementary case after the preceding condition failed.
                    int currentLargePopulation =
                        ResolveLargePopulation(
                            lambda0,
                            Math.Max(1, largeRestartIndex),
                            parameters.PopulationMultiplier); // Use the configured population multiplier for this operation.

                    plan =
                        new RunPlan(
                            RestartIndex: run,
                            Regime: RestartCmaEsRegime.SmallPopulation,
                            PopulationSize:
                                ResolveBipopSmallPopulation(
                                    lambda0,
                                    currentLargePopulation,
                                    context.Random.NextDouble()),
                            InitialStepSize:
                                sigma0 *
                                Math.Pow( // Apply the specified exponent to the supplied base.
                                    10.0,
                                    -2.0 *
                                    context.Random.NextDouble()),
                            InitialMean:
                                SampleUniformMean(
                                    searchSpace, // Use the search-space representation and bounds when determining the next selection.
                                    context.Random)); // Use the run-owned random stream instead of drawing from unrelated state.
                } // Finish the alternative path before continuing.
            } // Finish the alternative path before continuing.

            long evaluationsBefore =
                context.State.Evaluations;

            RunOutcome outcome =
                RunOne(
                    context, // Pass the context carrying run state and services to RunOne.
                    continuousProblem, // Pass the problem definition to RunOne.
                    parameters, // Pass the method-specific settings to RunOne.
                    plan,
                    largeBudget,
                    smallBudget,
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            lastPlan = plan;
            lastOutcome = outcome;

            long evaluationsUsed =
                context.State.Evaluations -
                evaluationsBefore;

            if (strategy == RestartCmaEsStrategy.Ipop)
            { // Keep the work that requires this condition separate from its alternative.
                largeBudget += evaluationsUsed;
            } // Finish the selected case before the common continuation.
            else if (plan.Regime == RestartCmaEsRegime.LargePopulation)
            { // Keep the work that requires this condition separate from its alternative.
                largeBudget += evaluationsUsed;
            } // Finish the selected case before the common continuation.
            else
            { // Handle the complementary case after the preceding condition failed.
                // In BIPOP, the initial run is accounted on the small-budget
                // side. This guarantees that the first actual restart enters
                // the large/IPOP regime and follows common BIPOP practice.
                smallBudget += evaluationsUsed;
            } // Finish the alternative path before continuing.

            if (outcome.GlobalStop)
            {
                RestartCmaEsState finalState =
                    new(
                        RestartIndex: plan.RestartIndex,
                        Regime: plan.Regime,
                        GenerationInRestart: outcome.CompleteGenerations,
                        PopulationSize: plan.PopulationSize, // Initialize the constructed value using the configured population size.
                        ParentCount:
                            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                                1,
                                plan.PopulationSize / 2),
                        StepSize: outcome.LastSigma,
                        ConditionNumberEstimate:
                            outcome.LastConditionNumber,
                        LargePopulationEvaluationBudget: largeBudget,
                        SmallPopulationEvaluationBudget: smallBudget,
                        GenerationBestFitness: null);

                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    outcome.StopDecision,
                    finalState);
            }
        } // Finish the current indexed update before advancing run.

        string criterion =
            strategy == RestartCmaEsStrategy.Ipop
                ? "MaximumIpopCmaEsRestarts"
                : "MaximumBipopCmaEsRestarts";

        string message =
            strategy == RestartCmaEsStrategy.Ipop
                ? "The configured IPOP-CMA-ES restart limit was reached."
                : "The configured BIPOP-CMA-ES restart limit was reached.";

        RestartCmaEsState completedState =
            new(
                RestartIndex: lastPlan.RestartIndex,
                Regime: lastPlan.Regime,
                GenerationInRestart: lastOutcome.CompleteGenerations,
                PopulationSize: lastPlan.PopulationSize, // Initialize the constructed value using the configured population size.
                ParentCount:
                    Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                        1,
                        lastPlan.PopulationSize / 2),
                StepSize: lastOutcome.LastSigma,
                ConditionNumberEstimate:
                    lastOutcome.LastConditionNumber,
                LargePopulationEvaluationBudget: largeBudget,
                SmallPopulationEvaluationBudget: smallBudget,
                GenerationBestFitness: null);

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                criterion,
                message),
            completedState);
    } // End the run after its result or stopping path has been resolved.

    private static RunOutcome RunOne(
        OptimizationContext<double[]> context,
        ISpanContinuousOptimizationProblem continuousProblem,
        RestartCmaEsParameters parameters,
        RunPlan plan,
        long largeBudget,
        long smallBudget,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the local state needed to produce the result of RunOne.
        int dimension =
            continuousProblem.SearchSpace.Dimension;

        int lambda =
            plan.PopulationSize;

        int mu =
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                1,
                lambda / 2);

        double[] weights = // Compute the configured weight data once for the operations that follow.
            BuildPositiveWeights(mu); // Compute the configured weight data using the operation and inputs below.

        double squaredWeightSum = 0.0;

        for (int i = 0; i < weights.Length; i++) // Visit each element of weights in index order.
        { // Process the current item selected by the i index.
            squaredWeightSum +=
                weights[i] * // Use the indexed entry from the configured weight data in the multiplicative term.
                weights[i]; // Use the indexed entry from the configured weight data in the multiplicative term.
        } // Finish the current indexed update before advancing i.

        double muEffective =
            1.0 /
            squaredWeightSum;

        double n =
            dimension;

        double cSigma =
            (muEffective + 2.0) /
            (n + muEffective + 5.0);

        double dSigma =
            1.0 +
            (2.0 *
             Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                 0.0,
                 Math.Sqrt( // Take the square root of the expression assembled below.
                     (muEffective - 1.0) /
                     (n + 1.0)) -
                 1.0)) +
            cSigma;

        double cC =
            (4.0 + (muEffective / n)) /
            (n + 4.0 +
             ((2.0 * muEffective) / n));

        double c1 =
            2.0 /
            (Math.Pow(n + 1.3, 2.0) +
             muEffective);

        double cMu =
            Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                1.0 - c1,
                (2.0 *
                 (muEffective -
                  2.0 +
                  (1.0 / muEffective))) /
                (Math.Pow(n + 2.0, 2.0) +
                 muEffective));

        double chiN =
            Math.Sqrt(n) *
            (1.0 -
             (1.0 / (4.0 * n)) +
             (1.0 / (21.0 * n * n)));

        double[] mean =
            (double[])plan.InitialMean.Clone();

        double sigma =
            plan.InitialStepSize;

        double[] covariance =
            new double[dimension * dimension];

        double[] eigenvectors =
            new double[dimension * dimension];

        double[] axisScales =
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        double[] pSigma =
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        double[] pC =
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
        { // Process the current item selected by the i index.
            covariance[(i * dimension) + i] = 1.0;
            eigenvectors[(i * dimension) + i] = 1.0;
            axisScales[i] = 1.0;
        } // Finish the current indexed update before advancing i.

        double conditionNumber = 1.0;

        double[][] population = // Allocate storage for the parent population before filling its entries.
            new double[lambda][]; // Allocate the array that will hold the parent population.

        double[][] normalizedSteps =
            new double[lambda][];

        double[] fitness = // Allocate storage for the fitness data before filling its entries.
            new double[lambda]; // Allocate the array that will hold the fitness data.

        int[] order =
            new int[lambda];

        for (int k = 0; k < lambda; k++)
        { // Process the current item selected by the k index.
            population[k] = // Write the indexed entry from the parent population into its indexed slot.
                new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

            normalizedSteps[k] =
                new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

            order[k] = k;
        } // Finish the current indexed update before advancing k.

        double[] z =
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        double[] transformed =
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        double[] deltaMean =
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        double[] whitenedDelta =
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        var gaussian =
            new CmaEsGaussianSampler();

        long evaluationsBefore =
            context.State.Evaluations;

        for (int generation = 1;
             generation <= parameters.MaximumGenerationsPerRestart;
             generation++) // Advance the current generation index after accounting for the current item.
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            double[] oldMean =
                (double[])mean.Clone();

            double? generationBest =
                null;

            for (int k = 0; k < lambda; k++)
            { // Process the current item selected by the k index.
                gaussian.Fill(
                    context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                    z);

                CmaEsSymmetricEigenSolver.Transform(
                    eigenvectors,
                    axisScales,
                    z,
                    transformed);

                double[] candidate = // Read the candidate solution from the relevant indexed position.
                    population[k];

                for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
                { // Process the current item selected by the i index.
                    candidate[i] = // Write the indexed entry from the candidate solution into its indexed slot.
                        oldMean[i] +
                        (sigma * transformed[i]);
                } // Finish the current indexed update before advancing i.

                continuousProblem.SearchSpace.Clamp(
                    candidate.AsSpan());

                double[] step = // Read the size of the proposed update from the relevant indexed position.
                    normalizedSteps[k];

                for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
                { // Process the current item selected by the i index.
                    step[i] = // Write the indexed entry from the size of the proposed update into its indexed slot.
                        (candidate[i] -
                         oldMean[i]) /
                        sigma;
                } // Finish the current indexed update before advancing i.

                RestartCmaEsState state =
                    new( // Construct the value that holds the current algorithm state.
                        RestartIndex: plan.RestartIndex,
                        Regime: plan.Regime,
                        GenerationInRestart: generation - 1,
                        PopulationSize: lambda,
                        ParentCount: mu,
                        StepSize: sigma,
                        ConditionNumberEstimate: conditionNumber,
                        LargePopulationEvaluationBudget: largeBudget,
                        SmallPopulationEvaluationBudget: smallBudget,
                        GenerationBestFitness: generationBest);

                double objective = // Keep the candidate's scalar objective for the comparison or update below.
                    context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                        candidate, // Evaluate the proposed candidate through the run's accounting context.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                if (!double.IsFinite(objective))
                { // Reject values that fail the numeric validity check before further arithmetic.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "Restart CMA-ES requires finite objective values.");
                } // Keep the validation failure inside the guard condition.

                fitness[k] = // Write the indexed entry from the fitness data into its indexed slot.
                    objective;

                if (!generationBest.HasValue ||
                    continuousProblem.Sense.IsBetter(
                        objective, // Pass the objective value to IsBetter.
                        generationBest.Value))
                { // Enter the replacement path only for a better objective under the configured sense.
                    generationBest =
                        objective;
                } // Keep the improvement update within the successful comparison branch.

                StoppingDecision partialStop =
                    context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

                if (partialStop.ShouldStop)
                { // Honor the current stop decision before attempting more search work.
                    return // Package this path's result using RunOutcome.
                        new RunOutcome(
                            GlobalStop: true,
                            StopDecision: partialStop,
                            EvaluationCount:
                                context.State.Evaluations -
                                evaluationsBefore,
                            CompleteGenerations:
                                generation - 1,
                            LastSigma: sigma,
                            LastConditionNumber: conditionNumber);
                } // Keep the termination handling within the positive stop branch.
            } // Finish the current indexed update before advancing k.

            Array.Sort(
                order,
                (left, right) =>
                    CompareFitness(
                        continuousProblem.Sense, // Use the configured optimization direction as an input to the comparison.
                        fitness[left], // Use the indexed entry from the fitness data as an input to the comparison.
                        fitness[right])); // Use the indexed entry from the fitness data as an input to the comparison.

            Array.Clear(
                mean, // Pass the current mean to Clear.
                0,
                mean.Length);

            for (int rank = 0; rank < mu; rank++)
            { // Process the current item selected by the rank index.
                int index =
                    order[rank];

                double weight = // Read the configured weight data from the relevant indexed position.
                    weights[rank];

                double[] candidate = // Read the candidate solution from the relevant indexed position.
                    population[index];

                for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
                { // Process the current item selected by the i index.
                    mean[i] += // Accumulate this contribution in the indexed entry from the current mean.
                        weight * // Use the configured weight data in the multiplicative term.
                        candidate[i]; // Use the indexed entry from the candidate solution in the multiplicative term.
                } // Finish the current indexed update before advancing i.
            } // Finish the current indexed update before advancing rank.

            for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
            { // Process the current item selected by the i index.
                deltaMean[i] =
                    (mean[i] -
                     oldMean[i]) /
                    sigma;
            } // Finish the current indexed update before advancing i.

            CmaEsSymmetricEigenSolver.ApplyInverseSquareRoot(
                eigenvectors,
                axisScales,
                deltaMean,
                whitenedDelta);

            double sigmaPathScale =
                Math.Sqrt( // Take the square root of the expression assembled below.
                    cSigma *
                    (2.0 - cSigma) *
                    muEffective);

            for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
            { // Process the current item selected by the i index.
                pSigma[i] =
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
                hSigma
                    ? Math.Sqrt(
                          cC *
                          (2.0 - cC) *
                          muEffective)
                    : 0.0;

            for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
            { // Process the current item selected by the i index.
                pC[i] =
                    ((1.0 - cC) *
                     pC[i]) +
                    (covariancePathScale *
                     deltaMean[i]);
            } // Finish the current indexed update before advancing i.

            double oldCovarianceFactor =
                1.0 -
                c1 -
                cMu +
                (hSigma
                    ? 0.0
                    : c1 *
                      cC *
                      (2.0 - cC));

            for (int row = 0; // Index this pass using the number of decision coordinates as its boundary.
                 row < dimension;
                 row++)
            { // Process the current item selected by the row index.
                for (int column = 0;
                     column <= row;
                     column++)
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

                    double rankMu = 0.0;

                    for (int rank = 0;
                         rank < mu;
                         rank++)
                    { // Process the current item selected by the rank index.
                        int index =
                            order[rank];

                        double[] step = // Read the size of the proposed update from the relevant indexed position.
                            normalizedSteps[index];

                        rankMu +=
                            weights[rank] * // Use the indexed entry from the configured weight data in the multiplicative term.
                            step[row] * // Use the indexed entry from the size of the proposed update in the multiplicative term.
                            step[column]; // Use the indexed entry from the size of the proposed update in the multiplicative term.
                    } // Finish the current indexed update before advancing rank.

                    updated +=
                        cMu *
                        rankMu;

                    if (!double.IsFinite(updated))
                    { // Reject values that fail the numeric validity check before further arithmetic.
                        throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                            "Restart CMA-ES covariance update became non-finite.");
                    } // Keep the validation failure inside the guard condition.

                    covariance[rc] =
                        updated;

                    covariance[
                        (column * dimension) +
                        row] =
                        updated;
                } // Finish the current indexed update before advancing column.
            } // Finish the current indexed update before advancing row.

            sigma *=
                Math.Exp(
                    (cSigma / dSigma) *
                    ((pSigmaNorm / chiN) -
                     1.0));

            if (!double.IsFinite(sigma) ||
                sigma <= 0.0)
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Restart CMA-ES step-size adaptation produced an invalid sigma.");
            } // Keep the validation failure inside the guard condition.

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

            if (!double.IsFinite(conditionNumber) ||
                conditionNumber <= 0.0)
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Restart CMA-ES covariance condition estimate is invalid.");
            } // Keep the validation failure inside the guard condition.

            RestartCmaEsState completed =
                new(
                    RestartIndex: plan.RestartIndex,
                    Regime: plan.Regime,
                    GenerationInRestart: generation, // Initialize the constructed value using the current generation index.
                    PopulationSize: lambda,
                    ParentCount: mu,
                    StepSize: sigma,
                    ConditionNumberEstimate: conditionNumber,
                    LargePopulationEvaluationBudget: largeBudget,
                    SmallPopulationEvaluationBudget: smallBudget,
                    GenerationBestFitness: generationBest);

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                generationBest,
                completed);

            StoppingDecision globalStop =
                context.EvaluateStopping(completed);

            if (globalStop.ShouldStop)
            { // Honor the current stop decision before attempting more search work.
                return // Package this path's result using RunOutcome.
                    new RunOutcome(
                        GlobalStop: true,
                        StopDecision: globalStop,
                        EvaluationCount:
                            context.State.Evaluations -
                            evaluationsBefore,
                        CompleteGenerations: generation, // Pass the current generation index to RunOutcome.
                        LastSigma: sigma,
                        LastConditionNumber: conditionNumber);
            } // Keep the termination handling within the positive stop branch.

            if (conditionNumber >=
                parameters.RestartConditionNumberThreshold)
            {
                return // Package this path's result using RunOutcome.
                    new RunOutcome(
                        GlobalStop: false,
                        StopDecision:
                            StoppingDecision.Continue(
                                "RestartConditionNumber"),
                        EvaluationCount:
                            context.State.Evaluations -
                            evaluationsBefore,
                        CompleteGenerations: generation, // Pass the current generation index to RunOutcome.
                        LastSigma: sigma,
                        LastConditionNumber: conditionNumber);
            }
        } // Finish the current indexed update before advancing generation.

        return // Package this path's result using RunOutcome.
            new RunOutcome(
                GlobalStop: false,
                StopDecision:
                    StoppingDecision.Continue(
                        "RestartGenerationLimit"),
                EvaluationCount:
                    context.State.Evaluations -
                    evaluationsBefore,
                CompleteGenerations: // Use the configured maximum generations per restart for this operation.
                    parameters.MaximumGenerationsPerRestart,
                LastSigma: sigma,
                LastConditionNumber: conditionNumber);
    } // End RunOne after resolving its result or failure path.

    private static int ResolveLargePopulation(
        int initialPopulation,
        int largeRestartIndex,
        double multiplier)
    { // Resolve the requested value from the available inputs and state.
        double resolved =
            initialPopulation *
            Math.Pow( // Apply the specified exponent to the supplied base.
                multiplier,
                largeRestartIndex);

        if (!double.IsFinite(resolved) ||
            resolved > int.MaxValue)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Restart CMA-ES population schedule exceeds Int32 capacity.");
        } // Keep the validation failure inside the guard condition.

        return
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                2,
                checked((int)Math.Round(
                    resolved,
                    MidpointRounding.AwayFromZero)));
    } // End the lookup after resolving the requested value or its failure path.

    private static int ResolveBipopSmallPopulation(
        int lambda0,
        int lambdaLarge,
        double uniform)
    { // Resolve the requested value from the available inputs and state.
        double exponent =
            uniform *
            uniform;

        double ratio =
            0.5 *
            lambdaLarge /
            lambda0;

        double resolved =
            lambda0 *
            Math.Pow( // Apply the specified exponent to the supplied base.
                Math.Max(1.0, ratio),
                exponent);

        int population =
            checked((int)Math.Floor(resolved));

        int upper = // Compute the upper bound once for the operations that follow.
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                lambda0,
                lambdaLarge / 2);

        return
            Math.Clamp( // Project the value into the lower and upper limits supplied below.
                population, // Pass the parent population to Clamp.
                lambda0,
                upper); // Pass the upper bound to Clamp.
    } // End the lookup after resolving the requested value or its failure path.

    private static double[] ResolveFirstMean(
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        double[]? configured)
    { // Resolve the requested value from the available inputs and state.
        int dimension =
            searchSpace.Dimension;

        if (configured is not null)
        { // Use the optional input only after verifying that it was supplied.
            if (configured.Length != dimension)
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "InitialMean dimension does not match the search space.",
                    nameof(configured));
            } // Continue into the operation only when the guard permits it.

            double[] mean =
                (double[])configured.Clone();

            if (!searchSpace.Contains(mean))
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(configured),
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
            center[i] =
                0.5 *
                (lower[i] + upper[i]);
        } // Finish the current indexed update before advancing i.

        return center;
    } // End the lookup after resolving the requested value or its failure path.

    private static double[] SampleUniformMean(
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        MetaheuristicsPlatform.Random.IRandomSource random)
    { // Draw the values required by the sampling operation.
        double[] mean = // Allocate storage for the current mean before filling its entries.
            new double[searchSpace.Dimension]; // Allocate the array that will hold the current mean.

        ReadOnlySpan<double> lower =
            searchSpace.LowerBounds;

        ReadOnlySpan<double> upper =
            searchSpace.UpperBounds;

        for (int i = 0; i < mean.Length; i++) // Visit each element of mean in index order.
        { // Process the current item selected by the i index.
            mean[i] = // Write the indexed entry from the current mean into its indexed slot.
                lower[i] + // Include the indexed entry from the lower bound as an additive contribution.
                (random.NextDouble() *
                 (upper[i] - lower[i]));
        } // Finish the current indexed update before advancing i.

        return mean; // Return the current mean to the caller.
    } // End the sampling operation with the resulting value or output slots.

    private static double ResolveInitialStepSize(
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        double? configured)
    { // Resolve the requested value from the available inputs and state.
        if (configured.HasValue)
        {
            return configured.Value;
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
                "Unable to derive a valid Restart CMA-ES initial step size.");
        } // Keep the validation failure inside the guard condition.

        return sigma;
    } // End the lookup after resolving the requested value or its failure path.

    private static double[] BuildPositiveWeights(
        int parentCount)
    { // Prepare the local state needed to produce the result of BuildPositiveWeights.
        double[] weights = // Allocate storage for the configured weight data before filling its entries.
            new double[parentCount]; // Allocate the array that will hold the configured weight data.

        double sum = 0.0; // Initialize the running sum before accumulating contributions.

        for (int rank = 0;
             rank < parentCount;
             rank++)
        { // Process the current item selected by the rank index.
            double weight =
                Math.Log( // Compute the configured weight data using the operation and inputs below.
                    parentCount + 0.5) -
                Math.Log(rank + 1.0); // Compute the configured weight data using the operation and inputs below.

            weights[rank] = // Write the indexed entry from the configured weight data into its indexed slot.
                weight;

            sum += // Accumulate this contribution in the running sum.
                weight;
        } // Finish the current indexed update before advancing rank.

        for (int rank = 0;
             rank < parentCount;
             rank++)
        { // Process the current item selected by the rank index.
            weights[rank] /= // Normalize the indexed entry from the configured weight data by the supplied divisor.
                sum;
        } // Finish the current indexed update before advancing rank.

        return weights; // Return the configured weight data to the caller.
    } // End BuildPositiveWeights after resolving its result or failure path.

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
} // End the scope of the members that make up RestartCmaEsKernel.
