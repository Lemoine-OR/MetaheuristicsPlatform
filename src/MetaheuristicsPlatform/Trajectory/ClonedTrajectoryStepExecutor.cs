using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Trajectory.Acceptance;
using MetaheuristicsPlatform.Trajectory.Moves;

namespace MetaheuristicsPlatform.Trajectory;

/// <summary>
/// Generic fallback executor for moves that cannot efficiently undo themselves.
/// </summary>
/// <remarks>
/// With an exact delta evaluator, rejected moves do not clone the solution.
/// Accepted moves clone once, apply to the clone, then replace the current solution.
///
/// Without a delta evaluator, one candidate clone is created, transformed, evaluated,
/// and retained only if accepted.
/// </remarks>
public sealed class ClonedTrajectoryStepExecutor<
    TSolution,
    TMove>
{ // Keep the implementation and owned state for ClonedTrajectoryStepExecutor within this type.
    private readonly IMoveOperator<
        TSolution,
        TMove> _moveOperator;

    private readonly TrajectorySolutionCloner<TSolution>
        _solutionCloner;

    private readonly TrajectoryObjectiveEvaluator<TSolution>
        _objectiveEvaluator;

    private readonly ITrajectoryAcceptancePolicy
        _acceptancePolicy;

    private readonly IMoveObjectiveDeltaEvaluator<
        TSolution,
        TMove>? _deltaEvaluator;

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="moveOperator">Operator responsible for applying a proposed move.</param>
    /// <param name="solutionCloner">Component used to retain independent solution snapshots.</param>
    /// <param name="objectiveEvaluator">Component used to evaluate a candidate objective.</param>
    /// <param name="acceptancePolicy">Policy that decides whether to retain a proposed transition.</param>
    /// <param name="deltaEvaluator">Optional evaluator for objective changes attributable to a move.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public ClonedTrajectoryStepExecutor( // Initializes the component with the supplied settings.
        IMoveOperator<TSolution, TMove> // Operator responsible for applying a proposed move.
            moveOperator,
        TrajectorySolutionCloner<TSolution> // Component used to retain independent solution snapshots.
            solutionCloner,
        TrajectoryObjectiveEvaluator<TSolution> // Component used to evaluate a candidate objective.
            objectiveEvaluator,
        ITrajectoryAcceptancePolicy // Policy that decides whether to retain a proposed transition.
            acceptancePolicy,
        IMoveObjectiveDeltaEvaluator< // Optional evaluator for objective changes attributable to a move.
            TSolution, // Optional evaluator for objective changes attributable to a move.
            TMove>? deltaEvaluator = null)
    { // Establish the initial state of ClonedTrajectoryStepExecutor.
        _moveOperator =
            moveOperator ??
            throw new ArgumentNullException(
                nameof(moveOperator));

        _solutionCloner =
            solutionCloner ??
            throw new ArgumentNullException(
                nameof(solutionCloner));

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
    } // Complete ClonedTrajectoryStepExecutor construction after its initialization steps.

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
                TSolution acceptedCandidate =
                    _solutionCloner(
                        in solution);

                _moveOperator.Apply(
                    ref acceptedCandidate,
                    in move);

                solution =
                    acceptedCandidate;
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

        TSolution candidate =
            _solutionCloner(
                in solution);

        _moveOperator.Apply(
            ref candidate,
            in move);

        cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

        double candidateObjective =
            _objectiveEvaluator(
                in candidate);

        var fullContext =
            new TrajectoryAcceptanceContext(
                sense,
                iteration,
                currentObjective,
                candidateObjective,
                bestObjective);

        bool fullAccepted =
            _acceptancePolicy.ShouldAccept(
                in fullContext,
                random);

        if (fullAccepted)
        {
            solution =
                candidate;
        }

        return
            new TrajectoryStepResult(
                Accepted: fullAccepted,
                UsedDeltaEvaluation: false,
                MoveApplied: true,
                MoveUndone: false,
                PreviousObjective:
                    currentObjective,
                CandidateObjective:
                    candidateObjective,
                ResultingObjective:
                    fullAccepted
                        ? candidateObjective
                        : currentObjective,
                Quality:
                    fullContext.Quality);
    }
} // End the scope of the members that make up ClonedTrajectoryStepExecutor.