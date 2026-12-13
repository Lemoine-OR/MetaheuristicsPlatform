using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.GeneticAlgorithm; // Keep the following types in the MetaheuristicsPlatform.Algorithms.GeneticAlgorithm namespace.

/// <summary>
/// Generic fixed-size generational Genetic Algorithm.
/// Representation-specific initialization, crossover and mutation are injected;
/// tournament selection is provided as the canonical foundation selector.
/// </summary>
public sealed class GenerationalGeneticAlgorithmOptimizer<TSolution> : // Keep the state and operations for GenerationalGeneticAlgorithmOptimizer together.
    IMetaheuristic<TSolution,GeneticAlgorithmParameters> // Provide the IMetaheuristic<TSolution,GeneticAlgorithmParameters> contract through this implementation.
{ // Keep the implementation and owned state for GenerationalGeneticAlgorithmOptimizer within this type.
    private readonly IGeneticPopulationInitializer<TSolution> _initializer; // Keep the initializer as state owned by this type.
    private readonly IGeneticParentSelectionMethod<TSolution> _parentSelection; // Keep the parent selection as state owned by this type.
    private readonly IGeneticCrossoverMethod<TSolution> _crossover; // Keep the crossover as state owned by this type.
    private readonly IGeneticMutationMethod<TSolution> _mutation; // Keep the mutation as state owned by this type.
    private readonly MetaheuristicDescriptor _descriptor; // Keep the descriptor as state owned by this type.
    private readonly IGeneticAlgorithmExecutionExtension<TSolution>? _executionExtension; // Keep the execution extension as state owned by this type.

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="initializer">Component or callback that supplies the initial population.</param>
    /// <param name="crossover">Component or callback that combines parent solutions.</param>
    /// <param name="mutation">Component or callback that generates a variation of a solution.</param>
    /// <param name="tournamentSize">Number of candidates compared in a selection tournament.</param>
    public GenerationalGeneticAlgorithmOptimizer( // Creates the optimizer with the components it will use to execute a run.
        IGeneticPopulationInitializer<TSolution> initializer, // Component or callback that supplies the initial population.
        IGeneticCrossoverMethod<TSolution> crossover, // Component or callback that combines parent solutions.
        IGeneticMutationMethod<TSolution> mutation, // Component or callback that generates a variation of a solution.
        int tournamentSize = 2) // Number of candidates compared in a selection tournament.
        : this( // Delegate initialization to the overload that takes the arguments below.
            initializer, // Provide initializer at input 1 to the delegated constructor.
            new TournamentGeneticParentSelectionMethod<TSolution>( // Construct the value consumed as argument 2.
                tournamentSize), // Use the current tournament size for TournamentGeneticParentSelectionMethod<TSolution>.
            crossover, // Provide crossover at input 3 to the delegated constructor.
            mutation) // Provide mutation at input 4 to the delegated constructor.
    { // Establish the initial state of GenerationalGeneticAlgorithmOptimizer.
    } // Complete GenerationalGeneticAlgorithmOptimizer construction after its initialization steps.

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="initializer">Component or callback that supplies the initial population.</param>
    /// <param name="parentSelection">Strategy that selects parents from the current population.</param>
    /// <param name="crossover">Component or callback that combines parent solutions.</param>
    /// <param name="mutation">Component or callback that generates a variation of a solution.</param>
    public GenerationalGeneticAlgorithmOptimizer( // Creates the optimizer with the components it will use to execute a run.
        IGeneticPopulationInitializer<TSolution> initializer, // Component or callback that supplies the initial population.
        IGeneticParentSelectionMethod<TSolution> parentSelection, // Strategy that selects parents from the current population.
        IGeneticCrossoverMethod<TSolution> crossover, // Component or callback that combines parent solutions.
        IGeneticMutationMethod<TSolution> mutation) // Component or callback that generates a variation of a solution.
        : this( // Delegate initialization to the overload that takes the arguments below.
            initializer, // Provide initializer at input 1 to the delegated constructor.
            parentSelection, // Provide parentSelection at input 2 to the delegated constructor.
            crossover, // Provide crossover at input 3 to the delegated constructor.
            mutation, // Provide mutation at input 4 to the delegated constructor.
            CreateCanonicalDescriptor(), // Use the value computed by CreateCanonicalDescriptor as argument 5.
            executionExtension: null) // Supply no value for argument 6 on this path.
    { // Establish the initial state of GenerationalGeneticAlgorithmOptimizer.
    } // Complete GenerationalGeneticAlgorithmOptimizer construction after its initialization steps.

    internal GenerationalGeneticAlgorithmOptimizer( // Initialize a GenerationalGeneticAlgorithmOptimizer with the state supplied by its caller.
        IGeneticPopulationInitializer<TSolution> initializer, // Receive the initializer through the IGeneticPopulationInitializer<TSolution> contract.
        IGeneticParentSelectionMethod<TSolution> parentSelection, // Receive the parent selection through the IGeneticParentSelectionMethod<TSolution> contract.
        IGeneticCrossoverMethod<TSolution> crossover, // Receive the crossover through the IGeneticCrossoverMethod<TSolution> contract.
        IGeneticMutationMethod<TSolution> mutation, // Receive the mutation through the IGeneticMutationMethod<TSolution> contract.
        MetaheuristicDescriptor descriptor, // Use the implementation descriptor supplied by the caller.
        IGeneticAlgorithmExecutionExtension<TSolution>? executionExtension) // Receive the execution extension through the IGeneticAlgorithmExecutionExtension<TSolution>? contract.
    { // Establish the initial state of GenerationalGeneticAlgorithmOptimizer.
        _initializer = // Set the initializer for later work on this path.
            initializer ?? // Compute the next initializer from the following expression.
            throw new ArgumentNullException(nameof(initializer)); // Supply the fallback when the preferred value is unavailable.

        _parentSelection = // Set the parent selection for later work on this path.
            parentSelection ?? // Compute the next parent selection from the following expression.
            throw new ArgumentNullException(nameof(parentSelection)); // Supply the fallback when the preferred value is unavailable.

        _crossover = // Set the crossover for later work on this path.
            crossover ?? // Compute the next crossover from the following expression.
            throw new ArgumentNullException(nameof(crossover)); // Supply the fallback when the preferred value is unavailable.

        _mutation = // Set the mutation for later work on this path.
            mutation ?? // Compute the next mutation from the following expression.
            throw new ArgumentNullException(nameof(mutation)); // Supply the fallback when the preferred value is unavailable.

        _descriptor = // Update the implementation descriptor for the current search step.
            descriptor ?? // Compute the next descriptor from the following expression.
            throw new ArgumentNullException(nameof(descriptor)); // Supply the fallback when the preferred value is unavailable.

        _executionExtension = // Set the execution extension for later work on this path.
            executionExtension; // Use this value for the execution extension update.
    } // Complete GenerationalGeneticAlgorithmOptimizer construction after its initialization steps.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor => _descriptor; // Expose the metadata used to identify the optimizer in catalog and run results.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public GeneticAlgorithmParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

    /// <summary>Runs this optimizer against the supplied problem using the configured search and stopping policies.</summary>
    /// <param name="problem">Problem that supplies the objective and its optimization direction.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="solutionCloner">Cloner used to capture independent solution snapshots.</param>
    /// <param name="stoppingCriterion">Criterion evaluated at the checkpoints defined by the implementation.</param>
    /// <param name="options">Optional run-wide settings such as the random seed.</param>
    /// <param name="callback">Optional observer of the optimization lifecycle.</param>
    /// <param name="cancellationToken">Token the run can observe when cancellation is requested.</param>
    /// <returns>The optimization result, including the best solution tracked by the run.</returns>
    public OptimizationResult<TSolution> Optimize( // Start the platform lifecycle with the problem and policies chosen by the caller.
        IOptimizationProblem<TSolution> problem, // Problem that supplies the objective and its optimization direction.
        GeneticAlgorithmParameters parameters, // Algorithm-specific configuration for this run.
        ISolutionCloner<TSolution> solutionCloner, // Cloner used to capture independent solution snapshots.
        IStoppingCriterion stoppingCriterion, // Receive the policy that decides when to stop at a checkpoint.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        IOptimizationCallback<TSolution>? callback = null, // Optional observer of the optimization lifecycle.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.
        ArgumentNullException.ThrowIfNull(stoppingCriterion); // Require the policy that controls termination at search checkpoints.

        parameters.Validate(); // Reject inconsistent search settings before using them.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<TSolution>( // Construct the value used for the context carrying run state and services before invoking its consumers.
                Descriptor, // Supply Descriptor as input 1 to OptimizationContext<TSolution>.
                problem, // Pass the problem definition to OptimizationContext<TSolution>.
                solutionCloner, // Pass the solution snapshot policy to OptimizationContext<TSolution>.
                stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<TSolution>.
                options, // Pass the configured execution controls to OptimizationContext<TSolution>.
                callback, // Pass the progress observer to OptimizationContext<TSolution>.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        long offspringEvaluated = 0; // Keep the offspring evaluated local to the operation that uses it below.
        long parentSelections = 0; // Keep the parent selections local to the operation that uses it below.
        long crossoverEvents = 0; // Keep the crossover events local to the operation that uses it below.
        long mutationEvents = 0; // Keep the mutation events local to the operation that uses it below.

        var state = // Keep the state local to the operation that uses it below.
            new GeneticAlgorithmState( // Construct the value used for the current algorithm state before invoking its consumers.
                0, // Supply this fixed value at argument 1 of GeneticAlgorithmState.
                0, // Supply this fixed value at argument 2 of GeneticAlgorithmState.
                offspringEvaluated, // Carry the computed offspring evaluated into GeneticAlgorithmState.
                parentSelections, // Carry the computed parent selections into GeneticAlgorithmState.
                crossoverEvents, // Carry the computed crossover events into GeneticAlgorithmState.
                mutationEvents, // Carry the computed mutation events into GeneticAlgorithmState.
                parameters.EliteCount); // Use the configured elite count for this operation.

        context.Start( // Publish the initial state before recording iteration progress.
            CreateAlgorithmState(state)); // Use the value computed by CreateAlgorithmState as an input to Start.

        var population = // Keep the population local to the operation that uses it below.
            new List<GeneticPopulationMember<TSolution>>( // Construct the value used for the parent population before invoking its consumers.
                parameters.PopulationSize); // Pass the configured population size to List<GeneticPopulationMember<TSolution>>.

        for (int index = 0; // Index this pass using the configured population size as its boundary.
             index < parameters.PopulationSize; // Keep this pass within the range ending at parameters.PopulationSize.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            TSolution generated = // Keep the generated local to the operation that uses it below.
                _initializer.Create( // Compute generated from the inputs supplied in the following call.
                    problem, // Provide the objective and representation used to prepare the algorithm state.
                    context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

            TSolution owned = // Keep the owned local to the operation that uses it below.
                solutionCloner.Clone(generated); // Capture a copy for use independently of subsequent updates.

            double objective = // Keep the candidate's scalar objective for the comparison or update below.
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    owned, // Supply owned as input 1 to Evaluate.
                    CreateAlgorithmState(state)); // Compute the objective value using the operation and inputs below.

            population.Add( // Retain the supplied entry in the destination collection.
                new GeneticPopulationMember<TSolution>( // Construct the value consumed as input 1 to Add.
                    owned, // Supply owned as input 1 to GeneticPopulationMember<TSolution>.
                    objective)); // Pass the objective value to GeneticPopulationMember<TSolution>.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new GeneticAlgorithmState( // Use this value for the state update.
                    0, // Supply this fixed value at argument 1 of GeneticAlgorithmState.
                    population.Count, // Read the count value for GeneticAlgorithmState.
                    offspringEvaluated, // Carry the computed offspring evaluated into GeneticAlgorithmState.
                    parentSelections, // Carry the computed parent selections into GeneticAlgorithmState.
                    crossoverEvents, // Carry the computed crossover events into GeneticAlgorithmState.
                    mutationEvents, // Carry the computed mutation events into GeneticAlgorithmState.
                    parameters.EliteCount); // Use the configured elite count for this operation.

            object algorithmState = // Keep the algorithm state local to the operation that uses it below.
                CreateAlgorithmState(state); // Use the result of CreateAlgorithmState as the algorithm state for subsequent work.

            StoppingDecision initializationStop = // Keep the initialization stop local to the operation that uses it below.
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    algorithmState); // Supply algorithmState as input 1 to EvaluateStopping.

            if (initializationStop.ShouldStop) // Honor the stopping decision from initialization before attempting a search update.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    initializationStop, // Supply initializationStop as input 1 to Complete.
                    algorithmState); // Supply algorithmState as input 2 to Complete.
        } // Finish the current indexed update before advancing index.

        object completedInitializationState = // Keep the completed initialization state local to the operation that uses it below.
            CreateAlgorithmState(state); // Use the result of CreateAlgorithmState as the completed initialization state for subsequent work.

        StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
            context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                completedInitializationState); // Supply completedInitializationState as input 1 to EvaluateStopping.

        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            return context.Complete( // Finalize the run using the stop decision and state supplied below.
                stop, // Attach the current termination decision when finalizing the run.
                completedInitializationState); // Supply completedInitializationState as input 2 to Complete.

        for (int generation = 1; // Index this pass using the configured generation limit as its boundary.
             generation <= parameters.MaximumGenerations; // Keep this pass within the range ending at parameters.MaximumGenerations.
             generation++) // Advance the current generation index after accounting for the current item.
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            long improvementsBeforeGeneration = // Keep the improvements before generation local to the operation that uses it below.
                context.State.ImprovementCount; // Read the current improvement count into the local improvements before generation.

            var nextPopulation = // Keep the next population local to the operation that uses it below.
                new List<GeneticPopulationMember<TSolution>>( // Construct the value used for next population before invoking its consumers.
                    parameters.PopulationSize); // Pass the configured population size to List<GeneticPopulationMember<TSolution>>.

            CopyElites( // Perform the copy elites operation before continuing with this path.
                population, // Pass the parent population to CopyElites.
                nextPopulation, // Supply nextPopulation as input 2 to CopyElites.
                parameters.EliteCount, // Use the configured elite count for this operation.
                problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                solutionCloner); // Pass the solution snapshot policy to CopyElites.

            while (nextPopulation.Count < parameters.PopulationSize) // Recheck the continuation condition before performing another pass.
            { // Perform one pass while the loop condition still permits progress.
                cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

                int firstParentIndex = // Record the first parent index for later lookup or update.
                    SelectParentIndex( // Compute first parent index from the inputs supplied in the following call.
                        population, // Use the parent population when determining the next selection.
                        problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                        context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

                int secondParentIndex = // Record the second parent index for later lookup or update.
                    SelectParentIndex( // Compute second parent index from the inputs supplied in the following call.
                        population, // Use the parent population when determining the next selection.
                        problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                        context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

                parentSelections += 2; // Accumulate this contribution in the parent selections.

                TSolution firstParent = // Keep the first parent local to the operation that uses it below.
                    solutionCloner.Clone( // Compute first parent from the inputs supplied in the following call.
                        population[firstParentIndex].Solution); // Read the solution value for Clone.

                TSolution secondParent = // Keep the second parent local to the operation that uses it below.
                    solutionCloner.Clone( // Compute second parent from the inputs supplied in the following call.
                        population[secondParentIndex].Solution); // Read the solution value for Clone.

                GeneticOffspringPair<TSolution> rawOffspring; // Reserve the local raw offspring for the value established below.

                if (ShouldApply( // Use the predicate's outcome to decide whether to enter the guarded work.
                        parameters.CrossoverProbability, // Use the configured crossover probability for this operation.
                        context.Random)) // Use the run-owned random stream instead of drawing from unrelated state.
                { // Keep the work that requires this condition separate from its alternative.
                    rawOffspring = // Replace the raw offspring with the value returned by Crossover.
                        _crossover.Crossover( // Use the result of Crossover to refresh the raw offspring.
                            firstParent, // Supply firstParent as input 1 to Crossover.
                            secondParent, // Supply secondParent as input 2 to Crossover.
                            problem, // Pass the problem definition to Crossover.
                            context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

                    crossoverEvents++; // Advance the crossover events after processing the current value.
                } // Finish the selected case before the common continuation.
                else // Select the alternative path when the preceding guard does not hold.
                { // Handle the complementary case after the preceding condition failed.
                    rawOffspring = // Set the raw offspring for later work on this path.
                        new GeneticOffspringPair<TSolution>( // Use this value for the raw offspring update.
                            firstParent, // Supply firstParent as input 1 to GeneticOffspringPair<TSolution>.
                            secondParent); // Supply secondParent as input 2 to GeneticOffspringPair<TSolution>.
                } // Finish the alternative path before continuing.

                GeneticPopulationMember<TSolution> firstChild = // Keep the first child local to the operation that uses it below.
                    EvaluateOffspring( // Compute first child from the inputs supplied in the following call.
                        rawOffspring.First, // Use rawOffspring's first as an input to EvaluateOffspring.
                        problem, // Supply the problem definition to the evaluation operation.
                        parameters, // Supply the method-specific settings to the evaluation operation.
                        solutionCloner, // Supply the solution snapshot policy to the evaluation operation.
                        context, // Keep objective calls and best-solution updates in the same run context.
                        generation, // Supply the current generation index to the evaluation operation.
                        nextPopulation.Count, // Use nextPopulation's count as an input to EvaluateOffspring.
                        offspringEvaluated, // Supply offspringEvaluated as input 8 to EvaluateOffspring.
                        parentSelections, // Supply parentSelections as input 9 to EvaluateOffspring.
                        crossoverEvents, // Supply crossoverEvents as input 10 to EvaluateOffspring.
                        ref mutationEvents, // Allow EvaluateOffspring to update mutationEvents in the caller's storage.
                        out state, // Supply the current algorithm state to the evaluation operation.
                        out stop); // Supply the checkpoint decision to the evaluation operation.

                offspringEvaluated++; // Advance the offspring evaluated after processing the current value.
                nextPopulation.Add(firstChild); // Retain the supplied entry in the destination collection.

                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                { // Take the requested termination path before starting another search step.
                    object stoppedState = // Keep the stopped state local to the operation that uses it below.
                        CreateAlgorithmState(state); // Use the result of CreateAlgorithmState as the stopped state for subsequent work.

                    return context.Complete( // Finalize the run using the stop decision and state supplied below.
                        stop, // Attach the current termination decision when finalizing the run.
                        stoppedState); // Supply stoppedState as input 2 to Complete.
                } // Keep the early return scoped to a positive stop decision.

                if (nextPopulation.Count >= parameters.PopulationSize) // Enter this case when the value reaches the upper side of the comparison boundary.
                    break; // End the current traversal once this branch establishes its outcome.

                GeneticPopulationMember<TSolution> secondChild = // Keep the second child local to the operation that uses it below.
                    EvaluateOffspring( // Compute second child from the inputs supplied in the following call.
                        rawOffspring.Second, // Use rawOffspring's second as an input to EvaluateOffspring.
                        problem, // Supply the problem definition to the evaluation operation.
                        parameters, // Supply the method-specific settings to the evaluation operation.
                        solutionCloner, // Supply the solution snapshot policy to the evaluation operation.
                        context, // Keep objective calls and best-solution updates in the same run context.
                        generation, // Supply the current generation index to the evaluation operation.
                        nextPopulation.Count, // Use nextPopulation's count as an input to EvaluateOffspring.
                        offspringEvaluated, // Supply offspringEvaluated as input 8 to EvaluateOffspring.
                        parentSelections, // Supply parentSelections as input 9 to EvaluateOffspring.
                        crossoverEvents, // Supply crossoverEvents as input 10 to EvaluateOffspring.
                        ref mutationEvents, // Allow EvaluateOffspring to update mutationEvents in the caller's storage.
                        out state, // Supply the current algorithm state to the evaluation operation.
                        out stop); // Supply the checkpoint decision to the evaluation operation.

                offspringEvaluated++; // Advance the offspring evaluated after processing the current value.
                nextPopulation.Add(secondChild); // Retain the supplied entry in the destination collection.

                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                { // Take the requested termination path before starting another search step.
                    object stoppedState = // Keep the stopped state local to the operation that uses it below.
                        CreateAlgorithmState(state); // Use the result of CreateAlgorithmState as the stopped state for subsequent work.

                    return context.Complete( // Finalize the run using the stop decision and state supplied below.
                        stop, // Attach the current termination decision when finalizing the run.
                        stoppedState); // Supply stoppedState as input 2 to Complete.
                } // Keep the early return scoped to a positive stop decision.
            } // Return to the condition before attempting another pass.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new GeneticAlgorithmState( // Use this value for the state update.
                    generation, // Capture the current generation index in the state snapshot.
                    nextPopulation.Count, // Read the count value for GeneticAlgorithmState.
                    offspringEvaluated, // Carry the computed offspring evaluated into GeneticAlgorithmState.
                    parentSelections, // Carry the computed parent selections into GeneticAlgorithmState.
                    crossoverEvents, // Carry the computed crossover events into GeneticAlgorithmState.
                    mutationEvents, // Carry the computed mutation events into GeneticAlgorithmState.
                    parameters.EliteCount); // Use the configured elite count for this operation.

            if (_executionExtension is not null) // Use the completed condition to select whether this branch may proceed.
            { // Use the optional input only after verifying that it was supplied.
                stop = // Update the checkpoint decision for the current search step.
                    _executionExtension.ProcessCompletedGeneration( // Use the result of ProcessCompletedGeneration to refresh the stop.
                        nextPopulation, // Supply nextPopulation as input 1 to ProcessCompletedGeneration.
                        state, // Carry the current algorithm state across the search step boundary.
                        context, // Carry the context carrying run state and services across the search step boundary.
                        solutionCloner, // Carry the solution snapshot policy across the search step boundary.
                        cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                { // Take the requested termination path before starting another search step.
                    object stoppedState = // Keep the stopped state local to the operation that uses it below.
                        CreateAlgorithmState(state); // Use the result of CreateAlgorithmState as the stopped state for subsequent work.

                    return context.Complete( // Finalize the run using the stop decision and state supplied below.
                        stop, // Attach the current termination decision when finalizing the run.
                        stoppedState); // Supply stoppedState as input 2 to Complete.
                } // Keep the early return scoped to a positive stop decision.
            } // Rejoin the common path after processing the available optional input.

            population = // Update the parent population for the current search step.
                nextPopulation; // Use this value for the population update.

            bool improvedGlobalBest = // Keep the improved global best local to the operation that uses it below.
                context.State.ImprovementCount > // Use this value on the left side of the range comparison.
                improvementsBeforeGeneration; // Use the improvements before generation on the right side of the range comparison.

            _executionExtension?.CompleteGeneration( // Complete the nested call or constructor before passing its value to the enclosing operation.
                improvedGlobalBest); // Report whether this iteration improved the best recorded solution.

            object generationState = // Keep the generation state local to the operation that uses it below.
                CreateAlgorithmState(state); // Use the result of CreateAlgorithmState as the generation state for subsequent work.

            double generationBest = // Keep the generation best local to the operation that uses it below.
                BestObjective( // Compute generation best from the inputs supplied in the following call.
                    population, // Pass the parent population to BestObjective.
                    problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                generationBest, // Supply generationBest as input 1 to CompleteIteration.
                generationState); // Supply generationState as input 2 to CompleteIteration.

            stop = // Update the checkpoint decision for the current search step.
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    generationState); // Supply generationState as input 1 to EvaluateStopping.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    stop, // Attach the current termination decision when finalizing the run.
                    generationState); // Supply generationState as input 2 to Complete.

            if (generation == parameters.MaximumGenerations) // Apply the case that requires these values to match.
            { // Resolve this case immediately instead of running the rest of the operation.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                        "MaximumGenerations", // Supply the literal text used by Stop on this path.
                        $"The configured maximum of {parameters.MaximumGenerations} generations was reached."), // Supply the final input to Complete before using its outcome.
                    generationState); // Supply generationState as input 2 to Complete.
            } // Continue into the remaining work only when this early-return condition does not hold.
        } // Finish the current indexed update before advancing generation.

        throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
            "The generational evolutionary loop terminated unexpectedly."); // Supply this fixed value at argument 1 of InvalidOperationException.
    } // End the run after its result or stopping path has been resolved.

    private object CreateAlgorithmState( // Construct the algorithm state consumed by the caller.
        in GeneticAlgorithmState state) => // Use the current algorithm state supplied by the caller.
        _executionExtension is null // Produce the result of CreateAlgorithmState from this expression.
            ? state // Use this value when the preceding condition holds.
            : _executionExtension.CreateAlgorithmState(state); // Use this alternative when the preceding condition fails.

    private int SelectParentIndex( // Expose the result of select parent index through the int contract.
        IReadOnlyList<GeneticPopulationMember<TSolution>> population, // Use the parent population supplied by the caller.
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        int selected = // Keep the selected local to the operation that uses it below.
            _parentSelection.SelectParent( // Compute selected from the inputs supplied in the following call.
                population, // Use the parent population when determining the next selection.
                sense, // Use the objective direction when determining the next selection.
                random); // Continue sampling from the stream supplied by the caller.

        if ((uint)selected >= (uint)population.Count) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "The parent-selection method returned an index outside the current population."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        return selected; // Pass the resulting selected back to the caller.
    } // Return the selected item or outcome before the caller applies the next update.

    private GeneticPopulationMember<TSolution> EvaluateOffspring( // Expose the result of evaluate offspring through the GeneticPopulationMember<TSolution> contract.
        TSolution rawOffspring, // Receive the raw offspring through the TSolution contract.
        IOptimizationProblem<TSolution> problem, // Use the problem definition supplied by the caller.
        GeneticAlgorithmParameters parameters, // Use the method-specific settings supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        OptimizationContext<TSolution> context, // Use the context carrying run state and services supplied by the caller.
        int generation, // Use the current generation index supplied by the caller.
        int nextPopulationCount, // Use the caller's next population count to scope this operation.
        long offspringEvaluated, // Receive the offspring evaluated through the long contract.
        long parentSelections, // Receive the parent selections through the long contract.
        long crossoverEvents, // Receive the crossover events through the long contract.
        ref long mutationEvents, // Receive the mutation events through the long contract.
        out GeneticAlgorithmState state, // Use the current algorithm state supplied by the caller.
        out StoppingDecision stop) // Use the checkpoint decision supplied by the caller.
    { // Keep the evaluation state and temporary results scoped to this call.
        TSolution candidate = // Compute the candidate solution once for the operations that follow.
            solutionCloner.Clone(rawOffspring); // Compute the candidate solution using the operation and inputs below.

        if (ShouldApply( // Use the predicate's outcome to decide whether to enter the guarded work.
                parameters.MutationProbability, // Use the configured mutation probability for this operation.
                context.Random)) // Use the run-owned random stream instead of drawing from unrelated state.
        { // Keep the work that depends on this condition within the guarded path.
            candidate = // Update the candidate solution for the current search step.
                _mutation.Mutate( // Use the result of Mutate to refresh the candidate.
                    candidate, // Pass the candidate solution to Mutate.
                    problem, // Pass the problem definition to Mutate.
                    context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

            mutationEvents++; // Advance the mutation events after processing the current value.
        } // Rejoin the enclosing operation after handling this condition.

        TSolution owned = // Keep the owned local to the operation that uses it below.
            solutionCloner.Clone(candidate); // Capture a copy for use independently of subsequent updates.

        var evaluationState = // Keep the evaluation state local to the operation that uses it below.
            new GeneticAlgorithmState( // Construct the value used for evaluation state before invoking its consumers.
                generation, // Capture the current generation index in the state snapshot.
                nextPopulationCount, // Use the current next population count for GeneticAlgorithmState.
                offspringEvaluated, // Carry the computed offspring evaluated into GeneticAlgorithmState.
                parentSelections, // Carry the computed parent selections into GeneticAlgorithmState.
                crossoverEvents, // Carry the computed crossover events into GeneticAlgorithmState.
                mutationEvents, // Carry the computed mutation events into GeneticAlgorithmState.
                parameters.EliteCount); // Use the configured elite count for this operation.

        double objective = // Keep the candidate's scalar objective for the comparison or update below.
            context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                owned, // Supply owned as input 1 to Evaluate.
                CreateAlgorithmState( // Compute the objective value using the operation and inputs below.
                    evaluationState)); // Carry the computed evaluation state into CreateAlgorithmState.

        state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
            new GeneticAlgorithmState( // Use this value for the state update.
                generation, // Capture the current generation index in the state snapshot.
                nextPopulationCount + 1, // Pass the sum of these contributions to GeneticAlgorithmState.
                offspringEvaluated + 1, // Pass the sum of these contributions to GeneticAlgorithmState.
                parentSelections, // Carry the computed parent selections into GeneticAlgorithmState.
                crossoverEvents, // Carry the computed crossover events into GeneticAlgorithmState.
                mutationEvents, // Carry the computed mutation events into GeneticAlgorithmState.
                parameters.EliteCount); // Use the configured elite count for this operation.

        stop = // Update the checkpoint decision for the current search step.
            context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                CreateAlgorithmState( // Use the value computed by CreateAlgorithmState as an input to EvaluateStopping.
                    state)); // Capture the current algorithm state in the state snapshot.

        return new GeneticPopulationMember<TSolution>( // Package this path's result using GeneticPopulationMember<TSolution>.
            owned, // Supply owned as input 1 to GeneticPopulationMember<TSolution>.
            objective); // Pass the objective value to GeneticPopulationMember<TSolution>.
    } // Finish this evaluation path before returning control to the caller.

    private static bool ShouldApply( // Expose the result of should apply through the bool contract.
        double probability, // Receive the probability through the double contract.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Prepare the local state needed to produce the result of ShouldApply.
        if (probability <= 0.0) // Enter this case when the value reaches the lower side of the comparison boundary.
            return false; // Report the negative outcome for this path.

        if (probability >= 1.0) // Enter this case when the value reaches the upper side of the comparison boundary.
            return true; // Report the affirmative outcome for this path.

        return random.NextDouble() < probability; // Use the comparison outcome as the method's result.
    } // End ShouldApply after resolving its result or failure path.

    private static void CopyElites( // Perform copy elites using the supplied inputs.
        IReadOnlyList<GeneticPopulationMember<TSolution>> population, // Use the parent population supplied by the caller.
        ICollection<GeneticPopulationMember<TSolution>> destination, // Receive the destination through the ICollection<GeneticPopulationMember<TSolution>> contract.
        int eliteCount, // Use the caller's elite count to scope this operation.
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        ISolutionCloner<TSolution> solutionCloner) // Use the solution snapshot policy supplied by the caller.
    { // Perform this transfer without exposing intermediate buffer state.
        if (eliteCount == 0) // Apply the case that requires these values to match.
            return; // Leave the operation without executing the remaining statements.

        int[] indices = // Compute the selected indices once for the operations that follow.
            Enumerable // Compute the selected indices using the operation and inputs below.
                .Range(0, population.Count) // Read or invoke the range member on the value produced above.
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        Array.Sort( // Order the supplied entries before the next selection or lookup.
            indices, // Pass the selected indices to Sort.
            (left, right) => // Supply a callback that the enclosing operation invokes with its current input.
                CompareObjectives( // Supply the final input to CompareObjectives before using its outcome.
                    population[left].Objective, // Read the objective value for CompareObjectives.
                    population[right].Objective, // Read the objective value for CompareObjectives.
                    sense)); // Use the objective direction as an input to the comparison.

        for (int eliteIndex = 0; // Process the indexed range using eliteIndex to select the current entry.
             eliteIndex < eliteCount; // Keep this pass within the range ending at eliteCount.
             eliteIndex++) // Advance the elite index before processing the next candidate.
        { // Process the current item selected by the eliteIndex index.
            GeneticPopulationMember<TSolution> member = // Keep the member local to the operation that uses it below.
                population[indices[eliteIndex]]; // Provide the initial value for the member.

            destination.Add( // Retain the supplied entry in the destination collection.
                new GeneticPopulationMember<TSolution>( // Construct the value consumed as input 1 to Add.
                    solutionCloner.Clone(member.Solution), // Capture a copy for use independently of subsequent updates.
                    member.Objective)); // Read the objective value for GeneticPopulationMember<TSolution>.
        } // Finish the current indexed update before advancing eliteIndex.
    } // Finish the transfer before its destination is used by subsequent operations.

    private static double BestObjective( // Expose the result of best objective through the double contract.
        IReadOnlyList<GeneticPopulationMember<TSolution>> population, // Use the parent population supplied by the caller.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of BestObjective.
        double best = // Keep the best available while comparing subsequent candidates.
            population[0].Objective; // Read the current objective into the local best.

        for (int index = 1; // Process the indexed range using index to select the current entry.
             index < population.Count; // Keep this pass within the range ending at population.Count.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            if (sense.IsBetter( // Use the optimization direction to decide whether the proposed value improves the reference.
                    population[index].Objective, // Read the objective value for IsBetter.
                    best)) // Pass the best solution retained so far to IsBetter.
            { // Enter the replacement path only for a better objective under the configured sense.
                best = // Update the best solution retained so far for the current search step.
                    population[index].Objective; // Use this value for the best update.
            } // Keep the improvement update within the successful comparison branch.
        } // Finish the current indexed update before advancing index.

        return best; // Return the best solution retained so far to the caller.
    } // End BestObjective after resolving its result or failure path.

    private static int CompareObjectives( // Expose the result of compare objectives through the int contract.
        double left, // Receive the left through the double contract.
        double right, // Receive the right through the double contract.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of CompareObjectives.
        if (sense.IsBetter(left, right)) // Use the predicate's outcome to decide whether to enter the guarded work.
            return -1; // Return the signed result selected by this branch.

        if (sense.IsBetter(right, left)) // Use the predicate's outcome to decide whether to enter the guarded work.
            return 1; // Return the ordering result selected by the comparison above.

        return 0; // Return the ordering result selected by the comparison above.
    } // End CompareObjectives after resolving its result or failure path.

    private static MetaheuristicDescriptor CreateCanonicalDescriptor() => // Construct the canonical descriptor consumed by the caller.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.GeneticAlgorithm, // Set the id for later work on this path.
            Name = "Generational Genetic Algorithm", // Set the constructed object's name before using it.
            Acronym = "GA", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary, // Classify the algorithm by its use of evolutionary search mechanisms.
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.EvolutionaryOperators, // Use this value for the mechanisms update.
            SearchSpaces = // Declare the search-space representations supported by this catalog descriptor.
                SearchSpaceKind.Continuous | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Binary | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Integer | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Permutation | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Combinatorial | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Mixed, // Include mixed variable representations in the supported-space mask.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
            [ // Provide the following sequence in the order expected by its consumer.
                GeneticAlgorithmReferences.EibenSmith2003, // Include this entry in the order expected by the collection's consumer.
                GeneticAlgorithmReferences.Whitley1994, // Include this entry in the order expected by the collection's consumer.
                GeneticAlgorithmReferences.BlickleThiele1996 // Include this entry in the order expected by the collection's consumer.
            ] // Complete the sequence before passing its elements to the next operation.
        }; // Complete the initialized value before exposing it to subsequent work.
} // End the scope of the members that make up GenerationalGeneticAlgorithmOptimizer.
