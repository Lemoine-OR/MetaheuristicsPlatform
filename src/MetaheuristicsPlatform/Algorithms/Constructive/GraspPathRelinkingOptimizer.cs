using MetaheuristicsPlatform.Algorithms.Neighborhood;
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.Constructive;

/// <summary>
/// GRASP with quality/diversity elite memory, configurable pairwise path relinking,
/// and optional generational evolutionary path-relinking post-optimization.
/// </summary>
public sealed class GraspPathRelinkingOptimizer<TSolution> :
    IMetaheuristic<TSolution, GraspPathRelinkingParameters>
{ // Keep the implementation and owned state for GraspPathRelinkingOptimizer within this type.
    private readonly IGraspConstructionProcedure<TSolution> _construction;
    private readonly ILocalSearchProcedure<TSolution> _localSearch;
    private readonly IPathRelinkingProcedure<TSolution> _pathRelinking;
    private readonly IPathRelinkingDistance<TSolution> _distance;

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="construction">Construction method used to assemble a solution.</param>
    /// <param name="localSearch">Local improvement procedure used by the search.</param>
    /// <param name="pathRelinking">Procedure that explores paths between selected solutions.</param>
    /// <param name="distance">Distance function or component used to compare solutions.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public GraspPathRelinkingOptimizer( // Creates the optimizer with the components it will use to execute a run.
        IGraspConstructionProcedure<TSolution> construction, // Construction method used to assemble a solution.
        ILocalSearchProcedure<TSolution> localSearch, // Local improvement procedure used by the search.
        IPathRelinkingProcedure<TSolution> pathRelinking, // Procedure that explores paths between selected solutions.
        IPathRelinkingDistance<TSolution> distance) // Distance function or component used to compare solutions.
    { // Establish the initial state of GraspPathRelinkingOptimizer.
        _construction =
            construction ?? throw new ArgumentNullException(nameof(construction));
        _localSearch =
            localSearch ?? throw new ArgumentNullException(nameof(localSearch));
        _pathRelinking =
            pathRelinking ?? throw new ArgumentNullException(nameof(pathRelinking));
        _distance =
            distance ?? throw new ArgumentNullException(nameof(distance));
    } // Complete GraspPathRelinkingOptimizer construction after its initialization steps.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = "grasp-path-relinking",
        Name = "GRASP with Path Relinking",
        Acronym = "GRASP-PR",
        SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
        Families = // Group the implementation under the scientific families listed below.
            MetaheuristicFamily.Constructive |
            MetaheuristicFamily.LocalSearch |
            MetaheuristicFamily.Hybrid,
        Mechanisms = // Record the operational mechanisms exposed in the descriptor.
            MetaheuristicMechanism.Constructive |
            MetaheuristicMechanism.Neighborhood |
            MetaheuristicMechanism.MemoryBased |
            MetaheuristicMechanism.Hybrid,
        SearchSpaces = // Declare the search-space representations supported by this catalog descriptor.
            SearchSpaceKind.Binary | // Include this representation in the descriptor's supported-space mask.
            SearchSpaceKind.Integer | // Include this representation in the descriptor's supported-space mask.
            SearchSpaceKind.Permutation | // Include this representation in the descriptor's supported-space mask.
            SearchSpaceKind.Combinatorial | // Include this representation in the descriptor's supported-space mask.
            SearchSpaceKind.Mixed,
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References = // Associate the descriptor with its existing scientific reference records.
        [
            GraspReferences.FeoResende1995,
            GraspReferences.ResendeRibeiro2003,
            GraspReferences.ResendeWerneck2004,
            GraspReferences.AiexResendePardalosToraldo2005,
            GraspReferences.ResendeMartiGallegoDuarte2010,
            GraspReferences.RibeiroResende2012
        ]
    };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public GraspPathRelinkingParameters CreateDefaultParameters() => // Expose the default configuration separately from the active run.
        new();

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
        GraspPathRelinkingParameters parameters, // Algorithm-specific configuration for this run.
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

        PathRelinkingExecutionOptions pathRelinkingOptions =
            parameters.CreatePathRelinkingExecutionOptions();

        PathRelinkingExecutionOptions evolutionaryOptions =
            parameters.CreateEvolutionaryPathRelinkingExecutionOptions();

        if ((!pathRelinkingOptions.IsCanonicalGreedyForward ||
             (parameters.EvolutionaryPathRelinkingEnabled &&
              !evolutionaryOptions.IsCanonicalGreedyForward)) &&
            _pathRelinking is not IAdvancedPathRelinkingProcedure<TSolution>)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Advanced path-relinking parameters require an " +
                "IAdvancedPathRelinkingProcedure<TSolution> implementation.");
        } // Continue into the operation only when the guard permits it.

        var context = new OptimizationContext<TSolution>(
            Descriptor,
            problem,
            solutionCloner,
            stoppingCriterion,
            options,
            callback,
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        var elitePool = new EliteSolutionPool<TSolution>(
            parameters.ElitePoolSize,
            parameters.MinimumEliteDistance,
            _distance,
            problem,
            solutionCloner);

        var state = CreateState(
            outerIterationsCompleted: 0,
            constructionSteps: 0,
            greedyScoreEvaluations: 0,
            acceptedLocalMoves: 0,
            pathRelinkingInvocations: 0,
            pathSteps: 0,
            pathCandidateEvaluations: 0,
            elitePoolCount: 0,
            elitePoolUpdates: 0);

        context.Start(state); // Publish the initial state before advancing the search.

        long totalConstructionSteps = 0;
        long totalGreedyScoreEvaluations = 0;
        long totalAcceptedLocalMoves = 0;
        long pathRelinkingInvocations = 0;
        long totalPathSteps = 0;
        long totalPathCandidateEvaluations = 0;
        long elitePoolUpdates = 0;

        int evolutionaryGenerationsCompleted = 0;
        long evolutionaryPairRelinkings = 0;
        long evolutionaryPathSteps = 0;
        long evolutionaryCandidateEvaluations = 0;
        long evolutionaryAcceptedLocalMoves = 0;
        long evolutionaryElitePoolUpdates = 0;

        for (int outerIteration = 1;
             outerIteration <= parameters.MaximumIterations;
             outerIteration++)
        { // Process the current item selected by the outerIteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            GraspConstructionResult<TSolution> constructionResult =
                _construction.Construct(
                    problem,
                    context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                    parameters.Alpha,
                    parameters.MaximumConstructionSteps,
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            totalConstructionSteps +=
                constructionResult.ConstructionSteps;
            totalGreedyScoreEvaluations +=
                constructionResult.GreedyScoreEvaluations;

            TSolution solution =
                constructionResult.Solution;

            state = CreateState(
                outerIteration - 1,
                totalConstructionSteps,
                totalGreedyScoreEvaluations,
                totalAcceptedLocalMoves,
                pathRelinkingInvocations,
                totalPathSteps,
                totalPathCandidateEvaluations,
                elitePool.Count,
                elitePoolUpdates);

            double fitness =
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    solution,
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
                context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            } // Keep the early return scoped to a positive stop decision.

            LocalSearchProcedureResult localResult =
                _localSearch.Improve(
                    ref solution,
                    fitness,
                    context,
                    solutionCloner,
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            fitness =
                localResult.Fitness;
            totalAcceptedLocalMoves +=
                localResult.AcceptedMoves;

            if (localResult.StoppingDecision.ShouldStop)
            {
                state = CreateState(
                    outerIteration - 1,
                    totalConstructionSteps,
                    totalGreedyScoreEvaluations,
                    totalAcceptedLocalMoves,
                    pathRelinkingInvocations,
                    totalPathSteps,
                    totalPathCandidateEvaluations,
                    elitePool.Count,
                    elitePoolUpdates);

                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    localResult.StoppingDecision,
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            }

            if (elitePool.TrySelectGuide(
                    in solution,
                    context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                    out TSolution guidingSolution,
                    out double guidingFitness))
            {
                pathRelinkingInvocations++;

                PathRelinkingProcedureResult<TSolution> relinkingResult;

                if (_pathRelinking is
                    IAdvancedPathRelinkingProcedure<TSolution> advancedPathRelinking)
                {
                    relinkingResult =
                        advancedPathRelinking.RelinkAdvanced(
                            in solution,
                            fitness,
                            in guidingSolution,
                            guidingFitness,
                            pathRelinkingOptions,
                            context,
                            solutionCloner,
                            parameters.MaximumPathSteps,
                            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
                }
                else
                { // Handle the complementary case after the preceding condition failed.
                    relinkingResult =
                        _pathRelinking.Relink(
                            in solution,
                            fitness,
                            in guidingSolution,
                            context,
                            solutionCloner,
                            parameters.MaximumPathSteps,
                            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
                }

                totalPathSteps +=
                    relinkingResult.PathSteps;
                totalPathCandidateEvaluations +=
                    relinkingResult.CandidateEvaluations;

                if (relinkingResult.StoppingDecision.ShouldStop)
                {
                    state = CreateState(
                        outerIteration - 1,
                        totalConstructionSteps,
                        totalGreedyScoreEvaluations,
                        totalAcceptedLocalMoves,
                        pathRelinkingInvocations,
                        totalPathSteps,
                        totalPathCandidateEvaluations,
                        elitePool.Count,
                        elitePoolUpdates);

                    return context.Complete( // Finalize the run using the stop decision and state supplied below.
                        relinkingResult.StoppingDecision,
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.
                }

                solution =
                    relinkingResult.BestSolution;
                fitness =
                    relinkingResult.BestFitness;
            }

            if (elitePool.TryAdd(
                    in solution,
                    fitness,
                    out _))
            {
                elitePoolUpdates++;
            }

            state = CreateState(
                outerIteration,
                totalConstructionSteps,
                totalGreedyScoreEvaluations,
                totalAcceptedLocalMoves,
                pathRelinkingInvocations,
                totalPathSteps,
                totalPathCandidateEvaluations,
                elitePool.Count,
                elitePoolUpdates);

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                fitness,
                state); // Publish the algorithm-specific state after completing this iteration.

            stop =
                context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            } // Keep the early return scoped to a positive stop decision.
        } // Finish the current indexed update before advancing outerIteration.

        if (parameters.EvolutionaryPathRelinkingEnabled &&
            elitePool.Count >= 2)
        {
            var evolutionaryProcedure =
                new EvolutionaryPathRelinkingProcedure<TSolution>(
                    _pathRelinking,
                    _localSearch);

            EvolutionaryPathRelinkingResult<TSolution> evolutionaryResult =
                evolutionaryProcedure.Evolve(
                    elitePool,
                    evolutionaryOptions,
                    context,
                    solutionCloner,
                    parameters.MaximumEvolutionaryGenerations,
                    parameters.MaximumEvolutionaryPathSteps,
                    parameters.ImproveEvolutionaryOffspring,
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            evolutionaryGenerationsCompleted =
                evolutionaryResult.GenerationsCompleted;
            evolutionaryPairRelinkings =
                evolutionaryResult.PairRelinkings;
            evolutionaryPathSteps =
                evolutionaryResult.PathSteps;
            evolutionaryCandidateEvaluations =
                evolutionaryResult.CandidateEvaluations;
            evolutionaryAcceptedLocalMoves =
                evolutionaryResult.AcceptedLocalMoves;
            evolutionaryElitePoolUpdates =
                evolutionaryResult.ElitePoolUpdates;

            pathRelinkingInvocations +=
                evolutionaryPairRelinkings;
            totalPathSteps +=
                evolutionaryPathSteps;
            totalPathCandidateEvaluations +=
                evolutionaryCandidateEvaluations;
            totalAcceptedLocalMoves +=
                evolutionaryAcceptedLocalMoves;
            elitePoolUpdates +=
                evolutionaryElitePoolUpdates;

            state = CreateState(
                parameters.MaximumIterations,
                totalConstructionSteps,
                totalGreedyScoreEvaluations,
                totalAcceptedLocalMoves,
                pathRelinkingInvocations,
                totalPathSteps,
                totalPathCandidateEvaluations,
                elitePool.Count,
                elitePoolUpdates,
                evolutionaryGenerationsCompleted,
                evolutionaryPairRelinkings,
                evolutionaryPathSteps,
                evolutionaryCandidateEvaluations,
                evolutionaryAcceptedLocalMoves,
                evolutionaryElitePoolUpdates);

            if (evolutionaryResult.StoppingDecision.ShouldStop)
            {
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    evolutionaryResult.StoppingDecision,
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            }
        }

        string completionMessage =
            parameters.EvolutionaryPathRelinkingEnabled
                ? "The configured GRASP Path Relinking outer-iteration limit was reached and the enabled evolutionary path-relinking post-optimization phase completed."
                : "The configured GRASP Path Relinking outer-iteration limit was reached.";

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                "MaximumGraspPathRelinkingIterations",
                completionMessage),
            CreateState(
                parameters.MaximumIterations,
                totalConstructionSteps,
                totalGreedyScoreEvaluations,
                totalAcceptedLocalMoves,
                pathRelinkingInvocations,
                totalPathSteps,
                totalPathCandidateEvaluations,
                elitePool.Count,
                elitePoolUpdates,
                evolutionaryGenerationsCompleted,
                evolutionaryPairRelinkings,
                evolutionaryPathSteps,
                evolutionaryCandidateEvaluations,
                evolutionaryAcceptedLocalMoves,
                evolutionaryElitePoolUpdates));
    } // End the run after its result or stopping path has been resolved.

    private static GraspPathRelinkingState CreateState(
        int outerIterationsCompleted,
        long constructionSteps,
        long greedyScoreEvaluations,
        long acceptedLocalMoves,
        long pathRelinkingInvocations,
        long pathSteps,
        long pathCandidateEvaluations,
        int elitePoolCount,
        long elitePoolUpdates,
        int evolutionaryGenerationsCompleted = 0,
        long evolutionaryPairRelinkings = 0,
        long evolutionaryPathSteps = 0,
        long evolutionaryCandidateEvaluations = 0,
        long evolutionaryAcceptedLocalMoves = 0,
        long evolutionaryElitePoolUpdates = 0) =>
        new(
            outerIterationsCompleted,
            constructionSteps,
            greedyScoreEvaluations,
            acceptedLocalMoves,
            pathRelinkingInvocations,
            pathSteps,
            pathCandidateEvaluations,
            elitePoolCount,
            elitePoolUpdates)
        { // Supply the configuration values before the constructed object is used.
            EvolutionaryGenerationsCompleted =
                evolutionaryGenerationsCompleted,
            EvolutionaryPairRelinkings =
                evolutionaryPairRelinkings,
            EvolutionaryPathSteps =
                evolutionaryPathSteps,
            EvolutionaryCandidateEvaluations =
                evolutionaryCandidateEvaluations,
            EvolutionaryAcceptedLocalMoves =
                evolutionaryAcceptedLocalMoves,
            EvolutionaryElitePoolUpdates =
                evolutionaryElitePoolUpdates
        };
} // End the scope of the members that make up GraspPathRelinkingOptimizer.

