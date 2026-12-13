using MetaheuristicsPlatform.Algorithms.Neighborhood;
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.Constructive;

/// <summary>
/// Canonical Greedy Randomized Adaptive Search Procedure (GRASP) of Feo and Resende.
/// Each outer iteration constructs one randomized greedy solution, then improves it by
/// a reusable local-search procedure. Best-so-far ownership remains in OptimizationContext.
/// </summary>
public sealed class GraspOptimizer<TSolution> :
    IMetaheuristic<TSolution, GraspParameters>
{
    private readonly IGraspConstructionProcedure<TSolution> _construction;
    private readonly ILocalSearchProcedure<TSolution> _localSearch;

    /// <summary>Creates a canonical GRASP composition.</summary>
    public GraspOptimizer( // Creates a canonical GRASP composition.
        IGraspConstructionProcedure<TSolution> construction,
        ILocalSearchProcedure<TSolution> localSearch)
    { // Establish the initial state of GraspOptimizer.
        _construction =
            construction ?? throw new ArgumentNullException(nameof(construction));
        _localSearch =
            localSearch ?? throw new ArgumentNullException(nameof(localSearch));
    } // Complete GraspOptimizer construction after its initialization steps.

    /// <inheritdoc />
    public MetaheuristicDescriptor Descriptor { get; } = new()
    {
        Id = "grasp-feo-resende-1995",
        Name = "GRASP - Feo-Resende",
        Acronym = "GRASP",
        SolutionModel = MetaheuristicSolutionModel.SingleSolution,
        Families =
            MetaheuristicFamily.Constructive |
            MetaheuristicFamily.LocalSearch,
        Mechanisms =
            MetaheuristicMechanism.Constructive |
            MetaheuristicMechanism.Neighborhood,
        SearchSpaces =
            SearchSpaceKind.Binary |
            SearchSpaceKind.Integer |
            SearchSpaceKind.Permutation |
            SearchSpaceKind.Combinatorial |
            SearchSpaceKind.Mixed |
            SearchSpaceKind.Continuous,
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References =
        [
            GraspReferences.FeoResende1989,
            GraspReferences.FeoResende1995
        ]
    };

    /// <inheritdoc />
    public GraspParameters CreateDefaultParameters() => new();

    /// <inheritdoc />
    public OptimizationResult<TSolution> Optimize(
        IOptimizationProblem<TSolution> problem,
        GraspParameters parameters,
        ISolutionCloner<TSolution> solutionCloner,
        IStoppingCriterion stoppingCriterion, // Receive the policy that decides when to stop at a checkpoint.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        IOptimizationCallback<TSolution>? callback = null,
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    {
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
            cancellationToken);

        var state = new GraspState(
            OuterIterationsCompleted: 0,
            ConstructionSteps: 0,
            GreedyScoreEvaluations: 0,
            AcceptedLocalMoves: 0,
            Alpha: parameters.Alpha);

        context.Start(state);

        long totalConstructionSteps = 0;
        long totalGreedyScoreEvaluations = 0;
        long totalAcceptedLocalMoves = 0;

        for (int outerIteration = 1;
             outerIteration <= parameters.MaximumIterations;
             outerIteration++)
        {
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            GraspConstructionResult<TSolution> constructionResult =
                _construction.Construct(
                    problem,
                    context.Random,
                    parameters.Alpha,
                    parameters.MaximumConstructionSteps,
                    cancellationToken);

            totalConstructionSteps +=
                constructionResult.ConstructionSteps;
            totalGreedyScoreEvaluations +=
                constructionResult.GreedyScoreEvaluations;

            state = new GraspState(
                outerIteration - 1,
                totalConstructionSteps,
                totalGreedyScoreEvaluations,
                totalAcceptedLocalMoves,
                parameters.Alpha);

            TSolution solution =
                constructionResult.Solution;

            double fitness =
                context.Evaluate(
                    solution,
                    state);

            StoppingDecision stop =
                context.EvaluateStopping(state);

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            {
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            }

            LocalSearchProcedureResult localResult =
                _localSearch.Improve(
                    ref solution,
                    fitness,
                    context,
                    solutionCloner,
                    cancellationToken);

            totalAcceptedLocalMoves +=
                localResult.AcceptedMoves;

            state = new GraspState(
                outerIteration,
                totalConstructionSteps,
                totalGreedyScoreEvaluations,
                totalAcceptedLocalMoves,
                parameters.Alpha);

            if (localResult.StoppingDecision.ShouldStop)
            {
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    localResult.StoppingDecision,
                    state);
            }

            context.CompleteIteration(
                localResult.Fitness,
                state);

            stop =
                context.EvaluateStopping(state);

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            {
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            }
        }

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                "MaximumGraspIterations",
                "The configured GRASP outer-iteration limit was reached."),
            new GraspState(
                parameters.MaximumIterations,
                totalConstructionSteps,
                totalGreedyScoreEvaluations,
                totalAcceptedLocalMoves,
                parameters.Alpha));
    }
}

/// <summary>Observable GRASP state for callbacks and custom stopping criteria.</summary>
public readonly record struct GraspState(
    int OuterIterationsCompleted,
    long ConstructionSteps,
    long GreedyScoreEvaluations,
    long AcceptedLocalMoves,
    double Alpha);
