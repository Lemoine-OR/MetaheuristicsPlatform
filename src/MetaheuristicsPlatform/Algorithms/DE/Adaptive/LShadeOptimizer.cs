using MetaheuristicsPlatform.Algorithms.DE.Execution; // Bring the MetaheuristicsPlatform.Algorithms.DE.Execution contracts into scope for this file.
using MetaheuristicsPlatform.Algorithms.DE.Random; // Bring the MetaheuristicsPlatform.Algorithms.DE.Random contracts into scope for this file.
using MetaheuristicsPlatform.Algorithms.DE.State; // Bring the MetaheuristicsPlatform.Algorithms.DE.State contracts into scope for this file.
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>
/// L-SHADE: SHADE 1.1 with Linear Population Size Reduction.
/// </summary>
/// <remarks>
/// Reference:
/// R. Tanabe, A. S. Fukunaga,
/// "Improving the Search Performance of SHADE Using Linear Population Size Reduction",
/// IEEE CEC 2014, 1658-1665.
/// DOI: 10.1109/CEC.2014.6900380.
/// </remarks>
public sealed class LShadeOptimizer : // Keep the state and operations for LShadeOptimizer together.
    IMetaheuristic<double[], LShadeParameters> // Provide the IMetaheuristic<double[], LShadeParameters> contract through this implementation.
{ // Keep the implementation and owned state for LShadeOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = "lshade-2014", // Set the id for later work on this path.
            Name = // Set the constructed object's name before using it.
                "L-SHADE: SHADE with Linear Population Size Reduction", // Use this value for the name update.
            Acronym = "L-SHADE", // Set the constructed object's acronym before using it.
            SolutionModel = // Set the constructed object's solution model before using it.
                MetaheuristicSolutionModel.VariablePopulation, // Use this value for the solution model update.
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
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    DeAdaptiveReferences.TanabeFukunaga2014 // Set entry 0 in the ordered data supplied by this initializer.
                } // Keep the array entries together as one ordered input.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public LShadeParameters CreateDefaultParameters() => // Expose the default configuration separately from the active run.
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
        LShadeParameters parameters, // Algorithm-specific configuration for this run.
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
                "The high-performance continuous L-SHADE implementation requires " + // Include this value in the accumulated sum.
                "ISpanContinuousOptimizationProblem."); // Include this value in the accumulated sum.
        } // Continue into the operation only when the guard permits it.

        OptimizationOptions runtimeOptions = // Keep the runtime options local to the operation that uses it below.
            options ?? // Provide the initial value for the runtime options.
            new OptimizationOptions(); // Supply the fallback when the preferred value is unavailable.

        runtimeOptions.Validate(); // Check the preconditions enforced by Validate before continuing.

        int dimension = // Resolve the number of coordinates before allocating or traversing candidate storage.
            continuousProblem.SearchSpace.Dimension; // Read the current dimension into the local dimension.

        int initialPopulationSize = // Keep the initial population size local to the operation that uses it below.
            parameters.ResolveInitialPopulationSize( // Compute initial population size from the inputs supplied in the following call.
                dimension); // Pass the number of decision coordinates to ResolveInitialPopulationSize.

        long maximumFunctionEvaluations = // Keep the maximum function evaluations local to the operation that uses it below.
            parameters.ResolveMaximumFunctionEvaluations( // Compute maximum function evaluations from the inputs supplied in the following call.
                dimension); // Pass the number of decision coordinates to ResolveMaximumFunctionEvaluations.

        if (maximumFunctionEvaluations < // Reject the invalid input or state before the remaining operation can use it.
            initialPopulationSize) // Use the initial population size on the right side of the range comparison.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "The L-SHADE evaluation budget must cover the initial population.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(parameters)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        int maximumArchiveCapacity = // Keep the maximum archive capacity local to the operation that uses it below.
            parameters.ResolveArchiveCapacity( // Compute maximum archive capacity from the inputs supplied in the following call.
                initialPopulationSize); // Use the current initial population size for ResolveArchiveCapacity.

        var population = // Keep the population local to the operation that uses it below.
            new DePopulationBuffers( // Construct the value used for the parent population before invoking its consumers.
                initialPopulationSize, // Use the current initial population size for DePopulationBuffers.
                dimension); // Pass the number of decision coordinates to DePopulationBuffers.

        var parameterBuffers = // Keep the parameter buffers local to the operation that uses it below.
            new DeParameterBuffers( // Construct the value used for parameter buffers before invoking its consumers.
                initialPopulationSize); // Use the current initial population size for DeParameterBuffers.

        var adaptation = // Keep the adaptation local to the operation that uses it below.
            new LShadeParameterAdaptationPolicy( // Construct the value used for adaptation before invoking its consumers.
                parameters.MemorySize, // Use the configured memory size for this operation.
                parameters.InitialMemoryValue, // Use the configured initial memory value for this operation.
                parameters.DistributionScale); // Use the configured distribution scale for this operation.

        adaptation.Initialize( // Prepare state through Initialize before consuming it.
            parameterBuffers, // Supply parameterBuffers as input 1 to Initialize.
            initialPopulationSize); // Use the current initial population size for Initialize.

        var randomStreams = // Keep the random streams local to the operation that uses it below.
            new DeTargetRandomStreams( // Construct the value used for the indexed random streams for this run before invoking its consumers.
                initialPopulationSize, // Use the current initial population size for DeTargetRandomStreams.
                runtimeOptions.Seed, // Read the seed value for DeTargetRandomStreams.
                runtimeOptions.RandomSourceFactory); // Read the random source factory value for DeTargetRandomStreams.

        IRandomSource archiveRandom = // Keep the archive random local to the operation that uses it below.
            runtimeOptions.RandomSourceFactory.Create( // Compute archive random from the inputs supplied in the following call.
                runtimeOptions.Seed ^ // Select this path according to the type, pattern, or comparison check.
                0xD1B54A32D192ED03UL); // Keep the bits that differ between the operands.

        DeExternalArchive? archive = // Keep the archive local to the operation that uses it below.
            parameters.UseExternalArchive // Resolve the donor or solution archive using the condition that selects the appropriate value.
                ? new DeExternalArchive( // Use this value when the preceding condition holds.
                    maximumArchiveCapacity, // Supply maximumArchiveCapacity as input 1 to DeExternalArchive.
                    dimension) // Pass the number of decision coordinates to DeExternalArchive.
                : null; // Use this alternative when the preceding condition fails.

        var ranking = // Keep the ranking local to the operation that uses it below.
            new int[ // Reserve the ordered storage for ranking before its entries are used.
                initialPopulationSize]; // Use this size when allocating the corresponding dimension of the array.

        var survivorIndices = // Keep the survivor indices local to the operation that uses it below.
            new int[ // Reserve the ordered storage for survivor indices before its entries are used.
                initialPopulationSize]; // Use this size when allocating the corresponding dimension of the array.

        var feedback = // Keep the feedback local to the operation that uses it below.
            GC.AllocateUninitializedArray<DeSelectionFeedback>( // Compute feedback from the inputs supplied in the following call.
                initialPopulationSize); // Use the current initial population size for AllocateUninitializedArray.

        var selected = // Keep the selected local to the operation that uses it below.
            GC.AllocateUninitializedArray<bool>( // Compute selected from the inputs supplied in the following call.
                initialPopulationSize); // Use the current initial population size for AllocateUninitializedArray.

        var successful = // Keep the successful local to the operation that uses it below.
            GC.AllocateUninitializedArray<bool>( // Compute successful from the inputs supplied in the following call.
                initialPopulationSize); // Use the current initial population size for AllocateUninitializedArray.

        OptimizationSense rankingSense = problem.Sense; // Keep the ranking sense local to the operation that uses it below.
        var rankingComparer = new DeFitnessIndexComparer(population, rankingSense); // Keep the ranking comparer local to the operation that uses it below.
        double[] rankingKeys = new double[initialPopulationSize]; // Keep the ranking keys local to the operation that uses it below.

        var schedule = // Keep the schedule local to the operation that uses it below.
            new LShadePopulationSchedule(); // Construct the value used for schedule before invoking its consumers.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<double[]>( // Create shared evaluation, stopping, and progress accounting for continuous vectors.
                Descriptor, // Supply Descriptor as input 1 to OptimizationContext<double[]>.
                problem, // Pass the problem definition to OptimizationContext<double[]>.
                solutionCloner, // Pass the solution snapshot policy to OptimizationContext<double[]>.
                stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<double[]>.
                runtimeOptions, // Supply runtimeOptions as input 5 to OptimizationContext<double[]>.
                callback, // Pass the progress observer to OptimizationContext<double[]>.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        int activePopulationSize = // Keep the active population size local to the operation that uses it below.
            initialPopulationSize; // Keep initialPopulationSize as the initial active population size for this operation.

        int archiveLimit = // Keep the archive limit local to the operation that uses it below.
            parameters.ResolveArchiveCapacity( // Compute archive limit from the inputs supplied in the following call.
                activePopulationSize); // Use the current active population size for ResolveArchiveCapacity.

        long functionEvaluations = 0; // Initialize the objective-evaluation count before accumulating contributions.

        var state = // Compute the current algorithm state once for the operations that follow.
            CreateState( // Compute the current algorithm state using the operation and inputs below.
                initialPopulationSize, // Use the current initial population size for CreateState.
                activePopulationSize, // Use the current active population size for CreateState.
                parameters.MinimumPopulationSize, // Use the configured minimum population size for this operation.
                dimension, // Capture the number of decision coordinates in the state snapshot.
                successfulTrials: 0, // Set the successful trials input explicitly for CreateState.
                archive?.Count ?? 0, // Report the current archive size and use zero when the optional archive is absent.
                archiveLimit, // Carry the computed archive limit into CreateState.
                adaptation.MemoryPosition, // Use adaptation's memory position as an input to CreateState.
                functionEvaluations, // Capture the objective-evaluation count in the state snapshot.
                maximumFunctionEvaluations); // Carry the computed maximum function evaluations into CreateState.

        context.Start(state); // Publish the initial state before advancing the search.

        InitializePopulation( // Prepare state through InitializePopulation before consuming it.
            population, // Use the parent population when building the requested state or component.
            activePopulationSize, // Use the current active population size for InitializePopulation.
            continuousProblem.SearchSpace, // Use the dimension and bounds from the checked continuous problem contract.
            parameters.VariationExecution, // Use the caller's variation scheduling policy for movement or selection.
            randomStreams, // Use the indexed random streams for this run when building the requested state or component.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        EvaluatePopulation( // Evaluate the selected population buffer before committing any selection decisions.
            continuousProblem, // Supply the problem definition to the evaluation operation.
            parameters.EvaluationExecution, // Use the caller's scheduling policy for objective evaluation.
            population, // Supply the parent population to the evaluation operation.
            activePopulationSize, // Use the current active population size for EvaluatePopulation.
            useTrialPopulation: false, // Select the parent buffer for initial evaluation or publication.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        functionEvaluations += // Charge the completed batch against the method's objective-evaluation counter.
            activePopulationSize; // Use this value for the function evaluations update.

        CommitPopulationEvaluations( // Publish the evaluated fitness values to shared run accounting.
            context, // Pass the context carrying run state and services to CommitPopulationEvaluations.
            population, // Pass the parent population to CommitPopulationEvaluations.
            activePopulationSize, // Use the current active population size for CommitPopulationEvaluations.
            useTrialPopulation: false); // Select the parent buffer for initial evaluation or publication.

        state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
            state with // Produce the next snapshot by overriding selected fields of the current state.
            { // Select the fields overridden in the next snapshot.
                FunctionEvaluations = // Set the constructed object's function evaluations before using it.
                    functionEvaluations // Use this value for the function evaluations update.
            }; // Complete the initialized value before exposing it to subsequent work.

        StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
            context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                state); // Supply the algorithm's state snapshot for this lifecycle operation.

        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
        { // Take the requested termination path before starting another search step.
            return context.Complete( // Finalize the run using the stop decision and state supplied below.
                stop, // Attach the current termination decision when finalizing the run.
                state); // Supply the algorithm's state snapshot for this lifecycle operation.
        } // Keep the early return scoped to a positive stop decision.

        int generation = 0; // Initialize the current generation index before accumulating contributions.
        bool rankingIsCurrent = false; // Keep the ranking is current local to the operation that uses it below.

        while (true) // Use the exit checks inside the loop to determine when the work is finished.
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            generation++; // Advance the generation counter before parameter adaptation and trial construction.

            if (!rankingIsCurrent) // Handle the case rejected by the predicate.
            { // Keep the work that depends on this condition within the guarded path.
                RankPopulation(population, ranking, rankingKeys, activePopulationSize, rankingSense, rankingComparer); // Perform the rank population operation before continuing with this path.
            } // Rejoin the enclosing operation after handling this condition.

            rankingIsCurrent = false; // Set the ranking is current for later work on this path.

            var adaptationContext = // Collect generation and budget information before sampling adaptive control parameters.
                new DeGenerationAdaptationContext( // Package the information the adaptation policy needs at its generation boundary.
                    Generation: generation, // Expose the current generation number to the adaptation policy.
                    ActivePopulationSize: // Set the active population size input explicitly for DeGenerationAdaptationContext.
                        activePopulationSize, // Supply the DeGenerationAdaptationContext instance constructed for this argument.
                    FunctionEvaluations: // Carry the objective-evaluation count across the search step boundary.
                        functionEvaluations, // Supply the DeGenerationAdaptationContext instance constructed for this argument.
                    MaximumFunctionEvaluations: // Supply the objective-call accounting for this operation or result.
                        maximumFunctionEvaluations); // Finish establishing the local adaptation context before using it below.

            adaptation.PrepareGeneration( // Prepare mutation and crossover parameters before generating trials from the parent population.
                in adaptationContext, // Pass the current generation and budget snapshot without making another value copy.
                parameterBuffers, // Supply parameterBuffers as input 2 to PrepareGeneration.
                randomStreams); // Carry the indexed random streams for this run across the search step boundary.

            BuildTrialPopulation( // Construct trial vectors while leaving the parent generation available for every donor lookup.
                population, // Provide the population from which this generation reads or selects candidates.
                parameterBuffers, // Supply parameterBuffers as input 2 to BuildTrialPopulation.
                archive, // Pass the donor or solution archive to BuildTrialPopulation.
                ranking, // Supply ranking as input 4 to BuildTrialPopulation.
                activePopulationSize, // Use the current active population size for BuildTrialPopulation.
                continuousProblem.SearchSpace, // Use the dimension and bounds from the checked continuous problem contract.
                parameters, // Pass the method-specific settings to BuildTrialPopulation.
                randomStreams, // Pass the indexed random streams for this run to BuildTrialPopulation.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            EvaluatePopulation( // Evaluate the selected population buffer before committing any selection decisions.
                continuousProblem, // Supply the problem definition to the evaluation operation.
                parameters.EvaluationExecution, // Use the caller's scheduling policy for objective evaluation.
                population, // Supply the parent population to the evaluation operation.
                activePopulationSize, // Use the current active population size for EvaluatePopulation.
                useTrialPopulation: true, // Select the trial buffer rather than the incumbent parents.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            functionEvaluations += // Charge the completed batch against the method's objective-evaluation counter.
                activePopulationSize; // Use this value for the function evaluations update.

            CommitPopulationEvaluations( // Publish the evaluated fitness values to shared run accounting.
                context, // Pass the context carrying run state and services to CommitPopulationEvaluations.
                population, // Pass the parent population to CommitPopulationEvaluations.
                activePopulationSize, // Use the current active population size for CommitPopulationEvaluations.
                useTrialPopulation: true); // Select the trial buffer rather than the incumbent parents.

            int successes = // Keep the successes local to the operation that uses it below.
                CompareGeneration( // Compare trial and parent scores before overwriting either generation.
                    population, // Provide the population from which this generation reads or selects candidates.
                    activePopulationSize, // Use the current active population size for CompareGeneration.
                    feedback, // Supply feedback as input 3 to CompareGeneration.
                    selected, // Supply selected as input 4 to CompareGeneration.
                    successful, // Supply successful as input 5 to CompareGeneration.
                    problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                    parameters.VariationExecution, // Use the caller's variation scheduling policy for movement or selection.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            if (archive is not null) // Use the donor or solution archive only when available.
            { // Use the optional donor archive only when the variant maintains one.
                ArchiveSuccessfulParents( // Preserve displaced parents for use as donor vectors in later generations.
                    population, // Pass the parent population to ArchiveSuccessfulParents.
                    activePopulationSize, // Use the current active population size for ArchiveSuccessfulParents.
                    archive, // Pass the donor or solution archive to ArchiveSuccessfulParents.
                    successful, // Supply successful as input 4 to ArchiveSuccessfulParents.
                    archiveRandom); // Supply archiveRandom as input 5 to ArchiveSuccessfulParents.

                archive.TrimToCount( // Perform the trim to count operation before continuing with this path.
                    archiveLimit, // Supply archiveLimit as input 1 to TrimToCount.
                    archiveRandom); // Supply archiveRandom as input 2 to TrimToCount.
            } // Finish archive handling before continuing with generation work.

            CommitSelectedTrials( // Promote accepted trials after comparisons and archive handling are complete.
                population, // Provide the population from which this generation reads or selects candidates.
                activePopulationSize, // Use the current active population size for CommitSelectedTrials.
                selected, // Supply selected as input 3 to CommitSelectedTrials.
                parameters.VariationExecution, // Use the caller's variation scheduling policy for movement or selection.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            adaptation.CompleteGeneration( // Feed the generation's success observations into future parameter sampling.
                in adaptationContext, // Pass the current generation and budget snapshot without making another value copy.
                parameterBuffers, // Supply parameterBuffers as input 2 to CompleteGeneration.
                feedback); // Supply feedback as input 3 to CompleteGeneration.

            int targetPopulationSize = // Keep the target population size local to the operation that uses it below.
                schedule.GetTargetPopulationSize( // Compute target population size from the inputs supplied in the following call.
                    initialPopulationSize, // Use the current initial population size for GetTargetPopulationSize.
                    activePopulationSize, // Use the current active population size for GetTargetPopulationSize.
                    parameters.MinimumPopulationSize, // Use the configured minimum population size for this operation.
                    functionEvaluations, // Pass the objective-evaluation count to GetTargetPopulationSize.
                    maximumFunctionEvaluations); // Supply maximumFunctionEvaluations as input 5 to GetTargetPopulationSize.

            if (targetPopulationSize < // Enter this case when the value reaches the lower side of the comparison boundary.
                activePopulationSize) // Use the active population size on the right side of the range comparison.
            { // Keep the work that depends on this condition within the guarded path.
                activePopulationSize = // Replace the active population size with the value returned by ReducePopulation.
                    ReducePopulation( // Use the result of ReducePopulation to refresh the active population size.
                        population, // Pass the parent population to ReducePopulation.
                        parameterBuffers, // Supply parameterBuffers as input 2 to ReducePopulation.
                        ranking, // Supply ranking as input 3 to ReducePopulation.
                        survivorIndices, // Supply survivorIndices as input 4 to ReducePopulation.
                        rankingKeys, // Supply rankingKeys as input 5 to ReducePopulation.
                        rankingSense, // Supply rankingSense as input 6 to ReducePopulation.
                        rankingComparer, // Supply rankingComparer as input 7 to ReducePopulation.
                        activePopulationSize, // Use the current active population size for ReducePopulation.
                        targetPopulationSize); // Use the current target population size for ReducePopulation.
                rankingIsCurrent = true; // Set the ranking is current for later work on this path.
            } // Rejoin the enclosing operation after handling this condition.

            archiveLimit = // Replace the archive limit with the value returned by ResolveArchiveCapacity.
                parameters.ResolveArchiveCapacity( // Use the result of ResolveArchiveCapacity to refresh the archive limit.
                    activePopulationSize); // Use the current active population size for ResolveArchiveCapacity.

            if (archive is not null) // Use the donor or solution archive only when available.
            { // Use the optional donor archive only when the variant maintains one.
                archive.TrimToCount( // Perform the trim to count operation before continuing with this path.
                    archiveLimit, // Supply archiveLimit as input 1 to TrimToCount.
                    archiveRandom); // Supply archiveRandom as input 2 to TrimToCount.
            } // Finish archive handling before continuing with generation work.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                CreateState( // Use the result of CreateState to refresh the state.
                    initialPopulationSize, // Use the current initial population size for CreateState.
                    activePopulationSize, // Use the current active population size for CreateState.
                    parameters.MinimumPopulationSize, // Use the configured minimum population size for this operation.
                    dimension, // Capture the number of decision coordinates in the state snapshot.
                    successes, // Carry the computed successes into CreateState.
                    archive?.Count ?? 0, // Report the current archive size and use zero when the optional archive is absent.
                    archiveLimit, // Carry the computed archive limit into CreateState.
                    adaptation.MemoryPosition, // Use adaptation's memory position as an input to CreateState.
                    functionEvaluations, // Capture the objective-evaluation count in the state snapshot.
                    maximumFunctionEvaluations); // Carry the computed maximum function evaluations into CreateState.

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

    private static LShadeIterationState CreateState( // Construct the state consumed by the caller.
        int initialPopulationSize, // Use the caller's initial population size to scope this operation.
        int activePopulationSize, // Use the caller's active population size to scope this operation.
        int minimumPopulationSize, // Use the caller's minimum population size to scope this operation.
        int dimension, // Size the constructed representation for this many coordinates.
        int successfulTrials, // Receive the successful trials through the int contract.
        int archiveCount, // Use the caller's archive count to scope this operation.
        int archiveLimit, // Use the caller's archive limit to scope this operation.
        int memoryPosition, // Receive the memory position through the int contract.
        long functionEvaluations, // Use the objective-evaluation count supplied by the caller.
        long maximumFunctionEvaluations) => // Receive the maximum function evaluations through the long contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            initialPopulationSize, // Use the current initial population size for the target-typed constructor.
            activePopulationSize, // Use the current active population size for the target-typed constructor.
            minimumPopulationSize, // Use the current minimum population size for the target-typed constructor.
            dimension, // Initialize the constructed value using the number of decision coordinates.
            successfulTrials, // Supply successfulTrials as input 5 to the enclosing constructor.
            archiveCount, // Use the current archive count for the target-typed constructor.
            archiveLimit, // Supply archiveLimit as input 7 to the enclosing constructor.
            memoryPosition, // Supply memoryPosition as input 8 to the enclosing constructor.
            functionEvaluations, // Initialize the constructed value using the objective-evaluation count.
            maximumFunctionEvaluations); // Supply maximumFunctionEvaluations as input 10 to the enclosing constructor.

    private static void PrepareRanking( // Perform prepare ranking using the supplied inputs.
        int[] ranking, // Receive the ranking through the int[] contract.
        int activePopulationSize) // Use the caller's active population size to scope this operation.
    { // Limit intermediate state for PrepareRanking to the current operation.
        for (int i = 0; // Process the indexed range using i to select the current entry.
             i < activePopulationSize; // Keep this pass within the range ending at activePopulationSize.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            ranking[i] = i; // Store this step's value in the selected entry of ranking.
        } // Finish the current indexed update before advancing i.
    } // Return control to the caller after PrepareRanking completes.

    private static void InitializePopulation( // Perform initialize population using the supplied inputs.
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        int activePopulationSize, // Use the caller's active population size to scope this operation.
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        DeExecutionOptions execution, // Receive the execution through the DeExecutionOptions contract.
        DeTargetRandomStreams randomStreams, // Use the indexed random streams for this run supplied by the caller.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the state consumed by the first search update.
        DeRangeExecutor.ForTargets( // Dispatch the work over target indices using the selected execution policy.
            activePopulationSize, // Use the current active population size for ForTargets.
            buffers.Dimension, // Pass the number of decision coordinates to ForTargets.
            execution, // Supply execution as input 3 to ForTargets.
            (start, end) => // Supply a callback that the enclosing operation invokes with its current input.
            { // Keep the callback's work scoped to the current invocation.
                for (int target = start; // Process one target candidate per pass of this generation loop.
                     target < end; // Keep this pass within the range ending at end.
                     target++) // Advance the target candidate index after accounting for the current item.
                { // Process the current item selected by the target index.
                    searchSpace.Sample( // Sample an initial candidate using the configured representation and bounds.
                        randomStreams.Get(target), // Use the value computed by Get as an input to Sample.
                        buffers.GetVector(target)); // Use the value computed by GetVector as an input to Sample.
                } // Finish the current indexed update before advancing target.
            }, // Finish supplying this expression's values before proceeding to its consumer.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // End initialization after setting up the initial search state.

    private static void EvaluatePopulation( // Perform evaluate population using the supplied inputs.
        ISpanContinuousOptimizationProblem problem, // Use the problem definition supplied by the caller.
        EvaluationExecutionOptions execution, // Receive the execution through the EvaluationExecutionOptions contract.
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        int activePopulationSize, // Use the caller's active population size to scope this operation.
        bool useTrialPopulation, // Receive the use trial population through the bool contract.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Keep the evaluation state and temporary results scoped to this call.
        EvaluationExecutor.ForCandidates( // Dispatch the evaluation work using the requested execution policy.
            activePopulationSize, // Use the current active population size for ForCandidates.
            buffers.Dimension, // Pass the number of decision coordinates to ForCandidates.
            problem.EvaluationCharacteristics, // Use problem's evaluation characteristics as an input to ForCandidates.
            execution, // Supply execution as input 4 to ForCandidates.
            (start, end) => // Supply a callback that the enclosing operation invokes with its current input.
            { // Keep the callback's work scoped to the current invocation.
                for (int target = start; // Process one target candidate per pass of this generation loop.
                     target < end; // Keep this pass within the range ending at end.
                     target++) // Advance the target candidate index after accounting for the current item.
                { // Process the current item selected by the target index.
                    ReadOnlySpan<double> vector = // Keep the vector local to the operation that uses it below.
                        useTrialPopulation // Resolve vector using the condition that selects the appropriate value.
                            ? buffers.GetTrialVectorReadOnly( // Use this value when the preceding condition holds.
                                target) // Pass the target candidate index to GetTrialVectorReadOnly.
                            : buffers.GetVectorReadOnly( // Use this alternative when the preceding condition fails.
                                target); // Pass the target candidate index to GetVectorReadOnly.

                    double fitness = // Compute the fitness data once for the operations that follow.
                        problem.Evaluate( // Compute the fitness data using the operation and inputs below.
                            vector); // Supply vector as input 1 to Evaluate.

                    if (useTrialPopulation) // Use the use trial population flag to select this path.
                    { // Keep the work that requires this condition separate from its alternative.
                        buffers.SetTrialFitness( // Perform the set trial fitness operation before continuing with this path.
                            target, // Supply the target candidate index to the evaluation operation.
                            fitness); // Supply the fitness data to the evaluation operation.
                    } // Finish the selected case before the common continuation.
                    else // Select the alternative path when the preceding guard does not hold.
                    { // Handle the complementary case after the preceding condition failed.
                        buffers.SetFitness( // Write the objective into the fitness slot paired with this candidate.
                            target, // Supply the target candidate index to the evaluation operation.
                            fitness); // Supply the fitness data to the evaluation operation.
                    } // Finish the alternative path before continuing.
                } // Finish the current indexed update before advancing target.
            }, // Finish supplying this expression's values before proceeding to its consumer.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // Finish this evaluation path before returning control to the caller.

    private static void CommitPopulationEvaluations( // Perform commit population evaluations using the supplied inputs.
        OptimizationContext<double[]> context, // Use the context carrying run state and services supplied by the caller.
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        int activePopulationSize, // Use the caller's active population size to scope this operation.
        bool useTrialPopulation) // Receive the use trial population through the bool contract.
    { // Limit intermediate state for CommitPopulationEvaluations to the current operation.
        for (int target = 0; // Process one target candidate per pass of this generation loop.
             target < activePopulationSize; // Keep this pass within the range ending at activePopulationSize.
             target++) // Advance the target candidate index after accounting for the current item.
        { // Process the current item selected by the target index.
            double value = // Keep the value local to the operation that uses it below.
                useTrialPopulation // Resolve value using the condition that selects the appropriate value.
                    ? buffers.GetTrialFitness( // Use this value when the preceding condition holds.
                        target) // Supply the target candidate index to the evaluation operation.
                    : buffers.GetFitness( // Use this alternative when the preceding condition fails.
                        target); // Supply the target candidate index to the evaluation operation.

            if (context.WouldImprove(value)) // Use the predicate's outcome to decide whether to enter the guarded work.
            { // Keep the work that requires this condition separate from its alternative.
                double[] snapshot = // Keep the snapshot local to the operation that uses it below.
                    (useTrialPopulation // Materialize the current sequence as an array for subsequent use.
                        ? buffers.GetTrialVectorReadOnly( // Use this value when the preceding condition holds.
                            target) // Pass the target candidate index to GetTrialVectorReadOnly.
                        : buffers.GetVectorReadOnly( // Use this alternative when the preceding condition fails.
                            target)) // Pass the target candidate index to GetVectorReadOnly.
                    .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

                context.RegisterOwnedExternalEvaluationSnapshot( // Perform the register owned external evaluation snapshot operation before continuing with this path.
                    snapshot, // Supply snapshot as input 1 to RegisterOwnedExternalEvaluationSnapshot.
                    value); // Supply value as input 2 to RegisterOwnedExternalEvaluationSnapshot.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                context.RegisterExternalEvaluation( // Update run accounting for an objective that was evaluated outside the context's own evaluator.
                    value); // Supply value as input 1 to RegisterExternalEvaluation.
            } // Finish the alternative path before continuing.
        } // Finish the current indexed update before advancing target.
    } // Return control to the caller after CommitPopulationEvaluations completes.

    private static void BuildTrialPopulation( // Perform build trial population using the supplied inputs.
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        DeParameterBuffers parameterBuffers, // Receive the parameter buffers through the DeParameterBuffers contract.
        DeExternalArchive? archive, // Use the donor or solution archive supplied by the caller.
        int[] ranking, // Receive the ranking through the int[] contract.
        int activePopulationSize, // Use the caller's active population size to scope this operation.
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        LShadeParameters parameters, // Use the method-specific settings supplied by the caller.
        DeTargetRandomStreams randomStreams, // Use the indexed random streams for this run supplied by the caller.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Limit intermediate state for BuildTrialPopulation to the current operation.
        int pBestCount = // Track the p best count separately from the candidate data.
            Math.Clamp( // Project the value into the lower and upper limits supplied below.
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    2, // Use this as the first value in the max comparison.
                    (int)Math.Round( // Compare against this second value before choosing the max.
                        parameters.PBestFraction * // Use this value as a factor in the product.
                        activePopulationSize, // Use the active population size as a factor in the product.
                        MidpointRounding.AwayFromZero)), // Use MidpointRounding's away from zero as an input to Round.
                1, // Supply the smallest value admitted by the projection.
                activePopulationSize); // Supply the largest value admitted by the projection.

        DeRangeExecutor.ForTargets( // Dispatch the work over target indices using the selected execution policy.
            activePopulationSize, // Use the current active population size for ForTargets.
            buffers.Dimension, // Pass the number of decision coordinates to ForTargets.
            parameters.VariationExecution, // Use the caller's variation scheduling policy for movement or selection.
            (start, end) => // Supply a callback that the enclosing operation invokes with its current input.
            { // Keep the callback's work scoped to the current invocation.
                ReadOnlySpan<double> lower = // Read the lower endpoints through a non-owning view of the configured bounds.
                    searchSpace.LowerBounds; // Read the current lower bounds into the local lower.

                ReadOnlySpan<double> upper = // Read the upper endpoints through a non-owning view of the configured bounds.
                    searchSpace.UpperBounds; // Read the current upper bounds into the local upper.

                for (int target = start; // Process one target candidate per pass of this generation loop.
                     target < end; // Keep this pass within the range ending at end.
                     target++) // Advance the target candidate index after accounting for the current item.
                { // Process the current item selected by the target index.
                    IRandomSource random = // Resolve the random source used by the operations that follow.
                        randomStreams.Get(target); // Compute the caller's random stream using the operation and inputs below.

                    int pBest = // Keep the p best local to the operation that uses it below.
                        ranking[ // Provide the initial value for the p best.
                            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                                pBestCount)]; // Set the exclusive upper endpoint of the integer draw.

                    int r1; // Reserve the local r1 for the value established below.

                    do // Run the search or sampling step once before checking whether it must repeat.
                    { // Attempt the work before checking whether another pass is needed.
                        r1 = // Replace the r1 with the value returned by NextInt32.
                            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                                activePopulationSize); // Set the exclusive upper endpoint of the integer draw.
                    } // Evaluate the continuation rule after completing this attempt.
                    while (r1 == target); // Use the condition to decide whether to repeat after the completed pass.

                    bool r2FromArchive; // Reserve the local r2 from archive for the value established below.
                    int r2Index; // Reserve the local r2 index for the value established below.

                    SelectR2( // Perform the select r2 operation before continuing with this path.
                        random, // Continue sampling from the stream supplied by the caller.
                        activePopulationSize, // Use the current active population size for SelectR2.
                        archive?.Count ?? 0, // Report the current archive size and use zero when the optional archive is absent.
                        target, // Use the target candidate index when determining the next selection.
                        r1, // Supply r1 as input 5 to SelectR2.
                        out r2FromArchive, // Receive r2FromArchive as an output of SelectR2.
                        out r2Index); // Receive r2Index as an output of SelectR2.

                    DeControlParameters control = // Keep the control local to the operation that uses it below.
                        parameterBuffers.GetTrial( // Compute control from the inputs supplied in the following call.
                            target); // Pass the target candidate index to GetTrial.

                    ReadOnlySpan<double> current = // Compute the incumbent solution once for the operations that follow.
                        buffers.GetVectorReadOnly( // Compute the incumbent solution using the operation and inputs below.
                            target); // Pass the target candidate index to GetVectorReadOnly.

                    ReadOnlySpan<double> pBestVector = // Keep the p best vector local to the operation that uses it below.
                        buffers.GetVectorReadOnly( // Compute p best vector from the inputs supplied in the following call.
                            pBest); // Supply pBest as input 1 to GetVectorReadOnly.

                    ReadOnlySpan<double> r1Vector = // Keep the r1 vector local to the operation that uses it below.
                        buffers.GetVectorReadOnly( // Compute r1 vector from the inputs supplied in the following call.
                            r1); // Supply r1 as input 1 to GetVectorReadOnly.

                    ReadOnlySpan<double> r2Vector = // Keep the r2 vector local to the operation that uses it below.
                        r2FromArchive // Resolve r2 vector using the condition that selects the appropriate value.
                            ? archive!.GetVectorReadOnly( // Use this value when the preceding condition holds.
                                r2Index) // Use the current r2 index for GetVectorReadOnly.
                            : buffers.GetVectorReadOnly( // Use this alternative when the preceding condition fails.
                                r2Index); // Use the current r2 index for GetVectorReadOnly.

                    Span<double> trial = // Compute the proposed trial representation once for the operations that follow.
                        buffers.GetTrialVector( // Compute the proposed trial representation using the operation and inputs below.
                            target); // Pass the target candidate index to GetTrialVector.

                    int forcedDimension = // Keep the forced dimension local to the operation that uses it below.
                        random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                            buffers.Dimension); // Pass the number of decision coordinates to NextInt32.

                    for (int d = 0; // Index this pass using the number of decision coordinates as its boundary.
                         d < buffers.Dimension; // Keep this pass within the range ending at buffers.Dimension.
                         d++) // Advance the traversal index only after processing the current entry.
                    { // Process the current item selected by the d index.
                        bool fromMutant = // Keep the from mutant local to the operation that uses it below.
                            d == forcedDimension || // Provide the initial value for the from mutant.
                            random.NextDouble() <= // Draw the stochastic input from the current random source.
                                control.CrossoverProbability; // Use this value on the right side of the range comparison.

                        if (!fromMutant) // Handle the case rejected by the predicate.
                        { // Keep the work that depends on this condition within the guarded path.
                            trial[d] = // Load the indexed entry from the proposed trial representation from the selected buffer position.
                                current[d]; // Read the selected indexed value into the selected buffer entry.

                            continue; // Leave this entry out of the remaining work for the current pass.
                        } // Rejoin the enclosing operation after handling this condition.

                        double mutant = // Keep the mutant local to the operation that uses it below.
                            current[d] + // Include the indexed entry from the incumbent solution as an additive contribution.
                            control.DifferentialWeight * // Use this value as a factor in the product.
                                (pBestVector[d] - // Use this value as a factor in the product.
                                 current[d]) + // Use the indexed entry from the incumbent solution as the reference being subtracted.
                            control.DifferentialWeight * // Use this value as a factor in the product.
                                (r1Vector[d] - // Use this value as a factor in the product.
                                 r2Vector[d]); // Subtract this value from the first term.

                        trial[d] = // Write the indexed entry from the proposed trial representation into its indexed slot.
                            HandleBoundary( // Use the result of HandleBoundary to refresh the selected buffer entry.
                                mutant, // Supply mutant as input 1 to HandleBoundary.
                                current[d], // Pass the selected entry from current to HandleBoundary.
                                lower[d], // Pass the selected entry from lower to HandleBoundary.
                                upper[d], // Pass the selected entry from upper to HandleBoundary.
                                parameters.BoundaryHandling); // Use the configured boundary handling for this operation.
                    } // Finish the current indexed update before advancing d.
                } // Finish the current indexed update before advancing target.
            }, // Finish supplying this expression's values before proceeding to its consumer.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // Return control to the caller after BuildTrialPopulation completes.

    private static void SelectR2( // Perform select r2 using the supplied inputs.
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        int activePopulationSize, // Use the caller's active population size to scope this operation.
        int archiveCount, // Use the caller's archive count to scope this operation.
        int target, // Use the target candidate index supplied by the caller.
        int r1, // Perform select r2 using the supplied inputs.
        out bool fromArchive, // Return the from archive through this output parameter.
        out int index) // Return the index through this output parameter.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        int unionCount = // Track the union count separately from the candidate data.
            activePopulationSize + // Include the active population size in the accumulated sum.
            archiveCount; // Include the archive count in the accumulated sum.

        while (true) // Use the exit checks inside the loop to determine when the work is finished.
        { // Perform one pass while the loop condition still permits progress.
            int selected = // Keep the selected local to the operation that uses it below.
                random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                    unionCount); // Set the exclusive upper endpoint of the integer draw.

            if (selected < // Enter this case when the value reaches the lower side of the comparison boundary.
                activePopulationSize) // Use the active population size on the right side of the range comparison.
            { // Keep the work that depends on this condition within the guarded path.
                if (selected == target || // Take this branch when any of the stated alternatives holds.
                    selected == r1) // Allow this final alternative to satisfy the branch condition.
                { // Exclude the current entry from the rest of this iteration.
                    continue; // Exclude the already selected target from this pass.
                } // Process only entries that survive this filter.

                fromArchive = false; // Set the from archive for later work on this path.
                index = selected; // Set the index for later work on this path.
                return; // Exit this path before performing the remaining work of the operation.
            } // Rejoin the enclosing operation after handling this condition.

            fromArchive = true; // Set the from archive for later work on this path.
            index = // Set the index for later work on this path.
                selected - // Use the selected as the starting value of the difference.
                activePopulationSize; // Subtract the active population size from the first term.

            return; // Leave the operation without executing the remaining statements.
        } // Return to the condition before attempting another pass.
    } // Return the selected item or outcome before the caller applies the next update.

    private static double HandleBoundary( // Expose the result of handle boundary through the double contract.
        double value, // Receive the value through the double contract.
        double targetValue, // Receive the target value through the double contract.
        double lower, // Use the lower bound supplied by the caller.
        double upper, // Use the upper bound supplied by the caller.
        JadeBoundaryHandling handling) // Receive the handling through the JadeBoundaryHandling contract.
    { // Prepare the local state needed to produce the result of HandleBoundary.
        if (value >= lower && // Require all the stated predicates before taking this branch.
            value <= upper) // Require this additional predicate before entering the guarded branch.
        { // Resolve this case immediately instead of running the rest of the operation.
            return value; // Pass the resulting value back to the caller.
        } // Continue into the remaining work only when this early-return condition does not hold.

        return handling switch // Select the case or result associated with the current selector value.
        { // Choose an outcome according to the incoming mode or category.
            JadeBoundaryHandling.MidpointToTarget => // Resolve the result for this explicit selection case.
                value < lower // Use the comparison to select the applicable bound or range case.
                    ? 0.5 * // Use this value when the preceding condition holds.
                        (lower + targetValue) // Use this value as a factor in the product.
                    : 0.5 * // Use this alternative when the preceding condition fails.
                        (upper + targetValue), // Use this value as a factor in the product.

            JadeBoundaryHandling.Clamp => // Resolve the result for this explicit selection case.
                Math.Clamp( // Project the value into the lower and upper limits supplied below.
                    value, // Project this proposed value into the permitted interval.
                    lower, // Pass the lower bound to Clamp.
                    upper), // Pass the upper bound to Clamp.

            JadeBoundaryHandling.Reflect => // Resolve the result for this explicit selection case.
                Reflect( // Supply the final input to Reflect before using its outcome.
                    value, // Supply value as input 1 to Reflect.
                    lower, // Pass the lower bound to Reflect.
                    upper), // Pass the upper bound to Reflect.

            _ => // Use this fallback for modes that have no more specific branch.
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(handling)) // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        }; // Return the result of this expression to the caller.
    } // End HandleBoundary after resolving its result or failure path.

    private static double Reflect( // Expose the result of reflect through the double contract.
        double value, // Receive the value through the double contract.
        double lower, // Use the lower bound supplied by the caller.
        double upper) // Use the upper bound supplied by the caller.
    { // Prepare the local state needed to produce the result of Reflect.
        double width = // Keep the width local to the operation that uses it below.
            upper - lower; // Provide the initial value for the width.

        double period = // Keep the period local to the operation that uses it below.
            2.0 * width; // Provide the initial value for the period.

        double shifted = // Keep the shifted local to the operation that uses it below.
            value - lower; // Provide the initial value for the shifted.

        double modulo = // Keep the modulo local to the operation that uses it below.
            shifted % period; // Provide the initial value for the modulo.

        if (modulo < 0.0) // Enter this case when the value reaches the lower side of the comparison boundary.
        { // Keep the work that depends on this condition within the guarded path.
            modulo += period; // Accumulate this contribution in the modulo.
        } // Rejoin the enclosing operation after handling this condition.

        return modulo <= width // Choose the caller-visible result according to the condition below.
            ? lower + modulo // Use this value when the preceding condition holds.
            : upper - // Use this alternative when the preceding condition fails.
                (modulo - width); // Subtract this value from the first term.
    } // End Reflect after resolving its result or failure path.

    private static int CompareGeneration( // Expose the result of compare generation through the int contract.
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        int activePopulationSize, // Use the caller's active population size to scope this operation.
        DeSelectionFeedback[] feedback, // Receive the feedback through the DeSelectionFeedback[] contract.
        bool[] selected, // Receive the selected through the bool[] contract.
        bool[] successful, // Receive the successful through the bool[] contract.
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        DeExecutionOptions execution, // Receive the execution through the DeExecutionOptions contract.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the local state needed to produce the result of CompareGeneration.
        Array.Clear( // Discard the previous contents before this storage is reused.
            selected, // Supply selected as input 1 to Clear.
            0, // Use this fixed numeric input at argument 2 of Clear.
            activePopulationSize); // Use the current active population size for Clear.

        Array.Clear( // Discard the previous contents before this storage is reused.
            successful, // Supply successful as input 1 to Clear.
            0, // Use this fixed numeric input at argument 2 of Clear.
            activePopulationSize); // Use the current active population size for Clear.

        int successCount = 0; // Track the success count separately from the candidate data.

        DeRangeExecutor.ForTargets( // Dispatch the work over target indices using the selected execution policy.
            activePopulationSize, // Use the current active population size for ForTargets.
            buffers.Dimension, // Pass the number of decision coordinates to ForTargets.
            execution, // Supply execution as input 3 to ForTargets.
            (start, end) => // Supply a callback that the enclosing operation invokes with its current input.
            { // Keep the callback's work scoped to the current invocation.
                int localSuccesses = 0; // Keep the local successes local to the operation that uses it below.

                for (int target = start; // Process one target candidate per pass of this generation loop.
                     target < end; // Keep this pass within the range ending at end.
                     target++) // Advance the target candidate index after accounting for the current item.
                { // Process the current item selected by the target index.
                    double parentFitness = // Keep the parent fitness local to the operation that uses it below.
                        buffers.GetFitness( // Compute parent fitness from the inputs supplied in the following call.
                            target); // Supply the target candidate index to the evaluation operation.

                    double trialFitness = // Compute the proposed fitness once for the operations that follow.
                        buffers.GetTrialFitness( // Compute the proposed fitness using the operation and inputs below.
                            target); // Supply the target candidate index to the evaluation operation.

                    bool strictlyBetter = // Keep the strictly better local to the operation that uses it below.
                        sense.IsBetter( // Compute strictly better from the inputs supplied in the following call.
                            trialFitness, // Pass the proposed fitness to IsBetter.
                            parentFitness); // Supply parentFitness as input 2 to IsBetter.

                    bool equal = // Keep the equal local to the operation that uses it below.
                        trialFitness == // Provide the initial value for the equal.
                        parentFitness; // Compare the preceding value against this reference.

                    selected[target] = // Store this step's value in the selected entry of selected.
                        strictlyBetter || // Compute the next selected buffer entry from the following expression.
                        equal; // Allow this alternative condition to satisfy the check.

                    successful[target] = // Store this step's value in the selected entry of successful.
                        strictlyBetter; // Store the updated value for later work in this operation.

                    feedback[target] = // Store this step's value in the selected entry of feedback.
                        new DeSelectionFeedback( // Capture the observed parent–trial comparison for the generation's adaptation policy.
                            target, // Use the target candidate index when determining the next selection.
                            strictlyBetter, // Supply strictlyBetter as input 2 to DeSelectionFeedback.
                            parentFitness, // Supply parentFitness as input 3 to DeSelectionFeedback.
                            trialFitness, // Use the proposed fitness when determining the next selection.
                            strictlyBetter // Select the argument value according to the condition of this call path.
                                ? Math.Abs( // Use this value when the preceding condition holds.
                                    parentFitness - // Use the parent fitness as the starting value of the difference.
                                    trialFitness) // Use the proposed fitness as the reference being subtracted.
                                : 0.0); // Use this alternative when the preceding condition fails.

                    if (strictlyBetter) // Use the strictly better flag to select this path.
                    { // Keep the work that depends on this condition within the guarded path.
                        localSuccesses++; // Advance the local successes after processing the current value.
                    } // Rejoin the enclosing operation after handling this condition.
                } // Finish the current indexed update before advancing target.

                if (localSuccesses != 0) // Handle the case where the compared values differ.
                { // Keep the work that depends on this condition within the guarded path.
                    Interlocked.Add( // Retain the supplied entry in the destination collection.
                        ref successCount, // Allow Add to update successCount in the caller's storage.
                        localSuccesses); // Supply localSuccesses as input 2 to Add.
                } // Rejoin the enclosing operation after handling this condition.
            }, // Finish supplying this expression's values before proceeding to its consumer.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        return successCount; // Pass the resulting success count back to the caller.
    } // End CompareGeneration after resolving its result or failure path.

    private static void ArchiveSuccessfulParents( // Perform archive successful parents using the supplied inputs.
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        int activePopulationSize, // Use the caller's active population size to scope this operation.
        DeExternalArchive archive, // Use the donor or solution archive supplied by the caller.
        bool[] successful, // Receive the successful through the bool[] contract.
        IRandomSource archiveRandom) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Limit intermediate state for ArchiveSuccessfulParents to the current operation.
        for (int target = 0; // Process one target candidate per pass of this generation loop.
             target < activePopulationSize; // Keep this pass within the range ending at activePopulationSize.
             target++) // Advance the target candidate index after accounting for the current item.
        { // Process the current item selected by the target index.
            if (!successful[target]) // Handle the case rejected by the predicate.
            { // Exclude the current entry from the rest of this iteration.
                continue; // Leave this entry out of the remaining work for the current pass.
            } // Process only entries that survive this filter.

            archive.Add( // Retain the supplied entry in the destination collection.
                buffers.GetVectorReadOnly( // Use the value computed by GetVectorReadOnly as an input to Add.
                    target), // Pass the target candidate index to GetVectorReadOnly.
                archiveRandom); // Supply archiveRandom as input 2 to Add.
        } // Finish the current indexed update before advancing target.
    } // Return control to the caller after ArchiveSuccessfulParents completes.

    private static void CommitSelectedTrials( // Perform commit selected trials using the supplied inputs.
        DePopulationBuffers buffers, // Access the parent and trial storage through the population buffer abstraction.
        int activePopulationSize, // Use the caller's active population size to scope this operation.
        bool[] selected, // Receive the selected through the bool[] contract.
        DeExecutionOptions execution, // Receive the execution through the DeExecutionOptions contract.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Limit intermediate state for CommitSelectedTrials to the current operation.
        DeRangeExecutor.ForTargets( // Dispatch the work over target indices using the selected execution policy.
            activePopulationSize, // Use the current active population size for ForTargets.
            buffers.Dimension, // Pass the number of decision coordinates to ForTargets.
            execution, // Supply execution as input 3 to ForTargets.
            (start, end) => // Supply a callback that the enclosing operation invokes with its current input.
            { // Keep the callback's work scoped to the current invocation.
                for (int target = start; // Process one target candidate per pass of this generation loop.
                     target < end; // Keep this pass within the range ending at end.
                     target++) // Advance the target candidate index after accounting for the current item.
                { // Process the current item selected by the target index.
                    if (!selected[target]) // Handle the case rejected by the predicate.
                    { // Exclude the current entry from the rest of this iteration.
                        continue; // Leave this entry out of the remaining work for the current pass.
                    } // Process only entries that survive this filter.

                    buffers // Use the current generation's buffer storage for this operation.
                        .GetTrialVectorReadOnly( // Read or invoke the get trial vector read only member on the value produced above.
                            target) // Pass the target candidate index to GetTrialVectorReadOnly.
                        .CopyTo( // Read or invoke the copy to member on the value produced above.
                            buffers.GetVector( // Write the copied values into this destination while preserving source order.
                                target)); // Pass the target candidate index to GetVector.

                    buffers.SetFitness( // Write the objective into the fitness slot paired with this candidate.
                        target, // Supply the target candidate index to the evaluation operation.
                        buffers.GetTrialFitness( // Use the value computed by GetTrialFitness as an input to SetFitness.
                            target)); // Supply the target candidate index to the evaluation operation.
                } // Finish the current indexed update before advancing target.
            }, // Finish supplying this expression's values before proceeding to its consumer.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // Return control to the caller after CommitSelectedTrials completes.

    private static void RankPopulation( // Perform rank population using the supplied inputs.
        DePopulationBuffers population, // Use the parent population supplied by the caller.
        int[] ranking, // Receive the ranking through the int[] contract.
        double[] keys, // Receive the keys through the double[] contract.
        int count, // Receive the count through the int contract.
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        DeFitnessIndexComparer rankingComparer) // Receive the ranking comparer through the DeFitnessIndexComparer contract.
    { // Limit intermediate state for RankPopulation to the current operation.
        PrepareRanking(ranking, count); // Perform the prepare ranking operation before continuing with this path.
        if (sense is not (OptimizationSense.Minimize or OptimizationSense.Maximize)) // Use the completed condition to select whether this branch may proceed.
        { // Keep the work that depends on this condition within the guarded path.
            Array.Sort(ranking, 0, count, rankingComparer); // Order the supplied entries before the next selection or lookup.
            return; // Exit this path before performing the remaining work of the operation.
        } // Rejoin the enclosing operation after handling this condition.

        ReadOnlySpan<double> fitness = population.FitnessReadOnly; // Keep the fitness local to the operation that uses it below.
        bool maximize = sense == OptimizationSense.Maximize; // Keep the maximize local to the operation that uses it below.
        for (int i = 0; i < count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            double value = fitness[i]; // Keep the value local to the operation that uses it below.
            keys[i] = double.IsNaN(value) ? double.PositiveInfinity : maximize ? -value : value; // Store this step's value in the selected entry of keys.
        } // Finish the current indexed update before advancing i.

        Array.Sort(keys, ranking, 0, count); // Order the supplied entries before the next selection or lookup.

        // The primitive sort gives the fitness order. Resolve equal keys with
        // the canonical comparer, including the NaN and infinity group.
        for (int start = 0; start < count;) // Process the indexed range using start to select the current entry.
        { // Process the current item selected by the start index.
            int end = start + 1; // Keep the end local to the operation that uses it below.
            while (end < count && keys[end] == keys[start]) // Recheck the continuation condition before performing another pass.
                end++; // Advance the end after processing the current value.

            if (end - start > 1) // Enter this case when the value reaches the upper side of the comparison boundary.
                Array.Sort(ranking, start, end - start, rankingComparer); // Order the supplied entries before the next selection or lookup.

            start = end; // Set the start for later work on this path.
        } // Finish the current indexed update before advancing start.
    } // Return control to the caller after RankPopulation completes.


    private static int ReducePopulation( // Expose the result of reduce population through the int contract.
        DePopulationBuffers population, // Use the parent population supplied by the caller.
        DeParameterBuffers parameterBuffers, // Receive the parameter buffers through the DeParameterBuffers contract.
        int[] ranking, // Receive the ranking through the int[] contract.
        int[] survivorIndices, // Receive the survivor indices through the int[] contract.
        double[] rankingKeys, // Receive the ranking keys through the double[] contract.
        OptimizationSense rankingSense, // Interpret objective comparisons using the caller's direction.
        DeFitnessIndexComparer rankingComparer, // Receive the ranking comparer through the DeFitnessIndexComparer contract.
        int activePopulationSize, // Use the caller's active population size to scope this operation.
        int targetPopulationSize) // Use the caller's target population size to scope this operation.
    { // Prepare the local state needed to produce the result of ReducePopulation.
        if (targetPopulationSize >= // Enter this case when the value reaches the upper side of the comparison boundary.
            activePopulationSize) // Use the active population size on the right side of the range comparison.
        { // Resolve this case immediately instead of running the rest of the operation.
            return activePopulationSize; // Pass the resulting active population size back to the caller.
        } // Continue into the remaining work only when this early-return condition does not hold.

        RankPopulation(population, ranking, rankingKeys, activePopulationSize, rankingSense, rankingComparer); // Perform the rank population operation before continuing with this path.

        // Survivors retain their original relative order during compaction.
        // A missing index is marked until the new position is known.
        Array.Fill(survivorIndices, -1, 0, activePopulationSize); // Initialize the selected region with a uniform value.
        for (int rank = 0; rank < targetPopulationSize; rank++) // Process the indexed range using rank to select the current entry.
            survivorIndices[ranking[rank]] = 0; // Store this step's value in the selected entry of survivorIndices.

        int write = 0; // Keep the write local to the operation that uses it below.
        for (int read = 0; read < activePopulationSize; read++) // Process the indexed range using read to select the current entry.
        { // Process the current item selected by the read index.
            if (survivorIndices[read] < 0) // Enter this case when the value reaches the lower side of the comparison boundary.
                continue; // Leave this entry out of the remaining work for the current pass.

            survivorIndices[read] = write; // Store this step's value in the selected entry of survivorIndices.

            if (write != read) // Handle the case where the compared values differ.
            { // Keep the work that depends on this condition within the guarded path.
                population // Use the active population as the source for this operation.
                    .GetVectorReadOnly(read) // Read or invoke the get vector read only member on the value produced above.
                    .CopyTo( // Read or invoke the copy to member on the value produced above.
                        population.GetVector(write)); // Write the copied values into this destination while preserving source order.

                population.SetFitness( // Perform the set fitness operation before continuing with this path.
                    write, // Supply write as input 1 to SetFitness.
                    population.GetFitness(read)); // Use the value computed by GetFitness as an input to SetFitness.

                DeControlParameters parentParameters = // Keep the parent parameters local to the operation that uses it below.
                    parameterBuffers.GetParent(read); // Use the result of GetParent as the parent parameters for subsequent work.

                DeControlParameters trialParameters = // Keep the trial parameters local to the operation that uses it below.
                    parameterBuffers.GetTrial(read); // Use the result of GetTrial as the trial parameters for subsequent work.

                parameterBuffers.SetParent( // Perform the set parent operation before continuing with this path.
                    write, // Supply write as input 1 to SetParent.
                    in parentParameters); // Pass parentParameters by read-only reference to SetParent.

                parameterBuffers.SetTrial( // Perform the set trial operation before continuing with this path.
                    write, // Supply write as input 1 to SetTrial.
                    in trialParameters); // Pass trialParameters by read-only reference to SetTrial.
            } // Rejoin the enclosing operation after handling this condition.

            write++; // Advance the write after processing the current value.
        } // Finish the current indexed update before advancing read.

        if (write != targetPopulationSize) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "L-SHADE population compaction did not produce the requested size."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        for (int rank = 0; rank < targetPopulationSize; rank++) // Process the indexed range using rank to select the current entry.
            ranking[rank] = survivorIndices[ranking[rank]]; // Store this step's value in the selected entry of ranking.

        return targetPopulationSize; // Pass the resulting target population size back to the caller.
    } // End ReducePopulation after resolving its result or failure path.
} // End the scope of the members that make up LShadeOptimizer.
