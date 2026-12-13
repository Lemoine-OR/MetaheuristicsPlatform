using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods; // Use the shared neighborhood definition and candidate enumeration contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory.Moves; // Use the platform contracts for proposing, evaluating, and applying moves.

namespace MetaheuristicsPlatform.Algorithms.Neighborhood; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Neighborhood namespace.

/// <summary>
/// Allocation-free move local search supporting first- and best-improvement selection.
/// Candidate objectives use exact deltas when available and reversible apply/evaluate/undo otherwise.
/// </summary>
public sealed class MoveLocalSearchProcedure< // Keep the state and operations for MoveLocalSearchProcedure together.
    TSolution, // Keep the implementation generic over TSolution.
    TMove, // Keep the implementation generic over TMove.
    TUndo, // Keep the implementation generic over TUndo.
    TEnumerator> : ILocalSearchProcedure<TSolution> // Keep the implementation generic over TEnumerator.
    where TEnumerator : struct, INeighborhoodEnumerator<TMove> // Require TEnumerator to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for MoveLocalSearchProcedure within this type.
    private readonly IEnumeratedNeighborhood<TSolution, TMove, TEnumerator> _neighborhood; // Keep the neighborhood as state owned by this type.
    private readonly IReversibleMoveOperator<TSolution, TMove, TUndo> _moveOperator; // Keep the move operator as state owned by this type.
    private readonly IMoveObjectiveDeltaEvaluator<TSolution, TMove>? _deltaEvaluator; // Keep the delta evaluator as state owned by this type.
    private readonly IMoveApplicability<TSolution, TMove>? _moveApplicability; // Keep the move applicability as state owned by this type.
    private readonly LocalSearchSelectionPolicy _selectionPolicy; // Keep the selection policy as state owned by this type.
    private readonly int _maximumAcceptedMoves; // Keep the maximum accepted moves as state owned by this type.

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="neighborhood">Neighborhood used to produce moves from the current solution.</param>
    /// <param name="moveOperator">Operator responsible for applying a proposed move.</param>
    /// <param name="selectionPolicy">Policy used to choose a move from the available proposals.</param>
    /// <param name="deltaEvaluator">Optional evaluator for objective changes attributable to a move.</param>
    /// <param name="moveApplicability">Optional predicate that determines whether a move can be applied.</param>
    /// <param name="maximumAcceptedMoves">Limit on moves accepted by the local search procedure.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public MoveLocalSearchProcedure( // Initializes the component with the supplied settings.
        IEnumeratedNeighborhood<TSolution, TMove, TEnumerator> neighborhood, // Neighborhood used to produce moves from the current solution.
        IReversibleMoveOperator<TSolution, TMove, TUndo> moveOperator, // Operator responsible for applying a proposed move.
        LocalSearchSelectionPolicy selectionPolicy, // Policy used to choose a move from the available proposals.
        IMoveObjectiveDeltaEvaluator<TSolution, TMove>? deltaEvaluator = null, // Optional evaluator for objective changes attributable to a move.
        IMoveApplicability<TSolution, TMove>? moveApplicability = null, // Optional predicate that determines whether a move can be applied.
        int maximumAcceptedMoves = int.MaxValue) // Limit on moves accepted by the local search procedure.
    { // Establish the initial state of MoveLocalSearchProcedure.
        _neighborhood = neighborhood ?? throw new ArgumentNullException(nameof(neighborhood)); // Set the neighborhood for later work on this path.
        _moveOperator = moveOperator ?? throw new ArgumentNullException(nameof(moveOperator)); // Set the move operator for later work on this path.

        if (!Enum.IsDefined(selectionPolicy)) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(selectionPolicy)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (maximumAcceptedMoves <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(maximumAcceptedMoves)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        _selectionPolicy = selectionPolicy; // Set the selection policy for later work on this path.
        _deltaEvaluator = deltaEvaluator; // Set the delta evaluator for later work on this path.
        _moveApplicability = moveApplicability; // Set the move applicability for later work on this path.
        _maximumAcceptedMoves = maximumAcceptedMoves; // Set the maximum accepted moves for later work on this path.
    } // Complete MoveLocalSearchProcedure construction after its initialization steps.

    /// <summary>Applies the configured local improvement to the candidate.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <param name="currentFitness">The objective already recorded for the incumbent.</param>
    /// <param name="context">Search state used by this operation.</param>
    /// <param name="solutionCloner">The policy for copying candidate solutions.</param>
    /// <param name="cancellationToken">Token the operation may observe for cancellation.</param>
    /// <returns>The result of the improvement procedure.</returns>
    public LocalSearchProcedureResult Improve( // Applies the configured local improvement to the candidate.
        ref TSolution solution, // Solution passed to the operation.
        double currentFitness, // The objective already recorded for the incumbent.
        OptimizationContext<TSolution> context, // Search state used by this operation.
        ISolutionCloner<TSolution> solutionCloner, // The policy for copying candidate solutions.
        CancellationToken cancellationToken) // Token the operation may observe for cancellation.
    { // Prepare the local state needed to produce the result of Improve.
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.

        long acceptedMoves = 0; // Initialize the accepted-move count before accumulating contributions.

        while (acceptedMoves < _maximumAcceptedMoves) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            TEnumerator enumerator = _neighborhood.GetEnumerator(in solution); // Keep the enumerator local to the operation that uses it below.
            bool selected = false; // Keep the selected local to the operation that uses it below.
            TMove selectedMove = default!; // Keep the selected move local to the operation that uses it below.
            double selectedFitness = currentFitness; // Keep the selected fitness local to the operation that uses it below.
            long selectedEvaluationIndex = 0; // Record the selected evaluation index for later lookup or update.

            while (enumerator.MoveNext(out TMove move)) // Recheck the continuation condition before performing another pass.
            { // Perform one pass while the loop condition still permits progress.
                cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

                if (_moveApplicability is not null && // Require all the stated predicates before taking this branch.
                    !_moveApplicability.IsApplicable(in solution, in move)) // Require this additional condition before taking the guarded path.
                { // Exclude the current entry from the rest of this iteration.
                    continue; // Leave this entry out of the remaining work for the current pass.
                } // Process only entries that survive this filter.

                double candidateFitness = EvaluateCandidate( // Compute the proposed fitness once for the operations that follow.
                    context.Problem, // Use context's problem as an input to EvaluateCandidate.
                    ref solution, // Supply the solution representation to the evaluation operation.
                    currentFitness, // Supply the current fitness to the evaluation operation.
                    in move); // Pass move by read-only reference to EvaluateCandidate.

                long evaluationIndex = // Record the evaluation index for later lookup or update.
                    context.RegisterExternalProbeEvaluation(candidateFitness); // Use the result of RegisterExternalProbeEvaluation as the evaluation index for subsequent work.

                StoppingDecision probeStop = context.EvaluateStopping(); // Keep the probe stop local to the operation that uses it below.
                if (probeStop.ShouldStop) // Use the configured stopping decision before performing more search work.
                { // Honor the current stop decision before attempting more search work.
                    return new LocalSearchProcedureResult( // Return the local-search outcome and its accounting through the common result contract.
                        currentFitness, // Pass the current fitness to LocalSearchProcedureResult.
                        acceptedMoves, // Pass the accepted-move count to LocalSearchProcedureResult.
                        localOptimum: false, // Set the local optimum input explicitly for LocalSearchProcedureResult.
                        probeStop); // Supply probeStop as input 4 to LocalSearchProcedureResult.
                } // Keep the termination handling within the positive stop branch.

                if (!context.Problem.Sense.IsBetter(candidateFitness, currentFitness)) // Handle the case rejected by the predicate.
                { // Enter the replacement path only for a better objective under the configured sense.
                    continue; // Leave this entry out of the remaining work for the current pass.
                } // Keep the improvement update within the successful comparison branch.

                if (_selectionPolicy == LocalSearchSelectionPolicy.FirstImprovement) // Apply the case that requires these values to match.
                { // Keep the work that depends on this condition within the guarded path.
                    selected = true; // Set the selected for later work on this path.
                    selectedMove = move; // Set the selected move for later work on this path.
                    selectedFitness = candidateFitness; // Set the selected fitness for later work on this path.
                    selectedEvaluationIndex = evaluationIndex; // Set the selected evaluation index for later work on this path.
                    break; // End the current traversal once this branch establishes its outcome.
                } // Rejoin the enclosing operation after handling this condition.

                if (!selected || // Take this branch when any of the stated alternatives holds.
                    context.Problem.Sense.IsBetter(candidateFitness, selectedFitness)) // Allow this alternative condition to satisfy the check.
                { // Enter the replacement path only for a better objective under the configured sense.
                    selected = true; // Set the selected for later work on this path.
                    selectedMove = move; // Set the selected move for later work on this path.
                    selectedFitness = candidateFitness; // Set the selected fitness for later work on this path.
                    selectedEvaluationIndex = evaluationIndex; // Set the selected evaluation index for later work on this path.
                } // Keep the improvement update within the successful comparison branch.
            } // Return to the condition before attempting another pass.

            if (!selected) // Handle the case rejected by the predicate.
            { // Resolve this case immediately instead of running the rest of the operation.
                return new LocalSearchProcedureResult( // Return the local-search outcome and its accounting through the common result contract.
                    currentFitness, // Pass the current fitness to LocalSearchProcedureResult.
                    acceptedMoves, // Pass the accepted-move count to LocalSearchProcedureResult.
                    localOptimum: true, // Set the local optimum input explicitly for LocalSearchProcedureResult.
                    StoppingDecision.Continue("LocalOptimum")); // Use the value computed by Continue as an input to LocalSearchProcedureResult.
            } // Continue into the remaining work only when this early-return condition does not hold.

            _moveOperator.Apply(ref solution, in selectedMove); // Apply the prepared operation through Apply at this point.
            currentFitness = selectedFitness; // Update the current fitness for the current search step.
            acceptedMoves++; // Advance the accepted-move count after accounting for the current item.

            if (context.WouldImprove(currentFitness)) // Use the predicate's outcome to decide whether to enter the guarded work.
            { // Keep the work that depends on this condition within the guarded path.
                TSolution snapshot = solutionCloner.Clone(solution); // Keep the snapshot local to the operation that uses it below.
                context.PromoteOwnedExternalProbeSnapshot( // Perform the promote owned external probe snapshot operation before continuing with this path.
                    snapshot, // Supply snapshot as input 1 to PromoteOwnedExternalProbeSnapshot.
                    currentFitness, // Pass the current fitness to PromoteOwnedExternalProbeSnapshot.
                    selectedEvaluationIndex); // Use the current selected evaluation index for PromoteOwnedExternalProbeSnapshot.
            } // Rejoin the enclosing operation after handling this condition.

            context.CompleteIteration(currentFitness); // Perform the complete iteration operation before continuing with this path.

            StoppingDecision stepStop = context.EvaluateStopping(); // Keep the step stop local to the operation that uses it below.
            if (stepStop.ShouldStop) // Use the configured stopping decision before performing more search work.
            { // Honor the current stop decision before attempting more search work.
                return new LocalSearchProcedureResult( // Return the local-search outcome and its accounting through the common result contract.
                    currentFitness, // Pass the current fitness to LocalSearchProcedureResult.
                    acceptedMoves, // Pass the accepted-move count to LocalSearchProcedureResult.
                    localOptimum: false, // Set the local optimum input explicitly for LocalSearchProcedureResult.
                    stepStop); // Supply stepStop as input 4 to LocalSearchProcedureResult.
            } // Keep the termination handling within the positive stop branch.
        } // Return to the condition before attempting another pass.

        return new LocalSearchProcedureResult( // Return the local-search outcome and its accounting through the common result contract.
            currentFitness, // Pass the current fitness to LocalSearchProcedureResult.
            acceptedMoves, // Pass the accepted-move count to LocalSearchProcedureResult.
            localOptimum: false, // Set the local optimum input explicitly for LocalSearchProcedureResult.
            StoppingDecision.Continue("MaximumAcceptedMoves")); // Use the value computed by Continue as an input to LocalSearchProcedureResult.
    } // End Improve after resolving its result or failure path.

    private double EvaluateCandidate( // Expose the result of evaluate candidate through the double contract.
        IOptimizationProblem<TSolution> problem, // Use the problem definition supplied by the caller.
        ref TSolution solution, // Allow this operation to update the caller's incumbent solution reference or value.
        double currentFitness, // Receive the recorded score of the current candidate before proposing an update.
        in TMove move) // Receive the move through the TMove contract.
    { // Keep the evaluation state and temporary results scoped to this call.
        if (_deltaEvaluator is not null && // Require all the stated predicates before taking this branch.
            _deltaEvaluator.TryEvaluateCandidateObjective( // Require this additional condition before taking the guarded path.
                in solution, // Pass the solution representation to TryEvaluateCandidateObjective.
                currentFitness, // Pass the current fitness to TryEvaluateCandidateObjective.
                in move, // Pass the existing move by read-only reference without copying its representation.
                out double candidateFitness)) // Receive the candidate fitness produced by TryEvaluateCandidateObjective in this scope.
        { // Resolve this case immediately instead of running the rest of the operation.
            return candidateFitness; // Return the proposed fitness to the caller.
        } // Continue into the remaining work only when this early-return condition does not hold.

        TUndo undo = _moveOperator.CaptureUndo(in solution, in move); // Keep the undo local to the operation that uses it below.
        _moveOperator.Apply(ref solution, in move); // Apply the prepared operation through Apply at this point.

        try // Run the operation under its associated recovery or cleanup policy.
        { // Protect this work with the cleanup that follows.
            return problem.Evaluate(solution); // Return the result produced by Evaluate directly to the caller.
        } // Leave the protected operation through its cleanup path.
        finally // Run this cleanup on both normal exit and exceptional exit.
        { // Enter the cleanup path on both normal and exceptional exit.
            _moveOperator.Undo(ref solution, in move, in undo); // Perform the undo operation before continuing with this path.
        } // Complete cleanup before control leaves the protected operation.
    } // Finish this evaluation path before returning control to the caller.
} // End the scope of the members that make up MoveLocalSearchProcedure.