/// <summary>Observable state for GRASP with Path Relinking.</summary>
public readonly record struct GraspPathRelinkingState(
    int OuterIterationsCompleted,
    long ConstructionSteps,
    long GreedyScoreEvaluations,
    long AcceptedLocalMoves,
    long PathRelinkingInvocations,
    long PathSteps,
    long PathCandidateEvaluations,
    int ElitePoolCount,
    long ElitePoolUpdates)
{ // Keep the implementation and owned state for GraspPathRelinkingState within this type.
    /// <summary>The completed evolutionary relinking generations.</summary>
    public int EvolutionaryGenerationsCompleted { get; init; } // The completed evolutionary relinking generations.

    /// <summary>The pair relinking operations in the evolutionary phase.</summary>
    public long EvolutionaryPairRelinkings { get; init; } // The pair relinking operations in the evolutionary phase.

    /// <summary>The path steps taken in the evolutionary phase.</summary>
    public long EvolutionaryPathSteps { get; init; } // The path steps taken in the evolutionary phase.

    /// <summary>The candidates evaluated in the evolutionary phase.</summary>
    public long EvolutionaryCandidateEvaluations { get; init; } // The candidates evaluated in the evolutionary phase.

    /// <summary>The local improvement moves accepted in the evolutionary phase.</summary>
    public long EvolutionaryAcceptedLocalMoves { get; init; } // The local improvement moves accepted in the evolutionary phase.

    /// <summary>The elite pool changes in the evolutionary phase.</summary>
    public long EvolutionaryElitePoolUpdates { get; init; } // The elite pool changes in the evolutionary phase.
} // End the scope of the members that make up GraspPathRelinkingState.
