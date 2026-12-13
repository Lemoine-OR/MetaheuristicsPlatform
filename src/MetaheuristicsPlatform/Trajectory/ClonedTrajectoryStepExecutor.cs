using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Trajectory.Acceptance; // Bring the MetaheuristicsPlatform.Trajectory.Acceptance contracts into scope for this file.
using MetaheuristicsPlatform.Trajectory.Moves; // Use the platform contracts for proposing, evaluating, and applying moves.

namespace MetaheuristicsPlatform.Trajectory; // Keep the following types in the MetaheuristicsPlatform.Trajectory namespace.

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
public sealed class ClonedTrajectoryStepExecutor< // Keep the state and operations for ClonedTrajectoryStepExecutor together.
    TSolution, // Keep the implementation generic over TSolution.
    TMove> // Keep the implementation generic over TMove.
{ // Keep the implementation and owned state for ClonedTrajectoryStepExecutor within this type.
    private readonly IMoveOperator< // Keep the move operator as state owned by this type.
        TSolution, // Bind IMoveOperator's generic slot 1 to TSolution.
        TMove> _moveOperator; // Bind IMoveOperator's generic slot 2 to TMove.

    private readonly TrajectorySolutionCloner<TSolution> // Keep the solution cloner as state owned by this type.
        _solutionCloner; // Retain the solution cloner within the owning type.

    private readonly TrajectoryObjectiveEvaluator<TSolution> // Keep the objective evaluator as state owned by this type.
        _objectiveEvaluator; // Retain the objective evaluator within the owning type.

    private readonly ITrajectoryAcceptancePolicy // Keep the acceptance policy as state owned by this type.
        _acceptancePolicy; // Retain the acceptance policy within the owning type.

    private readonly IMoveObjectiveDeltaEvaluator< // Keep the delta evaluator as state owned by this type.
        TSolution, // Bind IMoveObjectiveDeltaEvaluator's generic slot 1 to TSolution.
        TMove>? _deltaEvaluator; // Bind IMoveObjectiveDeltaEvaluator's generic slot 2 to TMove.

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="moveOperator">Operator responsible for applying a proposed move.</param>
    /// <param name="solutionCloner">Component used to retain independent solution snapshots.</param>
    /// <param name="objectiveEvaluator">Component used to evaluate a candidate objective.</param>
    /// <param name="acceptancePolicy">Policy that decides whether to retain a proposed transition.</param>
    /// <param name="deltaEvaluator">Optional evaluator for objective changes attributable to a move.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public ClonedTrajectoryStepExecutor( // Initializes the component with the supplied settings.
        IMoveOperator<TSolution, TMove> // Operator responsible for applying a proposed move.
            moveOperator, // Initialize a ClonedTrajectoryStepExecutor with the state supplied by its caller.
        TrajectorySolutionCloner<TSolution> // Component used to retain independent solution snapshots.
            solutionCloner, // Initialize a ClonedTrajectoryStepExecutor with the state supplied by its caller.
        TrajectoryObjectiveEvaluator<TSolution> // Component used to evaluate a candidate objective.
            objectiveEvaluator, // Initialize a ClonedTrajectoryStepExecutor with the state supplied by its caller.
        ITrajectoryAcceptancePolicy // Policy that decides whether to retain a proposed transition.
            acceptancePolicy, // Initialize a ClonedTrajectoryStepExecutor with the state supplied by its caller.
        IMoveObjectiveDeltaEvaluator< // Optional evaluator for objective changes attributable to a move.
            TSolution, // Optional evaluator for objective changes attributable to a move.
            TMove>? deltaEvaluator = null) // Bind IMoveObjectiveDeltaEvaluator's generic slot 2 to TMove.
    { // Establish the initial state of ClonedTrajectoryStepExecutor.
        _moveOperator = // Set the move operator for later work on this path.
            moveOperator ?? // Compute the next move operator from the following expression.
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(moveOperator)); // Use the value computed by nameof as an input to ArgumentNullException.

        _solutionCloner = // Update the solution snapshot policy for the current search step.
            solutionCloner ?? // Compute the next solution cloner from the following expression.
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(solutionCloner)); // Use the value computed by nameof as an input to ArgumentNullException.

        _objectiveEvaluator = // Set the objective evaluator for later work on this path.
            objectiveEvaluator ?? // Compute the next objective evaluator from the following expression.
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(objectiveEvaluator)); // Use the value computed by nameof as an input to ArgumentNullException.

        _acceptancePolicy = // Set the acceptance policy for later work on this path.
            acceptancePolicy ?? // Compute the next acceptance policy from the following expression.
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(acceptancePolicy)); // Use the value computed by nameof as an input to ArgumentNullException.

        _deltaEvaluator = // Set the delta evaluator for later work on this path.
            deltaEvaluator; // Use this value for the delta evaluator update.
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
    { // Prepare the local state needed to produce the result of Execute.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

        if (_deltaEvaluator is not null && // Require all the stated predicates before taking this branch.
            _deltaEvaluator.TryEvaluateCandidateObjective( // Require this additional condition before taking the guarded path.
                in solution, // Pass the solution representation to TryEvaluateCandidateObjective.
                currentObjective, // Pass the incumbent objective to TryEvaluateCandidateObjective.
                in move, // Pass the existing move by read-only reference without copying its representation.
                out double deltaCandidateObjective)) // Receive the delta candidate objective produced by TryEvaluateCandidateObjective in this scope.
        { // Keep the work that depends on this condition within the guarded path.
            var deltaContext = // Keep the delta context local to the operation that uses it below.
                new TrajectoryAcceptanceContext( // Construct the value used for delta context before invoking its consumers.
                    sense, // Pass the objective direction to TrajectoryAcceptanceContext.
                    iteration, // Pass the current iteration index to TrajectoryAcceptanceContext.
                    currentObjective, // Pass the incumbent objective to TrajectoryAcceptanceContext.
                    deltaCandidateObjective, // Supply deltaCandidateObjective as input 4 to TrajectoryAcceptanceContext.
                    bestObjective); // Pass the best objective recorded so far to TrajectoryAcceptanceContext.

            bool accepted = // Keep the accepted local to the operation that uses it below.
                _acceptancePolicy.ShouldAccept( // Compute accepted from the inputs supplied in the following call.
                    in deltaContext, // Pass deltaContext by read-only reference to ShouldAccept.
                    random); // Pass the caller's random stream to ShouldAccept.

            if (accepted) // Use the accepted flag to select this path.
            { // Keep the work that depends on this condition within the guarded path.
                TSolution acceptedCandidate = // Keep the accepted candidate local to the operation that uses it below.
                    _solutionCloner( // Compute accepted candidate from the inputs supplied in the following call.
                        in solution); // Pass the solution representation to _solutionCloner.

                _moveOperator.Apply( // Apply the prepared operation through Apply at this point.
                    ref acceptedCandidate, // Allow Apply to update acceptedCandidate in the caller's storage.
                    in move); // Pass move by read-only reference to Apply.

                solution = // Update the solution representation for the current search step.
                    acceptedCandidate; // Use this value for the solution update.
            } // Rejoin the enclosing operation after handling this condition.

            return // Package this path's result using TrajectoryStepResult.
                new TrajectoryStepResult( // Compute the value returned to the caller at this exit point.
                    Accepted: accepted, // Set the accepted input explicitly for TrajectoryStepResult.
                    UsedDeltaEvaluation: true, // Set the used delta evaluation input explicitly for TrajectoryStepResult.
                    MoveApplied: accepted, // Set the move applied input explicitly for TrajectoryStepResult.
                    MoveUndone: false, // Set the move undone input explicitly for TrajectoryStepResult.
                    PreviousObjective: // Pass the incumbent objective to TrajectoryStepResult.
                        currentObjective, // Supply the TrajectoryStepResult instance constructed for this argument.
                    CandidateObjective: // Set the candidate objective input explicitly for TrajectoryStepResult.
                        deltaCandidateObjective, // Supply the TrajectoryStepResult instance constructed for this argument.
                    ResultingObjective: // Set the resulting objective input explicitly for TrajectoryStepResult.
                        accepted // Use the acceptance decision reached by this evaluation path.
                            ? deltaCandidateObjective // Use this value when the preceding condition holds.
                            : currentObjective, // Use this alternative when the preceding condition fails.
                    Quality: // Set the quality input explicitly for TrajectoryStepResult.
                        deltaContext.Quality); // Return the result of this expression to the caller.
        } // Rejoin the enclosing operation after handling this condition.

        TSolution candidate = // Compute the candidate solution once for the operations that follow.
            _solutionCloner( // Compute the candidate solution using the operation and inputs below.
                in solution); // Pass the solution representation to _solutionCloner.

        _moveOperator.Apply( // Apply the prepared operation through Apply at this point.
            ref candidate, // Pass the candidate solution to the update or repair operation.
            in move); // Pass move by read-only reference to Apply.

        cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

        double candidateObjective = // Compute the proposed candidate objective once for the operations that follow.
            _objectiveEvaluator( // Compute the proposed candidate objective using the operation and inputs below.
                in candidate); // Pass the candidate solution to _objectiveEvaluator.

        var fullContext = // Keep the full context local to the operation that uses it below.
            new TrajectoryAcceptanceContext( // Construct the value used for full context before invoking its consumers.
                sense, // Pass the objective direction to TrajectoryAcceptanceContext.
                iteration, // Pass the current iteration index to TrajectoryAcceptanceContext.
                currentObjective, // Pass the incumbent objective to TrajectoryAcceptanceContext.
                candidateObjective, // Pass the proposed candidate objective to TrajectoryAcceptanceContext.
                bestObjective); // Pass the best objective recorded so far to TrajectoryAcceptanceContext.

        bool fullAccepted = // Keep the full accepted local to the operation that uses it below.
            _acceptancePolicy.ShouldAccept( // Compute full accepted from the inputs supplied in the following call.
                in fullContext, // Pass fullContext by read-only reference to ShouldAccept.
                random); // Pass the caller's random stream to ShouldAccept.

        if (fullAccepted) // Use the full accepted flag to select this path.
        { // Keep the work that depends on this condition within the guarded path.
            solution = // Update the solution representation for the current search step.
                candidate; // Use this value for the solution update.
        } // Rejoin the enclosing operation after handling this condition.

        return // Package this path's result using TrajectoryStepResult.
            new TrajectoryStepResult( // Compute the value returned to the caller at this exit point.
                Accepted: fullAccepted, // Set the accepted input explicitly for TrajectoryStepResult.
                UsedDeltaEvaluation: false, // Set the used delta evaluation input explicitly for TrajectoryStepResult.
                MoveApplied: true, // Set the move applied input explicitly for TrajectoryStepResult.
                MoveUndone: false, // Set the move undone input explicitly for TrajectoryStepResult.
                PreviousObjective: // Pass the incumbent objective to TrajectoryStepResult.
                    currentObjective, // Supply the TrajectoryStepResult instance constructed for this argument.
                CandidateObjective: // Pass the proposed candidate objective to TrajectoryStepResult.
                    candidateObjective, // Supply the TrajectoryStepResult instance constructed for this argument.
                ResultingObjective: // Set the resulting objective input explicitly for TrajectoryStepResult.
                    fullAccepted // Use the acceptance decision after the complete objective evaluation.
                        ? candidateObjective // Use this value when the preceding condition holds.
                        : currentObjective, // Use this alternative when the preceding condition fails.
                Quality: // Set the quality input explicitly for TrajectoryStepResult.
                    fullContext.Quality); // Return the result of this expression to the caller.
    } // End Execute after resolving its result or failure path.
} // End the scope of the members that make up ClonedTrajectoryStepExecutor.