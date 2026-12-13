using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Trajectory.Acceptance;
using MetaheuristicsPlatform.Trajectory.Moves;

namespace MetaheuristicsPlatform.Trajectory;

/// <summary>
/// Executes one trajectory move using a reversible move operator.
/// </summary>
/// <remarks>
/// Fast path:
/// if an exact move objective evaluator is available, candidate acceptance is decided
/// before mutation. Rejected moves therefore require neither Apply nor Undo.
///
/// Fallback path:
/// capture undo, apply, fully evaluate, and undo when rejected.
/// The executor also attempts to undo if evaluation or acceptance throws.
/// </remarks>
public sealed class ReversibleTrajectoryStepExecutor<
    TSolution,
    TMove,
    TUndo>
{ // Keep the implementation and owned state for ReversibleTrajectoryStepExecutor within this type.
    private readonly IReversibleMoveOperator<
        TSolution,
        TMove,
        TUndo> _moveOperator;

    private readonly TrajectoryObjectiveEvaluator<TSolution>
        _objectiveEvaluator;

    private readonly ITrajectoryAcceptancePolicy
        _acceptancePolicy;

    private readonly IMoveObjectiveDeltaEvaluator<
        TSolution,
        TMove>? _deltaEvaluator;

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="moveOperator">Operator responsible for applying a proposed move.</param>
    /// <param name="objectiveEvaluator">Component used to evaluate a candidate objective.</param>
    /// <param name="acceptancePolicy">Policy that decides whether to retain a proposed transition.</param>
    /// <param name="deltaEvaluator">Optional evaluator for objective changes attributable to a move.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public ReversibleTrajectoryStepExecutor( // Initializes the component with the supplied settings.
        IReversibleMoveOperator< // Operator responsible for applying a proposed move.
            TSolution, // Operator responsible for applying a proposed move.
            TMove, // Operator responsible for applying a proposed move.
            TUndo> moveOperator,
        TrajectoryObjectiveEvaluator<TSolution> // Component used to evaluate a candidate objective.
            objectiveEvaluator,
        ITrajectoryAcceptancePolicy // Policy that decides whether to retain a proposed transition.
            acceptancePolicy,
        IMoveObjectiveDeltaEvaluator< // Optional evaluator for objective changes attributable to a move.
            TSolution, // Optional evaluator for objective changes attributable to a move.
            TMove>? deltaEvaluator = null)
    { // Establish the initial state of ReversibleTrajectoryStepExecutor.
        _moveOperator =
            moveOperator ??
            throw new ArgumentNullException(
                nameof(moveOperator));

        _objectiveEvaluator =
            objectiveEvaluator ??
            throw new ArgumentNullException(
                nameof(objectiveEvaluator));

        _acceptancePolicy =
            acceptancePolicy ??
            throw new ArgumentNullException(
                nameof(acceptancePolicy));

        _deltaEvaluator =
            deltaEvaluator;
    } // Complete ReversibleTrajectoryStepExecutor construction after its initialization steps.

    /// <summary>Evaluates a proposed trajectory move and applies the configured acceptance logic.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <param name="currentObjective">The objective already recorded for the incumbent.</param>
    /// <param name="bestObjective">The best objective recorded so far.</param>
    /// <param name="move">Move proposed for the solution.</param>
    /// <param name="iteration">Search iteration at which this operation is invoked.</param>
    /// <param name="sense">Direction in which objective values are compared.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <param name="cancellationToken">Token the operation may observe for cancellation.</param>
    /// <returns>The decision and objective information for the proposed move.</returns>
    public TrajectoryStepResult Execute( // Evaluates a proposed trajectory move and applies the configured acceptance logic.
        ref TSolution solution, // Solution passed to the operation.
        double currentObjective, // The objective already recorded for the incumbent.
        double bestObjective, // The best objective recorded so far.
        in TMove move, // Move proposed for the solution.
        long iteration, // Search iteration at which this operation is invoked.
        OptimizationSense sense, // Direction in which objective values are compared.
        IRandomSource random, // Run-owned random source available to the operation.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    {
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

        if (_deltaEvaluator is not null &&
            _deltaEvaluator.TryEvaluateCandidateObjective(
                in solution,
                currentObjective,
                in move,
                out double deltaCandidateObjective))
        {
            var deltaContext =
                new TrajectoryAcceptanceContext(
                    sense,
                    iteration,
                    currentObjective,
                    deltaCandidateObjective,
                    bestObjective);

            bool accepted =
                _acceptancePolicy.ShouldAccept(
                    in deltaContext,
                    random);

            if (accepted)
            {
                _moveOperator.Apply(
                    ref solution,
                    in move);
            }

            return
                new TrajectoryStepResult(
                    Accepted: accepted,
                    UsedDeltaEvaluation: true,
                    MoveApplied: accepted,
                    MoveUndone: false,
                    PreviousObjective:
                        currentObjective,
                    CandidateObjective:
                        deltaCandidateObjective,
                    ResultingObjective:
                        accepted
                            ? deltaCandidateObjective
                            : currentObjective,
                    Quality:
                        deltaContext.Quality);
        }

        TUndo undo =
            _moveOperator.CaptureUndo(
                in solution,
                in move);

        _moveOperator.Apply(
            ref solution,
            in move);

        bool keepAppliedMove = false;
        bool undoAttempted = false;

        try
        { // Protect this work with the cleanup that follows.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            double candidateObjective =
                _objectiveEvaluator(
                    in solution);

            var fullContext =
                new TrajectoryAcceptanceContext(
                    sense,
                    iteration,
                    currentObjective,
                    candidateObjective,
                    bestObjective);

            bool accepted =
                _acceptancePolicy.ShouldAccept(
                    in fullContext,
                    random);

            if (accepted)
            {
                keepAppliedMove = true;
            }

            if (!accepted)
            {
                _moveOperator.Undo(
                    ref solution,
                    in move,
                    in undo);

                undoAttempted = true;
            }

            return
                new TrajectoryStepResult(
                    Accepted: accepted,
                    UsedDeltaEvaluation: false,
                    MoveApplied: true,
                    MoveUndone: !accepted,
                    PreviousObjective:
                        currentObjective,
                    CandidateObjective:
                        candidateObjective,
                    ResultingObjective:
                        accepted
                            ? candidateObjective
                            : currentObjective,
                    Quality:
                        fullContext.Quality);
        } // Leave the protected operation through its cleanup path.
        finally
        { // Enter the cleanup path on both normal and exceptional exit.
            if (!keepAppliedMove &&
                !undoAttempted)
            {
                _moveOperator.Undo(
                    ref solution,
                    in move,
                    in undo);
            }
        } // Complete cleanup before control leaves the protected operation.
    }
} // End the scope of the members that make up ReversibleTrajectoryStepExecutor.