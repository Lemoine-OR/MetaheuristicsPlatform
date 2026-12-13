using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.CMAES; // Keep the following types in the MetaheuristicsPlatform.Algorithms.CMAES namespace.

internal enum RestartCmaEsStrategy // Define the supported values carried by RestartCmaEsStrategy.
{ // Group the supported values of RestartCmaEsStrategy.
    Ipop = 0, // Represent the ipop case with this enum value.
    Bipop = 1 // Represent the bipop case with this enum value.
} // Close the set of named values used by this enumeration.

internal static class RestartCmaEsKernel // Keep the state and operations for RestartCmaEsKernel together.
{ // Keep the implementation and owned state for RestartCmaEsKernel within this type.
    private readonly record struct RunPlan( // Keep the supplied values together in the RunPlan record.
        int RestartIndex, // Use the caller's restart index to scope this operation.
        RestartCmaEsRegime Regime, // Receive the regime through the RestartCmaEsRegime contract.
        int PopulationSize, // Use the caller's population size to scope this operation.
        double InitialStepSize, // Use the caller's initial step size to scope this operation.
        double[] InitialMean); // Receive the initial mean through the double[] contract.

    private readonly record struct RunOutcome( // Keep the supplied values together in the RunOutcome record.
        bool GlobalStop, // Receive the global stop through the bool contract.
        StoppingDecision StopDecision, // Receive the stop decision through the StoppingDecision contract.
        long EvaluationCount, // Use the caller's evaluation count to scope this operation.
        int CompleteGenerations, // Receive the complete generations through the int contract.
        double LastSigma, // Receive the last sigma through the double contract.
        double LastConditionNumber); // Receive the last condition number through the double contract.

