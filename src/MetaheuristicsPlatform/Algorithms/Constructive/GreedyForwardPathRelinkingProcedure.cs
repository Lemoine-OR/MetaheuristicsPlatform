using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods; // Use the shared neighborhood definition and candidate enumeration contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory.Moves; // Use the platform contracts for proposing, evaluating, and applying moves.

namespace MetaheuristicsPlatform.Algorithms.Constructive;

/// <summary>
/// Greedy forward path relinking between an initiating solution and a guiding solution.
/// At each path position, all target-directed moves are probed and the best objective move
/// is selected. Objective deltas are used when an exact evaluator is supplied; otherwise
/// candidates are evaluated through reversible apply/evaluate/undo.
/// </summary>
public sealed class GreedyForwardPathRelinkingProcedure<
    TSolution,
    TMove,
    TUndo,
    TEnumerator> : IPathRelinkingProcedure<TSolution>
    where TEnumerator : struct, INeighborhoodEnumerator<TMove>
{ // Keep the implementation and owned state for GreedyForwardPathRelinkingProcedure within this type.
    private readonly IPathRelinkingNeighborhood<TSolution, TMove, TEnumerator> _neighborhood;
    private readonly IPathRelinkingDistance<TSolution> _distance;
    private readonly IReversibleMoveOperator<TSolution, TMove, TUndo> _moveOperator;
    private readonly IMoveObjectiveDeltaEvaluator<TSolution, TMove>? _deltaEvaluator;

    /// <summary>Creates the canonical greedy forward path-relinking procedure.</summary>
    public GreedyForwardPathRelinkingProcedure( // Creates the canonical greedy forward path-relinking procedure.
        IPathRelinkingNeighborhood<TSolution, TMove, TEnumerator> neighborhood,
        IPathRelinkingDistance<TSolution> distance, // Use the computed distance supplied by the caller.
        IReversibleMoveOperator<TSolution, TMove, TUndo> moveOperator,
        IMoveObjectiveDeltaEvaluator<TSolution, TMove>? deltaEvaluator = null)
    { // Establish the initial state of GreedyForwardPathRelinkingProcedure.
        _neighborhood =
            neighborhood ?? throw new ArgumentNullException(nameof(neighborhood));
        _distance = // Update the computed distance for the current search step.
            distance ?? throw new ArgumentNullException(nameof(distance));
        _moveOperator =
            moveOperator ?? throw new ArgumentNullException(nameof(moveOperator));
        _deltaEvaluator = deltaEvaluator;
    } // Complete GreedyForwardPathRelinkingProcedure construction after its initialization steps.

    /// <inheritdoc />
    public PathRelinkingProcedureResult<TSolution> Relink(
        in TSolution initiatingSolution,
        double initiatingFitness,
        in TSolution guidingSolution,
        OptimizationContext<TSolution> context, // Use the context carrying run state and services supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        int maximumPathSteps,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the local state needed to produce the result of Relink.
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.

        if (double.IsNaN(initiatingFitness))
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(initiatingFitness));
        } // Continue into the operation only when the guard permits it.

        if (maximumPathSteps <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(maximumPathSteps));
        } // Continue into the operation only when the guard permits it.

        TSolution current = // Compute the incumbent solution once for the operations that follow.
            solutionCloner.Clone(initiatingSolution); // Compute the incumbent solution using the operation and inputs below.

        double currentFitness =
            initiatingFitness;

        TSolution best = // Compute the best solution retained so far once for the operations that follow.
            solutionCloner.Clone(initiatingSolution); // Compute the best solution retained so far using the operation and inputs below.

        double bestFitness = // Keep the best fitness available while comparing subsequent candidates.
            initiatingFitness;

        int currentDistance = // Retain the current distance for the comparison or update below.
            GetValidatedDistance( // Compute current distance from the inputs supplied in the following call.
                in current, // Use the incumbent solution as an input to the comparison.
                in guidingSolution, // Pass guidingSolution by read-only reference to GetValidatedDistance.
                context.Problem);

        int pathSteps = 0;
        long candidateEvaluations = 0; // Initialize the number of candidate objective calls before accumulating contributions.

        while (currentDistance > 0 &&
               pathSteps < maximumPathSteps)
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            TEnumerator enumerator =
                _neighborhood.GetEnumerator( // Compute enumerator from the inputs supplied in the following call.
                    in current, // Pass the incumbent solution to GetEnumerator.
                    in guidingSolution, // Pass guidingSolution by read-only reference to GetEnumerator.
                    context.Problem);

            bool selected = false;
            TMove selectedMove = default!;
            double selectedFitness = currentFitness;
            long selectedEvaluationIndex = 0; // Record the selected evaluation index for later lookup or update.

            while (enumerator.MoveNext(out TMove move))
            { // Perform one pass while the loop condition still permits progress.
                cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

                double candidateFitness = // Compute the proposed fitness once for the operations that follow.
                    EvaluateCandidate( // Compute the proposed fitness using the operation and inputs below.
                        context.Problem,
                        ref current, // Supply the incumbent solution to the evaluation operation.
                        currentFitness, // Supply the current fitness to the evaluation operation.
                        in move); // Pass move by read-only reference to EvaluateCandidate.

                long evaluationIndex = // Record the evaluation index for later lookup or update.
                    context.RegisterExternalProbeEvaluation( // Compute evaluation index from the inputs supplied in the following call.
                        candidateFitness); // Pass the proposed fitness to RegisterExternalProbeEvaluation.

                candidateEvaluations++; // Advance the number of candidate objective calls after accounting for the current item.

                StoppingDecision probeStop =
                    context.EvaluateStopping();

                if (probeStop.ShouldStop)
                { // Honor the current stop decision before attempting more search work.
                    return new PathRelinkingProcedureResult<TSolution>( // Package this path's result using PathRelinkingProcedureResult<TSolution>.
                        best, // Pass the best solution retained so far to PathRelinkingProcedureResult<TSolution>.
                        bestFitness, // Pass the best objective recorded so far to PathRelinkingProcedureResult<TSolution>.
                        pathSteps,
                        candidateEvaluations, // Pass the number of candidate objective calls to PathRelinkingProcedureResult<TSolution>.
                        ReachedGuidingSolution: false, // Set the reached guiding solution input explicitly for PathRelinkingProcedureResult<TSolution>.
                        probeStop);
                } // Keep the termination handling within the positive stop branch.

                if (!selected ||
                    context.Problem.Sense.IsBetter(
                        candidateFitness, // Pass the proposed fitness to IsBetter.
                        selectedFitness))
                { // Enter the replacement path only for a better objective under the configured sense.
                    selected = true;
                    selectedMove = move;
                    selectedFitness = candidateFitness;
                    selectedEvaluationIndex = evaluationIndex;
                } // Keep the improvement update within the successful comparison branch.
            } // Return to the condition before attempting another pass.

            if (!selected)
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Path relinking has positive remaining distance but the domain " +
                    "neighborhood exposed no target-directed move.");
            } // Continue into the operation only when the guard permits it.

            _moveOperator.Apply(
                ref current, // Pass the incumbent solution to the update or repair operation.
                in selectedMove); // Pass selectedMove by read-only reference to Apply.

            int nextDistance = // Retain the next distance for the comparison or update below.
                GetValidatedDistance( // Compute next distance from the inputs supplied in the following call.
                    in current, // Use the incumbent solution as an input to the comparison.
                    in guidingSolution, // Pass guidingSolution by read-only reference to GetValidatedDistance.
                    context.Problem);

            if (nextDistance >= currentDistance)
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The selected path-relinking move did not strictly decrease " +
                    "the distance to the guiding solution.");
            } // Continue into the operation only when the guard permits it.

            currentDistance = nextDistance;
            currentFitness = selectedFitness; // Update the current fitness for the current search step.
            pathSteps++;

            if (context.WouldImprove(currentFitness))
            {
                TSolution globalSnapshot =
                    solutionCloner.Clone(current);

                context.PromoteOwnedExternalProbeSnapshot(
                    globalSnapshot,
                    currentFitness, // Pass the current fitness to PromoteOwnedExternalProbeSnapshot.
                    selectedEvaluationIndex); // Use the current selected evaluation index for PromoteOwnedExternalProbeSnapshot.
            }

            if (context.Problem.Sense.IsBetter(
                    currentFitness, // Pass the current fitness to IsBetter.
                    bestFitness)) // Pass the best objective recorded so far to IsBetter.
            { // Enter the replacement path only for a better objective under the configured sense.
                best = // Update the best solution retained so far for the current search step.
                    solutionCloner.Clone(current);
                bestFitness = // Update the best objective recorded so far for the current search step.
                    currentFitness;
            } // Keep the improvement update within the successful comparison branch.

            StoppingDecision stepStop =
                context.EvaluateStopping();

            if (stepStop.ShouldStop)
            { // Honor the current stop decision before attempting more search work.
                return new PathRelinkingProcedureResult<TSolution>( // Package this path's result using PathRelinkingProcedureResult<TSolution>.
                    best, // Pass the best solution retained so far to PathRelinkingProcedureResult<TSolution>.
                    bestFitness, // Pass the best objective recorded so far to PathRelinkingProcedureResult<TSolution>.
                    pathSteps,
                    candidateEvaluations, // Pass the number of candidate objective calls to PathRelinkingProcedureResult<TSolution>.
                    currentDistance == 0,
                    stepStop);
            } // Keep the termination handling within the positive stop branch.
        } // Return to the condition before attempting another pass.

        return new PathRelinkingProcedureResult<TSolution>( // Package this path's result using PathRelinkingProcedureResult<TSolution>.
            best, // Pass the best solution retained so far to PathRelinkingProcedureResult<TSolution>.
            bestFitness, // Pass the best objective recorded so far to PathRelinkingProcedureResult<TSolution>.
            pathSteps,
            candidateEvaluations, // Pass the number of candidate objective calls to PathRelinkingProcedureResult<TSolution>.
            currentDistance == 0,
            StoppingDecision.Continue(
                currentDistance == 0
                    ? "PathRelinkingReachedGuide"
                    : "MaximumPathSteps"));
    } // End Relink after resolving its result or failure path.

    private int GetValidatedDistance(
        in TSolution first,
        in TSolution second,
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
                "Path-relinking distance must be non-negative.");
        } // Continue into the operation only when the guard permits it.

        return distance; // Return the distance after accumulating the contributions from the compared inputs.
    } // End the lookup after resolving the requested value or its failure path.

    private double EvaluateCandidate(
        IOptimizationProblem<TSolution> problem, // Use the problem definition supplied by the caller.
        ref TSolution solution, // Allow this operation to update the caller's incumbent solution reference or value.
        double currentFitness, // Receive the recorded score of the current candidate before proposing an update.
        in TMove move)
    { // Keep the evaluation state and temporary results scoped to this call.
        if (_deltaEvaluator is not null &&
            _deltaEvaluator.TryEvaluateCandidateObjective(
                in solution, // Pass the solution representation to TryEvaluateCandidateObjective.
                currentFitness, // Pass the current fitness to TryEvaluateCandidateObjective.
                in move, // Pass the existing move by read-only reference without copying its representation.
                out double candidateFitness))
        {
            if (double.IsNaN(candidateFitness))
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The path-relinking delta evaluator returned NaN.");
            } // Continue into the operation only when the guard permits it.

            return candidateFitness; // Return the proposed fitness to the caller.
        }

        TUndo undo =
            _moveOperator.CaptureUndo( // Compute undo from the inputs supplied in the following call.
                in solution, // Pass the solution representation to CaptureUndo.
                in move); // Pass move by read-only reference to CaptureUndo.

        _moveOperator.Apply(
            ref solution, // Pass the solution representation to the update or repair operation.
            in move); // Pass move by read-only reference to Apply.

        try
        { // Protect this work with the cleanup that follows.
            double evaluatedFitness =
                problem.Evaluate(solution);

            if (double.IsNaN(evaluatedFitness))
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The objective returned NaN during path relinking.");
            } // Continue into the operation only when the guard permits it.

            return evaluatedFitness; // Pass the resulting evaluated fitness back to the caller.
        } // Leave the protected operation through its cleanup path.
        finally
        { // Enter the cleanup path on both normal and exceptional exit.
            _moveOperator.Undo(
                ref solution, // Pass the solution representation to Undo.
                in move, // Pass the existing move by read-only reference without copying its representation.
                in undo); // Pass undo by read-only reference to Undo.
        } // Complete cleanup before control leaves the protected operation.
    } // Finish this evaluation path before returning control to the caller.
} // End the scope of the members that make up GreedyForwardPathRelinkingProcedure.