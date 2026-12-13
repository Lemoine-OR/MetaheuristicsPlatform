using System.Buffers;
using System.Runtime.CompilerServices;
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods; // Use the shared neighborhood definition and candidate enumeration contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory.Moves; // Use the platform contracts for proposing, evaluating, and applying moves.

namespace MetaheuristicsPlatform.Algorithms.Constructive;

/// <summary>
/// Literature-backed advanced path-relinking engine supporting forward, backward,
/// back-and-forward and mixed directions, orthogonal path truncation, and canonical
/// greedy-randomized adaptive restricted candidate lists.
/// </summary>
public sealed class AdvancedPathRelinkingProcedure<
    TSolution,
    TMove,
    TUndo,
    TEnumerator> : IAdvancedPathRelinkingProcedure<TSolution>
    where TEnumerator : struct, INeighborhoodEnumerator<TMove>
{ // Keep the implementation and owned state for AdvancedPathRelinkingProcedure within this type.
    private readonly IPathRelinkingNeighborhood<TSolution, TMove, TEnumerator> _neighborhood;
    private readonly IPathRelinkingDistance<TSolution> _distance;
    private readonly IReversibleMoveOperator<TSolution, TMove, TUndo> _moveOperator;
    private readonly IMoveObjectiveDeltaEvaluator<TSolution, TMove>? _deltaEvaluator;

    /// <summary>Creates an advanced path-relinking engine.</summary>
    public AdvancedPathRelinkingProcedure( // Creates an advanced path-relinking engine.
        IPathRelinkingNeighborhood<TSolution, TMove, TEnumerator> neighborhood,
        IPathRelinkingDistance<TSolution> distance, // Use the computed distance supplied by the caller.
        IReversibleMoveOperator<TSolution, TMove, TUndo> moveOperator,
        IMoveObjectiveDeltaEvaluator<TSolution, TMove>? deltaEvaluator = null)
    { // Establish the initial state of AdvancedPathRelinkingProcedure.
        _neighborhood = neighborhood ?? throw new ArgumentNullException(nameof(neighborhood));
        _distance = distance ?? throw new ArgumentNullException(nameof(distance)); // Update the computed distance for the current search step.
        _moveOperator = moveOperator ?? throw new ArgumentNullException(nameof(moveOperator));
        _deltaEvaluator = deltaEvaluator;
    } // Complete AdvancedPathRelinkingProcedure construction after its initialization steps.

    /// <summary>
    /// Compatibility entry point preserving the v0.30.x greedy-forward behavior.
    /// </summary>
    public PathRelinkingProcedureResult<TSolution> Relink( // Compatibility entry point preserving the v0.30.x greedy-forward behavior.
        in TSolution initiatingSolution,
        double initiatingFitness,
        in TSolution guidingSolution,
        OptimizationContext<TSolution> context, // Use the context carrying run state and services supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        int maximumPathSteps,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the local state needed to produce the result of Relink.
        ValidateCommon(initiatingFitness, context, solutionCloner, maximumPathSteps);

        return RunDirectional( // Return the result of the operation configured by the following arguments.
            in initiatingSolution, // Pass initiatingSolution by read-only reference to RunDirectional.
            initiatingFitness,
            in guidingSolution, // Pass guidingSolution by read-only reference to RunDirectional.
            PathRelinkingMoveSelectionStrategy.Greedy,
            greedyRandomizedAlpha: 0.0, // Set the greedy randomized alpha input explicitly for RunDirectional.
            pathFraction: 1.0, // Set the path fraction input explicitly for RunDirectional.
            context, // Pass the context carrying run state and services to RunDirectional.
            solutionCloner, // Pass the solution snapshot policy to RunDirectional.
            maximumPathSteps,
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // End Relink after resolving its result or failure path.

    /// <inheritdoc />
    public PathRelinkingProcedureResult<TSolution> RelinkAdvanced(
        in TSolution initiatingSolution,
        double initiatingFitness,
        in TSolution guidingSolution,
        double guidingFitness,
        PathRelinkingExecutionOptions executionOptions, // Use the configured execution controls supplied by the caller.
        OptimizationContext<TSolution> context, // Use the context carrying run state and services supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        int maximumPathSteps,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the local state needed to produce the result of RelinkAdvanced.
        ValidateCommon(initiatingFitness, context, solutionCloner, maximumPathSteps);

        if (double.IsNaN(guidingFitness))
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(guidingFitness));
        } // Continue into the operation only when the guard permits it.

        executionOptions.Validate();

        return executionOptions.Direction switch
        { // Choose an outcome according to the incoming mode or category.
            PathRelinkingDirectionStrategy.Forward =>
                RunDirectional(
                    in initiatingSolution, // Pass initiatingSolution by read-only reference to RunDirectional.
                    initiatingFitness,
                    in guidingSolution, // Pass guidingSolution by read-only reference to RunDirectional.
                    executionOptions.MoveSelection,
                    executionOptions.GreedyRandomizedAlpha,
                    executionOptions.PathFraction,
                    context, // Pass the context carrying run state and services to RunDirectional.
                    solutionCloner, // Pass the solution snapshot policy to RunDirectional.
                    maximumPathSteps,
                    cancellationToken), // Pass the caller's cancellation signal to RunDirectional.

            PathRelinkingDirectionStrategy.Backward =>
                RunDirectional(
                    in guidingSolution, // Pass guidingSolution by read-only reference to RunDirectional.
                    guidingFitness,
                    in initiatingSolution, // Pass initiatingSolution by read-only reference to RunDirectional.
                    executionOptions.MoveSelection,
                    executionOptions.GreedyRandomizedAlpha,
                    executionOptions.PathFraction,
                    context, // Pass the context carrying run state and services to RunDirectional.
                    solutionCloner, // Pass the solution snapshot policy to RunDirectional.
                    maximumPathSteps,
                    cancellationToken), // Pass the caller's cancellation signal to RunDirectional.

            PathRelinkingDirectionStrategy.BackAndForward =>
                RunBackAndForward(
                    in initiatingSolution, // Pass initiatingSolution by read-only reference to RunBackAndForward.
                    initiatingFitness,
                    in guidingSolution, // Pass guidingSolution by read-only reference to RunBackAndForward.
                    guidingFitness,
                    executionOptions, // Pass the configured execution controls to RunBackAndForward.
                    context, // Pass the context carrying run state and services to RunBackAndForward.
                    solutionCloner, // Pass the solution snapshot policy to RunBackAndForward.
                    maximumPathSteps,
                    cancellationToken), // Pass the caller's cancellation signal to RunBackAndForward.

            PathRelinkingDirectionStrategy.Mixed =>
                RunMixed(
                    in initiatingSolution, // Pass initiatingSolution by read-only reference to RunMixed.
                    initiatingFitness,
                    in guidingSolution, // Pass guidingSolution by read-only reference to RunMixed.
                    guidingFitness,
                    executionOptions, // Pass the configured execution controls to RunMixed.
                    context, // Pass the context carrying run state and services to RunMixed.
                    solutionCloner, // Pass the solution snapshot policy to RunMixed.
                    maximumPathSteps,
                    cancellationToken), // Pass the caller's cancellation signal to RunMixed.

            _ => throw new ArgumentOutOfRangeException(nameof(executionOptions)) // Use this fallback for modes that have no more specific branch.
        };
    } // End RelinkAdvanced after resolving its result or failure path.

    private PathRelinkingProcedureResult<TSolution> RunBackAndForward(
        in TSolution initiatingSolution,
        double initiatingFitness,
        in TSolution guidingSolution,
        double guidingFitness,
        PathRelinkingExecutionOptions options, // Use the configured execution controls supplied by the caller.
        OptimizationContext<TSolution> context, // Use the context carrying run state and services supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        int maximumPathSteps,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the local state needed to produce the result of RunBackAndForward.
        PathRelinkingProcedureResult<TSolution> backward =
            RunDirectional( // Compute backward from the inputs supplied in the following call.
                in guidingSolution, // Pass guidingSolution by read-only reference to RunDirectional.
                guidingFitness,
                in initiatingSolution, // Pass initiatingSolution by read-only reference to RunDirectional.
                options.MoveSelection,
                options.GreedyRandomizedAlpha,
                options.PathFraction,
                context, // Pass the context carrying run state and services to RunDirectional.
                solutionCloner, // Pass the solution snapshot policy to RunDirectional.
                maximumPathSteps,
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        if (backward.StoppingDecision.ShouldStop)
        { // Honor the current stop decision before attempting more search work.
            return backward; // Pass the resulting backward back to the caller.
        } // Keep the termination handling within the positive stop branch.

        PathRelinkingProcedureResult<TSolution> forward =
            RunDirectional( // Compute forward from the inputs supplied in the following call.
                in initiatingSolution, // Pass initiatingSolution by read-only reference to RunDirectional.
                initiatingFitness,
                in guidingSolution, // Pass guidingSolution by read-only reference to RunDirectional.
                options.MoveSelection,
                options.GreedyRandomizedAlpha,
                options.PathFraction,
                context, // Pass the context carrying run state and services to RunDirectional.
                solutionCloner, // Pass the solution snapshot policy to RunDirectional.
                maximumPathSteps,
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        TSolution bestSolution;
        double bestFitness;

        if (context.Problem.Sense.IsBetter(backward.BestFitness, forward.BestFitness))
        { // Enter the replacement path only for a better objective under the configured sense.
            bestSolution = backward.BestSolution; // Update the best solution retained so far for the current search step.
            bestFitness = backward.BestFitness; // Update the best objective recorded so far for the current search step.
        } // Keep the improvement update within the successful comparison branch.
        else // Select the alternative path when the preceding guard does not hold.
        { // Handle the complementary case after the preceding condition failed.
            bestSolution = forward.BestSolution; // Update the best solution retained so far for the current search step.
            bestFitness = forward.BestFitness; // Update the best objective recorded so far for the current search step.
        } // Finish the alternative path before continuing.

        return new PathRelinkingProcedureResult<TSolution>( // Package this path's result using PathRelinkingProcedureResult<TSolution>.
            bestSolution, // Pass the best solution retained so far to PathRelinkingProcedureResult<TSolution>.
            bestFitness, // Pass the best objective recorded so far to PathRelinkingProcedureResult<TSolution>.
            backward.PathSteps + forward.PathSteps,
            backward.CandidateEvaluations + forward.CandidateEvaluations,
            backward.ReachedGuidingSolution && forward.ReachedGuidingSolution,
            forward.StoppingDecision.ShouldStop
                ? forward.StoppingDecision
                : StoppingDecision.Continue("BackAndForwardPathRelinkingCompleted"));
    } // End RunBackAndForward after resolving its result or failure path.

    private PathRelinkingProcedureResult<TSolution> RunDirectional(
        in TSolution startSolution,
        double startFitness,
        in TSolution targetSolution,
        PathRelinkingMoveSelectionStrategy moveSelection,
        double greedyRandomizedAlpha,
        double pathFraction,
        OptimizationContext<TSolution> context, // Use the context carrying run state and services supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        int maximumPathSteps,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the local state needed to produce the result of RunDirectional.
        TSolution current = solutionCloner.Clone(startSolution); // Compute the incumbent solution once for the operations that follow.
        double currentFitness = startFitness;
        TSolution best = solutionCloner.Clone(startSolution); // Compute the best solution retained so far once for the operations that follow.
        double bestFitness = startFitness; // Keep the best fitness available while comparing subsequent candidates.

        int currentDistance = // Retain the current distance for the comparison or update below.
            GetValidatedDistance(in current, in targetSolution, context.Problem);
        int initialDistance = currentDistance; // Retain the initial distance for the comparison or update below.
        int requiredReduction = RequiredReduction(initialDistance, pathFraction);

        int pathSteps = 0;
        long candidateEvaluations = 0; // Initialize the number of candidate objective calls before accumulating contributions.

        while (currentDistance > 0 &&
               pathSteps < maximumPathSteps &&
               initialDistance - currentDistance < requiredReduction)
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            MoveSelectionResult selected =
                SelectMove( // Compute selected from the inputs supplied in the following call.
                    ref current, // Use the incumbent solution when determining the next selection.
                    currentFitness, // Use the current fitness when determining the next selection.
                    in targetSolution, // Pass targetSolution by read-only reference to SelectMove.
                    moveSelection, // Carry the computed move selection into SelectMove.
                    greedyRandomizedAlpha, // Carry the computed greedy randomized alpha into SelectMove.
                    context, // Use the context carrying run state and services when determining the next selection.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            candidateEvaluations += selected.CandidateEvaluations; // Accumulate this contribution in the number of candidate objective calls.

            if (selected.StoppingDecision.ShouldStop)
            { // Honor the current stop decision before attempting more search work.
                return new PathRelinkingProcedureResult<TSolution>( // Package this path's result using PathRelinkingProcedureResult<TSolution>.
                    best, // Pass the best solution retained so far to PathRelinkingProcedureResult<TSolution>.
                    bestFitness, // Pass the best objective recorded so far to PathRelinkingProcedureResult<TSolution>.
                    pathSteps,
                    candidateEvaluations, // Pass the number of candidate objective calls to PathRelinkingProcedureResult<TSolution>.
                    false,
                    selected.StoppingDecision);
            } // Keep the termination handling within the positive stop branch.

            if (!selected.Selected)
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Path relinking has positive remaining distance but the domain " +
                    "neighborhood exposed no target-directed move.");
            } // Continue into the operation only when the guard permits it.

            TMove selectedMove = selected.Move;

            _moveOperator.Apply(ref current, in selectedMove);

            int nextDistance = // Retain the next distance for the comparison or update below.
                GetValidatedDistance(in current, in targetSolution, context.Problem);

            if (nextDistance >= currentDistance)
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The selected path-relinking move did not strictly decrease " +
                    "the distance to the guiding solution.");
            } // Continue into the operation only when the guard permits it.

            currentDistance = nextDistance;
            currentFitness = selected.Fitness; // Update the current fitness for the current search step.
            pathSteps++;

            PromoteVisitedProbe(
                in current, // Pass the incumbent solution to PromoteVisitedProbe.
                currentFitness, // Pass the current fitness to PromoteVisitedProbe.
                selected.EvaluationIndex,
                context, // Pass the context carrying run state and services to PromoteVisitedProbe.
                solutionCloner); // Pass the solution snapshot policy to PromoteVisitedProbe.

            if (context.Problem.Sense.IsBetter(currentFitness, bestFitness))
            { // Enter the replacement path only for a better objective under the configured sense.
                best = solutionCloner.Clone(current); // Update the best solution retained so far for the current search step.
                bestFitness = currentFitness; // Update the best objective recorded so far for the current search step.
            } // Keep the improvement update within the successful comparison branch.

            StoppingDecision stop = context.EvaluateStopping(); // Check whether the current evaluation counters or state require termination.
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return new PathRelinkingProcedureResult<TSolution>( // Package this path's result using PathRelinkingProcedureResult<TSolution>.
                    best, // Pass the best solution retained so far to PathRelinkingProcedureResult<TSolution>.
                    bestFitness, // Pass the best objective recorded so far to PathRelinkingProcedureResult<TSolution>.
                    pathSteps,
                    candidateEvaluations, // Pass the number of candidate objective calls to PathRelinkingProcedureResult<TSolution>.
                    currentDistance == 0,
                    stop); // Pass the checkpoint decision to PathRelinkingProcedureResult<TSolution>.
            } // Keep the early return scoped to a positive stop decision.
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
                    : initialDistance - currentDistance >= requiredReduction
                        ? "PathRelinkingTruncatedFractionCompleted"
                        : "MaximumPathSteps"));
    } // End RunDirectional after resolving its result or failure path.

    private PathRelinkingProcedureResult<TSolution> RunMixed(
        in TSolution initiatingSolution,
        double initiatingFitness,
        in TSolution guidingSolution,
        double guidingFitness,
        PathRelinkingExecutionOptions options, // Use the configured execution controls supplied by the caller.
        OptimizationContext<TSolution> context, // Use the context carrying run state and services supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        int maximumPathSteps,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the local state needed to produce the result of RunMixed.
        TSolution left = solutionCloner.Clone(initiatingSolution);
        TSolution right = solutionCloner.Clone(guidingSolution);
        double leftFitness = initiatingFitness;
        double rightFitness = guidingFitness;

        TSolution best;
        double bestFitness;

        if (context.Problem.Sense.IsBetter(leftFitness, rightFitness))
        { // Enter the replacement path only for a better objective under the configured sense.
            best = solutionCloner.Clone(left); // Update the best solution retained so far for the current search step.
            bestFitness = leftFitness; // Update the best objective recorded so far for the current search step.
        } // Keep the improvement update within the successful comparison branch.
        else // Select the alternative path when the preceding guard does not hold.
        { // Handle the complementary case after the preceding condition failed.
            best = solutionCloner.Clone(right); // Update the best solution retained so far for the current search step.
            bestFitness = rightFitness; // Update the best objective recorded so far for the current search step.
        } // Finish the alternative path before continuing.

        int currentDistance = // Retain the current distance for the comparison or update below.
            GetValidatedDistance(in left, in right, context.Problem);
        int initialDistance = currentDistance; // Retain the initial distance for the comparison or update below.
        int requiredReduction = RequiredReduction(initialDistance, options.PathFraction);

        int pathSteps = 0;
        long candidateEvaluations = 0; // Initialize the number of candidate objective calls before accumulating contributions.
        bool advanceLeft = true;

        while (currentDistance > 0 &&
               pathSteps < maximumPathSteps &&
               initialDistance - currentDistance < requiredReduction)
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            MoveSelectionResult selected;

            if (advanceLeft)
            { // Keep the work that requires this condition separate from its alternative.
                selected = SelectMove(
                    ref left, // Allow SelectMove to update left in the caller's storage.
                    leftFitness, // Carry the computed left fitness into SelectMove.
                    in right, // Pass right by read-only reference to SelectMove.
                    options.MoveSelection,
                    options.GreedyRandomizedAlpha,
                    context, // Use the context carrying run state and services when determining the next selection.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                selected = SelectMove(
                    ref right, // Allow SelectMove to update right in the caller's storage.
                    rightFitness, // Carry the computed right fitness into SelectMove.
                    in left, // Pass left by read-only reference to SelectMove.
                    options.MoveSelection,
                    options.GreedyRandomizedAlpha,
                    context, // Use the context carrying run state and services when determining the next selection.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
            } // Finish the alternative path before continuing.

            candidateEvaluations += selected.CandidateEvaluations; // Accumulate this contribution in the number of candidate objective calls.

            if (selected.StoppingDecision.ShouldStop)
            { // Honor the current stop decision before attempting more search work.
                return new PathRelinkingProcedureResult<TSolution>( // Package this path's result using PathRelinkingProcedureResult<TSolution>.
                    best, // Pass the best solution retained so far to PathRelinkingProcedureResult<TSolution>.
                    bestFitness, // Pass the best objective recorded so far to PathRelinkingProcedureResult<TSolution>.
                    pathSteps,
                    candidateEvaluations, // Pass the number of candidate objective calls to PathRelinkingProcedureResult<TSolution>.
                    false,
                    selected.StoppingDecision);
            } // Keep the termination handling within the positive stop branch.

            if (!selected.Selected)
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Mixed path relinking has positive remaining endpoint distance but " +
                    "the active endpoint exposed no target-directed move.");
            } // Continue into the operation only when the guard permits it.

            TMove selectedMove = selected.Move;

            if (advanceLeft)
            { // Keep the work that requires this condition separate from its alternative.
                _moveOperator.Apply(ref left, in selectedMove);
                leftFitness = selected.Fitness;
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                _moveOperator.Apply(ref right, in selectedMove);
                rightFitness = selected.Fitness;
            } // Finish the alternative path before continuing.

            int nextDistance = // Retain the next distance for the comparison or update below.
                GetValidatedDistance(in left, in right, context.Problem);

            if (nextDistance >= currentDistance)
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The selected mixed path-relinking move did not strictly decrease " +
                    "the distance between active endpoints.");
            } // Continue into the operation only when the guard permits it.

            currentDistance = nextDistance;
            pathSteps++;

            if (advanceLeft)
            { // Keep the work that requires this condition separate from its alternative.
                PromoteVisitedProbe(
                    in left, // Pass left by read-only reference to PromoteVisitedProbe.
                    leftFitness,
                    selected.EvaluationIndex,
                    context, // Pass the context carrying run state and services to PromoteVisitedProbe.
                    solutionCloner); // Pass the solution snapshot policy to PromoteVisitedProbe.

                if (context.Problem.Sense.IsBetter(leftFitness, bestFitness))
                { // Enter the replacement path only for a better objective under the configured sense.
                    best = solutionCloner.Clone(left); // Update the best solution retained so far for the current search step.
                    bestFitness = leftFitness; // Update the best objective recorded so far for the current search step.
                } // Keep the improvement update within the successful comparison branch.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                PromoteVisitedProbe(
                    in right, // Pass right by read-only reference to PromoteVisitedProbe.
                    rightFitness,
                    selected.EvaluationIndex,
                    context, // Pass the context carrying run state and services to PromoteVisitedProbe.
                    solutionCloner); // Pass the solution snapshot policy to PromoteVisitedProbe.

                if (context.Problem.Sense.IsBetter(rightFitness, bestFitness))
                { // Enter the replacement path only for a better objective under the configured sense.
                    best = solutionCloner.Clone(right); // Update the best solution retained so far for the current search step.
                    bestFitness = rightFitness; // Update the best objective recorded so far for the current search step.
                } // Keep the improvement update within the successful comparison branch.
            } // Finish the alternative path before continuing.

            advanceLeft = !advanceLeft;

            StoppingDecision stop = context.EvaluateStopping(); // Check whether the current evaluation counters or state require termination.
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return new PathRelinkingProcedureResult<TSolution>( // Package this path's result using PathRelinkingProcedureResult<TSolution>.
                    best, // Pass the best solution retained so far to PathRelinkingProcedureResult<TSolution>.
                    bestFitness, // Pass the best objective recorded so far to PathRelinkingProcedureResult<TSolution>.
                    pathSteps,
                    candidateEvaluations, // Pass the number of candidate objective calls to PathRelinkingProcedureResult<TSolution>.
                    currentDistance == 0,
                    stop); // Pass the checkpoint decision to PathRelinkingProcedureResult<TSolution>.
            } // Keep the early return scoped to a positive stop decision.
        } // Return to the condition before attempting another pass.

        return new PathRelinkingProcedureResult<TSolution>( // Package this path's result using PathRelinkingProcedureResult<TSolution>.
            best, // Pass the best solution retained so far to PathRelinkingProcedureResult<TSolution>.
            bestFitness, // Pass the best objective recorded so far to PathRelinkingProcedureResult<TSolution>.
            pathSteps,
            candidateEvaluations, // Pass the number of candidate objective calls to PathRelinkingProcedureResult<TSolution>.
            currentDistance == 0,
            StoppingDecision.Continue(
                currentDistance == 0
                    ? "MixedPathRelinkingEndpointsMet"
                    : initialDistance - currentDistance >= requiredReduction
                        ? "MixedPathRelinkingTruncatedFractionCompleted"
                        : "MaximumPathSteps"));
    } // End RunMixed after resolving its result or failure path.

    private MoveSelectionResult SelectMove(
        ref TSolution current, // Allow this operation to update the incumbent solution in the caller.
        double currentFitness, // Receive the recorded score of the current candidate before proposing an update.
        in TSolution target, // Use the target candidate index supplied by the caller.
        PathRelinkingMoveSelectionStrategy selection,
        double alpha,
        OptimizationContext<TSolution> context, // Use the context carrying run state and services supplied by the caller.
        CancellationToken cancellationToken) => // Receive the cancellation signal owned by the caller.
        selection switch
        { // Choose an outcome according to the incoming mode or category.
            PathRelinkingMoveSelectionStrategy.Greedy =>
                SelectGreedyMove(
                    ref current, // Use the incumbent solution when determining the next selection.
                    currentFitness, // Use the current fitness when determining the next selection.
                    in target, // Use the target candidate index when determining the next selection.
                    context, // Use the context carrying run state and services when determining the next selection.
                    cancellationToken), // Use the caller's cancellation signal when determining the next selection.

            PathRelinkingMoveSelectionStrategy.GreedyRandomizedAdaptive =>
                SelectGreedyRandomizedMove(
                    ref current, // Use the incumbent solution when determining the next selection.
                    currentFitness, // Use the current fitness when determining the next selection.
                    in target, // Use the target candidate index when determining the next selection.
                    alpha, // Carry the computed alpha into SelectGreedyRandomizedMove.
                    context, // Use the context carrying run state and services when determining the next selection.
                    cancellationToken), // Use the caller's cancellation signal when determining the next selection.

            _ => throw new ArgumentOutOfRangeException(nameof(selection)) // Use this fallback for modes that have no more specific branch.
        };

    private MoveSelectionResult SelectGreedyMove(
        ref TSolution current, // Allow this operation to update the incumbent solution in the caller.
        double currentFitness, // Receive the recorded score of the current candidate before proposing an update.
        in TSolution target, // Use the target candidate index supplied by the caller.
        OptimizationContext<TSolution> context, // Use the context carrying run state and services supplied by the caller.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        TEnumerator enumerator =
            _neighborhood.GetEnumerator(in current, in target, context.Problem);

        bool selected = false;
        TMove selectedMove = default!;
        double selectedFitness = currentFitness;
        long selectedEvaluationIndex = 0; // Record the selected evaluation index for later lookup or update.
        long candidateEvaluations = 0; // Initialize the number of candidate objective calls before accumulating contributions.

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
                context.RegisterExternalProbeEvaluation(candidateFitness);

            candidateEvaluations++; // Advance the number of candidate objective calls after accounting for the current item.

            StoppingDecision probeStop = context.EvaluateStopping();
            if (probeStop.ShouldStop)
            { // Honor the current stop decision before attempting more search work.
                return new MoveSelectionResult( // Package this path's result using MoveSelectionResult.
                    false,
                    default!,
                    currentFitness, // Use the current fitness when determining the next selection.
                    0,
                    candidateEvaluations, // Use the number of candidate objective calls when determining the next selection.
                    probeStop);
            } // Keep the termination handling within the positive stop branch.

            if (!selected ||
                context.Problem.Sense.IsBetter(candidateFitness, selectedFitness))
            { // Enter the replacement path only for a better objective under the configured sense.
                selected = true;
                selectedMove = move;
                selectedFitness = candidateFitness;
                selectedEvaluationIndex = evaluationIndex;
            } // Keep the improvement update within the successful comparison branch.
        } // Return to the condition before attempting another pass.

        return new MoveSelectionResult( // Package this path's result using MoveSelectionResult.
            selected,
            selectedMove,
            selectedFitness,
            selectedEvaluationIndex, // Use the current selected evaluation index for MoveSelectionResult.
            candidateEvaluations, // Use the number of candidate objective calls when determining the next selection.
            StoppingDecision.Continue("PathRelinkingMoveSelected"));
    } // Return the selected item or outcome before the caller applies the next update.

    private MoveSelectionResult SelectGreedyRandomizedMove(
        ref TSolution current, // Allow this operation to update the incumbent solution in the caller.
        double currentFitness, // Receive the recorded score of the current candidate before proposing an update.
        in TSolution target, // Use the target candidate index supplied by the caller.
        double alpha,
        OptimizationContext<TSolution> context, // Use the context carrying run state and services supplied by the caller.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        CandidateProbe[] buffer = // Compute the search workspace once for the operations that follow.
            ArrayPool<CandidateProbe>.Shared.Rent(16); // Compute the search workspace using the operation and inputs below.

        int count = 0;
        double best = 0.0; // Initialize the best solution retained so far before accumulating contributions.
        double worst = 0.0;
        long candidateEvaluations = 0; // Initialize the number of candidate objective calls before accumulating contributions.

        try
        { // Protect this work with the cleanup that follows.
            TEnumerator enumerator =
                _neighborhood.GetEnumerator(in current, in target, context.Problem);

            while (enumerator.MoveNext(out TMove move))
            { // Perform one pass while the loop condition still permits progress.
                cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

                double candidateFitness = // Compute the proposed fitness once for the operations that follow.
                    EvaluateCandidate( // Compute the proposed fitness using the operation and inputs below.
                        context.Problem,
                        ref current, // Supply the incumbent solution to the evaluation operation.
                        currentFitness, // Supply the current fitness to the evaluation operation.
                        in move); // Pass move by read-only reference to EvaluateCandidate.

                if (!double.IsFinite(candidateFitness))
                { // Reject values that fail the numeric validity check before further arithmetic.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "Greedy-randomized path relinking requires finite candidate objectives.");
                } // Keep the validation failure inside the guard condition.

                long evaluationIndex = // Record the evaluation index for later lookup or update.
                    context.RegisterExternalProbeEvaluation(candidateFitness);

                candidateEvaluations++; // Advance the number of candidate objective calls after accounting for the current item.

                StoppingDecision probeStop = context.EvaluateStopping();
                if (probeStop.ShouldStop)
                { // Honor the current stop decision before attempting more search work.
                    return new MoveSelectionResult( // Package this path's result using MoveSelectionResult.
                        false,
                        default!,
                        currentFitness, // Use the current fitness when determining the next selection.
                        0,
                        candidateEvaluations, // Use the number of candidate objective calls when determining the next selection.
                        probeStop);
                } // Keep the termination handling within the positive stop branch.

                if (count == buffer.Length)
                { // Apply the case selected by the size of the inputs or current state.
                    CandidateProbe[] larger =
                        ArrayPool<CandidateProbe>.Shared.Rent(buffer.Length * 2);

                    Array.Copy(buffer, larger, count);
                    ReturnBuffer(buffer);
                    buffer = larger; // Update the search workspace for the current search step.
                } // Finish processing the size-dependent case.

                buffer[count++] = // Write the indexed entry from the search workspace into its indexed slot.
                    new CandidateProbe(move, candidateFitness, evaluationIndex);

                if (count == 1)
                { // Keep the work that requires this condition separate from its alternative.
                    best = candidateFitness; // Update the best solution retained so far for the current search step.
                    worst = candidateFitness;
                } // Finish the selected case before the common continuation.
                else // Select the alternative path when the preceding guard does not hold.
                { // Handle the complementary case after the preceding condition failed.
                    if (context.Problem.Sense.IsBetter(candidateFitness, best))
                    { // Enter the replacement path only for a better objective under the configured sense.
                        best = candidateFitness; // Update the best solution retained so far for the current search step.
                    } // Keep the improvement update within the successful comparison branch.

                    if (context.Problem.Sense.IsBetter(worst, candidateFitness))
                    { // Enter the replacement path only for a better objective under the configured sense.
                        worst = candidateFitness;
                    } // Keep the improvement update within the successful comparison branch.
                } // Finish the alternative path before continuing.
            } // Return to the condition before attempting another pass.

            if (count == 0)
            {
                return new MoveSelectionResult( // Package this path's result using MoveSelectionResult.
                    false,
                    default!,
                    currentFitness, // Use the current fitness when determining the next selection.
                    0,
                    candidateEvaluations, // Use the number of candidate objective calls when determining the next selection.
                    StoppingDecision.Continue("NoTargetDirectedMove"));
            }

            double threshold =
                context.Problem.Sense == OptimizationSense.Minimize // Resolve the decision threshold using the condition that selects the appropriate value.
                    ? best + alpha * (worst - best)
                    : best - alpha * (best - worst);

            int eligibleCount = 0; // Track the eligible count separately from the candidate data.
            for (int i = 0; i < count; i++)
            { // Process the current item selected by the i index.
                if (IsEligible(buffer[i].Fitness, threshold, context.Problem.Sense))
                {
                    eligibleCount++; // Advance the eligible count before processing the next candidate.
                }
            } // Finish the current indexed update before advancing i.

            if (eligibleCount <= 0)
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The greedy-randomized path-relinking restricted candidate list is empty.");
            } // Continue into the operation only when the guard permits it.

            int selectedOrdinal = context.Random.NextInt32(eligibleCount);

            for (int i = 0; i < count; i++)
            { // Process the current item selected by the i index.
                CandidateProbe probe = buffer[i];
                if (!IsEligible(probe.Fitness, threshold, context.Problem.Sense))
                {
                    continue; // Leave this entry out of the remaining work for the current pass.
                }

                if (selectedOrdinal == 0)
                {
                    return new MoveSelectionResult( // Package this path's result using MoveSelectionResult.
                        true,
                        probe.Move,
                        probe.Fitness,
                        probe.EvaluationIndex,
                        candidateEvaluations, // Use the number of candidate objective calls when determining the next selection.
                        StoppingDecision.Continue("GreedyRandomizedPathMoveSelected"));
                }

                selectedOrdinal--;
            } // Finish the current indexed update before advancing i.

            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Unable to select a greedy-randomized path-relinking move.");
        } // Leave the protected operation through its cleanup path.
        finally
        { // Enter the cleanup path on both normal and exceptional exit.
            ReturnBuffer(buffer);
        } // Complete cleanup before control leaves the protected operation.
    } // Return the selected item or outcome before the caller applies the next update.

    private static bool IsEligible(
        double fitness, // Use the fitness data supplied by the caller.
        double threshold, // Use the decision threshold supplied by the caller.
        OptimizationSense sense) => // Interpret objective comparisons using the caller's direction.
        sense == OptimizationSense.Minimize
            ? fitness <= threshold
            : fitness >= threshold;

    private static int RequiredReduction(
        int initialDistance,
        double pathFraction)
    { // Prepare the local state needed to produce the result of RequiredReduction.
        if (initialDistance <= 0)
        {
            return 0;
        }

        return Math.Max( // Return the result of the operation configured by the following arguments.
            1, // Use this as the first value in the max comparison.
            (int)Math.Ceiling(initialDistance * pathFraction)); // Compare against this second value before choosing the max.
    } // End RequiredReduction after resolving its result or failure path.

    private void PromoteVisitedProbe(
        in TSolution solution, // Inspect the current solution without replacing the caller's value.
        double fitness, // Use the fitness data supplied by the caller.
        long evaluationIndex, // Use the caller's evaluation index to scope this operation.
        OptimizationContext<TSolution> context, // Use the context carrying run state and services supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner) // Use the solution snapshot policy supplied by the caller.
    { // Limit intermediate state for PromoteVisitedProbe to the current operation.
        if (!context.WouldImprove(fitness))
        {
            return; // Exit this path before performing the remaining work of the operation.
        }

        TSolution snapshot = solutionCloner.Clone(solution);
        context.PromoteOwnedExternalProbeSnapshot(snapshot, fitness, evaluationIndex);
    } // Return control to the caller after PromoteVisitedProbe completes.

    private int GetValidatedDistance(
        in TSolution first,
        in TSolution second,
        IOptimizationProblem<TSolution> problem) // Use the problem definition supplied by the caller.
    { // Resolve the requested value from the available inputs and state.
        int distance = _distance.GetDistance(in first, in second, problem); // Compute the computed distance once for the operations that follow.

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

        TUndo undo = _moveOperator.CaptureUndo(in solution, in move);
        _moveOperator.Apply(ref solution, in move);

        try
        { // Protect this work with the cleanup that follows.
            double evaluatedFitness = problem.Evaluate(solution);

            if (double.IsNaN(evaluatedFitness))
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The objective returned NaN during path relinking.");
            } // Continue into the operation only when the guard permits it.

            return evaluatedFitness; // Pass the resulting evaluated fitness back to the caller.
        } // Leave the protected operation through its cleanup path.
        finally
        { // Enter the cleanup path on both normal and exceptional exit.
            _moveOperator.Undo(ref solution, in move, in undo);
        } // Complete cleanup before control leaves the protected operation.
    } // Finish this evaluation path before returning control to the caller.

    private static void ValidateCommon(
        double initiatingFitness,
        OptimizationContext<TSolution> context, // Use the context carrying run state and services supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        int maximumPathSteps)
    { // Check the preconditions handled by ValidateCommon.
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
    } // Return normally once the applicable validation checks have passed.

    private static void ReturnBuffer(CandidateProbe[] buffer) =>
        ArrayPool<CandidateProbe>.Shared.Return(
            buffer, // Pass the search workspace to Return.
            clearArray: RuntimeHelpers.IsReferenceOrContainsReferences<CandidateProbe>()); // Set the clear array input explicitly for Return.

    private readonly record struct CandidateProbe(
        TMove Move,
        double Fitness,
        long EvaluationIndex); // Use the caller's evaluation index to scope this operation.

    private readonly record struct MoveSelectionResult(
        bool Selected,
        TMove Move,
        double Fitness,
        long EvaluationIndex, // Use the caller's evaluation index to scope this operation.
        long CandidateEvaluations,
        StoppingDecision StoppingDecision);
} // End the scope of the members that make up AdvancedPathRelinkingProcedure.