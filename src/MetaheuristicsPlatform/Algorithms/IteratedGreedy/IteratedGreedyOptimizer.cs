using MetaheuristicsPlatform.Algorithms.Neighborhood;
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.IteratedGreedy;

/// <summary>
/// Generic Iterated Greedy optimizer following the destruction-reconstruction framework of
/// Ruiz and Stützle, with optional reusable local improvement and pluggable acceptance.
/// v0.38.0 adds optional destruction-size control and partial-solution improvement without
/// changing the canonical stable algorithm identity.
/// </summary>
public sealed class IteratedGreedyOptimizer<TSolution,TRemoved> :
    IMetaheuristic<TSolution,IteratedGreedyParameters>
{ // Keep the implementation and owned state for IteratedGreedyOptimizer within this type.
    private readonly INeighborhoodSearchInitialSolutionGenerator<TSolution> _initial;
    private readonly IIteratedGreedyDestruction<TSolution,TRemoved> _destruction;
    private readonly IIteratedGreedyConstruction<TSolution,TRemoved> _construction;
    private readonly IIteratedGreedyAcceptancePolicy _acceptance;
    private readonly IIteratedGreedyDestructionSizePolicy _destructionSizePolicy;
    private readonly IIteratedGreedyPartialSolutionImprovement<TSolution,TRemoved>? _partialSolutionImprovement;
    private readonly ILocalSearchProcedure<TSolution>? _localSearch;

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="initialSolutionGenerator">Generator that supplies the initial solution for a run.</param>
    /// <param name="destruction">Procedure that removes selected components from a solution.</param>
    /// <param name="construction">Construction method used to assemble a solution.</param>
    /// <param name="acceptance">Policy that decides whether to retain a proposed solution.</param>
    /// <param name="localSearch">Local improvement procedure used by the search.</param>
    public IteratedGreedyOptimizer( // Creates the optimizer with the components it will use to execute a run.
        INeighborhoodSearchInitialSolutionGenerator<TSolution> initialSolutionGenerator, // Generator that supplies the initial solution for a run.
        IIteratedGreedyDestruction<TSolution,TRemoved> destruction, // Procedure that removes selected components from a solution.
        IIteratedGreedyConstruction<TSolution,TRemoved> construction, // Construction method used to assemble a solution.
        IIteratedGreedyAcceptancePolicy acceptance, // Policy that decides whether to retain a proposed solution.
        ILocalSearchProcedure<TSolution>? localSearch = null) // Local improvement procedure used by the search.
        : this(
            initialSolutionGenerator,
            destruction,
            construction,
            acceptance,
            FixedIteratedGreedyDestructionSizePolicy.Instance,
            partialSolutionImprovement: null,
            localSearch: localSearch)
    { // Establish the initial state of IteratedGreedyOptimizer.
    } // Complete IteratedGreedyOptimizer construction after its initialization steps.

    /// <summary>
    /// Advanced composition constructor. The original constructor remains source compatible.
    /// </summary>
    public IteratedGreedyOptimizer( // Advanced composition constructor. The original constructor remains source compatible.
        INeighborhoodSearchInitialSolutionGenerator<TSolution> initialSolutionGenerator,
        IIteratedGreedyDestruction<TSolution,TRemoved> destruction,
        IIteratedGreedyConstruction<TSolution,TRemoved> construction,
        IIteratedGreedyAcceptancePolicy acceptance,
        IIteratedGreedyDestructionSizePolicy destructionSizePolicy,
        IIteratedGreedyPartialSolutionImprovement<TSolution,TRemoved>? partialSolutionImprovement = null,
        ILocalSearchProcedure<TSolution>? localSearch = null)
    { // Establish the initial state of IteratedGreedyOptimizer.
        _initial =
            initialSolutionGenerator ??
            throw new ArgumentNullException(nameof(initialSolutionGenerator));

        _destruction =
            destruction ??
            throw new ArgumentNullException(nameof(destruction));

        _construction =
            construction ??
            throw new ArgumentNullException(nameof(construction));

        _acceptance =
            acceptance ??
            throw new ArgumentNullException(nameof(acceptance));

        _destructionSizePolicy =
            destructionSizePolicy ??
            throw new ArgumentNullException(nameof(destructionSizePolicy));

        _partialSolutionImprovement =
            partialSolutionImprovement;

        _localSearch =
            localSearch;
    } // Complete IteratedGreedyOptimizer construction after its initialization steps.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = "iterated-greedy-ruiz-stutzle-2007",
        Name = "Iterated Greedy - Ruiz-Stützle",
        Acronym = "IG",
        SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
        Families = MetaheuristicFamily.TrajectoryBased | MetaheuristicFamily.Constructive,
        Mechanisms = MetaheuristicMechanism.Trajectory | MetaheuristicMechanism.Constructive,
        SearchSpaces = // Declare the search-space representations supported by this catalog descriptor.
            SearchSpaceKind.Binary | SearchSpaceKind.Integer | SearchSpaceKind.Permutation | // Include this representation in the descriptor's supported-space mask.
            SearchSpaceKind.Combinatorial | SearchSpaceKind.Mixed,
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References = // Associate the descriptor with its existing scientific reference records.
        [
            IteratedGreedyReferences.RuizStutzle2007,
            IteratedGreedyReferences.StutzleRuiz2025
        ]
    };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public IteratedGreedyParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        IteratedGreedyParameters parameters, // Algorithm-specific configuration for this run.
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

        var context = new OptimizationContext<TSolution>(
            Descriptor,
            problem,
            solutionCloner,
            stoppingCriterion,
            options,
            callback,
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        long acceptedCandidates = 0;
        long rejectedCandidates = 0;
        long localSearchInvocations = 0;
        long acceptedLocalSearchMoves = 0;
        int consecutiveNonImprovingIterations = 0;

        var initialState = new IteratedGreedyState(
            0,
            double.NaN,
            problem.Sense.WorstValue(),
            double.NaN,
            parameters.DestructionSize,
            0,0,0,0);

        context.Start(initialState);

        TSolution current =
            _initial.Create(
                problem,
                context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

        double currentObjective =
            context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                current,
                initialState);

        if (_localSearch is not null)
        {
            LocalSearchProcedureResult initialImprovement =
                _localSearch.Improve(
                    ref current,
                    currentObjective,
                    context,
                    solutionCloner,
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            localSearchInvocations++;
            acceptedLocalSearchMoves +=
                initialImprovement.AcceptedMoves;

            currentObjective =
                initialImprovement.Fitness;

            if (initialImprovement.StoppingDecision.ShouldStop)
            {
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    initialImprovement.StoppingDecision,
                    CreateState(
                        0,
                        currentObjective,
                        context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                        currentObjective,
                        parameters.DestructionSize,
                        acceptedCandidates,
                        rejectedCandidates,
                        localSearchInvocations,
                        acceptedLocalSearchMoves));
            }
        }

        IteratedGreedyState state =
            CreateState(
                0,
                currentObjective,
                context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                currentObjective,
                parameters.DestructionSize,
                acceptedCandidates,
                rejectedCandidates,
                localSearchInvocations,
                acceptedLocalSearchMoves);

        StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
            context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.

        for (int iteration = 1; iteration <= parameters.MaximumIterations; iteration++)
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            long improvementCountBeforeIteration =
                context.State.ImprovementCount;

            var sizeContext =
                new IteratedGreedyDestructionSizeContext(
                    problem.Sense,
                    iteration,
                    parameters.DestructionSize,
                    consecutiveNonImprovingIterations,
                    currentObjective,
                    context.State.BestFitness);

            int destructionSize =
                _destructionSizePolicy.SelectDestructionSize(
                    in sizeContext);

            if (destructionSize <= 0)
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The Iterated Greedy destruction-size policy returned a non-positive size.");
            } // Continue into the operation only when the guard permits it.

            TSolution candidate =
                solutionCloner.Clone(current);

            TRemoved removed =
                _destruction.Destroy(
                    ref candidate,
                    destructionSize,
                    problem,
                    context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

            _partialSolutionImprovement?.Improve(
                ref candidate,
                in removed,
                problem,
                context.Random,
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            _construction.Reconstruct(
                ref candidate,
                in removed,
                problem,
                context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                CreateState(
                    iteration - 1,
                    currentObjective,
                    context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                    double.NaN,
                    destructionSize,
                    acceptedCandidates,
                    rejectedCandidates,
                    localSearchInvocations,
                    acceptedLocalSearchMoves);

            double candidateObjective =
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    candidate, // Evaluate the proposed candidate through the run's accounting context.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            // Audit fix v0.38.0: stopping criteria now receive the objective of the
            // complete reconstructed candidate that has just been evaluated.
            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                CreateState(
                    iteration - 1,
                    currentObjective,
                    context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                    candidateObjective,
                    destructionSize,
                    acceptedCandidates,
                    rejectedCandidates,
                    localSearchInvocations,
                    acceptedLocalSearchMoves);

            stop =
                context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.

            if (_localSearch is not null)
            {
                LocalSearchProcedureResult localResult =
                    _localSearch.Improve(
                        ref candidate,
                        candidateObjective,
                        context,
                        solutionCloner,
                        cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

                localSearchInvocations++;
                acceptedLocalSearchMoves +=
                    localResult.AcceptedMoves;

                candidateObjective =
                    localResult.Fitness;

                if (localResult.StoppingDecision.ShouldStop)
                {
                    return context.Complete( // Finalize the run using the stop decision and state supplied below.
                        localResult.StoppingDecision,
                        CreateState(
                            iteration - 1,
                            currentObjective,
                            context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                            candidateObjective,
                            destructionSize,
                            acceptedCandidates,
                            rejectedCandidates,
                            localSearchInvocations,
                            acceptedLocalSearchMoves));
                }
            }

            var acceptanceContext =
                new IteratedGreedyAcceptanceContext(
                    problem.Sense,
                    iteration,
                    currentObjective,
                    candidateObjective,
                    context.State.BestFitness);

            if (_acceptance.ShouldAccept(
                    in acceptanceContext,
                    context.Random)) // Use the run-owned random stream instead of drawing from unrelated state.
            {
                current =
                    candidate;

                currentObjective =
                    candidateObjective;

                acceptedCandidates++;
            }
            else
            { // Handle the complementary case after the preceding condition failed.
                rejectedCandidates++;
            }

            if (context.State.ImprovementCount >
                improvementCountBeforeIteration)
            {
                consecutiveNonImprovingIterations = 0;
            }
            else
            { // Handle the complementary case after the preceding condition failed.
                consecutiveNonImprovingIterations =
                    checked(
                        consecutiveNonImprovingIterations +
                        1);
            }

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                CreateState(
                    iteration,
                    currentObjective,
                    context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                    candidateObjective,
                    destructionSize,
                    acceptedCandidates,
                    rejectedCandidates,
                    localSearchInvocations,
                    acceptedLocalSearchMoves);

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                currentObjective,
                state); // Publish the algorithm-specific state after completing this iteration.

            stop =
                context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
        } // Finish the current indexed update before advancing iteration.

        state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
            CreateState(
                parameters.MaximumIterations,
                currentObjective,
                context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                currentObjective,
                parameters.DestructionSize,
                acceptedCandidates,
                rejectedCandidates,
                localSearchInvocations,
                acceptedLocalSearchMoves);

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                "MaximumIteratedGreedyIterations",
                "The configured Iterated Greedy cycle limit was reached."),
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static IteratedGreedyState CreateState(
        int iterationsCompleted,
        double currentObjective,
        double bestObjective,
        double lastCandidateObjective,
        int destructionSize,
        long acceptedCandidates,
        long rejectedCandidates,
        long localSearchInvocations,
        long acceptedLocalSearchMoves) =>
        new(
            iterationsCompleted,
            currentObjective,
            bestObjective,
            lastCandidateObjective,
            destructionSize,
            acceptedCandidates,
            rejectedCandidates,
            localSearchInvocations,
            acceptedLocalSearchMoves);
} // End the scope of the members that make up IteratedGreedyOptimizer.
