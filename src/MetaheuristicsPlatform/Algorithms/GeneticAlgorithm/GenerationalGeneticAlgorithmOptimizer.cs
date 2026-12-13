using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.GeneticAlgorithm;

/// <summary>
/// Generic fixed-size generational Genetic Algorithm.
/// Representation-specific initialization, crossover and mutation are injected;
/// tournament selection is provided as the canonical foundation selector.
/// </summary>
public sealed class GenerationalGeneticAlgorithmOptimizer<TSolution> :
    IMetaheuristic<TSolution,GeneticAlgorithmParameters>
{ // Keep the implementation and owned state for GenerationalGeneticAlgorithmOptimizer within this type.
    private readonly IGeneticPopulationInitializer<TSolution> _initializer;
    private readonly IGeneticParentSelectionMethod<TSolution> _parentSelection;
    private readonly IGeneticCrossoverMethod<TSolution> _crossover;
    private readonly IGeneticMutationMethod<TSolution> _mutation;
    private readonly MetaheuristicDescriptor _descriptor;
    private readonly IGeneticAlgorithmExecutionExtension<TSolution>? _executionExtension;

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
        : this(
            initializer,
            new TournamentGeneticParentSelectionMethod<TSolution>(
                tournamentSize),
            crossover,
            mutation)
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
        : this(
            initializer,
            parentSelection,
            crossover,
            mutation,
            CreateCanonicalDescriptor(),
            executionExtension: null)
    { // Establish the initial state of GenerationalGeneticAlgorithmOptimizer.
    } // Complete GenerationalGeneticAlgorithmOptimizer construction after its initialization steps.

    internal GenerationalGeneticAlgorithmOptimizer(
        IGeneticPopulationInitializer<TSolution> initializer,
        IGeneticParentSelectionMethod<TSolution> parentSelection,
        IGeneticCrossoverMethod<TSolution> crossover,
        IGeneticMutationMethod<TSolution> mutation,
        MetaheuristicDescriptor descriptor,
        IGeneticAlgorithmExecutionExtension<TSolution>? executionExtension)
    { // Establish the initial state of GenerationalGeneticAlgorithmOptimizer.
        _initializer =
            initializer ??
            throw new ArgumentNullException(nameof(initializer));

        _parentSelection =
            parentSelection ??
            throw new ArgumentNullException(nameof(parentSelection));

        _crossover =
            crossover ??
            throw new ArgumentNullException(nameof(crossover));

        _mutation =
            mutation ??
            throw new ArgumentNullException(nameof(mutation));

        _descriptor =
            descriptor ??
            throw new ArgumentNullException(nameof(descriptor));

        _executionExtension =
            executionExtension;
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
            new OptimizationContext<TSolution>(
                Descriptor,
                problem,
                solutionCloner,
                stoppingCriterion,
                options,
                callback,
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        long offspringEvaluated = 0;
        long parentSelections = 0;
        long crossoverEvents = 0;
        long mutationEvents = 0;

        var state =
            new GeneticAlgorithmState(
                0,
                0,
                offspringEvaluated,
                parentSelections,
                crossoverEvents,
                mutationEvents,
                parameters.EliteCount);

        context.Start(
            CreateAlgorithmState(state));

        var population =
            new List<GeneticPopulationMember<TSolution>>(
                parameters.PopulationSize);

        for (int index = 0;
             index < parameters.PopulationSize;
             index++)
        { // Process the current item selected by the index index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            TSolution generated =
                _initializer.Create(
                    problem,
                    context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

            TSolution owned =
                solutionCloner.Clone(generated);

            double objective = // Keep the candidate's scalar objective for the comparison or update below.
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    owned,
                    CreateAlgorithmState(state));

            population.Add(
                new GeneticPopulationMember<TSolution>(
                    owned,
                    objective));

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new GeneticAlgorithmState(
                    0,
                    population.Count,
                    offspringEvaluated,
                    parentSelections,
                    crossoverEvents,
                    mutationEvents,
                    parameters.EliteCount);

            object algorithmState =
                CreateAlgorithmState(state);

            StoppingDecision initializationStop =
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    algorithmState);

            if (initializationStop.ShouldStop)
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    initializationStop,
                    algorithmState);
        } // Finish the current indexed update before advancing index.

        object completedInitializationState =
            CreateAlgorithmState(state);

        StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
            context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                completedInitializationState);

        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            return context.Complete( // Finalize the run using the stop decision and state supplied below.
                stop, // Attach the current termination decision when finalizing the run.
                completedInitializationState);

        for (int generation = 1;
             generation <= parameters.MaximumGenerations;
             generation++)
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            long improvementsBeforeGeneration =
                context.State.ImprovementCount;

            var nextPopulation =
                new List<GeneticPopulationMember<TSolution>>(
                    parameters.PopulationSize);

            CopyElites(
                population,
                nextPopulation,
                parameters.EliteCount,
                problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                solutionCloner);

            while (nextPopulation.Count < parameters.PopulationSize)
            { // Perform one pass while the loop condition still permits progress.
                cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

                int firstParentIndex =
                    SelectParentIndex(
                        population,
                        problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                        context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

                int secondParentIndex =
                    SelectParentIndex(
                        population,
                        problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                        context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

                parentSelections += 2;

                TSolution firstParent =
                    solutionCloner.Clone(
                        population[firstParentIndex].Solution);

                TSolution secondParent =
                    solutionCloner.Clone(
                        population[secondParentIndex].Solution);

                GeneticOffspringPair<TSolution> rawOffspring;

                if (ShouldApply(
                        parameters.CrossoverProbability,
                        context.Random)) // Use the run-owned random stream instead of drawing from unrelated state.
                {
                    rawOffspring =
                        _crossover.Crossover(
                            firstParent,
                            secondParent,
                            problem,
                            context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

                    crossoverEvents++;
                }
                else
                { // Handle the complementary case after the preceding condition failed.
                    rawOffspring =
                        new GeneticOffspringPair<TSolution>(
                            firstParent,
                            secondParent);
                }

                GeneticPopulationMember<TSolution> firstChild =
                    EvaluateOffspring(
                        rawOffspring.First,
                        problem,
                        parameters,
                        solutionCloner,
                        context,
                        generation,
                        nextPopulation.Count,
                        offspringEvaluated,
                        parentSelections,
                        crossoverEvents,
                        ref mutationEvents,
                        out state,
                        out stop);

                offspringEvaluated++;
                nextPopulation.Add(firstChild);

                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                { // Take the requested termination path before starting another search step.
                    object stoppedState =
                        CreateAlgorithmState(state);

                    return context.Complete( // Finalize the run using the stop decision and state supplied below.
                        stop, // Attach the current termination decision when finalizing the run.
                        stoppedState);
                } // Keep the early return scoped to a positive stop decision.

                if (nextPopulation.Count >= parameters.PopulationSize)
                    break;

                GeneticPopulationMember<TSolution> secondChild =
                    EvaluateOffspring(
                        rawOffspring.Second,
                        problem,
                        parameters,
                        solutionCloner,
                        context,
                        generation,
                        nextPopulation.Count,
                        offspringEvaluated,
                        parentSelections,
                        crossoverEvents,
                        ref mutationEvents,
                        out state,
                        out stop);

                offspringEvaluated++;
                nextPopulation.Add(secondChild);

                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                { // Take the requested termination path before starting another search step.
                    object stoppedState =
                        CreateAlgorithmState(state);

                    return context.Complete( // Finalize the run using the stop decision and state supplied below.
                        stop, // Attach the current termination decision when finalizing the run.
                        stoppedState);
                } // Keep the early return scoped to a positive stop decision.
            } // Return to the condition before attempting another pass.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new GeneticAlgorithmState(
                    generation,
                    nextPopulation.Count,
                    offspringEvaluated,
                    parentSelections,
                    crossoverEvents,
                    mutationEvents,
                    parameters.EliteCount);

            if (_executionExtension is not null)
            {
                stop =
                    _executionExtension.ProcessCompletedGeneration(
                        nextPopulation,
                        state,
                        context,
                        solutionCloner,
                        cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                { // Take the requested termination path before starting another search step.
                    object stoppedState =
                        CreateAlgorithmState(state);

                    return context.Complete( // Finalize the run using the stop decision and state supplied below.
                        stop, // Attach the current termination decision when finalizing the run.
                        stoppedState);
                } // Keep the early return scoped to a positive stop decision.
            }

            population =
                nextPopulation;

            bool improvedGlobalBest =
                context.State.ImprovementCount >
                improvementsBeforeGeneration;

            _executionExtension?.CompleteGeneration(
                improvedGlobalBest);

            object generationState =
                CreateAlgorithmState(state);

            double generationBest =
                BestObjective(
                    population,
                    problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                generationBest,
                generationState);

            stop =
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    generationState);

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    stop, // Attach the current termination decision when finalizing the run.
                    generationState);

            if (generation == parameters.MaximumGenerations)
            {
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    StoppingDecision.Stop(
                        "MaximumGenerations",
                        $"The configured maximum of {parameters.MaximumGenerations} generations was reached."),
                    generationState);
            }
        } // Finish the current indexed update before advancing generation.

        throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
            "The generational evolutionary loop terminated unexpectedly.");
    } // End the run after its result or stopping path has been resolved.

    private object CreateAlgorithmState(
        in GeneticAlgorithmState state) =>
        _executionExtension is null
            ? state
            : _executionExtension.CreateAlgorithmState(state);

    private int SelectParentIndex(
        IReadOnlyList<GeneticPopulationMember<TSolution>> population,
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    {
        int selected =
            _parentSelection.SelectParent(
                population,
                sense,
                random); // Continue sampling from the stream supplied by the caller.

        if ((uint)selected >= (uint)population.Count)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "The parent-selection method returned an index outside the current population.");
        } // Continue into the operation only when the guard permits it.

        return selected;
    }

    private GeneticPopulationMember<TSolution> EvaluateOffspring(
        TSolution rawOffspring,
        IOptimizationProblem<TSolution> problem,
        GeneticAlgorithmParameters parameters,
        ISolutionCloner<TSolution> solutionCloner,
        OptimizationContext<TSolution> context,
        int generation,
        int nextPopulationCount,
        long offspringEvaluated,
        long parentSelections,
        long crossoverEvents,
        ref long mutationEvents,
        out GeneticAlgorithmState state,
        out StoppingDecision stop)
    { // Keep the evaluation state and temporary results scoped to this call.
        TSolution candidate =
            solutionCloner.Clone(rawOffspring);

        if (ShouldApply(
                parameters.MutationProbability,
                context.Random)) // Use the run-owned random stream instead of drawing from unrelated state.
        {
            candidate =
                _mutation.Mutate(
                    candidate,
                    problem,
                    context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

            mutationEvents++;
        }

        TSolution owned =
            solutionCloner.Clone(candidate);

        var evaluationState =
            new GeneticAlgorithmState(
                generation,
                nextPopulationCount,
                offspringEvaluated,
                parentSelections,
                crossoverEvents,
                mutationEvents,
                parameters.EliteCount);

        double objective = // Keep the candidate's scalar objective for the comparison or update below.
            context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                owned,
                CreateAlgorithmState(
                    evaluationState));

        state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
            new GeneticAlgorithmState(
                generation,
                nextPopulationCount + 1,
                offspringEvaluated + 1,
                parentSelections,
                crossoverEvents,
                mutationEvents,
                parameters.EliteCount);

        stop =
            context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                CreateAlgorithmState(
                    state));

        return new GeneticPopulationMember<TSolution>(
            owned,
            objective);
    } // Finish this evaluation path before returning control to the caller.

    private static bool ShouldApply(
        double probability,
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    {
        if (probability <= 0.0)
            return false;

        if (probability >= 1.0)
            return true;

        return random.NextDouble() < probability;
    }

    private static void CopyElites(
        IReadOnlyList<GeneticPopulationMember<TSolution>> population,
        ICollection<GeneticPopulationMember<TSolution>> destination,
        int eliteCount,
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        ISolutionCloner<TSolution> solutionCloner)
    {
        if (eliteCount == 0)
            return;

        int[] indices =
            Enumerable
                .Range(0, population.Count)
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        Array.Sort(
            indices,
            (left, right) =>
                CompareObjectives(
                    population[left].Objective,
                    population[right].Objective,
                    sense));

        for (int eliteIndex = 0;
             eliteIndex < eliteCount;
             eliteIndex++)
        { // Process the current item selected by the eliteIndex index.
            GeneticPopulationMember<TSolution> member =
                population[indices[eliteIndex]];

            destination.Add(
                new GeneticPopulationMember<TSolution>(
                    solutionCloner.Clone(member.Solution),
                    member.Objective));
        } // Finish the current indexed update before advancing eliteIndex.
    }

    private static double BestObjective(
        IReadOnlyList<GeneticPopulationMember<TSolution>> population,
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    {
        double best =
            population[0].Objective;

        for (int index = 1;
             index < population.Count;
             index++)
        { // Process the current item selected by the index index.
            if (sense.IsBetter(
                    population[index].Objective,
                    best))
            {
                best =
                    population[index].Objective;
            }
        } // Finish the current indexed update before advancing index.

        return best;
    }

    private static int CompareObjectives(
        double left,
        double right,
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    {
        if (sense.IsBetter(left, right))
            return -1;

        if (sense.IsBetter(right, left))
            return 1;

        return 0;
    }

    private static MetaheuristicDescriptor CreateCanonicalDescriptor() =>
        new()
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.GeneticAlgorithm,
            Name = "Generational Genetic Algorithm",
            Acronym = "GA",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary,
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.EvolutionaryOperators,
            SearchSpaces = // Declare the search-space representations supported by this catalog descriptor.
                SearchSpaceKind.Continuous | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Binary | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Integer | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Permutation | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Combinatorial | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Mixed,
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
            [
                GeneticAlgorithmReferences.EibenSmith2003,
                GeneticAlgorithmReferences.Whitley1994,
                GeneticAlgorithmReferences.BlickleThiele1996
            ]
        };
} // End the scope of the members that make up GenerationalGeneticAlgorithmOptimizer.
