using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods;
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory.Moves;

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
        IPathRelinkingDistance<TSolution> distance,
        IReversibleMoveOperator<TSolution, TMove, TUndo> moveOperator,
        IMoveObjectiveDeltaEvaluator<TSolution, TMove>? deltaEvaluator = null)
    { // Establish the initial state of GreedyForwardPathRelinkingProcedure.
        _neighborhood =
            neighborhood ?? throw new ArgumentNullException(nameof(neighborhood));
        _distance =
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
        OptimizationContext<TSolution> context,
        ISolutionCloner<TSolution> solutionCloner,
        int maximumPathSteps,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    {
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

        TSolution current =
            solutionCloner.Clone(initiatingSolution);

        double currentFitness =
            initiatingFitness;

        TSolution best =
            solutionCloner.Clone(initiatingSolution);

        double bestFitness =
            initiatingFitness;

        int currentDistance =
            GetValidatedDistance(
                in current,
                in guidingSolution,
                context.Problem);

        int pathSteps = 0;
        long candidateEvaluations = 0;

        while (currentDistance > 0 &&
               pathSteps < maximumPathSteps)
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            TEnumerator enumerator =
                _neighborhood.GetEnumerator(
                    in current,
                    in guidingSolution,
                    context.Problem);

            bool selected = false;
            TMove selectedMove = default!;
            double selectedFitness = currentFitness;
            long selectedEvaluationIndex = 0;

            while (enumerator.MoveNext(out TMove move))
            { // Perform one pass while the loop condition still permits progress.
                cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

                double candidateFitness =
                    EvaluateCandidate(
                        context.Problem,
                        ref current,
                        currentFitness,
                        in move);

                long evaluationIndex =
                    context.RegisterExternalProbeEvaluation(
                        candidateFitness);

                candidateEvaluations++;

                StoppingDecision probeStop =
                    context.EvaluateStopping();

                if (probeStop.ShouldStop)
                {
                    return new PathRelinkingProcedureResult<TSolution>(
                        best,
                        bestFitness,
                        pathSteps,
                        candidateEvaluations,
                        ReachedGuidingSolution: false,
                        probeStop);
                }

                if (!selected ||
                    context.Problem.Sense.IsBetter(
                        candidateFitness,
                        selectedFitness))
                {
                    selected = true;
                    selectedMove = move;
                    selectedFitness = candidateFitness;
                    selectedEvaluationIndex = evaluationIndex;
                }
            } // Return to the condition before attempting another pass.

            if (!selected)
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Path relinking has positive remaining distance but the domain " +
                    "neighborhood exposed no target-directed move.");
            } // Continue into the operation only when the guard permits it.

            _moveOperator.Apply(
                ref current,
                in selectedMove);

            int nextDistance =
                GetValidatedDistance(
                    in current,
                    in guidingSolution,
                    context.Problem);

            if (nextDistance >= currentDistance)
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The selected path-relinking move did not strictly decrease " +
                    "the distance to the guiding solution.");
            } // Continue into the operation only when the guard permits it.

            currentDistance = nextDistance;
            currentFitness = selectedFitness;
            pathSteps++;

            if (context.WouldImprove(currentFitness))
            {
                TSolution globalSnapshot =
                    solutionCloner.Clone(current);

                context.PromoteOwnedExternalProbeSnapshot(
                    globalSnapshot,
                    currentFitness,
                    selectedEvaluationIndex);
            }

            if (context.Problem.Sense.IsBetter(
                    currentFitness,
                    bestFitness))
            {
                best =
                    solutionCloner.Clone(current);
                bestFitness =
                    currentFitness;
            }

            StoppingDecision stepStop =
                context.EvaluateStopping();

            if (stepStop.ShouldStop)
            {
                return new PathRelinkingProcedureResult<TSolution>(
                    best,
                    bestFitness,
                    pathSteps,
                    candidateEvaluations,
                    currentDistance == 0,
                    stepStop);
            }
        } // Return to the condition before attempting another pass.

        return new PathRelinkingProcedureResult<TSolution>(
            best,
            bestFitness,
            pathSteps,
            candidateEvaluations,
            currentDistance == 0,
            StoppingDecision.Continue(
                currentDistance == 0
                    ? "PathRelinkingReachedGuide"
                    : "MaximumPathSteps"));
    }

    private int GetValidatedDistance(
        in TSolution first,
        in TSolution second,
        IOptimizationProblem<TSolution> problem)
    {
        int distance =
            _distance.GetDistance(
                in first,
                in second,
                problem);

        if (distance < 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Path-relinking distance must be non-negative.");
        } // Continue into the operation only when the guard permits it.

        return distance; // Return the distance after accumulating the contributions from the compared inputs.
    }

    private double EvaluateCandidate(
        IOptimizationProblem<TSolution> problem,
        ref TSolution solution,
        double currentFitness,
        in TMove move)
    { // Keep the evaluation state and temporary results scoped to this call.
        if (_deltaEvaluator is not null &&
            _deltaEvaluator.TryEvaluateCandidateObjective(
                in solution,
                currentFitness,
                in move,
                out double candidateFitness))
        {
            if (double.IsNaN(candidateFitness))
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The path-relinking delta evaluator returned NaN.");
            } // Continue into the operation only when the guard permits it.

            return candidateFitness;
        }

        TUndo undo =
            _moveOperator.CaptureUndo(
                in solution,
                in move);

        _moveOperator.Apply(
            ref solution,
            in move);

        try
        { // Protect this work with the cleanup that follows.
            double evaluatedFitness =
                problem.Evaluate(solution);

            if (double.IsNaN(evaluatedFitness))
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The objective returned NaN during path relinking.");
            } // Continue into the operation only when the guard permits it.

            return evaluatedFitness;
        } // Leave the protected operation through its cleanup path.
        finally
        { // Enter the cleanup path on both normal and exceptional exit.
            _moveOperator.Undo(
                ref solution,
                in move,
                in undo);
        } // Complete cleanup before control leaves the protected operation.
    } // Finish this evaluation path before returning control to the caller.
} // End the scope of the members that make up GreedyForwardPathRelinkingProcedure.