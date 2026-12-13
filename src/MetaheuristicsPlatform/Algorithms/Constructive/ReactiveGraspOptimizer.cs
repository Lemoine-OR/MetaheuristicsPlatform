using MetaheuristicsPlatform.Algorithms.Neighborhood;
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.Constructive;

/// <summary>
/// Reactive GRASP of Prais and Ribeiro.
/// The RCL parameter alpha is sampled from a discrete probability distribution whose
/// weights are periodically updated from the average locally improved solution quality.
/// </summary>
public sealed class ReactiveGraspOptimizer<TSolution> :
    IMetaheuristic<TSolution, ReactiveGraspParameters>
{ // Keep the implementation and owned state for ReactiveGraspOptimizer within this type.
    private readonly IGraspConstructionProcedure<TSolution> _construction;
    private readonly ILocalSearchProcedure<TSolution> _localSearch;

    /// <summary>Creates a Reactive GRASP composition.</summary>
    public ReactiveGraspOptimizer( // Creates a Reactive GRASP composition.
        IGraspConstructionProcedure<TSolution> construction,
        ILocalSearchProcedure<TSolution> localSearch)
    { // Establish the initial state of ReactiveGraspOptimizer.
        _construction =
            construction ?? throw new ArgumentNullException(nameof(construction));
        _localSearch =
            localSearch ?? throw new ArgumentNullException(nameof(localSearch));
    } // Complete ReactiveGraspOptimizer construction after its initialization steps.

    /// <inheritdoc />
    public MetaheuristicDescriptor Descriptor { get; } = new()
    {
        Id = "reactive-grasp-prais-ribeiro-2000",
        Name = "Reactive GRASP - Prais-Ribeiro",
        Acronym = "R-GRASP",
        SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
        Families =
            MetaheuristicFamily.Constructive |
            MetaheuristicFamily.LocalSearch,
        Mechanisms = // Record the operational mechanisms exposed in the descriptor.
            MetaheuristicMechanism.Constructive |
            MetaheuristicMechanism.Neighborhood |
            MetaheuristicMechanism.Adaptive,
        SearchSpaces =
            SearchSpaceKind.Binary |
            SearchSpaceKind.Integer |
            SearchSpaceKind.Permutation |
            SearchSpaceKind.Combinatorial |
            SearchSpaceKind.Mixed |
            SearchSpaceKind.Continuous,
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References = // Associate the descriptor with its existing scientific reference records.
        [
            GraspReferences.FeoResende1995,
            GraspReferences.PraisRibeiro2000
        ]
    };

    /// <inheritdoc />
    public ReactiveGraspParameters CreateDefaultParameters() => new();

    /// <inheritdoc />
    public OptimizationResult<TSolution> Optimize(
        IOptimizationProblem<TSolution> problem,
        ReactiveGraspParameters parameters,
        ISolutionCloner<TSolution> solutionCloner,
        IStoppingCriterion stoppingCriterion, // Receive the policy that decides when to stop at a checkpoint.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        IOptimizationCallback<TSolution>? callback = null,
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

        var controller =
            new PraisRibeiroReactiveAlphaController(
                parameters.AlphaValues,
                parameters.ProbabilityUpdatePeriod,
                problem.Sense);

        var state = new ReactiveGraspState(
            OuterIterationsCompleted: 0,
            ConstructionSteps: 0,
            GreedyScoreEvaluations: 0,
            AcceptedLocalMoves: 0,
            CurrentAlpha: double.NaN,
            DistinctAlphaValuesObserved: 0,
            ProbabilityUpdates: 0);

        context.Start(state); // Publish the initial state before advancing the search.

        long totalConstructionSteps = 0;
        long totalGreedyScoreEvaluations = 0;
        long totalAcceptedLocalMoves = 0;

        for (int outerIteration = 1;
             outerIteration <= parameters.MaximumIterations;
             outerIteration++)
        { // Process the current item selected by the outerIteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int alphaIndex =
                controller.SelectAlphaIndex(context.Random);

            double alpha =
                controller.GetAlpha(alphaIndex);

            GraspConstructionResult<TSolution> constructionResult =
                _construction.Construct(
                    problem,
                    context.Random,
                    alpha,
                    parameters.MaximumConstructionSteps,
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            totalConstructionSteps +=
                constructionResult.ConstructionSteps;
            totalGreedyScoreEvaluations +=
                constructionResult.GreedyScoreEvaluations;

            state = new ReactiveGraspState(
                outerIteration - 1,
                totalConstructionSteps,
                totalGreedyScoreEvaluations,
                totalAcceptedLocalMoves,
                alpha,
                controller.DistinctObserved,
                controller.ProbabilityUpdates);

            TSolution solution =
                constructionResult.Solution;

            double fitness =
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    solution,
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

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
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            fitness = localResult.Fitness;
            totalAcceptedLocalMoves +=
                localResult.AcceptedMoves;

            if (localResult.StoppingDecision.ShouldStop)
            {
                state = new ReactiveGraspState(
                    outerIteration - 1,
                    totalConstructionSteps,
                    totalGreedyScoreEvaluations,
                    totalAcceptedLocalMoves,
                    alpha,
                    controller.DistinctObserved,
                    controller.ProbabilityUpdates);

                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    localResult.StoppingDecision,
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            }

            controller.Observe(
                alphaIndex,
                fitness);

            state = new ReactiveGraspState(
                outerIteration,
                totalConstructionSteps,
                totalGreedyScoreEvaluations,
                totalAcceptedLocalMoves,
                alpha,
                controller.DistinctObserved,
                controller.ProbabilityUpdates);

            context.CompleteIteration(
                fitness,
                state);

            stop =
                context.EvaluateStopping(state);

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            {
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            }
        } // Finish the current indexed update before advancing outerIteration.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                "MaximumReactiveGraspIterations",
                "The configured Reactive GRASP outer-iteration limit was reached."),
            new ReactiveGraspState(
                parameters.MaximumIterations,
                totalConstructionSteps,
                totalGreedyScoreEvaluations,
                totalAcceptedLocalMoves,
                state.CurrentAlpha,
                controller.DistinctObserved,
                controller.ProbabilityUpdates));
    } // End the run after its result or stopping path has been resolved.
} // End the scope of the members that make up ReactiveGraspOptimizer.

/// <summary>Observable Reactive GRASP state for callbacks and custom stopping criteria.</summary>
public readonly record struct ReactiveGraspState(
    int OuterIterationsCompleted,
    long ConstructionSteps,
    long GreedyScoreEvaluations,
    long AcceptedLocalMoves,
    double CurrentAlpha,
    int DistinctAlphaValuesObserved,
    int ProbabilityUpdates);