    public static OptimizationResult<double[]> Optimize( // Run the configured search using the objective, representation, and controls provided by the caller.
        MetaheuristicDescriptor descriptor, // Use the implementation descriptor supplied by the caller.
        RestartCmaEsStrategy strategy, // Receive the strategy through the RestartCmaEsStrategy contract.
        IOptimizationProblem<double[]> problem, // Use the problem definition supplied by the caller.
        RestartCmaEsParameters parameters, // Use the method-specific settings supplied by the caller.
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
                "Restart CMA-ES requires ISpanContinuousOptimizationProblem."); // Supply this fixed value at argument 1 of NotSupportedException.
        } // Continue into the operation only when the guard permits it.

        IBoundedContinuousSearchSpace searchSpace = // Keep the search space local to the operation that uses it below.
            continuousProblem.SearchSpace; // Read the current search space into the local search space.

        int dimension = // Resolve the number of coordinates before allocating or traversing candidate storage.
            searchSpace.Dimension; // Read the current dimension into the local dimension.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Restart CMA-ES requires a positive search-space dimension."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        int lambda0 = // Keep the lambda0 local to the operation that uses it below.
            parameters.InitialPopulationSize > 0 // Resolve lambda0 using the condition that selects the appropriate value.
                ? parameters.InitialPopulationSize // Use this value when the preceding condition holds.
                : Math.Max( // Use this alternative when the preceding condition fails.
                    2, // Use this as the first value in the max comparison.
                    4 + // Compare against this second value before choosing the max.
                    (int)Math.Floor( // Include this value in the accumulated sum.
                        3.0 * // Use this value as a factor in the product.
                        Math.Log(dimension))); // Use this value as a factor in the product.

        double sigma0 = // Keep the sigma0 local to the operation that uses it below.
            ResolveInitialStepSize( // Compute sigma0 from the inputs supplied in the following call.
                searchSpace, // Pass the search-space representation and bounds to ResolveInitialStepSize.
                parameters.InitialStepSize); // Use the configured initial step size for this operation.

        double[] firstMean = // Keep the first mean local to the operation that uses it below.
            ResolveFirstMean( // Compute first mean from the inputs supplied in the following call.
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

        long largeBudget = 0; // Keep the large budget local to the operation that uses it below.
        long smallBudget = 0; // Keep the small budget local to the operation that uses it below.
        int largeRestartIndex = 0; // Record the large restart index for later lookup or update.
        int totalRuns = // Keep the total runs local to the operation that uses it below.
            parameters.MaximumRestarts + 1; // Provide the initial value for the total runs.

        RunPlan lastPlan = // Keep the last plan local to the operation that uses it below.
            new( // Construct the value used for last plan before invoking its consumers.
                RestartIndex: 0, // Set the restart index input explicitly for the target-typed constructor.
                Regime: RestartCmaEsRegime.Initial, // Set the regime input explicitly for the target-typed constructor.
                PopulationSize: lambda0, // Set the population size input explicitly for the target-typed constructor.
                InitialStepSize: sigma0, // Set the initial step size input explicitly for the target-typed constructor.
                InitialMean: firstMean); // Set the initial mean input explicitly for the target-typed constructor.

        RunOutcome lastOutcome = // Keep the last outcome local to the operation that uses it below.
            new( // Construct the value used for last outcome before invoking its consumers.
                GlobalStop: false, // Set the global stop input explicitly for the target-typed constructor.
                StopDecision: // Set the stop decision input explicitly for the target-typed constructor.
                    StoppingDecision.Continue( // Supply the final input to Continue before using its outcome.
                        "NotStarted"), // Supply the literal text used by Continue on this path.
                EvaluationCount: 0, // Set the evaluation count input explicitly for the target-typed constructor.
                CompleteGenerations: 0, // Set the complete generations input explicitly for the target-typed constructor.
                LastSigma: sigma0, // Set the last sigma input explicitly for the target-typed constructor.
                LastConditionNumber: 1.0); // Set the last condition number input explicitly for the target-typed constructor.

        RestartCmaEsState initialState = // Keep the initial state local to the operation that uses it below.
            new( // Construct the value used for initial state before invoking its consumers.
                RestartIndex: 0, // Set the restart index input explicitly for the target-typed constructor.
                Regime: RestartCmaEsRegime.Initial, // Set the regime input explicitly for the target-typed constructor.
                GenerationInRestart: 0, // Set the generation in restart input explicitly for the target-typed constructor.
                PopulationSize: lambda0, // Set the population size input explicitly for the target-typed constructor.
                ParentCount: Math.Max(1, lambda0 / 2), // Set the parent count input explicitly for the target-typed constructor.
                StepSize: sigma0, // Set the step size input explicitly for the target-typed constructor.
                ConditionNumberEstimate: 1.0, // Set the condition number estimate input explicitly for the target-typed constructor.
                LargePopulationEvaluationBudget: 0, // Set the large population evaluation budget input explicitly for the target-typed constructor.
                SmallPopulationEvaluationBudget: 0, // Set the small population evaluation budget input explicitly for the target-typed constructor.
                GenerationBestFitness: null); // Set the generation best fitness input explicitly for the target-typed constructor.

        context.Start(initialState); // Publish the initial algorithm state before recording search progress.

        for (int run = 0; run < totalRuns; run++) // Process the indexed range using run to select the current entry.
        { // Process the current item selected by the run index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            RunPlan plan; // Reserve the local plan for the value established below.

            if (run == 0) // Apply the case that requires these values to match.
            { // Keep the work that requires this condition separate from its alternative.
                plan = // Set the plan for later work on this path.
                    new RunPlan( // Use this value for the plan update.
                        RestartIndex: 0, // Set the restart index input explicitly for RunPlan.
                        Regime: RestartCmaEsRegime.Initial, // Set the regime input explicitly for RunPlan.
                        PopulationSize: lambda0, // Set the population size input explicitly for RunPlan.
                        InitialStepSize: sigma0, // Set the initial step size input explicitly for RunPlan.
                        InitialMean: firstMean); // Set the initial mean input explicitly for RunPlan.
            } // Finish the selected case before the common continuation.
            else if (strategy == RestartCmaEsStrategy.Ipop) // Finish evaluating the condition before choosing the permitted path.
            { // Keep the work that requires this condition separate from its alternative.
                largeRestartIndex++; // Advance the large restart index before processing the next candidate.

                plan = // Set the plan for later work on this path.
                    new RunPlan( // Use this value for the plan update.
                        RestartIndex: run, // Set the restart index input explicitly for RunPlan.
                        Regime: RestartCmaEsRegime.LargePopulation, // Set the regime input explicitly for RunPlan.
                        PopulationSize: // Set the population size input explicitly for RunPlan.
                            ResolveLargePopulation( // Supply the final input to ResolveLargePopulation before using its outcome.
                                lambda0, // Supply lambda0 as input 1 to ResolveLargePopulation.
                                largeRestartIndex, // Use the current large restart index for ResolveLargePopulation.
                                parameters.PopulationMultiplier), // Use the configured population multiplier for this operation.
                        InitialStepSize: sigma0, // Set the initial step size input explicitly for RunPlan.
                        InitialMean: // Set the initial mean input explicitly for RunPlan.
                            SampleUniformMean( // Supply the final input to SampleUniformMean before using its outcome.
                                searchSpace, // Use the search-space representation and bounds when determining the next selection.
                                context.Random)); // Use the run-owned random stream instead of drawing from unrelated state.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                bool chooseLarge = // Keep the choose large local to the operation that uses it below.
                    largeBudget <= smallBudget; // Provide the initial value for the choose large.

                if (chooseLarge) // Use the choose large flag to select this path.
                { // Keep the work that requires this condition separate from its alternative.
                    largeRestartIndex++; // Advance the large restart index before processing the next candidate.

                    plan = // Set the plan for later work on this path.
                        new RunPlan( // Use this value for the plan update.
                            RestartIndex: run, // Set the restart index input explicitly for RunPlan.
                            Regime: RestartCmaEsRegime.LargePopulation, // Set the regime input explicitly for RunPlan.
                            PopulationSize: // Set the population size input explicitly for RunPlan.
                                ResolveLargePopulation( // Supply the final input to ResolveLargePopulation before using its outcome.
                                    lambda0, // Supply lambda0 as input 1 to ResolveLargePopulation.
                                    largeRestartIndex, // Use the current large restart index for ResolveLargePopulation.
                                    parameters.PopulationMultiplier), // Use the configured population multiplier for this operation.
                            InitialStepSize: sigma0, // Set the initial step size input explicitly for RunPlan.
                            InitialMean: // Set the initial mean input explicitly for RunPlan.
                                SampleUniformMean( // Supply the final input to SampleUniformMean before using its outcome.
                                    searchSpace, // Use the search-space representation and bounds when determining the next selection.
                                    context.Random)); // Use the run-owned random stream instead of drawing from unrelated state.
                } // Finish the selected case before the common continuation.
                else // Select the alternative path when the preceding guard does not hold.
                { // Handle the complementary case after the preceding condition failed.
                    int currentLargePopulation = // Keep the current large population local to the operation that uses it below.
                        ResolveLargePopulation( // Compute current large population from the inputs supplied in the following call.
                            lambda0, // Supply lambda0 as input 1 to ResolveLargePopulation.
                            Math.Max(1, largeRestartIndex), // Use the value computed by Max as an input to ResolveLargePopulation.
                            parameters.PopulationMultiplier); // Use the configured population multiplier for this operation.

                    plan = // Set the plan for later work on this path.
                        new RunPlan( // Use this value for the plan update.
                            RestartIndex: run, // Set the restart index input explicitly for RunPlan.
                            Regime: RestartCmaEsRegime.SmallPopulation, // Set the regime input explicitly for RunPlan.
                            PopulationSize: // Set the population size input explicitly for RunPlan.
                                ResolveBipopSmallPopulation( // Supply the final input to ResolveBipopSmallPopulation before using its outcome.
                                    lambda0, // Supply lambda0 as input 1 to ResolveBipopSmallPopulation.
                                    currentLargePopulation, // Supply currentLargePopulation as input 2 to ResolveBipopSmallPopulation.
                                    context.Random.NextDouble()), // Draw the stochastic input from the current random source.
                            InitialStepSize: // Set the initial step size input explicitly for RunPlan.
                                sigma0 * // Use the sigma0 as a factor in the product.
                                Math.Pow( // Apply the specified exponent to the supplied base.
                                    10.0, // Use this fixed numeric input at argument 1 of Pow.
                                    -2.0 * // Use this value as a factor in the product.
                                    context.Random.NextDouble()), // Draw the stochastic input from the current random source.
                            InitialMean: // Set the initial mean input explicitly for RunPlan.
                                SampleUniformMean( // Supply the final input to SampleUniformMean before using its outcome.
                                    searchSpace, // Use the search-space representation and bounds when determining the next selection.
                                    context.Random)); // Use the run-owned random stream instead of drawing from unrelated state.
                } // Finish the alternative path before continuing.
            } // Finish the alternative path before continuing.

            long evaluationsBefore = // Keep the evaluations before local to the operation that uses it below.
                context.State.Evaluations; // Read the current evaluations into the local evaluations before.

            RunOutcome outcome = // Keep the outcome local to the operation that uses it below.
                RunOne( // Compute outcome from the inputs supplied in the following call.
                    context, // Pass the context carrying run state and services to RunOne.
                    continuousProblem, // Pass the problem definition to RunOne.
                    parameters, // Pass the method-specific settings to RunOne.
                    plan, // Supply plan as input 4 to RunOne.
                    largeBudget, // Supply largeBudget as input 5 to RunOne.
                    smallBudget, // Supply smallBudget as input 6 to RunOne.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            lastPlan = plan; // Set the last plan for later work on this path.
            lastOutcome = outcome; // Set the last outcome for later work on this path.

            long evaluationsUsed = // Keep the evaluations used local to the operation that uses it below.
                context.State.Evaluations - // Use this value as the starting value of the difference.
                evaluationsBefore; // Subtract the evaluations before from the first term.

            if (strategy == RestartCmaEsStrategy.Ipop) // Apply the case that requires these values to match.
            { // Keep the work that requires this condition separate from its alternative.
                largeBudget += evaluationsUsed; // Accumulate this contribution in the large budget.
            } // Finish the selected case before the common continuation.
            else if (plan.Regime == RestartCmaEsRegime.LargePopulation) // Finish evaluating the condition before choosing the permitted path.
            { // Keep the work that requires this condition separate from its alternative.
                largeBudget += evaluationsUsed; // Accumulate this contribution in the large budget.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                // In BIPOP, the initial run is accounted on the small-budget
                // side. This guarantees that the first actual restart enters
                // the large/IPOP regime and follows common BIPOP practice.
                smallBudget += evaluationsUsed; // Accumulate this contribution in the small budget.
            } // Finish the alternative path before continuing.

            if (outcome.GlobalStop) // Use the completed condition to select whether this branch may proceed.
            { // Keep the work that depends on this condition within the guarded path.
                RestartCmaEsState finalState = // Keep the final state local to the operation that uses it below.
                    new( // Construct the value used for final state before invoking its consumers.
                        RestartIndex: plan.RestartIndex, // Set the restart index input explicitly for the target-typed constructor.
                        Regime: plan.Regime, // Set the regime input explicitly for the target-typed constructor.
                        GenerationInRestart: outcome.CompleteGenerations, // Set the generation in restart input explicitly for the target-typed constructor.
                        PopulationSize: plan.PopulationSize, // Initialize the constructed value using the configured population size.
                        ParentCount: // Set the parent count input explicitly for the target-typed constructor.
                            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                                1, // Use this as the first value in the max comparison.
                                plan.PopulationSize / 2), // Compare against this second value before choosing the max.
                        StepSize: outcome.LastSigma, // Set the step size input explicitly for the target-typed constructor.
                        ConditionNumberEstimate: // Set the condition number estimate input explicitly for the target-typed constructor.
                            outcome.LastConditionNumber, // Complete the nested call or constructor before passing its value to the enclosing operation.
                        LargePopulationEvaluationBudget: largeBudget, // Set the large population evaluation budget input explicitly for the target-typed constructor.
                        SmallPopulationEvaluationBudget: smallBudget, // Set the small population evaluation budget input explicitly for the target-typed constructor.
                        GenerationBestFitness: null); // Set the generation best fitness input explicitly for the target-typed constructor.

                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    outcome.StopDecision, // Use outcome's stop decision as an input to Complete.
                    finalState); // Supply finalState as input 2 to Complete.
            } // Rejoin the enclosing operation after handling this condition.
        } // Finish the current indexed update before advancing run.

        string criterion = // Keep the criterion local to the operation that uses it below.
            strategy == RestartCmaEsStrategy.Ipop // Resolve criterion using the condition that selects the appropriate value.
                ? "MaximumIpopCmaEsRestarts" // Use this value when the preceding condition holds.
                : "MaximumBipopCmaEsRestarts"; // Use this alternative when the preceding condition fails.

        string message = // Keep the message local to the operation that uses it below.
            strategy == RestartCmaEsStrategy.Ipop // Resolve message using the condition that selects the appropriate value.
                ? "The configured IPOP-CMA-ES restart limit was reached." // Use this value when the preceding condition holds.
                : "The configured BIPOP-CMA-ES restart limit was reached."; // Use this alternative when the preceding condition fails.

        RestartCmaEsState completedState = // Keep the completed state local to the operation that uses it below.
            new( // Construct the value used for completed state before invoking its consumers.
                RestartIndex: lastPlan.RestartIndex, // Set the restart index input explicitly for the target-typed constructor.
                Regime: lastPlan.Regime, // Set the regime input explicitly for the target-typed constructor.
                GenerationInRestart: lastOutcome.CompleteGenerations, // Set the generation in restart input explicitly for the target-typed constructor.
                PopulationSize: lastPlan.PopulationSize, // Initialize the constructed value using the configured population size.
                ParentCount: // Set the parent count input explicitly for the target-typed constructor.
                    Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                        1, // Use this as the first value in the max comparison.
                        lastPlan.PopulationSize / 2), // Compare against this second value before choosing the max.
                StepSize: lastOutcome.LastSigma, // Set the step size input explicitly for the target-typed constructor.
                ConditionNumberEstimate: // Set the condition number estimate input explicitly for the target-typed constructor.
                    lastOutcome.LastConditionNumber, // Complete the nested call or constructor before passing its value to the enclosing operation.
                LargePopulationEvaluationBudget: largeBudget, // Set the large population evaluation budget input explicitly for the target-typed constructor.
                SmallPopulationEvaluationBudget: smallBudget, // Set the small population evaluation budget input explicitly for the target-typed constructor.
                GenerationBestFitness: null); // Set the generation best fitness input explicitly for the target-typed constructor.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                criterion, // Supply criterion as input 1 to Stop.
                message), // Supply message as input 2 to Stop.
            completedState); // Supply completedState as input 2 to Complete.
    } // End the run after its result or stopping path has been resolved.

    private static RunOutcome RunOne( // Expose the result of run one through the RunOutcome contract.
        OptimizationContext<double[]> context, // Use the context carrying run state and services supplied by the caller.
        ISpanContinuousOptimizationProblem continuousProblem, // Use the problem definition supplied by the caller.
        RestartCmaEsParameters parameters, // Use the method-specific settings supplied by the caller.
        RunPlan plan, // Receive the plan through the RunPlan contract.
        long largeBudget, // Receive the large budget through the long contract.
        long smallBudget, // Receive the small budget through the long contract.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the local state needed to produce the result of RunOne.
        int dimension = // Resolve the number of coordinates before allocating or traversing candidate storage.
            continuousProblem.SearchSpace.Dimension; // Read the current dimension into the local dimension.

        int lambda = // Keep the lambda local to the operation that uses it below.
            plan.PopulationSize; // Read the current population size into the local lambda.

        int mu = // Keep the mu local to the operation that uses it below.
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                1, // Use this as the first value in the max comparison.
                lambda / 2); // Compare against this second value before choosing the max.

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

        double[] mean = // Keep the mean local to the operation that uses it below.
            (double[])plan.InitialMean.Clone(); // Provide the initial value for the mean.

        double sigma = // Keep the sigma local to the operation that uses it below.
            plan.InitialStepSize; // Read the current initial step size into the local sigma.

        double[] covariance = // Keep the covariance local to the operation that uses it below.
            new double[dimension * dimension]; // Reserve the ordered storage for covariance before its entries are used.

        double[] eigenvectors = // Keep the eigenvectors local to the operation that uses it below.
            new double[dimension * dimension]; // Reserve the ordered storage for eigenvectors before its entries are used.

        double[] axisScales = // Keep the axis scales local to the operation that uses it below.
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        double[] pSigma = // Keep the p sigma local to the operation that uses it below.
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        double[] pC = // Keep the p c local to the operation that uses it below.
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
        { // Process the current item selected by the i index.
            covariance[(i * dimension) + i] = 1.0; // Store this step's value in the selected entry of covariance.
            eigenvectors[(i * dimension) + i] = 1.0; // Store this step's value in the selected entry of eigenvectors.
            axisScales[i] = 1.0; // Store this step's value in the selected entry of axisScales.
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

        long evaluationsBefore = // Keep the evaluations before local to the operation that uses it below.
            context.State.Evaluations; // Read the current evaluations into the local evaluations before.

        for (int generation = 1; // Process the indexed range using generation to select the current entry.
             generation <= parameters.MaximumGenerationsPerRestart; // Keep this pass within the range ending at parameters.MaximumGenerationsPerRestart.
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

                RestartCmaEsState state = // Keep the state local to the operation that uses it below.
                    new( // Construct the value that holds the current algorithm state.
                        RestartIndex: plan.RestartIndex, // Set the restart index input explicitly for the target-typed constructor.
                        Regime: plan.Regime, // Set the regime input explicitly for the target-typed constructor.
                        GenerationInRestart: generation - 1, // Set the generation in restart input explicitly for the target-typed constructor.
                        PopulationSize: lambda, // Set the population size input explicitly for the target-typed constructor.
                        ParentCount: mu, // Set the parent count input explicitly for the target-typed constructor.
                        StepSize: sigma, // Set the step size input explicitly for the target-typed constructor.
                        ConditionNumberEstimate: conditionNumber, // Set the condition number estimate input explicitly for the target-typed constructor.
                        LargePopulationEvaluationBudget: largeBudget, // Set the large population evaluation budget input explicitly for the target-typed constructor.
                        SmallPopulationEvaluationBudget: smallBudget, // Set the small population evaluation budget input explicitly for the target-typed constructor.
                        GenerationBestFitness: generationBest); // Set the generation best fitness input explicitly for the target-typed constructor.

                double objective = // Keep the candidate's scalar objective for the comparison or update below.
                    context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                        candidate, // Evaluate the proposed candidate through the run's accounting context.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                if (!double.IsFinite(objective)) // Reject the invalid input or state before the remaining operation can use it.
                { // Reject values that fail the numeric validity check before further arithmetic.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "Restart CMA-ES requires finite objective values."); // Supply this fixed value at argument 1 of InvalidOperationException.
                } // Keep the validation failure inside the guard condition.

                fitness[k] = // Write the indexed entry from the fitness data into its indexed slot.
                    objective; // Store the updated value for later work in this operation.

                if (!generationBest.HasValue || // Take this branch when any of the stated alternatives holds.
                    continuousProblem.Sense.IsBetter( // Allow this alternative condition to satisfy the check.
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
                    return // Package this path's result using RunOutcome.
                        new RunOutcome( // Compute the value returned to the caller at this exit point.
                            GlobalStop: true, // Set the global stop input explicitly for RunOutcome.
                            StopDecision: partialStop, // Set the stop decision input explicitly for RunOutcome.
                            EvaluationCount: // Set the evaluation count input explicitly for RunOutcome.
                                context.State.Evaluations - // Use this value as the starting value of the difference.
                                evaluationsBefore, // Subtract the evaluations before from the first term.
                            CompleteGenerations: // Set the complete generations input explicitly for RunOutcome.
                                generation - 1, // Supply the RunOutcome instance constructed for this argument.
                            LastSigma: sigma, // Set the last sigma input explicitly for RunOutcome.
                            LastConditionNumber: conditionNumber); // Set the last condition number input explicitly for RunOutcome.
                } // Keep the termination handling within the positive stop branch.
            } // Finish the current indexed update before advancing k.

            Array.Sort( // Order the supplied entries before the next selection or lookup.
                order, // Supply order as input 1 to Sort.
                (left, right) => // Supply a callback that the enclosing operation invokes with its current input.
                    CompareFitness( // Supply the final input to CompareFitness before using its outcome.
                        continuousProblem.Sense, // Use the configured optimization direction as an input to the comparison.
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
                            "Restart CMA-ES covariance update became non-finite."); // Supply this fixed value at argument 1 of InvalidOperationException.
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
                    "Restart CMA-ES step-size adaptation produced an invalid sigma."); // Supply this fixed value at argument 1 of InvalidOperationException.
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
                    "Restart CMA-ES covariance condition estimate is invalid."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Keep the validation failure inside the guard condition.

            RestartCmaEsState completed = // Keep the completed local to the operation that uses it below.
                new( // Construct the value used for completed before invoking its consumers.
                    RestartIndex: plan.RestartIndex, // Set the restart index input explicitly for the target-typed constructor.
                    Regime: plan.Regime, // Set the regime input explicitly for the target-typed constructor.
                    GenerationInRestart: generation, // Initialize the constructed value using the current generation index.
                    PopulationSize: lambda, // Set the population size input explicitly for the target-typed constructor.
                    ParentCount: mu, // Set the parent count input explicitly for the target-typed constructor.
                    StepSize: sigma, // Set the step size input explicitly for the target-typed constructor.
                    ConditionNumberEstimate: conditionNumber, // Set the condition number estimate input explicitly for the target-typed constructor.
                    LargePopulationEvaluationBudget: largeBudget, // Set the large population evaluation budget input explicitly for the target-typed constructor.
                    SmallPopulationEvaluationBudget: smallBudget, // Set the small population evaluation budget input explicitly for the target-typed constructor.
                    GenerationBestFitness: generationBest); // Set the generation best fitness input explicitly for the target-typed constructor.

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                generationBest, // Supply generationBest as input 1 to CompleteIteration.
                completed); // Supply completed as input 2 to CompleteIteration.

            StoppingDecision globalStop = // Keep the global stop local to the operation that uses it below.
                context.EvaluateStopping(completed); // Use the result of EvaluateStopping as the global stop for subsequent work.

            if (globalStop.ShouldStop) // Use the configured stopping decision before performing more search work.
            { // Honor the current stop decision before attempting more search work.
                return // Package this path's result using RunOutcome.
                    new RunOutcome( // Compute the value returned to the caller at this exit point.
                        GlobalStop: true, // Set the global stop input explicitly for RunOutcome.
                        StopDecision: globalStop, // Set the stop decision input explicitly for RunOutcome.
                        EvaluationCount: // Set the evaluation count input explicitly for RunOutcome.
                            context.State.Evaluations - // Use this value as the starting value of the difference.
                            evaluationsBefore, // Subtract the evaluations before from the first term.
                        CompleteGenerations: generation, // Pass the current generation index to RunOutcome.
                        LastSigma: sigma, // Set the last sigma input explicitly for RunOutcome.
                        LastConditionNumber: conditionNumber); // Set the last condition number input explicitly for RunOutcome.
            } // Keep the termination handling within the positive stop branch.

            if (conditionNumber >= // Enter this case when the value reaches the upper side of the comparison boundary.
                parameters.RestartConditionNumberThreshold) // Use this value on the right side of the range comparison.
            { // Resolve this case immediately instead of running the rest of the operation.
                return // Package this path's result using RunOutcome.
                    new RunOutcome( // Compute the value returned to the caller at this exit point.
                        GlobalStop: false, // Set the global stop input explicitly for RunOutcome.
                        StopDecision: // Set the stop decision input explicitly for RunOutcome.
                            StoppingDecision.Continue( // Supply the final input to Continue before using its outcome.
                                "RestartConditionNumber"), // Supply the literal text used by Continue on this path.
                        EvaluationCount: // Set the evaluation count input explicitly for RunOutcome.
                            context.State.Evaluations - // Use this value as the starting value of the difference.
                            evaluationsBefore, // Subtract the evaluations before from the first term.
                        CompleteGenerations: generation, // Pass the current generation index to RunOutcome.
                        LastSigma: sigma, // Set the last sigma input explicitly for RunOutcome.
                        LastConditionNumber: conditionNumber); // Set the last condition number input explicitly for RunOutcome.
            } // Continue into the remaining work only when this early-return condition does not hold.
        } // Finish the current indexed update before advancing generation.

        return // Package this path's result using RunOutcome.
            new RunOutcome( // Compute the value returned to the caller at this exit point.
                GlobalStop: false, // Set the global stop input explicitly for RunOutcome.
                StopDecision: // Set the stop decision input explicitly for RunOutcome.
                    StoppingDecision.Continue( // Supply the final input to Continue before using its outcome.
                        "RestartGenerationLimit"), // Supply the literal text used by Continue on this path.
                EvaluationCount: // Set the evaluation count input explicitly for RunOutcome.
                    context.State.Evaluations - // Use this value as the starting value of the difference.
                    evaluationsBefore, // Subtract the evaluations before from the first term.
                CompleteGenerations: // Use the configured maximum generations per restart for this operation.
                    parameters.MaximumGenerationsPerRestart, // Supply the RunOutcome instance constructed for this argument.
                LastSigma: sigma, // Set the last sigma input explicitly for RunOutcome.
                LastConditionNumber: conditionNumber); // Set the last condition number input explicitly for RunOutcome.
    } // End RunOne after resolving its result or failure path.

    private static int ResolveLargePopulation( // Expose the result of resolve large population through the int contract.
        int initialPopulation, // Receive the initial population through the int contract.
        int largeRestartIndex, // Use the caller's large restart index to scope this operation.
        double multiplier) // Receive the multiplier through the double contract.
    { // Resolve the requested value from the available inputs and state.
        double resolved = // Keep the resolved local to the operation that uses it below.
            initialPopulation * // Use the initial population as a factor in the product.
            Math.Pow( // Apply the specified exponent to the supplied base.
                multiplier, // Supply multiplier as input 1 to Pow.
                largeRestartIndex); // Use the current large restart index for Pow.

        if (!double.IsFinite(resolved) || // Reject the invalid input or state before the remaining operation can use it.
            resolved > int.MaxValue) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Restart CMA-ES population schedule exceeds Int32 capacity."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.

        return // Return the result produced by Max directly to the caller.
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                2, // Use this as the first value in the max comparison.
                checked((int)Math.Round( // Compare against this second value before choosing the max.
                    resolved, // Supply resolved as input 1 to Round.
                    MidpointRounding.AwayFromZero))); // Use MidpointRounding's away from zero as an input to Round.
    } // End the lookup after resolving the requested value or its failure path.

    private static int ResolveBipopSmallPopulation( // Expose the result of resolve bipop small population through the int contract.
        int lambda0, // Receive the lambda0 through the int contract.
        int lambdaLarge, // Receive the lambda large through the int contract.
        double uniform) // Receive the uniform through the double contract.
    { // Resolve the requested value from the available inputs and state.
        double exponent = // Keep the exponent local to the operation that uses it below.
            uniform * // Use the uniform as a factor in the product.
            uniform; // Use the uniform as a factor in the product.

        double ratio = // Keep the ratio local to the operation that uses it below.
            0.5 * // Use this value as a factor in the product.
            lambdaLarge / // Use the lambda large as a factor in the product.
            lambda0; // Use this denominator to scale the numerator.

        double resolved = // Keep the resolved local to the operation that uses it below.
            lambda0 * // Use the lambda0 as a factor in the product.
            Math.Pow( // Apply the specified exponent to the supplied base.
                Math.Max(1.0, ratio), // Use the value computed by Max as an input to Pow.
                exponent); // Supply exponent as input 2 to Pow.

        int population = // Keep the population local to the operation that uses it below.
            checked((int)Math.Floor(resolved)); // Provide the initial value for the population.

        int upper = // Compute the upper bound once for the operations that follow.
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                lambda0, // Use this as the first value in the max comparison.
                lambdaLarge / 2); // Compare against this second value before choosing the max.

        return // Return the result produced by Clamp directly to the caller.
            Math.Clamp( // Project the value into the lower and upper limits supplied below.
                population, // Pass the parent population to Clamp.
                lambda0, // Supply the smallest value admitted by the projection.
                upper); // Pass the upper bound to Clamp.
    } // End the lookup after resolving the requested value or its failure path.

    private static double[] ResolveFirstMean( // Expose the result of resolve first mean through the double[] contract.
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        double[]? configured) // Receive the configured through the double[]? contract.
    { // Resolve the requested value from the available inputs and state.
        int dimension = // Resolve the number of coordinates before allocating or traversing candidate storage.
            searchSpace.Dimension; // Read the current dimension into the local dimension.

        if (configured is not null) // Use the completed condition to select whether this branch may proceed.
        { // Use the optional input only after verifying that it was supplied.
            if (configured.Length != dimension) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "InitialMean dimension does not match the search space.", // Supply this fixed value at argument 1 of ArgumentException.
                    nameof(configured)); // Use the value computed by nameof as an input to ArgumentException.
            } // Continue into the operation only when the guard permits it.

            double[] mean = // Keep the mean local to the operation that uses it below.
                (double[])configured.Clone(); // Provide the initial value for the mean.

            if (!searchSpace.Contains(mean)) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(configured), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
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

    private static double[] SampleUniformMean( // Expose the result of sample uniform mean through the double[] contract.
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        MetaheuristicsPlatform.Random.IRandomSource random) // Use the caller's random stream supplied by the caller.
    { // Draw the values required by the sampling operation.
        double[] mean = // Allocate storage for the current mean before filling its entries.
            new double[searchSpace.Dimension]; // Allocate the array that will hold the current mean.

        ReadOnlySpan<double> lower = // Read the lower endpoints through a non-owning view of the configured bounds.
            searchSpace.LowerBounds; // Read the current lower bounds into the local lower.

        ReadOnlySpan<double> upper = // Read the upper endpoints through a non-owning view of the configured bounds.
            searchSpace.UpperBounds; // Read the current upper bounds into the local upper.

        for (int i = 0; i < mean.Length; i++) // Visit each element of mean in index order.
        { // Process the current item selected by the i index.
            mean[i] = // Write the indexed entry from the current mean into its indexed slot.
                lower[i] + // Include the indexed entry from the lower bound as an additive contribution.
                (random.NextDouble() * // Include this value in the accumulated sum.
                 (upper[i] - lower[i])); // Use this value as a factor in the product.
        } // Finish the current indexed update before advancing i.

        return mean; // Return the current mean to the caller.
    } // End the sampling operation with the resulting value or output slots.

    private static double ResolveInitialStepSize( // Expose the result of resolve initial step size through the double contract.
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        double? configured) // Receive the configured through the double? contract.
    { // Resolve the requested value from the available inputs and state.
        if (configured.HasValue) // Use the completed condition to select whether this branch may proceed.
        { // Resolve this case immediately instead of running the rest of the operation.
            return configured.Value; // Expose the resulting value to the caller.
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
                "Unable to derive a valid Restart CMA-ES initial step size."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.

        return sigma; // Pass the resulting sigma back to the caller.
    } // End the lookup after resolving the requested value or its failure path.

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
} // End the scope of the members that make up RestartCmaEsKernel.
