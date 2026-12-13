using System.Buffers; // Bring the System.Buffers contracts into scope for this file.
using System.Runtime.CompilerServices; // Bring the System.Runtime.CompilerServices contracts into scope for this file.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods; // Use the shared neighborhood definition and candidate enumeration contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory.Moves; // Use the platform contracts for proposing, evaluating, and applying moves.

namespace MetaheuristicsPlatform.Algorithms.Constructive; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Constructive namespace.

/// <summary>
/// Literature-backed advanced path-relinking engine supporting forward, backward,
/// back-and-forward and mixed directions, orthogonal path truncation, and canonical
/// greedy-randomized adaptive restricted candidate lists.
/// </summary>
public sealed class AdvancedPathRelinkingProcedure< // Keep the state and operations for AdvancedPathRelinkingProcedure together.
    TSolution, // Keep the implementation generic over TSolution.
    TMove, // Keep the implementation generic over TMove.
    TUndo, // Keep the implementation generic over TUndo.
    TEnumerator> : IAdvancedPathRelinkingProcedure<TSolution> // Keep the implementation generic over TEnumerator.
    where TEnumerator : struct, INeighborhoodEnumerator<TMove> // Require TEnumerator to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for AdvancedPathRelinkingProcedure within this type.
    private readonly IPathRelinkingNeighborhood<TSolution, TMove, TEnumerator> _neighborhood; // Keep the neighborhood as state owned by this type.
    private readonly IPathRelinkingDistance<TSolution> _distance; // Keep the distance as state owned by this type.
    private readonly IReversibleMoveOperator<TSolution, TMove, TUndo> _moveOperator; // Keep the move operator as state owned by this type.
    private readonly IMoveObjectiveDeltaEvaluator<TSolution, TMove>? _deltaEvaluator; // Keep the delta evaluator as state owned by this type.

    /// <summary>Creates an advanced path-relinking engine.</summary>
    public AdvancedPathRelinkingProcedure( // Creates an advanced path-relinking engine.
        IPathRelinkingNeighborhood<TSolution, TMove, TEnumerator> neighborhood, // Receive the neighborhood through the IPathRelinkingNeighborhood<TSolution, TMove, TEnumerator> contract.
        IPathRelinkingDistance<TSolution> distance, // Use the computed distance supplied by the caller.
        IReversibleMoveOperator<TSolution, TMove, TUndo> moveOperator, // Receive the move operator through the IReversibleMoveOperator<TSolution, TMove, TUndo> contract.
        IMoveObjectiveDeltaEvaluator<TSolution, TMove>? deltaEvaluator = null) // Receive the delta evaluator through the IMoveObjectiveDeltaEvaluator<TSolution, TMove>? contract.
    { // Establish the initial state of AdvancedPathRelinkingProcedure.
        _neighborhood = neighborhood ?? throw new ArgumentNullException(nameof(neighborhood)); // Set the neighborhood for later work on this path.
        _distance = distance ?? throw new ArgumentNullException(nameof(distance)); // Update the computed distance for the current search step.
        _moveOperator = moveOperator ?? throw new ArgumentNullException(nameof(moveOperator)); // Set the move operator for later work on this path.
        _deltaEvaluator = deltaEvaluator; // Set the delta evaluator for later work on this path.
    } // Complete AdvancedPathRelinkingProcedure construction after its initialization steps.

    /// <summary>
    /// Compatibility entry point preserving the v0.30.x greedy-forward behavior.
    /// </summary>
    public PathRelinkingProcedureResult<TSolution> Relink( // Compatibility entry point preserving the v0.30.x greedy-forward behavior.
        in TSolution initiatingSolution, // Receive the initiating solution through the TSolution contract.
        double initiatingFitness, // Receive the initiating fitness through the double contract.
        in TSolution guidingSolution, // Receive the guiding solution through the TSolution contract.
        OptimizationContext<TSolution> context, // Use the context carrying run state and services supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        int maximumPathSteps, // Receive the maximum path steps through the int contract.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the local state needed to produce the result of Relink.
        ValidateCommon(initiatingFitness, context, solutionCloner, maximumPathSteps); // Check the preconditions enforced by ValidateCommon before continuing.

        return RunDirectional( // Return the result of the operation configured by the following arguments.
            in initiatingSolution, // Pass initiatingSolution by read-only reference to RunDirectional.
            initiatingFitness, // Supply initiatingFitness as input 2 to RunDirectional.
            in guidingSolution, // Pass guidingSolution by read-only reference to RunDirectional.
            PathRelinkingMoveSelectionStrategy.Greedy, // Use PathRelinkingMoveSelectionStrategy's greedy as an input to RunDirectional.
            greedyRandomizedAlpha: 0.0, // Set the greedy randomized alpha input explicitly for RunDirectional.
            pathFraction: 1.0, // Set the path fraction input explicitly for RunDirectional.
            context, // Pass the context carrying run state and services to RunDirectional.
            solutionCloner, // Pass the solution snapshot policy to RunDirectional.
            maximumPathSteps, // Supply maximumPathSteps as input 9 to RunDirectional.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // End Relink after resolving its result or failure path.

    /// <inheritdoc />
    public PathRelinkingProcedureResult<TSolution> RelinkAdvanced( // Expose the result of relink advanced through the PathRelinkingProcedureResult<TSolution> contract.
        in TSolution initiatingSolution, // Receive the initiating solution through the TSolution contract.
        double initiatingFitness, // Receive the initiating fitness through the double contract.
        in TSolution guidingSolution, // Receive the guiding solution through the TSolution contract.
        double guidingFitness, // Receive the guiding fitness through the double contract.
        PathRelinkingExecutionOptions executionOptions, // Use the configured execution controls supplied by the caller.
        OptimizationContext<TSolution> context, // Use the context carrying run state and services supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        int maximumPathSteps, // Receive the maximum path steps through the int contract.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the local state needed to produce the result of RelinkAdvanced.
        ValidateCommon(initiatingFitness, context, solutionCloner, maximumPathSteps); // Check the preconditions enforced by ValidateCommon before continuing.

        if (double.IsNaN(guidingFitness)) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(guidingFitness)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        executionOptions.Validate(); // Check the preconditions enforced by Validate before continuing.

        return executionOptions.Direction switch // Select the case or result associated with the current selector value.
        { // Choose an outcome according to the incoming mode or category.
            PathRelinkingDirectionStrategy.Forward => // Resolve the result for this explicit selection case.
                RunDirectional( // Supply the final input to RunDirectional before using its outcome.
                    in initiatingSolution, // Pass initiatingSolution by read-only reference to RunDirectional.
                    initiatingFitness, // Supply initiatingFitness as input 2 to RunDirectional.
                    in guidingSolution, // Pass guidingSolution by read-only reference to RunDirectional.
                    executionOptions.MoveSelection, // Use executionOptions's move selection as an input to RunDirectional.
                    executionOptions.GreedyRandomizedAlpha, // Use executionOptions's greedy randomized alpha as an input to RunDirectional.
                    executionOptions.PathFraction, // Use executionOptions's path fraction as an input to RunDirectional.
                    context, // Pass the context carrying run state and services to RunDirectional.
                    solutionCloner, // Pass the solution snapshot policy to RunDirectional.
                    maximumPathSteps, // Supply maximumPathSteps as input 9 to RunDirectional.
                    cancellationToken), // Pass the caller's cancellation signal to RunDirectional.

            PathRelinkingDirectionStrategy.Backward => // Resolve the result for this explicit selection case.
                RunDirectional( // Supply the final input to RunDirectional before using its outcome.
                    in guidingSolution, // Pass guidingSolution by read-only reference to RunDirectional.
                    guidingFitness, // Supply guidingFitness as input 2 to RunDirectional.
                    in initiatingSolution, // Pass initiatingSolution by read-only reference to RunDirectional.
                    executionOptions.MoveSelection, // Use executionOptions's move selection as an input to RunDirectional.
                    executionOptions.GreedyRandomizedAlpha, // Use executionOptions's greedy randomized alpha as an input to RunDirectional.
                    executionOptions.PathFraction, // Use executionOptions's path fraction as an input to RunDirectional.
                    context, // Pass the context carrying run state and services to RunDirectional.
                    solutionCloner, // Pass the solution snapshot policy to RunDirectional.
                    maximumPathSteps, // Supply maximumPathSteps as input 9 to RunDirectional.
                    cancellationToken), // Pass the caller's cancellation signal to RunDirectional.

            PathRelinkingDirectionStrategy.BackAndForward => // Resolve the result for this explicit selection case.
                RunBackAndForward( // Supply the final input to RunBackAndForward before using its outcome.
                    in initiatingSolution, // Pass initiatingSolution by read-only reference to RunBackAndForward.
                    initiatingFitness, // Supply initiatingFitness as input 2 to RunBackAndForward.
                    in guidingSolution, // Pass guidingSolution by read-only reference to RunBackAndForward.
                    guidingFitness, // Supply guidingFitness as input 4 to RunBackAndForward.
                    executionOptions, // Pass the configured execution controls to RunBackAndForward.
                    context, // Pass the context carrying run state and services to RunBackAndForward.
                    solutionCloner, // Pass the solution snapshot policy to RunBackAndForward.
                    maximumPathSteps, // Supply maximumPathSteps as input 8 to RunBackAndForward.
                    cancellationToken), // Pass the caller's cancellation signal to RunBackAndForward.

            PathRelinkingDirectionStrategy.Mixed => // Resolve the result for this explicit selection case.
                RunMixed( // Supply the final input to RunMixed before using its outcome.
                    in initiatingSolution, // Pass initiatingSolution by read-only reference to RunMixed.
                    initiatingFitness, // Supply initiatingFitness as input 2 to RunMixed.
                    in guidingSolution, // Pass guidingSolution by read-only reference to RunMixed.
                    guidingFitness, // Supply guidingFitness as input 4 to RunMixed.
                    executionOptions, // Pass the configured execution controls to RunMixed.
                    context, // Pass the context carrying run state and services to RunMixed.
                    solutionCloner, // Pass the solution snapshot policy to RunMixed.
                    maximumPathSteps, // Supply maximumPathSteps as input 8 to RunMixed.
                    cancellationToken), // Pass the caller's cancellation signal to RunMixed.

            _ => throw new ArgumentOutOfRangeException(nameof(executionOptions)) // Use this fallback for modes that have no more specific branch.
        }; // Return the result of this expression to the caller.
    } // End RelinkAdvanced after resolving its result or failure path.

    private PathRelinkingProcedureResult<TSolution> RunBackAndForward( // Expose the result of run back and forward through the PathRelinkingProcedureResult<TSolution> contract.
        in TSolution initiatingSolution, // Receive the initiating solution through the TSolution contract.
        double initiatingFitness, // Receive the initiating fitness through the double contract.
        in TSolution guidingSolution, // Receive the guiding solution through the TSolution contract.
        double guidingFitness, // Receive the guiding fitness through the double contract.
        PathRelinkingExecutionOptions options, // Use the configured execution controls supplied by the caller.
        OptimizationContext<TSolution> context, // Use the context carrying run state and services supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        int maximumPathSteps, // Receive the maximum path steps through the int contract.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the local state needed to produce the result of RunBackAndForward.
        PathRelinkingProcedureResult<TSolution> backward = // Keep the backward local to the operation that uses it below.
            RunDirectional( // Compute backward from the inputs supplied in the following call.
                in guidingSolution, // Pass guidingSolution by read-only reference to RunDirectional.
                guidingFitness, // Supply guidingFitness as input 2 to RunDirectional.
                in initiatingSolution, // Pass initiatingSolution by read-only reference to RunDirectional.
                options.MoveSelection, // Use options's move selection as an input to RunDirectional.
                options.GreedyRandomizedAlpha, // Use options's greedy randomized alpha as an input to RunDirectional.
                options.PathFraction, // Use options's path fraction as an input to RunDirectional.
                context, // Pass the context carrying run state and services to RunDirectional.
                solutionCloner, // Pass the solution snapshot policy to RunDirectional.
                maximumPathSteps, // Supply maximumPathSteps as input 9 to RunDirectional.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        if (backward.StoppingDecision.ShouldStop) // Use the configured stopping decision before performing more search work.
        { // Honor the current stop decision before attempting more search work.
            return backward; // Pass the resulting backward back to the caller.
        } // Keep the termination handling within the positive stop branch.

        PathRelinkingProcedureResult<TSolution> forward = // Keep the forward local to the operation that uses it below.
            RunDirectional( // Compute forward from the inputs supplied in the following call.
                in initiatingSolution, // Pass initiatingSolution by read-only reference to RunDirectional.
                initiatingFitness, // Supply initiatingFitness as input 2 to RunDirectional.
                in guidingSolution, // Pass guidingSolution by read-only reference to RunDirectional.
                options.MoveSelection, // Use options's move selection as an input to RunDirectional.
                options.GreedyRandomizedAlpha, // Use options's greedy randomized alpha as an input to RunDirectional.
                options.PathFraction, // Use options's path fraction as an input to RunDirectional.
                context, // Pass the context carrying run state and services to RunDirectional.
                solutionCloner, // Pass the solution snapshot policy to RunDirectional.
                maximumPathSteps, // Supply maximumPathSteps as input 9 to RunDirectional.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        TSolution bestSolution; // Reserve the local best solution for the value established below.
        double bestFitness; // Reserve the local best fitness for the value established below.

        if (context.Problem.Sense.IsBetter(backward.BestFitness, forward.BestFitness)) // Use the predicate's outcome to decide whether to enter the guarded work.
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
            backward.PathSteps + forward.PathSteps, // Pass the sum of these contributions to PathRelinkingProcedureResult<TSolution>.
            backward.CandidateEvaluations + forward.CandidateEvaluations, // Pass the sum of these contributions to PathRelinkingProcedureResult<TSolution>.
            backward.ReachedGuidingSolution && forward.ReachedGuidingSolution, // Supply the PathRelinkingProcedureResult<TSolution> instance constructed for this argument.
            forward.StoppingDecision.ShouldStop // Select the argument value according to the condition of this call path.
                ? forward.StoppingDecision // Use this value when the preceding condition holds.
                : StoppingDecision.Continue("BackAndForwardPathRelinkingCompleted")); // Use this alternative when the preceding condition fails.
    } // End RunBackAndForward after resolving its result or failure path.

    private PathRelinkingProcedureResult<TSolution> RunDirectional( // Expose the result of run directional through the PathRelinkingProcedureResult<TSolution> contract.
        in TSolution startSolution, // Receive the start solution through the TSolution contract.
        double startFitness, // Receive the start fitness through the double contract.
        in TSolution targetSolution, // Receive the target solution through the TSolution contract.
        PathRelinkingMoveSelectionStrategy moveSelection, // Receive the move selection through the PathRelinkingMoveSelectionStrategy contract.
        double greedyRandomizedAlpha, // Receive the greedy randomized alpha through the double contract.
        double pathFraction, // Receive the path fraction through the double contract.
        OptimizationContext<TSolution> context, // Use the context carrying run state and services supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        int maximumPathSteps, // Receive the maximum path steps through the int contract.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the local state needed to produce the result of RunDirectional.
        TSolution current = solutionCloner.Clone(startSolution); // Compute the incumbent solution once for the operations that follow.
        double currentFitness = startFitness; // Keep the current fitness local to the operation that uses it below.
        TSolution best = solutionCloner.Clone(startSolution); // Compute the best solution retained so far once for the operations that follow.
        double bestFitness = startFitness; // Keep the best fitness available while comparing subsequent candidates.

        int currentDistance = // Retain the current distance for the comparison or update below.
            GetValidatedDistance(in current, in targetSolution, context.Problem); // Use the result of GetValidatedDistance as the current distance for subsequent work.
        int initialDistance = currentDistance; // Retain the initial distance for the comparison or update below.
        int requiredReduction = RequiredReduction(initialDistance, pathFraction); // Keep the required reduction local to the operation that uses it below.

        int pathSteps = 0; // Keep the path steps local to the operation that uses it below.
        long candidateEvaluations = 0; // Initialize the number of candidate objective calls before accumulating contributions.

        while (currentDistance > 0 && // Recheck the continuation condition before performing another pass.
               pathSteps < maximumPathSteps && // Require this check together with the preceding predicate.
               initialDistance - currentDistance < requiredReduction) // Finish the continuation test before attempting the next pass.
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            MoveSelectionResult selected = // Keep the selected local to the operation that uses it below.
                SelectMove( // Compute selected from the inputs supplied in the following call.
                    ref current, // Use the incumbent solution when determining the next selection.
                    currentFitness, // Use the current fitness when determining the next selection.
                    in targetSolution, // Pass targetSolution by read-only reference to SelectMove.
                    moveSelection, // Carry the computed move selection into SelectMove.
                    greedyRandomizedAlpha, // Carry the computed greedy randomized alpha into SelectMove.
                    context, // Use the context carrying run state and services when determining the next selection.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            candidateEvaluations += selected.CandidateEvaluations; // Accumulate this contribution in the number of candidate objective calls.

            if (selected.StoppingDecision.ShouldStop) // Use the configured stopping decision before performing more search work.
            { // Honor the current stop decision before attempting more search work.
                return new PathRelinkingProcedureResult<TSolution>( // Package this path's result using PathRelinkingProcedureResult<TSolution>.
                    best, // Pass the best solution retained so far to PathRelinkingProcedureResult<TSolution>.
                    bestFitness, // Pass the best objective recorded so far to PathRelinkingProcedureResult<TSolution>.
                    pathSteps, // Supply pathSteps as input 3 to PathRelinkingProcedureResult<TSolution>.
                    candidateEvaluations, // Pass the number of candidate objective calls to PathRelinkingProcedureResult<TSolution>.
                    false, // Supply this fixed value at argument 5 of PathRelinkingProcedureResult<TSolution>.
                    selected.StoppingDecision); // Read the stopping decision value for PathRelinkingProcedureResult<TSolution>.
            } // Keep the termination handling within the positive stop branch.

            if (!selected.Selected) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Path relinking has positive remaining distance but the domain " + // Include this value in the accumulated sum.
                    "neighborhood exposed no target-directed move."); // Include this value in the accumulated sum.
            } // Continue into the operation only when the guard permits it.

            TMove selectedMove = selected.Move; // Keep the selected move local to the operation that uses it below.

            _moveOperator.Apply(ref current, in selectedMove); // Apply the prepared operation through Apply at this point.

            int nextDistance = // Retain the next distance for the comparison or update below.
                GetValidatedDistance(in current, in targetSolution, context.Problem); // Use the result of GetValidatedDistance as the next distance for subsequent work.

            if (nextDistance >= currentDistance) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The selected path-relinking move did not strictly decrease " + // Include this value in the accumulated sum.
                    "the distance to the guiding solution."); // Include this value in the accumulated sum.
            } // Continue into the operation only when the guard permits it.

            currentDistance = nextDistance; // Set the current distance for later work on this path.
            currentFitness = selected.Fitness; // Update the current fitness for the current search step.
            pathSteps++; // Advance the path steps after processing the current value.

            PromoteVisitedProbe( // Perform the promote visited probe operation before continuing with this path.
                in current, // Pass the incumbent solution to PromoteVisitedProbe.
                currentFitness, // Pass the current fitness to PromoteVisitedProbe.
                selected.EvaluationIndex, // Use selected's evaluation index as an input to PromoteVisitedProbe.
                context, // Pass the context carrying run state and services to PromoteVisitedProbe.
                solutionCloner); // Pass the solution snapshot policy to PromoteVisitedProbe.

            if (context.Problem.Sense.IsBetter(currentFitness, bestFitness)) // Use the predicate's outcome to decide whether to enter the guarded work.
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
                    pathSteps, // Supply pathSteps as input 3 to PathRelinkingProcedureResult<TSolution>.
                    candidateEvaluations, // Pass the number of candidate objective calls to PathRelinkingProcedureResult<TSolution>.
                    currentDistance == 0, // Supply the PathRelinkingProcedureResult<TSolution> instance constructed for this argument.
                    stop); // Pass the checkpoint decision to PathRelinkingProcedureResult<TSolution>.
            } // Keep the early return scoped to a positive stop decision.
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
                    : initialDistance - currentDistance >= requiredReduction // Use this alternative when the preceding condition fails.
                        ? "PathRelinkingTruncatedFractionCompleted" // Use this value when the preceding condition holds.
                        : "MaximumPathSteps")); // Use this alternative when the preceding condition fails.
    } // End RunDirectional after resolving its result or failure path.

    private PathRelinkingProcedureResult<TSolution> RunMixed( // Expose the result of run mixed through the PathRelinkingProcedureResult<TSolution> contract.
        in TSolution initiatingSolution, // Receive the initiating solution through the TSolution contract.
        double initiatingFitness, // Receive the initiating fitness through the double contract.
        in TSolution guidingSolution, // Receive the guiding solution through the TSolution contract.
        double guidingFitness, // Receive the guiding fitness through the double contract.
        PathRelinkingExecutionOptions options, // Use the configured execution controls supplied by the caller.
        OptimizationContext<TSolution> context, // Use the context carrying run state and services supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        int maximumPathSteps, // Receive the maximum path steps through the int contract.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the local state needed to produce the result of RunMixed.
        TSolution left = solutionCloner.Clone(initiatingSolution); // Keep the left local to the operation that uses it below.
        TSolution right = solutionCloner.Clone(guidingSolution); // Keep the right local to the operation that uses it below.
        double leftFitness = initiatingFitness; // Keep the left fitness local to the operation that uses it below.
        double rightFitness = guidingFitness; // Keep the right fitness local to the operation that uses it below.

        TSolution best; // Reserve the local best for the value established below.
        double bestFitness; // Reserve the local best fitness for the value established below.

        if (context.Problem.Sense.IsBetter(leftFitness, rightFitness)) // Use the predicate's outcome to decide whether to enter the guarded work.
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
            GetValidatedDistance(in left, in right, context.Problem); // Use the result of GetValidatedDistance as the current distance for subsequent work.
        int initialDistance = currentDistance; // Retain the initial distance for the comparison or update below.
        int requiredReduction = RequiredReduction(initialDistance, options.PathFraction); // Keep the required reduction local to the operation that uses it below.

        int pathSteps = 0; // Keep the path steps local to the operation that uses it below.
        long candidateEvaluations = 0; // Initialize the number of candidate objective calls before accumulating contributions.
        bool advanceLeft = true; // Keep the advance left local to the operation that uses it below.

        while (currentDistance > 0 && // Recheck the continuation condition before performing another pass.
               pathSteps < maximumPathSteps && // Require this check together with the preceding predicate.
               initialDistance - currentDistance < requiredReduction) // Finish the continuation test before attempting the next pass.
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            MoveSelectionResult selected; // Reserve the local selected for the value established below.

            if (advanceLeft) // Use the advance left flag to select this path.
            { // Keep the work that requires this condition separate from its alternative.
                selected = SelectMove( // Replace the selected with the value returned by SelectMove.
                    ref left, // Allow SelectMove to update left in the caller's storage.
                    leftFitness, // Carry the computed left fitness into SelectMove.
                    in right, // Pass right by read-only reference to SelectMove.
                    options.MoveSelection, // Use options's move selection as an input to SelectMove.
                    options.GreedyRandomizedAlpha, // Use options's greedy randomized alpha as an input to SelectMove.
                    context, // Use the context carrying run state and services when determining the next selection.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                selected = SelectMove( // Replace the selected with the value returned by SelectMove.
                    ref right, // Allow SelectMove to update right in the caller's storage.
                    rightFitness, // Carry the computed right fitness into SelectMove.
                    in left, // Pass left by read-only reference to SelectMove.
                    options.MoveSelection, // Use options's move selection as an input to SelectMove.
                    options.GreedyRandomizedAlpha, // Use options's greedy randomized alpha as an input to SelectMove.
                    context, // Use the context carrying run state and services when determining the next selection.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
            } // Finish the alternative path before continuing.

            candidateEvaluations += selected.CandidateEvaluations; // Accumulate this contribution in the number of candidate objective calls.

            if (selected.StoppingDecision.ShouldStop) // Use the configured stopping decision before performing more search work.
            { // Honor the current stop decision before attempting more search work.
                return new PathRelinkingProcedureResult<TSolution>( // Package this path's result using PathRelinkingProcedureResult<TSolution>.
                    best, // Pass the best solution retained so far to PathRelinkingProcedureResult<TSolution>.
                    bestFitness, // Pass the best objective recorded so far to PathRelinkingProcedureResult<TSolution>.
                    pathSteps, // Supply pathSteps as input 3 to PathRelinkingProcedureResult<TSolution>.
                    candidateEvaluations, // Pass the number of candidate objective calls to PathRelinkingProcedureResult<TSolution>.
                    false, // Supply this fixed value at argument 5 of PathRelinkingProcedureResult<TSolution>.
                    selected.StoppingDecision); // Read the stopping decision value for PathRelinkingProcedureResult<TSolution>.
            } // Keep the termination handling within the positive stop branch.

            if (!selected.Selected) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Mixed path relinking has positive remaining endpoint distance but " + // Include this value in the accumulated sum.
                    "the active endpoint exposed no target-directed move."); // Include this value in the accumulated sum.
            } // Continue into the operation only when the guard permits it.

            TMove selectedMove = selected.Move; // Keep the selected move local to the operation that uses it below.

            if (advanceLeft) // Use the advance left flag to select this path.
            { // Keep the work that requires this condition separate from its alternative.
                _moveOperator.Apply(ref left, in selectedMove); // Apply the prepared operation through Apply at this point.
                leftFitness = selected.Fitness; // Set the left fitness for later work on this path.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                _moveOperator.Apply(ref right, in selectedMove); // Apply the prepared operation through Apply at this point.
                rightFitness = selected.Fitness; // Set the right fitness for later work on this path.
            } // Finish the alternative path before continuing.

            int nextDistance = // Retain the next distance for the comparison or update below.
                GetValidatedDistance(in left, in right, context.Problem); // Use the result of GetValidatedDistance as the next distance for subsequent work.

            if (nextDistance >= currentDistance) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The selected mixed path-relinking move did not strictly decrease " + // Include this value in the accumulated sum.
                    "the distance between active endpoints."); // Include this value in the accumulated sum.
            } // Continue into the operation only when the guard permits it.

            currentDistance = nextDistance; // Set the current distance for later work on this path.
            pathSteps++; // Advance the path steps after processing the current value.

            if (advanceLeft) // Use the advance left flag to select this path.
            { // Keep the work that requires this condition separate from its alternative.
                PromoteVisitedProbe( // Perform the promote visited probe operation before continuing with this path.
                    in left, // Pass left by read-only reference to PromoteVisitedProbe.
                    leftFitness, // Supply leftFitness as input 2 to PromoteVisitedProbe.
                    selected.EvaluationIndex, // Use selected's evaluation index as an input to PromoteVisitedProbe.
                    context, // Pass the context carrying run state and services to PromoteVisitedProbe.
                    solutionCloner); // Pass the solution snapshot policy to PromoteVisitedProbe.

                if (context.Problem.Sense.IsBetter(leftFitness, bestFitness)) // Use the predicate's outcome to decide whether to enter the guarded work.
                { // Enter the replacement path only for a better objective under the configured sense.
                    best = solutionCloner.Clone(left); // Update the best solution retained so far for the current search step.
                    bestFitness = leftFitness; // Update the best objective recorded so far for the current search step.
                } // Keep the improvement update within the successful comparison branch.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                PromoteVisitedProbe( // Perform the promote visited probe operation before continuing with this path.
                    in right, // Pass right by read-only reference to PromoteVisitedProbe.
                    rightFitness, // Supply rightFitness as input 2 to PromoteVisitedProbe.
                    selected.EvaluationIndex, // Use selected's evaluation index as an input to PromoteVisitedProbe.
                    context, // Pass the context carrying run state and services to PromoteVisitedProbe.
                    solutionCloner); // Pass the solution snapshot policy to PromoteVisitedProbe.

                if (context.Problem.Sense.IsBetter(rightFitness, bestFitness)) // Use the predicate's outcome to decide whether to enter the guarded work.
                { // Enter the replacement path only for a better objective under the configured sense.
                    best = solutionCloner.Clone(right); // Update the best solution retained so far for the current search step.
                    bestFitness = rightFitness; // Update the best objective recorded so far for the current search step.
                } // Keep the improvement update within the successful comparison branch.
            } // Finish the alternative path before continuing.

            advanceLeft = !advanceLeft; // Set the advance left for later work on this path.

            StoppingDecision stop = context.EvaluateStopping(); // Check whether the current evaluation counters or state require termination.
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return new PathRelinkingProcedureResult<TSolution>( // Package this path's result using PathRelinkingProcedureResult<TSolution>.
                    best, // Pass the best solution retained so far to PathRelinkingProcedureResult<TSolution>.
                    bestFitness, // Pass the best objective recorded so far to PathRelinkingProcedureResult<TSolution>.
                    pathSteps, // Supply pathSteps as input 3 to PathRelinkingProcedureResult<TSolution>.
                    candidateEvaluations, // Pass the number of candidate objective calls to PathRelinkingProcedureResult<TSolution>.
                    currentDistance == 0, // Supply the PathRelinkingProcedureResult<TSolution> instance constructed for this argument.
                    stop); // Pass the checkpoint decision to PathRelinkingProcedureResult<TSolution>.
            } // Keep the early return scoped to a positive stop decision.
        } // Return to the condition before attempting another pass.

        return new PathRelinkingProcedureResult<TSolution>( // Package this path's result using PathRelinkingProcedureResult<TSolution>.
            best, // Pass the best solution retained so far to PathRelinkingProcedureResult<TSolution>.
            bestFitness, // Pass the best objective recorded so far to PathRelinkingProcedureResult<TSolution>.
            pathSteps, // Supply pathSteps as input 3 to PathRelinkingProcedureResult<TSolution>.
            candidateEvaluations, // Pass the number of candidate objective calls to PathRelinkingProcedureResult<TSolution>.
            currentDistance == 0, // Supply the PathRelinkingProcedureResult<TSolution> instance constructed for this argument.
            StoppingDecision.Continue( // Use the value computed by Continue as an input to PathRelinkingProcedureResult<TSolution>.
                currentDistance == 0 // Select the argument value according to the condition of this call path.
                    ? "MixedPathRelinkingEndpointsMet" // Use this value when the preceding condition holds.
                    : initialDistance - currentDistance >= requiredReduction // Use this alternative when the preceding condition fails.
                        ? "MixedPathRelinkingTruncatedFractionCompleted" // Use this value when the preceding condition holds.
                        : "MaximumPathSteps")); // Use this alternative when the preceding condition fails.
    } // End RunMixed after resolving its result or failure path.

    private MoveSelectionResult SelectMove( // Expose the result of select move through the MoveSelectionResult contract.
        ref TSolution current, // Allow this operation to update the incumbent solution in the caller.
        double currentFitness, // Receive the recorded score of the current candidate before proposing an update.
        in TSolution target, // Use the target candidate index supplied by the caller.
        PathRelinkingMoveSelectionStrategy selection, // Receive the selection through the PathRelinkingMoveSelectionStrategy contract.
        double alpha, // Receive the alpha through the double contract.
        OptimizationContext<TSolution> context, // Use the context carrying run state and services supplied by the caller.
        CancellationToken cancellationToken) => // Receive the cancellation signal owned by the caller.
        selection switch // Produce the result of SelectMove from this expression.
        { // Choose an outcome according to the incoming mode or category.
            PathRelinkingMoveSelectionStrategy.Greedy => // Resolve the result for this explicit selection case.
                SelectGreedyMove( // Supply the final input to SelectGreedyMove before using its outcome.
                    ref current, // Use the incumbent solution when determining the next selection.
                    currentFitness, // Use the current fitness when determining the next selection.
                    in target, // Use the target candidate index when determining the next selection.
                    context, // Use the context carrying run state and services when determining the next selection.
                    cancellationToken), // Use the caller's cancellation signal when determining the next selection.

            PathRelinkingMoveSelectionStrategy.GreedyRandomizedAdaptive => // Resolve the result for this explicit selection case.
                SelectGreedyRandomizedMove( // Supply the final input to SelectGreedyRandomizedMove before using its outcome.
                    ref current, // Use the incumbent solution when determining the next selection.
                    currentFitness, // Use the current fitness when determining the next selection.
                    in target, // Use the target candidate index when determining the next selection.
                    alpha, // Carry the computed alpha into SelectGreedyRandomizedMove.
                    context, // Use the context carrying run state and services when determining the next selection.
                    cancellationToken), // Use the caller's cancellation signal when determining the next selection.

            _ => throw new ArgumentOutOfRangeException(nameof(selection)) // Use this fallback for modes that have no more specific branch.
        }; // Expose the result of select move through the MoveSelectionResult contract.

    private MoveSelectionResult SelectGreedyMove( // Expose the result of select greedy move through the MoveSelectionResult contract.
        ref TSolution current, // Allow this operation to update the incumbent solution in the caller.
        double currentFitness, // Receive the recorded score of the current candidate before proposing an update.
        in TSolution target, // Use the target candidate index supplied by the caller.
        OptimizationContext<TSolution> context, // Use the context carrying run state and services supplied by the caller.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        TEnumerator enumerator = // Keep the enumerator local to the operation that uses it below.
            _neighborhood.GetEnumerator(in current, in target, context.Problem); // Use the result of GetEnumerator as the enumerator for subsequent work.

        bool selected = false; // Keep the selected local to the operation that uses it below.
        TMove selectedMove = default!; // Keep the selected move local to the operation that uses it below.
        double selectedFitness = currentFitness; // Keep the selected fitness local to the operation that uses it below.
        long selectedEvaluationIndex = 0; // Record the selected evaluation index for later lookup or update.
        long candidateEvaluations = 0; // Initialize the number of candidate objective calls before accumulating contributions.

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
                context.RegisterExternalProbeEvaluation(candidateFitness); // Use the result of RegisterExternalProbeEvaluation as the evaluation index for subsequent work.

            candidateEvaluations++; // Advance the number of candidate objective calls after accounting for the current item.

            StoppingDecision probeStop = context.EvaluateStopping(); // Keep the probe stop local to the operation that uses it below.
            if (probeStop.ShouldStop) // Use the configured stopping decision before performing more search work.
            { // Honor the current stop decision before attempting more search work.
                return new MoveSelectionResult( // Package this path's result using MoveSelectionResult.
                    false, // Supply this fixed value at argument 1 of MoveSelectionResult.
                    default!, // Use the value after applying the operation specified for this argument.
                    currentFitness, // Use the current fitness when determining the next selection.
                    0, // Supply this fixed value at argument 4 of MoveSelectionResult.
                    candidateEvaluations, // Use the number of candidate objective calls when determining the next selection.
                    probeStop); // Supply probeStop as input 6 to MoveSelectionResult.
            } // Keep the termination handling within the positive stop branch.

            if (!selected || // Take this branch when any of the stated alternatives holds.
                context.Problem.Sense.IsBetter(candidateFitness, selectedFitness)) // Allow this alternative condition to satisfy the check.
            { // Enter the replacement path only for a better objective under the configured sense.
                selected = true; // Set the selected for later work on this path.
                selectedMove = move; // Set the selected move for later work on this path.
                selectedFitness = candidateFitness; // Set the selected fitness for later work on this path.
                selectedEvaluationIndex = evaluationIndex; // Set the selected evaluation index for later work on this path.
            } // Keep the improvement update within the successful comparison branch.
        } // Return to the condition before attempting another pass.

        return new MoveSelectionResult( // Package this path's result using MoveSelectionResult.
            selected, // Supply selected as input 1 to MoveSelectionResult.
            selectedMove, // Supply selectedMove as input 2 to MoveSelectionResult.
            selectedFitness, // Supply selectedFitness as input 3 to MoveSelectionResult.
            selectedEvaluationIndex, // Use the current selected evaluation index for MoveSelectionResult.
            candidateEvaluations, // Use the number of candidate objective calls when determining the next selection.
            StoppingDecision.Continue("PathRelinkingMoveSelected")); // Use the value computed by Continue as an input to MoveSelectionResult.
    } // Return the selected item or outcome before the caller applies the next update.

    private MoveSelectionResult SelectGreedyRandomizedMove( // Expose the result of select greedy randomized move through the MoveSelectionResult contract.
        ref TSolution current, // Allow this operation to update the incumbent solution in the caller.
        double currentFitness, // Receive the recorded score of the current candidate before proposing an update.
        in TSolution target, // Use the target candidate index supplied by the caller.
        double alpha, // Receive the alpha through the double contract.
        OptimizationContext<TSolution> context, // Use the context carrying run state and services supplied by the caller.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        CandidateProbe[] buffer = // Compute the search workspace once for the operations that follow.
            ArrayPool<CandidateProbe>.Shared.Rent(16); // Compute the search workspace using the operation and inputs below.

        int count = 0; // Keep the count local to the operation that uses it below.
        double best = 0.0; // Initialize the best solution retained so far before accumulating contributions.
        double worst = 0.0; // Keep the worst local to the operation that uses it below.
        long candidateEvaluations = 0; // Initialize the number of candidate objective calls before accumulating contributions.

        try // Run the operation under its associated recovery or cleanup policy.
        { // Protect this work with the cleanup that follows.
            TEnumerator enumerator = // Keep the enumerator local to the operation that uses it below.
                _neighborhood.GetEnumerator(in current, in target, context.Problem); // Use the result of GetEnumerator as the enumerator for subsequent work.

            while (enumerator.MoveNext(out TMove move)) // Recheck the continuation condition before performing another pass.
            { // Perform one pass while the loop condition still permits progress.
                cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

                double candidateFitness = // Compute the proposed fitness once for the operations that follow.
                    EvaluateCandidate( // Compute the proposed fitness using the operation and inputs below.
                        context.Problem, // Use context's problem as an input to EvaluateCandidate.
                        ref current, // Supply the incumbent solution to the evaluation operation.
                        currentFitness, // Supply the current fitness to the evaluation operation.
                        in move); // Pass move by read-only reference to EvaluateCandidate.

                if (!double.IsFinite(candidateFitness)) // Reject the invalid input or state before the remaining operation can use it.
                { // Reject values that fail the numeric validity check before further arithmetic.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "Greedy-randomized path relinking requires finite candidate objectives."); // Supply this fixed value at argument 1 of InvalidOperationException.
                } // Keep the validation failure inside the guard condition.

                long evaluationIndex = // Record the evaluation index for later lookup or update.
                    context.RegisterExternalProbeEvaluation(candidateFitness); // Use the result of RegisterExternalProbeEvaluation as the evaluation index for subsequent work.

                candidateEvaluations++; // Advance the number of candidate objective calls after accounting for the current item.

                StoppingDecision probeStop = context.EvaluateStopping(); // Keep the probe stop local to the operation that uses it below.
                if (probeStop.ShouldStop) // Use the configured stopping decision before performing more search work.
                { // Honor the current stop decision before attempting more search work.
                    return new MoveSelectionResult( // Package this path's result using MoveSelectionResult.
                        false, // Supply this fixed value at argument 1 of MoveSelectionResult.
                        default!, // Use the value after applying the operation specified for this argument.
                        currentFitness, // Use the current fitness when determining the next selection.
                        0, // Supply this fixed value at argument 4 of MoveSelectionResult.
                        candidateEvaluations, // Use the number of candidate objective calls when determining the next selection.
                        probeStop); // Supply probeStop as input 6 to MoveSelectionResult.
                } // Keep the termination handling within the positive stop branch.

                if (count == buffer.Length) // Apply the case that requires these values to match.
                { // Apply the case selected by the size of the inputs or current state.
                    CandidateProbe[] larger = // Keep the larger local to the operation that uses it below.
                        ArrayPool<CandidateProbe>.Shared.Rent(buffer.Length * 2); // Use the result of Rent as the larger for subsequent work.

                    Array.Copy(buffer, larger, count); // Perform the copy operation before continuing with this path.
                    ReturnBuffer(buffer); // Perform the return buffer operation before continuing with this path.
                    buffer = larger; // Update the search workspace for the current search step.
                } // Finish processing the size-dependent case.

                buffer[count++] = // Write the indexed entry from the search workspace into its indexed slot.
                    new CandidateProbe(move, candidateFitness, evaluationIndex); // Store the updated value for later work in this operation.

                if (count == 1) // Apply the case that requires these values to match.
                { // Keep the work that requires this condition separate from its alternative.
                    best = candidateFitness; // Update the best solution retained so far for the current search step.
                    worst = candidateFitness; // Set the worst for later work on this path.
                } // Finish the selected case before the common continuation.
                else // Select the alternative path when the preceding guard does not hold.
                { // Handle the complementary case after the preceding condition failed.
                    if (context.Problem.Sense.IsBetter(candidateFitness, best)) // Use the predicate's outcome to decide whether to enter the guarded work.
                    { // Enter the replacement path only for a better objective under the configured sense.
                        best = candidateFitness; // Update the best solution retained so far for the current search step.
                    } // Keep the improvement update within the successful comparison branch.

                    if (context.Problem.Sense.IsBetter(worst, candidateFitness)) // Use the predicate's outcome to decide whether to enter the guarded work.
                    { // Enter the replacement path only for a better objective under the configured sense.
                        worst = candidateFitness; // Set the worst for later work on this path.
                    } // Keep the improvement update within the successful comparison branch.
                } // Finish the alternative path before continuing.
            } // Return to the condition before attempting another pass.

            if (count == 0) // Apply the case that requires these values to match.
            { // Resolve this case immediately instead of running the rest of the operation.
                return new MoveSelectionResult( // Package this path's result using MoveSelectionResult.
                    false, // Supply this fixed value at argument 1 of MoveSelectionResult.
                    default!, // Use the value after applying the operation specified for this argument.
                    currentFitness, // Use the current fitness when determining the next selection.
                    0, // Supply this fixed value at argument 4 of MoveSelectionResult.
                    candidateEvaluations, // Use the number of candidate objective calls when determining the next selection.
                    StoppingDecision.Continue("NoTargetDirectedMove")); // Use the value computed by Continue as an input to MoveSelectionResult.
            } // Continue into the remaining work only when this early-return condition does not hold.

            double threshold = // Keep the threshold local to the operation that uses it below.
                context.Problem.Sense == OptimizationSense.Minimize // Resolve the decision threshold using the condition that selects the appropriate value.
                    ? best + alpha * (worst - best) // Use this value when the preceding condition holds.
                    : best - alpha * (best - worst); // Use this alternative when the preceding condition fails.

            int eligibleCount = 0; // Track the eligible count separately from the candidate data.
            for (int i = 0; i < count; i++) // Process the indexed range using i to select the current entry.
            { // Process the current item selected by the i index.
                if (IsEligible(buffer[i].Fitness, threshold, context.Problem.Sense)) // Use the predicate's outcome to decide whether to enter the guarded work.
                { // Keep the work that depends on this condition within the guarded path.
                    eligibleCount++; // Advance the eligible count before processing the next candidate.
                } // Rejoin the enclosing operation after handling this condition.
            } // Finish the current indexed update before advancing i.

            if (eligibleCount <= 0) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The greedy-randomized path-relinking restricted candidate list is empty."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Continue into the operation only when the guard permits it.

            int selectedOrdinal = context.Random.NextInt32(eligibleCount); // Keep the selected ordinal local to the operation that uses it below.

            for (int i = 0; i < count; i++) // Process the indexed range using i to select the current entry.
            { // Process the current item selected by the i index.
                CandidateProbe probe = buffer[i]; // Keep the probe local to the operation that uses it below.
                if (!IsEligible(probe.Fitness, threshold, context.Problem.Sense)) // Handle the case rejected by the predicate.
                { // Exclude the current entry from the rest of this iteration.
                    continue; // Leave this entry out of the remaining work for the current pass.
                } // Process only entries that survive this filter.

                if (selectedOrdinal == 0) // Apply the case that requires these values to match.
                { // Resolve this case immediately instead of running the rest of the operation.
                    return new MoveSelectionResult( // Package this path's result using MoveSelectionResult.
                        true, // Supply this fixed value at argument 1 of MoveSelectionResult.
                        probe.Move, // Read the move value for MoveSelectionResult.
                        probe.Fitness, // Read the fitness value for MoveSelectionResult.
                        probe.EvaluationIndex, // Read the evaluation index value for MoveSelectionResult.
                        candidateEvaluations, // Use the number of candidate objective calls when determining the next selection.
                        StoppingDecision.Continue("GreedyRandomizedPathMoveSelected")); // Use the value computed by Continue as an input to MoveSelectionResult.
                } // Continue into the remaining work only when this early-return condition does not hold.

                selectedOrdinal--; // Reduce the selected ordinal after the current step.
            } // Finish the current indexed update before advancing i.

            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Unable to select a greedy-randomized path-relinking move."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Leave the protected operation through its cleanup path.
        finally // Run this cleanup on both normal exit and exceptional exit.
        { // Enter the cleanup path on both normal and exceptional exit.
            ReturnBuffer(buffer); // Perform the return buffer operation before continuing with this path.
        } // Complete cleanup before control leaves the protected operation.
    } // Return the selected item or outcome before the caller applies the next update.

    private static bool IsEligible( // Expose the result of is eligible through the bool contract.
        double fitness, // Use the fitness data supplied by the caller.
        double threshold, // Use the decision threshold supplied by the caller.
        OptimizationSense sense) => // Interpret objective comparisons using the caller's direction.
        sense == OptimizationSense.Minimize // Produce the result of IsEligible from this expression.
            ? fitness <= threshold // Use this value when the preceding condition holds.
            : fitness >= threshold; // Use this alternative when the preceding condition fails.

    private static int RequiredReduction( // Expose the result of required reduction through the int contract.
        int initialDistance, // Receive the initial distance through the int contract.
        double pathFraction) // Receive the path fraction through the double contract.
    { // Prepare the local state needed to produce the result of RequiredReduction.
        if (initialDistance <= 0) // Enter this case when the value reaches the lower side of the comparison boundary.
        { // Resolve this case immediately instead of running the rest of the operation.
            return 0; // Report the fixed numeric outcome for this case.
        } // Continue into the remaining work only when this early-return condition does not hold.

        return Math.Max( // Return the result of the operation configured by the following arguments.
            1, // Use this as the first value in the max comparison.
            (int)Math.Ceiling(initialDistance * pathFraction)); // Compare against this second value before choosing the max.
    } // End RequiredReduction after resolving its result or failure path.

    private void PromoteVisitedProbe( // Perform promote visited probe using the supplied inputs.
        in TSolution solution, // Inspect the current solution without replacing the caller's value.
        double fitness, // Use the fitness data supplied by the caller.
        long evaluationIndex, // Use the caller's evaluation index to scope this operation.
        OptimizationContext<TSolution> context, // Use the context carrying run state and services supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner) // Use the solution snapshot policy supplied by the caller.
    { // Limit intermediate state for PromoteVisitedProbe to the current operation.
        if (!context.WouldImprove(fitness)) // Handle the case rejected by the predicate.
        { // Resolve this case immediately instead of running the rest of the operation.
            return; // Exit this path before performing the remaining work of the operation.
        } // Continue into the remaining work only when this early-return condition does not hold.

        TSolution snapshot = solutionCloner.Clone(solution); // Keep the snapshot local to the operation that uses it below.
        context.PromoteOwnedExternalProbeSnapshot(snapshot, fitness, evaluationIndex); // Perform the promote owned external probe snapshot operation before continuing with this path.
    } // Return control to the caller after PromoteVisitedProbe completes.

    private int GetValidatedDistance( // Expose the result of get validated distance through the int contract.
        in TSolution first, // Receive the first through the TSolution contract.
        in TSolution second, // Receive the second through the TSolution contract.
        IOptimizationProblem<TSolution> problem) // Use the problem definition supplied by the caller.
    { // Resolve the requested value from the available inputs and state.
        int distance = _distance.GetDistance(in first, in second, problem); // Compute the computed distance once for the operations that follow.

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

        TUndo undo = _moveOperator.CaptureUndo(in solution, in move); // Keep the undo local to the operation that uses it below.
        _moveOperator.Apply(ref solution, in move); // Apply the prepared operation through Apply at this point.

        try // Run the operation under its associated recovery or cleanup policy.
        { // Protect this work with the cleanup that follows.
            double evaluatedFitness = problem.Evaluate(solution); // Keep the evaluated fitness local to the operation that uses it below.

            if (double.IsNaN(evaluatedFitness)) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The objective returned NaN during path relinking."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Continue into the operation only when the guard permits it.

            return evaluatedFitness; // Pass the resulting evaluated fitness back to the caller.
        } // Leave the protected operation through its cleanup path.
        finally // Run this cleanup on both normal exit and exceptional exit.
        { // Enter the cleanup path on both normal and exceptional exit.
            _moveOperator.Undo(ref solution, in move, in undo); // Perform the undo operation before continuing with this path.
        } // Complete cleanup before control leaves the protected operation.
    } // Finish this evaluation path before returning control to the caller.

    private static void ValidateCommon( // Check the supplied state or options before letting downstream operations use them.
        double initiatingFitness, // Receive the initiating fitness through the double contract.
        OptimizationContext<TSolution> context, // Use the context carrying run state and services supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        int maximumPathSteps) // Receive the maximum path steps through the int contract.
    { // Check the preconditions handled by ValidateCommon.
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
    } // Return normally once the applicable validation checks have passed.

    private static void ReturnBuffer(CandidateProbe[] buffer) => // Perform return buffer using the supplied inputs.
        ArrayPool<CandidateProbe>.Shared.Return( // Produce the result of ReturnBuffer from this expression.
            buffer, // Pass the search workspace to Return.
            clearArray: RuntimeHelpers.IsReferenceOrContainsReferences<CandidateProbe>()); // Set the clear array input explicitly for Return.

    private readonly record struct CandidateProbe( // Keep the supplied values together in the CandidateProbe record.
        TMove Move, // Receive the move through the TMove contract.
        double Fitness, // Receive the fitness through the double contract.
        long EvaluationIndex); // Use the caller's evaluation index to scope this operation.

    private readonly record struct MoveSelectionResult( // Keep the supplied values together in the MoveSelectionResult record.
        bool Selected, // Receive the selected through the bool contract.
        TMove Move, // Receive the move through the TMove contract.
        double Fitness, // Receive the fitness through the double contract.
        long EvaluationIndex, // Use the caller's evaluation index to scope this operation.
        long CandidateEvaluations, // Receive the candidate evaluations through the long contract.
        StoppingDecision StoppingDecision); // Receive the stopping decision through the StoppingDecision contract.
} // End the scope of the members that make up AdvancedPathRelinkingProcedure.