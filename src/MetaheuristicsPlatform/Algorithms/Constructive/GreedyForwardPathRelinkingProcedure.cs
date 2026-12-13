using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods; // Use the shared neighborhood definition and candidate enumeration contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory.Moves; // Use the platform contracts for proposing, evaluating, and applying moves.

namespace MetaheuristicsPlatform.Algorithms.Constructive; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Constructive namespace.

/// <summary>
/// Greedy forward path relinking between an initiating solution and a guiding solution.
/// At each path position, all target-directed moves are probed and the best objective move
/// is selected. Objective deltas are used when an exact evaluator is supplied; otherwise
/// candidates are evaluated through reversible apply/evaluate/undo.
/// </summary>
public sealed class GreedyForwardPathRelinkingProcedure< // Keep the state and operations for GreedyForwardPathRelinkingProcedure together.
    TSolution, // Keep the implementation generic over TSolution.
    TMove, // Keep the implementation generic over TMove.
    TUndo, // Keep the implementation generic over TUndo.
    TEnumerator> : IPathRelinkingProcedure<TSolution> // Keep the implementation generic over TEnumerator.
    where TEnumerator : struct, INeighborhoodEnumerator<TMove> // Require TEnumerator to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for GreedyForwardPathRelinkingProcedure within this type.
    private readonly IPathRelinkingNeighborhood<TSolution, TMove, TEnumerator> _neighborhood; // Keep the neighborhood as state owned by this type.
    private readonly IPathRelinkingDistance<TSolution> _distance; // Keep the distance as state owned by this type.
    private readonly IReversibleMoveOperator<TSolution, TMove, TUndo> _moveOperator; // Keep the move operator as state owned by this type.
    private readonly IMoveObjectiveDeltaEvaluator<TSolution, TMove>? _deltaEvaluator; // Keep the delta evaluator as state owned by this type.

    /// <summary>Creates the canonical greedy forward path-relinking procedure.</summary>
    public GreedyForwardPathRelinkingProcedure( // Creates the canonical greedy forward path-relinking procedure.
        IPathRelinkingNeighborhood<TSolution, TMove, TEnumerator> neighborhood, // Receive the neighborhood through the IPathRelinkingNeighborhood<TSolution, TMove, TEnumerator> contract.
        IPathRelinkingDistance<TSolution> distance, // Use the computed distance supplied by the caller.
        IReversibleMoveOperator<TSolution, TMove, TUndo> moveOperator, // Receive the move operator through the IReversibleMoveOperator<TSolution, TMove, TUndo> contract.
        IMoveObjectiveDeltaEvaluator<TSolution, TMove>? deltaEvaluator = null) // Receive the delta evaluator through the IMoveObjectiveDeltaEvaluator<TSolution, TMove>? contract.
    { // Establish the initial state of GreedyForwardPathRelinkingProcedure.
        _neighborhood = // Set the neighborhood for later work on this path.
            neighborhood ?? throw new ArgumentNullException(nameof(neighborhood)); // Compute the next neighborhood from the following expression.
        _distance = // Update the computed distance for the current search step.
            distance ?? throw new ArgumentNullException(nameof(distance)); // Compute the next distance from the following expression.
        _moveOperator = // Set the move operator for later work on this path.
            moveOperator ?? throw new ArgumentNullException(nameof(moveOperator)); // Compute the next move operator from the following expression.
        _deltaEvaluator = deltaEvaluator; // Set the delta evaluator for later work on this path.
    } // Complete GreedyForwardPathRelinkingProcedure construction after its initialization steps.

    /// <inheritdoc />
    public PathRelinkingProcedureResult<TSolution> Relink( // Expose the result of relink through the PathRelinkingProcedureResult<TSolution> contract.
        in TSolution initiatingSolution, // Receive the initiating solution through the TSolution contract.
        double initiatingFitness, // Receive the initiating fitness through the double contract.
        in TSolution guidingSolution, // Receive the guiding solution through the TSolution contract.
        OptimizationContext<TSolution> context, // Use the context carrying run state and services supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        int maximumPathSteps, // Receive the maximum path steps through the int contract.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the local state needed to produce the result of Relink.
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.

        if (double.IsNaN(initiatingFitness)) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(initiatingFitness)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (maximumPathSteps <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(maximumPathSteps)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        TSolution current = // Compute the incumbent solution once for the operations that follow.
            solutionCloner.Clone(initiatingSolution); // Compute the incumbent solution using the operation and inputs below.

        double currentFitness = // Keep the current fitness local to the operation that uses it below.
            initiatingFitness; // Keep initiatingFitness as the initial current fitness for this operation.

        TSolution best = // Compute the best solution retained so far once for the operations that follow.
            solutionCloner.Clone(initiatingSolution); // Compute the best solution retained so far using the operation and inputs below.

        double bestFitness = // Keep the best fitness available while comparing subsequent candidates.
            initiatingFitness; // Keep initiatingFitness as the initial best fitness for this operation.

        int currentDistance = // Retain the current distance for the comparison or update below.
            GetValidatedDistance( // Compute current distance from the inputs supplied in the following call.
                in current, // Use the incumbent solution as an input to the comparison.
                in guidingSolution, // Pass guidingSolution by read-only reference to GetValidatedDistance.
                context.Problem); // Use context's problem as an input to GetValidatedDistance.

        int pathSteps = 0; // Keep the path steps local to the operation that uses it below.
        long candidateEvaluations = 0; // Initialize the number of candidate objective calls before accumulating contributions.

        while (currentDistance > 0 && // Recheck the continuation condition before performing another pass.
               pathSteps < maximumPathSteps) // Finish the continuation test before attempting the next pass.
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            TEnumerator enumerator = // Keep the enumerator local to the operation that uses it below.
                _neighborhood.GetEnumerator( // Compute enumerator from the inputs supplied in the following call.
                    in current, // Pass the incumbent solution to GetEnumerator.
                    in guidingSolution, // Pass guidingSolution by read-only reference to GetEnumerator.
                    context.Problem); // Use context's problem as an input to GetEnumerator.

            bool selected = false; // Keep the selected local to the operation that uses it below.
            TMove selectedMove = default!; // Keep the selected move local to the operation that uses it below.
            double selectedFitness = currentFitness; // Keep the selected fitness local to the operation that uses it below.
            long selectedEvaluationIndex = 0; // Record the selected evaluation index for later lookup or update.

            while (enumerator.MoveNext(out TMove move)) // Recheck the continuation condition before performing another pass.
            { // Perform one pass while the loop condition still permits progress.
                cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

                double candidateFitness = // Compute the proposed fitness once for the operations that follow.
                    EvaluateCandidate( // Compute the proposed fitness using the operation and inputs below.
                        context.Problem, // Use context's problem as an input to EvaluateCandidate.
                        ref current, // Supply the incumbent solution to the evaluation operation.
                        currentFitness, // Supply the current fitness to the evaluation operation.
                        in move); // Pass move by read-only reference to EvaluateCandidate.

                long evaluationIndex = // Record the evaluation index for later lookup or update.
                    context.RegisterExternalProbeEvaluation( // Compute evaluation index from the inputs supplied in the following call.
                        candidateFitness); // Pass the proposed fitness to RegisterExternalProbeEvaluation.

                candidateEvaluations++; // Advance the number of candidate objective calls after accounting for the current item.

                StoppingDecision probeStop = // Keep the probe stop local to the operation that uses it below.
                    context.EvaluateStopping(); // Use the result of EvaluateStopping as the probe stop for subsequent work.

                if (probeStop.ShouldStop) // Use the configured stopping decision before performing more search work.
                { // Honor the current stop decision before attempting more search work.
                    return new PathRelinkingProcedureResult<TSolution>( // Package this path's result using PathRelinkingProcedureResult<TSolution>.
                        best, // Pass the best solution retained so far to PathRelinkingProcedureResult<TSolution>.
                        bestFitness, // Pass the best objective recorded so far to PathRelinkingProcedureResult<TSolution>.
                        pathSteps, // Supply pathSteps as input 3 to PathRelinkingProcedureResult<TSolution>.
                        candidateEvaluations, // Pass the number of candidate objective calls to PathRelinkingProcedureResult<TSolution>.
                        ReachedGuidingSolution: false, // Set the reached guiding solution input explicitly for PathRelinkingProcedureResult<TSolution>.
                        probeStop); // Supply probeStop as input 6 to PathRelinkingProcedureResult<TSolution>.
                } // Keep the termination handling within the positive stop branch.

                if (!selected || // Take this branch when any of the stated alternatives holds.
                    context.Problem.Sense.IsBetter( // Allow this alternative condition to satisfy the check.
                        candidateFitness, // Pass the proposed fitness to IsBetter.
                        selectedFitness)) // Supply selectedFitness as input 2 to IsBetter.
                { // Enter the replacement path only for a better objective under the configured sense.
                    selected = true; // Set the selected for later work on this path.
                    selectedMove = move; // Set the selected move for later work on this path.
                    selectedFitness = candidateFitness; // Set the selected fitness for later work on this path.
                    selectedEvaluationIndex = evaluationIndex; // Set the selected evaluation index for later work on this path.
                } // Keep the improvement update within the successful comparison branch.
            } // Return to the condition before attempting another pass.

            if (!selected) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Path relinking has positive remaining distance but the domain " + // Include this value in the accumulated sum.
                    "neighborhood exposed no target-directed move."); // Include this value in the accumulated sum.
            } // Continue into the operation only when the guard permits it.

            _moveOperator.Apply( // Apply the prepared operation through Apply at this point.
                ref current, // Pass the incumbent solution to the update or repair operation.
                in selectedMove); // Pass selectedMove by read-only reference to Apply.

            int nextDistance = // Retain the next distance for the comparison or update below.
                GetValidatedDistance( // Compute next distance from the inputs supplied in the following call.
                    in current, // Use the incumbent solution as an input to the comparison.
                    in guidingSolution, // Pass guidingSolution by read-only reference to GetValidatedDistance.
                    context.Problem); // Use context's problem as an input to GetValidatedDistance.

            if (nextDistance >= currentDistance) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The selected path-relinking move did not strictly decrease " + // Include this value in the accumulated sum.
                    "the distance to the guiding solution."); // Include this value in the accumulated sum.
            } // Continue into the operation only when the guard permits it.

            currentDistance = nextDistance; // Set the current distance for later work on this path.
            currentFitness = selectedFitness; // Update the current fitness for the current search step.
            pathSteps++; // Advance the path steps after processing the current value.

            if (context.WouldImprove(currentFitness)) // Use the predicate's outcome to decide whether to enter the guarded work.
            { // Keep the work that depends on this condition within the guarded path.
                TSolution globalSnapshot = // Keep the global snapshot local to the operation that uses it below.
                    solutionCloner.Clone(current); // Capture a copy for use independently of subsequent updates.

                context.PromoteOwnedExternalProbeSnapshot( // Perform the promote owned external probe snapshot operation before continuing with this path.
                    globalSnapshot, // Supply globalSnapshot as input 1 to PromoteOwnedExternalProbeSnapshot.
                    currentFitness, // Pass the current fitness to PromoteOwnedExternalProbeSnapshot.
                    selectedEvaluationIndex); // Use the current selected evaluation index for PromoteOwnedExternalProbeSnapshot.
            } // Rejoin the enclosing operation after handling this condition.

            if (context.Problem.Sense.IsBetter( // Use the predicate's outcome to decide whether to enter the guarded work.
                    currentFitness, // Pass the current fitness to IsBetter.
                    bestFitness)) // Pass the best objective recorded so far to IsBetter.
            { // Enter the replacement path only for a better objective under the configured sense.
                best = // Update the best solution retained so far for the current search step.
                    solutionCloner.Clone(current); // Capture a copy for use independently of subsequent updates.
                bestFitness = // Update the best objective recorded so far for the current search step.
                    currentFitness; // Use this value for the best fitness update.
            } // Keep the improvement update within the successful comparison branch.

            StoppingDecision stepStop = // Keep the step stop local to the operation that uses it below.
                context.EvaluateStopping(); // Use the result of EvaluateStopping as the step stop for subsequent work.

            if (stepStop.ShouldStop) // Use the configured stopping decision before performing more search work.
            { // Honor the current stop decision before attempting more search work.
                return new PathRelinkingProcedureResult<TSolution>( // Package this path's result using PathRelinkingProcedureResult<TSolution>.
                    best, // Pass the best solution retained so far to PathRelinkingProcedureResult<TSolution>.
                    bestFitness, // Pass the best objective recorded so far to PathRelinkingProcedureResult<TSolution>.
                    pathSteps, // Supply pathSteps as input 3 to PathRelinkingProcedureResult<TSolution>.
                    candidateEvaluations, // Pass the number of candidate objective calls to PathRelinkingProcedureResult<TSolution>.
                    currentDistance == 0, // Supply the PathRelinkingProcedureResult<TSolution> instance constructed for this argument.
                    stepStop); // Supply stepStop as input 6 to PathRelinkingProcedureResult<TSolution>.
            } // Keep the termination handling within the positive stop branch.
        } // Return to the condition before attempting another pass.

        return new PathRelinkingProcedureResult<TSolution>( // Package this path's result using PathRelinkingProcedureResult<TSolution>.
            best, // Pass the best solution retained so far to PathRelinkingProcedureResult<TSolution>.
            bestFitness, // Pass the best objective recorded so far to PathRelinkingProcedureResult<TSolution>.
            pathSteps, // Supply pathSteps as input 3 to PathRelinkingProcedureResult<TSolution>.
            candidateEvaluations, // Pass the number of candidate objective calls to PathRelinkingProcedureResult<TSolution>.
            currentDistance == 0, // Supply the PathRelinkingProcedureResult<TSolution> instance constructed for this argument.
            StoppingDecision.Continue( // Use the value computed by Continue as an input to PathRelinkingProcedureResult<TSolution>.
                currentDistance == 0 // Select the argument value according to the condition of this call path.
                    ? "PathRelinkingReachedGuide" // Use this value when the preceding condition holds.
                    : "MaximumPathSteps")); // Use this alternative when the preceding condition fails.
    } // End Relink after resolving its result or failure path.

    private int GetValidatedDistance( // Expose the result of get validated distance through the int contract.
        in TSolution first, // Receive the first through the TSolution contract.
        in TSolution second, // Receive the second through the TSolution contract.
        IOptimizationProblem<TSolution> problem) // Use the problem definition supplied by the caller.
    { // Resolve the requested value from the available inputs and state.
        int distance = // Compute the computed distance once for the operations that follow.
            _distance.GetDistance( // Compute the computed distance using the operation and inputs below.
                in first, // Pass first by read-only reference to GetDistance.
                in second, // Pass second by read-only reference to GetDistance.
                problem); // Use the problem definition as an input to the comparison.

        if (distance < 0) // Handle a negative value for the computed distance.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Path-relinking distance must be non-negative."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        return distance; // Return the distance after accumulating the contributions from the compared inputs.
    } // End the lookup after resolving the requested value or its failure path.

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
        { // Keep the work that depends on this condition within the guarded path.
            if (double.IsNaN(candidateFitness)) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The path-relinking delta evaluator returned NaN."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Continue into the operation only when the guard permits it.

            return candidateFitness; // Return the proposed fitness to the caller.
        } // Rejoin the enclosing operation after handling this condition.

        TUndo undo = // Keep the undo local to the operation that uses it below.
            _moveOperator.CaptureUndo( // Compute undo from the inputs supplied in the following call.
                in solution, // Pass the solution representation to CaptureUndo.
                in move); // Pass move by read-only reference to CaptureUndo.

        _moveOperator.Apply( // Apply the prepared operation through Apply at this point.
            ref solution, // Pass the solution representation to the update or repair operation.
            in move); // Pass move by read-only reference to Apply.

        try // Run the operation under its associated recovery or cleanup policy.
        { // Protect this work with the cleanup that follows.
            double evaluatedFitness = // Keep the evaluated fitness local to the operation that uses it below.
                problem.Evaluate(solution); // Use the result of Evaluate as the evaluated fitness for subsequent work.

            if (double.IsNaN(evaluatedFitness)) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The objective returned NaN during path relinking."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Continue into the operation only when the guard permits it.

            return evaluatedFitness; // Pass the resulting evaluated fitness back to the caller.
        } // Leave the protected operation through its cleanup path.
        finally // Run this cleanup on both normal exit and exceptional exit.
        { // Enter the cleanup path on both normal and exceptional exit.
            _moveOperator.Undo( // Perform the undo operation before continuing with this path.
                ref solution, // Pass the solution representation to Undo.
                in move, // Pass the existing move by read-only reference without copying its representation.
                in undo); // Pass undo by read-only reference to Undo.
        } // Complete cleanup before control leaves the protected operation.
    } // Finish this evaluation path before returning control to the caller.
} // End the scope of the members that make up GreedyForwardPathRelinkingProcedure.