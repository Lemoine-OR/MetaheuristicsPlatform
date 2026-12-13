using MetaheuristicsPlatform.Algorithms.DE.Execution;
using MetaheuristicsPlatform.Algorithms.DE.Random;
using MetaheuristicsPlatform.Algorithms.DE.State;
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Evaluation; // Use shared objective evaluation and result-handling services.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.DE;

/// <summary>
/// High-performance synchronous/generational continuous Differential Evolution.
/// </summary>
public sealed class DifferentialEvolutionOptimizer :
    IMetaheuristic<double[], DifferentialEvolutionParameters>
{ // Keep the implementation and owned state for DifferentialEvolutionOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = "de-continuous",
            Name = "Differential Evolution", // Set the constructed object's name before using it.
            Acronym = "DE", // Set the constructed object's acronym before using it.
            SolutionModel = // Set the constructed object's solution model before using it.
                MetaheuristicSolutionModel.Population,
            Families = // Group the implementation under the scientific families listed below.
                MetaheuristicFamily.Evolutionary,
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.EvolutionaryOperators,
            SearchSpaces = // Declare the search-space representations supported by this catalog descriptor.
                SearchSpaceKind.Continuous,
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    DifferentialEvolutionReferences.StornPrice1997
                } // Keep the array entries together as one ordered input.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public DifferentialEvolutionParameters // Expose the default configuration separately from the active run.
        CreateDefaultParameters() =>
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
        DifferentialEvolutionParameters parameters, // Algorithm-specific configuration for this run.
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

        if (problem is not
            ISpanContinuousOptimizationProblem continuousProblem)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new NotSupportedException( // Reject an operation outside the contract supported by this implementation.
                "The high-performance continuous DE requires " +
                "ISpanContinuousOptimizationProblem.");
        } // Continue into the operation only when the guard permits it.

        OptimizationOptions runtimeOptions =
            options ??
            new OptimizationOptions();

        runtimeOptions.Validate();

        int populationSize =
            parameters.PopulationSize;

        int dimension =
            continuousProblem.SearchSpace.Dimension;

        var buffers =
            new DePopulationBuffers( // Construct the value used for the search workspace before invoking its consumers.
                populationSize, // Pass the active population size to DePopulationBuffers.
                dimension); // Pass the number of decision coordinates to DePopulationBuffers.

        var randomStreams =
            new DeTargetRandomStreams( // Construct the value used for the indexed random streams for this run before invoking its consumers.
                populationSize, // Pass the active population size to DeTargetRandomStreams.
                runtimeOptions.Seed,
                runtimeOptions.RandomSourceFactory);

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<double[]>( // Create shared evaluation, stopping, and progress accounting for continuous vectors.
                Descriptor,
                problem, // Pass the problem definition to OptimizationContext<double[]>.
                solutionCloner, // Pass the solution snapshot policy to OptimizationContext<double[]>.
                stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<double[]>.
                runtimeOptions,
                callback, // Pass the progress observer to OptimizationContext<double[]>.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        var state =
            new DeIterationState( // Construct the value used for the current algorithm state before invoking its consumers.
                populationSize, // Capture the active population size in the state snapshot.
                dimension, // Capture the number of decision coordinates in the state snapshot.
                parameters.MutationStrategy, // Use the configured mutation strategy for this operation.
                parameters.CrossoverStrategy, // Use the configured crossover strategy for this operation.
                AcceptedTrials: 0); // Set the accepted trials input explicitly for DeIterationState.

        context.Start(state); // Publish the initial state before advancing the search.

        InitializePopulation(
            buffers, // Use the search workspace when building the requested state or component.
            continuousProblem.SearchSpace, // Use the dimension and bounds from the checked continuous problem contract.
            parameters.VariationExecution, // Use the caller's variation scheduling policy for movement or selection.
            randomStreams, // Use the indexed random streams for this run when building the requested state or component.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        EvaluatePopulation( // Evaluate the selected population buffer before committing any selection decisions.
            continuousProblem, // Supply the problem definition to the evaluation operation.
            parameters.EvaluationExecution, // Use the caller's scheduling policy for objective evaluation.
            buffers, // Supply the search workspace to the evaluation operation.
            useTrialPopulation: false, // Select the parent buffer for initial evaluation or publication.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        CommitPopulationEvaluations( // Publish the evaluated fitness values to shared run accounting.
            context, // Pass the context carrying run state and services to CommitPopulationEvaluations.
            buffers, // Pass the search workspace to CommitPopulationEvaluations.
            useTrialPopulation: false); // Select the parent buffer for initial evaluation or publication.

        StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
            context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                state); // Supply the algorithm's state snapshot for this lifecycle operation.

        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
        { // Take the requested termination path before starting another search step.
            return context.Complete( // Finalize the run using the stop decision and state supplied below.
                stop, // Attach the current termination decision when finalizing the run.
                state); // Supply the algorithm's state snapshot for this lifecycle operation.
        } // Keep the early return scoped to a positive stop decision.

        while (true)
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int bestIndex = // Keep the best index available while comparing subsequent candidates.
                FindBestIndex( // Compute best index from the inputs supplied in the following call.
                    buffers.FitnessReadOnly,
                    problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

            BuildTrialPopulation( // Construct trial vectors while leaving the parent generation available for every donor lookup.
                buffers, // Pass the storage that separates current candidates from generation work.
                continuousProblem.SearchSpace, // Use the dimension and bounds from the checked continuous problem contract.
                parameters, // Pass the method-specific settings to BuildTrialPopulation.
                randomStreams, // Pass the indexed random streams for this run to BuildTrialPopulation.
                bestIndex, // Use the current best index for BuildTrialPopulation.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            EvaluatePopulation( // Evaluate the selected population buffer before committing any selection decisions.
                continuousProblem, // Supply the problem definition to the evaluation operation.
                parameters.EvaluationExecution, // Use the caller's scheduling policy for objective evaluation.
                buffers, // Supply the search workspace to the evaluation operation.
                useTrialPopulation: true, // Select the trial buffer rather than the incumbent parents.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            CommitPopulationEvaluations( // Publish the evaluated fitness values to shared run accounting.
                context, // Pass the context carrying run state and services to CommitPopulationEvaluations.
                buffers, // Pass the search workspace to CommitPopulationEvaluations.
                useTrialPopulation: true); // Select the trial buffer rather than the incumbent parents.

            int accepted =
                SelectGeneration( // Compute accepted from the inputs supplied in the following call.
                    buffers, // Pass the storage that separates current candidates from generation work.
                    problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                    parameters.VariationExecution, // Use the caller's variation scheduling policy for movement or selection.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new DeIterationState(
                    populationSize, // Capture the active population size in the state snapshot.
                    dimension, // Capture the number of decision coordinates in the state snapshot.
                    parameters.MutationStrategy, // Use the configured mutation strategy for this operation.
                    parameters.CrossoverStrategy, // Use the configured crossover strategy for this operation.
                    accepted); // Carry the computed accepted into DeIterationState.

            context.CompleteIteration( // Publish the completed generation before checking the stopping policy.
                context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                state); // Publish the algorithm-specific state after completing this iteration.

            stop = // Update the checkpoint decision for the current search step.
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    stop, // Attach the current termination decision when finalizing the run.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Keep the early return scoped to a positive stop decision.
        } // Return to the condition before attempting another pass.
    } // End the run after its result or stopping path has been resolved.

    private static void InitializePopulation(
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        DeExecutionOptions execution,
        DeTargetRandomStreams randomStreams, // Use the indexed random streams for this run supplied by the caller.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the state consumed by the first search update.
        DeRangeExecutor.ForTargets(
            buffers.PopulationSize, // Pass the configured population size to ForTargets.
            buffers.Dimension, // Pass the number of decision coordinates to ForTargets.
            execution,
            (start, end) =>
            { // Keep the callback's work scoped to the current invocation.
                for (int target = start; // Process one target candidate per pass of this generation loop.
                     target < end; // Keep this pass within the range ending at end.
                     target++) // Advance the target candidate index after accounting for the current item.
                { // Process the current item selected by the target index.
                    searchSpace.Sample(
                        randomStreams.Get(target),
                        buffers.GetVector(target));
                } // Finish the current indexed update before advancing target.
            },
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // End initialization after setting up the initial search state.

    private static void EvaluatePopulation(
        ISpanContinuousOptimizationProblem problem, // Use the problem definition supplied by the caller.
        EvaluationExecutionOptions execution,
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        bool useTrialPopulation,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Keep the evaluation state and temporary results scoped to this call.
        EvaluationExecutor.ForCandidates(
            buffers.PopulationSize, // Pass the configured population size to ForCandidates.
            buffers.Dimension, // Pass the number of decision coordinates to ForCandidates.
            problem.EvaluationCharacteristics,
            execution,
            (start, end) =>
            { // Keep the callback's work scoped to the current invocation.
                for (int target = start; // Process one target candidate per pass of this generation loop.
                     target < end; // Keep this pass within the range ending at end.
                     target++) // Advance the target candidate index after accounting for the current item.
                { // Process the current item selected by the target index.
                    ReadOnlySpan<double> vector =
                        useTrialPopulation // Resolve vector using the condition that selects the appropriate value.
                            ? buffers.GetTrialVectorReadOnly(target)
                            : buffers.GetVectorReadOnly(target);

                    double fitness = // Compute the fitness data once for the operations that follow.
                        problem.Evaluate( // Compute the fitness data using the operation and inputs below.
                            vector);

                    if (useTrialPopulation)
                    { // Keep the work that requires this condition separate from its alternative.
                        buffers.SetTrialFitness(
                            target, // Supply the target candidate index to the evaluation operation.
                            fitness); // Supply the fitness data to the evaluation operation.
                    } // Finish the selected case before the common continuation.
                    else // Select the alternative path when the preceding guard does not hold.
                    { // Handle the complementary case after the preceding condition failed.
                        buffers.SetFitness(
                            target, // Supply the target candidate index to the evaluation operation.
                            fitness); // Supply the fitness data to the evaluation operation.
                    } // Finish the alternative path before continuing.
                } // Finish the current indexed update before advancing target.
            },
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // Finish this evaluation path before returning control to the caller.

    private static void CommitPopulationEvaluations(
        OptimizationContext<double[]> context, // Use the context carrying run state and services supplied by the caller.
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        bool useTrialPopulation)
    { // Limit intermediate state for CommitPopulationEvaluations to the current operation.
        ReadOnlySpan<double> fitness =
            useTrialPopulation // Resolve the fitness data using the condition that selects the appropriate value.
                ? buffers.TrialFitness
                : buffers.Fitness;

        for (int target = 0; // Index this pass using the configured population size as its boundary.
             target < buffers.PopulationSize; // Keep this pass within the range ending at buffers.PopulationSize.
             target++) // Advance the target candidate index after accounting for the current item.
        { // Process the current item selected by the target index.
            double value =
                fitness[target];

            if (context.WouldImprove(value))
            { // Keep the work that requires this condition separate from its alternative.
                double[] snapshot =
                    (useTrialPopulation
                        ? buffers.GetTrialVectorReadOnly(target)
                        : buffers.GetVectorReadOnly(target))
                    .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

                context.RegisterOwnedExternalEvaluationSnapshot(
                    snapshot,
                    value);
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                context.RegisterExternalEvaluation(
                    value);
            } // Finish the alternative path before continuing.
        } // Finish the current indexed update before advancing target.
    } // Return control to the caller after CommitPopulationEvaluations completes.

    private static int FindBestIndex(
        ReadOnlySpan<double> fitness, // Use the fitness data supplied by the caller.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of FindBestIndex.
        if (fitness.Length == 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Population fitness cannot be empty.",
                nameof(fitness));
        } // Continue into the operation only when the guard permits it.

        int bestIndex = 0; // Keep the best index available while comparing subsequent candidates.
        double best = fitness[0]; // Read the best solution retained so far from the relevant indexed position.

        for (int i = 1;
             i < fitness.Length; // Keep this pass within the range ending at fitness.Length.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            double candidate = // Read the candidate solution from the relevant indexed position.
                fitness[i];

            if (sense.IsBetter( // Use the optimization direction to decide whether the proposed value improves the reference.
                    candidate, // Pass the candidate solution to IsBetter.
                    best)) // Pass the best solution retained so far to IsBetter.
            { // Enter the replacement path only for a better objective under the configured sense.
                best = // Update the best solution retained so far for the current search step.
                    candidate;

                bestIndex =
                    i;
            } // Keep the improvement update within the successful comparison branch.
        } // Finish the current indexed update before advancing i.

        return bestIndex; // Pass the resulting best index back to the caller.
    } // End FindBestIndex after resolving its result or failure path.

    private static void BuildTrialPopulation(
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        DifferentialEvolutionParameters parameters, // Use the method-specific settings supplied by the caller.
        DeTargetRandomStreams randomStreams, // Use the indexed random streams for this run supplied by the caller.
        int bestIndex, // Use the caller's best index to scope this operation.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Limit intermediate state for BuildTrialPopulation to the current operation.
        DeRangeExecutor.ForTargets(
            buffers.PopulationSize, // Pass the configured population size to ForTargets.
            buffers.Dimension, // Pass the number of decision coordinates to ForTargets.
            parameters.VariationExecution, // Use the caller's variation scheduling policy for movement or selection.
            (start, end) =>
            { // Keep the callback's work scoped to the current invocation.
                ReadOnlySpan<double> lower =
                    searchSpace.LowerBounds;

                ReadOnlySpan<double> upper =
                    searchSpace.UpperBounds;

                for (int target = start; // Process one target candidate per pass of this generation loop.
                     target < end; // Keep this pass within the range ending at end.
                     target++) // Advance the target candidate index after accounting for the current item.
                { // Process the current item selected by the target index.
                    IRandomSource random = // Resolve the random source used by the operations that follow.
                        randomStreams.Get( // Compute the caller's random stream using the operation and inputs below.
                            target); // Pass the target candidate index to Get.

                    Span<double> trial = // Compute the proposed trial representation once for the operations that follow.
                        buffers.GetTrialVector( // Compute the proposed trial representation using the operation and inputs below.
                            target); // Pass the target candidate index to GetTrialVector.

                    ReadOnlySpan<double> current = // Compute the incumbent solution once for the operations that follow.
                        buffers.GetVectorReadOnly( // Compute the incumbent solution using the operation and inputs below.
                            target); // Pass the target candidate index to GetVectorReadOnly.

                    switch (parameters.CrossoverStrategy)
                    { // Dispatch the work using the requested mode or representation.
                        case DeCrossoverStrategy.Binomial:
                            BuildBinomialTrial(
                                buffers, // Pass the storage that separates current candidates from generation work.
                                target, // Pass the target candidate index to BuildBinomialTrial.
                                bestIndex, // Use the current best index for BuildBinomialTrial.
                                current, // Pass the incumbent solution to BuildBinomialTrial.
                                trial, // Pass the proposed trial representation to BuildBinomialTrial.
                                lower, // Pass the lower bound to BuildBinomialTrial.
                                upper, // Pass the upper bound to BuildBinomialTrial.
                                parameters, // Pass the method-specific settings to BuildBinomialTrial.
                                random); // Pass the caller's random stream to BuildBinomialTrial.
                            break;

                        case DeCrossoverStrategy.Exponential:
                            BuildExponentialTrial(
                                buffers, // Pass the storage that separates current candidates from generation work.
                                target, // Pass the target candidate index to BuildExponentialTrial.
                                bestIndex, // Use the current best index for BuildExponentialTrial.
                                current, // Pass the incumbent solution to BuildExponentialTrial.
                                trial, // Pass the proposed trial representation to BuildExponentialTrial.
                                lower, // Pass the lower bound to BuildExponentialTrial.
                                upper, // Pass the upper bound to BuildExponentialTrial.
                                parameters, // Pass the method-specific settings to BuildExponentialTrial.
                                random); // Pass the caller's random stream to BuildExponentialTrial.
                            break;

                        default: // Handle values not matched by any explicit case.
                            throw new ArgumentOutOfRangeException();
                    } // Rejoin the common path after the selected case finishes.
                } // Finish the current indexed update before advancing target.
            },
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // Return control to the caller after BuildTrialPopulation completes.

    private static void BuildBinomialTrial(
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        int target, // Use the target candidate index supplied by the caller.
        int bestIndex, // Use the caller's best index to scope this operation.
        ReadOnlySpan<double> current, // Use the incumbent solution supplied by the caller.
        Span<double> trial, // Use the proposed trial representation supplied by the caller.
        ReadOnlySpan<double> lower, // Use the lower bound supplied by the caller.
        ReadOnlySpan<double> upper, // Use the upper bound supplied by the caller.
        DifferentialEvolutionParameters parameters, // Use the method-specific settings supplied by the caller.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Limit intermediate state for BuildBinomialTrial to the current operation.
        int jRandom =
            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                buffers.Dimension); // Pass the number of decision coordinates to NextInt32.

        GetDonorIndices(
            buffers.PopulationSize, // Pass the configured population size to GetDonorIndices.
            target, // Pass the target candidate index to GetDonorIndices.
            parameters.MutationStrategy, // Use the configured mutation strategy for this operation.
            random, // Pass the caller's random stream to GetDonorIndices.
            out int r1,
            out int r2,
            out int r3,
            out int r4,
            out int r5);

        for (int d = 0; // Index this pass using the number of decision coordinates as its boundary.
             d < buffers.Dimension; // Keep this pass within the range ending at buffers.Dimension.
             d++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the d index.
            bool fromMutant =
                d == jRandom ||
                random.NextDouble() <
                    parameters.CrossoverProbability;

            double value =
                fromMutant // Resolve value using the condition that selects the appropriate value.
                    ? MutantComponent(
                        buffers, // Pass the search workspace to MutantComponent.
                        target, // Pass the target candidate index to MutantComponent.
                        bestIndex, // Use the current best index for MutantComponent.
                        d,
                        r1,
                        r2,
                        r3,
                        r4,
                        r5,
                        parameters) // Pass the method-specific settings to MutantComponent.
                    : current[d];

            trial[d] = // Write the indexed entry from the proposed trial representation into its indexed slot.
                HandleBoundary(
                    value,
                    lower[d],
                    upper[d],
                    parameters.BoundaryHandling); // Use the configured boundary handling for this operation.
        } // Finish the current indexed update before advancing d.
    } // Return control to the caller after BuildBinomialTrial completes.

    private static void BuildExponentialTrial(
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        int target, // Use the target candidate index supplied by the caller.
        int bestIndex, // Use the caller's best index to scope this operation.
        ReadOnlySpan<double> current, // Use the incumbent solution supplied by the caller.
        Span<double> trial, // Use the proposed trial representation supplied by the caller.
        ReadOnlySpan<double> lower, // Use the lower bound supplied by the caller.
        ReadOnlySpan<double> upper, // Use the upper bound supplied by the caller.
        DifferentialEvolutionParameters parameters, // Use the method-specific settings supplied by the caller.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Limit intermediate state for BuildExponentialTrial to the current operation.
        current.CopyTo(
            trial); // Pass the proposed trial representation to CopyTo.

        GetDonorIndices(
            buffers.PopulationSize, // Pass the configured population size to GetDonorIndices.
            target, // Pass the target candidate index to GetDonorIndices.
            parameters.MutationStrategy, // Use the configured mutation strategy for this operation.
            random, // Pass the caller's random stream to GetDonorIndices.
            out int r1,
            out int r2,
            out int r3,
            out int r4,
            out int r5);

        int startDimension =
            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                buffers.Dimension); // Pass the number of decision coordinates to NextInt32.

        int length = 1;

        while (length <
                    buffers.Dimension &&
               random.NextDouble() <
                    parameters.CrossoverProbability)
        { // Perform one pass while the loop condition still permits progress.
            length++;
        } // Return to the condition before attempting another pass.

        for (int offset = 0;
             offset < length; // Keep this pass within the range ending at length.
             offset++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the offset index.
            int d =
                startDimension + offset;

            if (d >= buffers.Dimension)
            {
                d -= buffers.Dimension;
            }

            double value =
                MutantComponent( // Compute value from the inputs supplied in the following call.
                    buffers, // Pass the search workspace to MutantComponent.
                    target, // Pass the target candidate index to MutantComponent.
                    bestIndex, // Use the current best index for MutantComponent.
                    d,
                    r1,
                    r2,
                    r3,
                    r4,
                    r5,
                    parameters); // Pass the method-specific settings to MutantComponent.

            trial[d] = // Write the indexed entry from the proposed trial representation into its indexed slot.
                HandleBoundary(
                    value,
                    lower[d],
                    upper[d],
                    parameters.BoundaryHandling); // Use the configured boundary handling for this operation.
        } // Finish the current indexed update before advancing offset.
    } // Return control to the caller after BuildExponentialTrial completes.

    private static void GetDonorIndices(
        int populationSize, // Use the number of active candidates rather than the allocated population capacity.
        int target, // Use the target candidate index supplied by the caller.
        DeMutationStrategy strategy,
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        out int r1, // Return the r1 through this output parameter.
        out int r2, // Return the r2 through this output parameter.
        out int r3, // Return the r3 through this output parameter.
        out int r4, // Return the r4 through this output parameter.
        out int r5) // Return the r5 through this output parameter.
    { // Resolve the requested value from the available inputs and state.
        r4 = -1;
        r5 = -1;

        if (strategy ==
            DeMutationStrategy.Rand2)
        {
            DeDistinctIndexSampler.Sample5(
                random, // Continue sampling from the stream supplied by the caller.
                populationSize, // Use the active population size when determining the next selection.
                target, // Use the target candidate index when determining the next selection.
                out r1,
                out r2,
                out r3,
                out r4,
                out r5);

            return; // Exit this path before performing the remaining work of the operation.
        }

        DeDistinctIndexSampler.Sample3(
            random, // Continue sampling from the stream supplied by the caller.
            populationSize, // Use the active population size when determining the next selection.
            target, // Use the target candidate index when determining the next selection.
            out r1,
            out r2,
            out r3);
    } // End the lookup after resolving the requested value or its failure path.

    private static double MutantComponent(
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        int target, // Use the target candidate index supplied by the caller.
        int bestIndex, // Use the caller's best index to scope this operation.
        int dimension, // Use the coordinate count of the representation processed by this operation.
        int r1,
        int r2,
        int r3,
        int r4,
        int r5,
        DifferentialEvolutionParameters parameters) // Use the method-specific settings supplied by the caller.
    { // Prepare the local state needed to produce the result of MutantComponent.
        double f =
            parameters.DifferentialWeight;

        return parameters.MutationStrategy switch
        { // Choose an outcome according to the incoming mode or category.
            DeMutationStrategy.Rand1 =>
                Component(buffers, r1, dimension) +
                f *
                (Component(buffers, r2, dimension) -
                 Component(buffers, r3, dimension)),

            DeMutationStrategy.Best1 =>
                Component(buffers, bestIndex, dimension) +
                f *
                (Component(buffers, r1, dimension) -
                 Component(buffers, r2, dimension)),

            DeMutationStrategy.CurrentToBest1 =>
                Component(buffers, target, dimension) +
                f *
                (Component(buffers, bestIndex, dimension) -
                 Component(buffers, target, dimension)) +
                f *
                (Component(buffers, r1, dimension) -
                 Component(buffers, r2, dimension)),

            DeMutationStrategy.Rand2 =>
                Component(buffers, r1, dimension) +
                f *
                (Component(buffers, r2, dimension) -
                 Component(buffers, r3, dimension)) +
                f *
                (Component(buffers, r4, dimension) -
                 Component(buffers, r5, dimension)),

            _ => // Use this fallback for modes that have no more specific branch.
                throw new ArgumentOutOfRangeException()
        };
    } // End MutantComponent after resolving its result or failure path.

    private static double Component(
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        int target, // Use the target candidate index supplied by the caller.
        int dimension) => // Use the coordinate count of the representation processed by this operation.
        buffers.GetVectorReadOnly(
            target)[dimension]; // Pass the target candidate index to GetVectorReadOnly.

    private static double HandleBoundary(
        double value,
        double lower, // Use the lower bound supplied by the caller.
        double upper, // Use the upper bound supplied by the caller.
        DeBoundaryHandling handling)
    { // Prepare the local state needed to produce the result of HandleBoundary.
        if (value >= lower &&
            value <= upper)
        {
            return value; // Pass the resulting value back to the caller.
        }

        return handling switch
        { // Choose an outcome according to the incoming mode or category.
            DeBoundaryHandling.Clamp =>
                Math.Clamp( // Project the value into the lower and upper limits supplied below.
                    value, // Project this proposed value into the permitted interval.
                    lower, // Pass the lower bound to Clamp.
                    upper), // Pass the upper bound to Clamp.

            DeBoundaryHandling.Reflect =>
                Reflect(
                    value,
                    lower, // Pass the lower bound to Reflect.
                    upper), // Pass the upper bound to Reflect.

            _ => // Use this fallback for modes that have no more specific branch.
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(handling))
        };
    } // End HandleBoundary after resolving its result or failure path.

    private static double Reflect(
        double value,
        double lower, // Use the lower bound supplied by the caller.
        double upper) // Use the upper bound supplied by the caller.
    { // Prepare the local state needed to produce the result of Reflect.
        double width =
            upper - lower;

        double period =
            2.0 * width;

        double shifted =
            value - lower;

        double modulo =
            shifted % period;

        if (modulo < 0.0)
        {
            modulo += period;
        }

        return modulo <= width // Choose the caller-visible result according to the condition below.
            ? lower + modulo
            : upper - (modulo - width);
    } // End Reflect after resolving its result or failure path.

    private static int SelectGeneration(
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        DeExecutionOptions execution,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        int accepted = 0;

        DeRangeExecutor.ForTargets(
            buffers.PopulationSize, // Pass the configured population size to ForTargets.
            buffers.Dimension, // Pass the number of decision coordinates to ForTargets.
            execution,
            (start, end) =>
            { // Keep the callback's work scoped to the current invocation.
                int localAccepted = 0;

                for (int target = start; // Process one target candidate per pass of this generation loop.
                     target < end; // Keep this pass within the range ending at end.
                     target++) // Advance the target candidate index after accounting for the current item.
                { // Process the current item selected by the target index.
                    double trialFitness = // Compute the proposed fitness once for the operations that follow.
                        buffers.GetTrialFitness( // Compute the proposed fitness using the operation and inputs below.
                            target); // Supply the target candidate index to the evaluation operation.

                    double currentFitness = // Compute the current fitness once for the operations that follow.
                        buffers.GetFitness( // Compute the current fitness using the operation and inputs below.
                            target); // Supply the target candidate index to the evaluation operation.

                    if (sense.IsBetter( // Use the optimization direction to decide whether the proposed value improves the reference.
                            trialFitness, // Pass the proposed fitness to IsBetter.
                            currentFitness) || // Pass the current fitness to IsBetter.
                        trialFitness ==
                            currentFitness)
                    { // Enter the replacement path only for a better objective under the configured sense.
                        buffers
                            .GetTrialVectorReadOnly(target)
                            .CopyTo(
                                buffers.GetVector(target)); // Write the copied values into this destination while preserving source order.

                        buffers.SetFitness(
                            target, // Supply the target candidate index to the evaluation operation.
                            trialFitness); // Supply the proposed fitness to the evaluation operation.

                        localAccepted++;
                    } // Keep the improvement update within the successful comparison branch.
                } // Finish the current indexed update before advancing target.

                if (localAccepted != 0)
                {
                    Interlocked.Add(
                        ref accepted, // Allow Add to update accepted in the caller's storage.
                        localAccepted);
                }
            },
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        return accepted; // Pass the resulting accepted back to the caller.
    } // Return the selected item or outcome before the caller applies the next update.
} // End the scope of the members that make up DifferentialEvolutionOptimizer.
