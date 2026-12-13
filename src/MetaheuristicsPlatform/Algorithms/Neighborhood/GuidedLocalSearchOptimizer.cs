using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods; // Use the shared neighborhood definition and candidate enumeration contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory.Moves; // Use the platform contracts for proposing, evaluating, and applying moves.

namespace MetaheuristicsPlatform.Algorithms.Neighborhood; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Neighborhood namespace.

/// <summary>
/// Canonical Guided Local Search (GLS) of Voudouris and Tsang.
/// Local descent is performed on an augmented objective while the common
/// <see cref="OptimizationContext{TSolution}"/> continues to own the original
/// objective, best-so-far state, accounting, callbacks and stopping.
/// </summary>
public sealed class GuidedLocalSearchOptimizer< // Keep the state and operations for GuidedLocalSearchOptimizer together.
    TSolution, // Keep the implementation generic over TSolution.
    TMove, // Keep the implementation generic over TMove.
    TUndo, // Keep the implementation generic over TUndo.
    TMoveEnumerator, // Keep the implementation generic over TMoveEnumerator.
    TFeature, // Keep the implementation generic over TFeature.
    TFeatureEnumerator> : // Keep the implementation generic over TFeatureEnumerator.
    IMetaheuristic<TSolution, GuidedLocalSearchParameters> // Provide the IMetaheuristic<TSolution, GuidedLocalSearchParameters> contract through this implementation.
    where TMoveEnumerator : struct, INeighborhoodEnumerator<TMove> // Require TMoveEnumerator to satisfy the operations used by this generic implementation.
    where TFeature : notnull // Require TFeature to satisfy the operations used by this generic implementation.
    where TFeatureEnumerator : struct, IGuidedLocalSearchFeatureEnumerator<TFeature> // Require TFeatureEnumerator to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for GuidedLocalSearchOptimizer within this type.
    private readonly INeighborhoodSearchInitialSolutionGenerator<TSolution> _initialGenerator; // Keep the initial generator as state owned by this type.
    private readonly IEnumeratedNeighborhood<TSolution, TMove, TMoveEnumerator> _neighborhood; // Keep the neighborhood as state owned by this type.
    private readonly IReversibleMoveOperator<TSolution, TMove, TUndo> _moveOperator; // Keep the move operator as state owned by this type.
    private readonly IGuidedLocalSearchFeatureModel< // Keep the feature model as state owned by this type.
        TSolution, // Bind IGuidedLocalSearchFeatureModel's generic slot 1 to TSolution.
        TFeature, // Bind IGuidedLocalSearchFeatureModel's generic slot 2 to TFeature.
        TFeatureEnumerator> _featureModel; // Bind IGuidedLocalSearchFeatureModel's generic slot 3 to TFeatureEnumerator.
    private readonly IMoveObjectiveDeltaEvaluator<TSolution, TMove>? _objectiveDeltaEvaluator; // Keep the objective delta evaluator as state owned by this type.
    private readonly IGuidedLocalSearchPenaltyDeltaEvaluator< // Keep the penalty delta evaluator as state owned by this type.
        TSolution, // Bind IGuidedLocalSearchPenaltyDeltaEvaluator's generic slot 1 to TSolution.
        TMove, // Bind IGuidedLocalSearchPenaltyDeltaEvaluator's generic slot 2 to TMove.
        TFeature>? _penaltyDeltaEvaluator; // Bind IGuidedLocalSearchPenaltyDeltaEvaluator's generic slot 3 to TFeature.
    private readonly IMoveApplicability<TSolution, TMove>? _moveApplicability; // Keep the move applicability as state owned by this type.
    private readonly IEqualityComparer<TFeature>? _featureComparer; // Keep the feature comparer as state owned by this type.

    /// <summary>Creates a canonical generic Guided Local Search optimizer.</summary>
    public GuidedLocalSearchOptimizer( // Creates a canonical generic Guided Local Search optimizer.
        INeighborhoodSearchInitialSolutionGenerator<TSolution> initialGenerator, // Receive the initial generator through the INeighborhoodSearchInitialSolutionGenerator<TSolution> contract.
        IEnumeratedNeighborhood<TSolution, TMove, TMoveEnumerator> neighborhood, // Receive the neighborhood through the IEnumeratedNeighborhood<TSolution, TMove, TMoveEnumerator> contract.
        IReversibleMoveOperator<TSolution, TMove, TUndo> moveOperator, // Receive the move operator through the IReversibleMoveOperator<TSolution, TMove, TUndo> contract.
        IGuidedLocalSearchFeatureModel< // Supply the type arguments used by IGuidedLocalSearchFeatureModel.
            TSolution, // Bind IGuidedLocalSearchFeatureModel's generic slot 1 to TSolution.
            TFeature, // Bind IGuidedLocalSearchFeatureModel's generic slot 2 to TFeature.
            TFeatureEnumerator> featureModel, // Bind IGuidedLocalSearchFeatureModel's generic slot 3 to TFeatureEnumerator.
        IMoveObjectiveDeltaEvaluator<TSolution, TMove>? objectiveDeltaEvaluator = null, // Receive the objective delta evaluator through the IMoveObjectiveDeltaEvaluator<TSolution, TMove>? contract.
        IGuidedLocalSearchPenaltyDeltaEvaluator< // Supply the type arguments used by IGuidedLocalSearchPenaltyDeltaEvaluator.
            TSolution, // Bind IGuidedLocalSearchPenaltyDeltaEvaluator's generic slot 1 to TSolution.
            TMove, // Bind IGuidedLocalSearchPenaltyDeltaEvaluator's generic slot 2 to TMove.
            TFeature>? penaltyDeltaEvaluator = null, // Bind IGuidedLocalSearchPenaltyDeltaEvaluator's generic slot 3 to TFeature.
        IMoveApplicability<TSolution, TMove>? moveApplicability = null, // Receive the move applicability through the IMoveApplicability<TSolution, TMove>? contract.
        IEqualityComparer<TFeature>? featureComparer = null) // Receive the feature comparer through the IEqualityComparer<TFeature>? contract.
    { // Establish the initial state of GuidedLocalSearchOptimizer.
        _initialGenerator = // Set the initial generator for later work on this path.
            initialGenerator ?? throw new ArgumentNullException(nameof(initialGenerator)); // Compute the next initial generator from the following expression.
        _neighborhood = // Set the neighborhood for later work on this path.
            neighborhood ?? throw new ArgumentNullException(nameof(neighborhood)); // Compute the next neighborhood from the following expression.
        _moveOperator = // Set the move operator for later work on this path.
            moveOperator ?? throw new ArgumentNullException(nameof(moveOperator)); // Compute the next move operator from the following expression.
        _featureModel = // Set the feature model for later work on this path.
            featureModel ?? throw new ArgumentNullException(nameof(featureModel)); // Compute the next feature model from the following expression.
        _objectiveDeltaEvaluator = objectiveDeltaEvaluator; // Set the objective delta evaluator for later work on this path.
        _penaltyDeltaEvaluator = penaltyDeltaEvaluator; // Set the penalty delta evaluator for later work on this path.
        _moveApplicability = moveApplicability; // Set the move applicability for later work on this path.
        _featureComparer = featureComparer; // Set the feature comparer for later work on this path.
    } // Complete GuidedLocalSearchOptimizer construction after its initialization steps.

    /// <inheritdoc />
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the descriptor through this member.
    { // Supply the configuration values before the constructed object is used.
        Id = "guided-local-search-voudouris-tsang-1999", // Set the id for later work on this path.
        Name = "Guided Local Search - Voudouris-Tsang", // Set the constructed object's name before using it.
        Acronym = "GLS", // Set the constructed object's acronym before using it.
        SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
        Families = MetaheuristicFamily.TrajectoryBased | MetaheuristicFamily.LocalSearch, // Set the constructed object's families before using it.
        Mechanisms = MetaheuristicMechanism.Neighborhood | // Set the constructed object's mechanisms before using it.
                     MetaheuristicMechanism.Trajectory | // Include this flag alongside the other capabilities described by the mask.
                     MetaheuristicMechanism.MemoryBased, // Include this flag alongside the other capabilities described by the mask.
        SearchSpaces = SearchSpaceKind.Continuous | // Set the constructed object's search spaces before using it.
                       SearchSpaceKind.Binary | // Include this representation in the descriptor's supported-space mask.
                       SearchSpaceKind.Integer | // Include this representation in the descriptor's supported-space mask.
                       SearchSpaceKind.Permutation | // Include this representation in the descriptor's supported-space mask.
                       SearchSpaceKind.Combinatorial | // Include this representation in the descriptor's supported-space mask.
                       SearchSpaceKind.Mixed, // Include mixed variable representations in the supported-space mask.
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References = new[] // Set the constructed object's references before using it.
        { // List the values in the order expected by the receiving operation.
            GuidedLocalSearchReferences.TsangVoudouris1997, // Set entry 0 in the ordered data supplied by this initializer.
            GuidedLocalSearchReferences.VoudourisTsang1999 // Set entry 1 in the ordered data supplied by this initializer.
        } // Keep the array entries together as one ordered input.
    }; // Complete the initialized value before exposing it to subsequent work.

    /// <inheritdoc />
    public GuidedLocalSearchParameters CreateDefaultParameters() => new(); // Construct the default parameters consumed by the caller.

    /// <inheritdoc />
    public OptimizationResult<TSolution> Optimize( // Run the configured search using the objective, representation, and controls provided by the caller.
        IOptimizationProblem<TSolution> problem, // Use the problem definition supplied by the caller.
        GuidedLocalSearchParameters parameters, // Use the method-specific settings supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        IStoppingCriterion stoppingCriterion, // Receive the policy that decides when to stop at a checkpoint.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        IOptimizationCallback<TSolution>? callback = null, // Use the progress observer supplied by the caller.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.
        ArgumentNullException.ThrowIfNull(stoppingCriterion); // Require the policy that controls termination at search checkpoints.
        parameters.Validate(); // Reject inconsistent search settings before using them.

        var context = new OptimizationContext<TSolution>( // Keep the context local to the operation that uses it below.
            Descriptor, // Supply Descriptor as input 1 to OptimizationContext<TSolution>.
            problem, // Pass the problem definition to OptimizationContext<TSolution>.
            solutionCloner, // Pass the solution snapshot policy to OptimizationContext<TSolution>.
            stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<TSolution>.
            options, // Pass the configured execution controls to OptimizationContext<TSolution>.
            callback, // Pass the progress observer to OptimizationContext<TSolution>.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        context.Start(); // Publish the start of the run before its search steps proceed.

        TSolution current = _initialGenerator.Create(problem, context.Random); // Compute the incumbent solution once for the operations that follow.
        double currentObjective = context.Evaluate(current); // Compute the incumbent objective once for the operations that follow.

        var penalties = _featureComparer is null // Keep the penalties local to the operation that uses it below.
            ? new Dictionary<TFeature, int>() // Use this value when the preceding condition holds.
            : new Dictionary<TFeature, int>(_featureComparer); // Use this alternative when the preceding condition fails.

        var maximumUtilityFeatures = new List<TFeature>(); // Keep the maximum utility features local to the operation that uses it below.

        long currentPenaltySum = 0; // Keep the current penalty sum local to the operation that uses it below.
        long acceptedMoves = 0; // Initialize the accepted-move count before accumulating contributions.
        long totalPenaltyIncrements = 0; // Keep the total penalty increments local to the operation that uses it below.

        StoppingDecision stop = context.EvaluateStopping( // Check whether the current evaluation counters or state require termination.
            CreateState( // Compute the checkpoint decision using the operation and inputs below.
                0, // Use this fixed numeric input at argument 1 of CreateState.
                acceptedMoves, // Capture the accepted-move count in the state snapshot.
                penalties, // Capture the penalties tracked by the search in the state snapshot.
                totalPenaltyIncrements, // Carry the computed total penalty increments into CreateState.
                currentObjective, // Record the current incumbent objective in the progress snapshot.
                currentPenaltySum, // Carry the computed current penalty sum into CreateState.
                problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                parameters.PenaltyWeight)); // Use the configured penalty weight for this operation.

        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
        { // Take the requested termination path before starting another search step.
            return context.Complete(stop); // Finalize optimization through the shared context so its accounting is retained.
        } // Keep the early return scoped to a positive stop decision.

        GuidedDescentResult initialDescent = Descend( // Keep the initial descent local to the operation that uses it below.
            ref current, // Pass the incumbent solution to Descend.
            currentObjective, // Pass the incumbent objective to Descend.
            currentPenaltySum, // Supply currentPenaltySum as input 3 to Descend.
            penaltyUpdates: 0, // Set the penalty updates input explicitly for Descend.
            acceptedMoves, // Pass the accepted-move count to Descend.
            totalPenaltyIncrements, // Supply totalPenaltyIncrements as input 6 to Descend.
            penalties, // Pass the penalties tracked by the search to Descend.
            parameters, // Pass the method-specific settings to Descend.
            context, // Pass the context carrying run state and services to Descend.
            solutionCloner, // Pass the solution snapshot policy to Descend.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        currentObjective = initialDescent.Objective; // Update the incumbent objective for the current search step.
        currentPenaltySum = initialDescent.PenaltySum; // Set the current penalty sum for later work on this path.
        acceptedMoves = initialDescent.AcceptedMoves; // Update the accepted-move count for the current search step.

        if (initialDescent.StoppingDecision.ShouldStop) // Use the configured stopping decision before performing more search work.
        { // Honor the current stop decision before attempting more search work.
            return context.Complete(initialDescent.StoppingDecision); // Finalize optimization through the shared context so its accounting is retained.
        } // Keep the termination handling within the positive stop branch.

        for (int penaltyUpdate = 1; // Process the indexed range using penaltyUpdate to select the current entry.
             penaltyUpdate <= parameters.MaximumPenaltyUpdates; // Keep this pass within the range ending at parameters.MaximumPenaltyUpdates.
             penaltyUpdate++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the penaltyUpdate index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            maximumUtilityFeatures.Clear(); // Discard the previous contents before this storage is reused.
            double maximumUtility = FindMaximumUtilityFeatures( // Keep the maximum utility local to the operation that uses it below.
                in current, // Pass the incumbent solution to FindMaximumUtilityFeatures.
                penalties, // Pass the penalties tracked by the search to FindMaximumUtilityFeatures.
                maximumUtilityFeatures); // Supply maximumUtilityFeatures as input 3 to FindMaximumUtilityFeatures.

            if (maximumUtilityFeatures.Count == 0 || maximumUtility <= 0.0) // Take this branch when any of the stated alternatives holds.
            { // Apply the case selected by the size of the inputs or current state.
                var state = CreateState( // Compute the current algorithm state once for the operations that follow.
                    penaltyUpdate - 1, // Pass the difference of these values to CreateState.
                    acceptedMoves, // Capture the accepted-move count in the state snapshot.
                    penalties, // Capture the penalties tracked by the search in the state snapshot.
                    totalPenaltyIncrements, // Carry the computed total penalty increments into CreateState.
                    currentObjective, // Record the current incumbent objective in the progress snapshot.
                    currentPenaltySum, // Carry the computed current penalty sum into CreateState.
                    problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                    parameters.PenaltyWeight); // Use the configured penalty weight for this operation.

                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                        "NoPenalizableFeatures", // Supply the literal text used by Stop on this path.
                        "No active feature with strictly positive GLS utility remains."), // Supply the literal text used by Stop on this path.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Finish processing the size-dependent case.

            foreach (TFeature feature in maximumUtilityFeatures) // Process each feature from the supplied sequence.
            { // Handle the current feature from the input sequence.
                penalties.TryGetValue(feature, out int existingPenalty); // Look up the requested key and use the success flag before reading its value.
                penalties[feature] = checked(existingPenalty + 1); // Write the indexed entry from the penalties tracked by the search into its indexed slot.
            } // Finish the current feature before advancing the sequence.

            currentPenaltySum = checked( // Set the current penalty sum for later work on this path.
                currentPenaltySum + maximumUtilityFeatures.Count); // Store the updated value for later work in this operation.
            totalPenaltyIncrements = checked( // Set the total penalty increments for later work on this path.
                totalPenaltyIncrements + maximumUtilityFeatures.Count); // Store the updated value for later work in this operation.

            var penaltyState = CreateState( // Keep the penalty state local to the operation that uses it below.
                penaltyUpdate, // Carry the computed penalty update into CreateState.
                acceptedMoves, // Capture the accepted-move count in the state snapshot.
                penalties, // Capture the penalties tracked by the search in the state snapshot.
                totalPenaltyIncrements, // Carry the computed total penalty increments into CreateState.
                currentObjective, // Record the current incumbent objective in the progress snapshot.
                currentPenaltySum, // Carry the computed current penalty sum into CreateState.
                problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                parameters.PenaltyWeight); // Use the configured penalty weight for this operation.

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                currentObjective, // Record the current incumbent objective in the progress snapshot.
                penaltyState); // Supply penaltyState as input 2 to CompleteIteration.

            stop = context.EvaluateStopping(penaltyState); // Update the checkpoint decision for the current search step.
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return context.Complete(stop, penaltyState); // Finalize optimization through the shared context so its accounting is retained.
            } // Keep the early return scoped to a positive stop decision.

            GuidedDescentResult descent = Descend( // Keep the descent local to the operation that uses it below.
                ref current, // Pass the incumbent solution to Descend.
                currentObjective, // Pass the incumbent objective to Descend.
                currentPenaltySum, // Supply currentPenaltySum as input 3 to Descend.
                penaltyUpdate, // Supply penaltyUpdate as input 4 to Descend.
                acceptedMoves, // Pass the accepted-move count to Descend.
                totalPenaltyIncrements, // Supply totalPenaltyIncrements as input 6 to Descend.
                penalties, // Pass the penalties tracked by the search to Descend.
                parameters, // Pass the method-specific settings to Descend.
                context, // Pass the context carrying run state and services to Descend.
                solutionCloner, // Pass the solution snapshot policy to Descend.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            currentObjective = descent.Objective; // Update the incumbent objective for the current search step.
            currentPenaltySum = descent.PenaltySum; // Set the current penalty sum for later work on this path.
            acceptedMoves = descent.AcceptedMoves; // Update the accepted-move count for the current search step.

            if (descent.StoppingDecision.ShouldStop) // Use the configured stopping decision before performing more search work.
            { // Honor the current stop decision before attempting more search work.
                return context.Complete(descent.StoppingDecision); // Finalize optimization through the shared context so its accounting is retained.
            } // Keep the termination handling within the positive stop branch.
        } // Finish the current indexed update before advancing penaltyUpdate.

        var finalState = CreateState( // Keep the final state local to the operation that uses it below.
            parameters.MaximumPenaltyUpdates, // Use the configured maximum penalty updates for this operation.
            acceptedMoves, // Capture the accepted-move count in the state snapshot.
            penalties, // Capture the penalties tracked by the search in the state snapshot.
            totalPenaltyIncrements, // Carry the computed total penalty increments into CreateState.
            currentObjective, // Record the current incumbent objective in the progress snapshot.
            currentPenaltySum, // Carry the computed current penalty sum into CreateState.
            problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
            parameters.PenaltyWeight); // Use the configured penalty weight for this operation.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumGuidedPenaltyUpdates", // Supply the literal text used by Stop on this path.
                "The configured Guided Local Search penalty-update limit was reached."), // Supply the literal text used by Stop on this path.
            finalState); // Supply finalState as input 2 to Complete.
    } // End the run after its result or stopping path has been resolved.

    private GuidedDescentResult Descend( // Expose the result of descend through the GuidedDescentResult contract.
        ref TSolution solution, // Allow this operation to update the caller's incumbent solution reference or value.
        double currentObjective, // Receive the objective already associated with the incumbent solution.
        long currentPenaltySum, // Receive the current penalty sum through the long contract.
        int penaltyUpdates, // Receive the penalty updates through the int contract.
        long acceptedMoves, // Use the accepted-move count supplied by the caller.
        long totalPenaltyIncrements, // Receive the total penalty increments through the long contract.
        Dictionary<TFeature, int> penalties, // Use the penalties tracked by the search supplied by the caller.
        GuidedLocalSearchParameters parameters, // Use the method-specific settings supplied by the caller.
        OptimizationContext<TSolution> context, // Use the context carrying run state and services supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the local state needed to produce the result of Descend.
        int acceptedInPhase = 0; // Keep the accepted in phase local to the operation that uses it below.

        while (acceptedInPhase < parameters.MaximumAcceptedMovesPerPenaltyPhase) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            double currentAugmented = Augment( // Keep the current augmented local to the operation that uses it below.
                currentObjective, // Pass the incumbent objective to Augment.
                currentPenaltySum, // Supply currentPenaltySum as input 2 to Augment.
                context.Problem.Sense, // Pass the configured optimization direction to Augment.
                parameters.PenaltyWeight); // Use the configured penalty weight for this operation.

            TMoveEnumerator enumerator = _neighborhood.GetEnumerator(in solution); // Keep the enumerator local to the operation that uses it below.

            bool selected = false; // Keep the selected local to the operation that uses it below.
            TMove selectedMove = default!; // Keep the selected move local to the operation that uses it below.
            double selectedObjective = currentObjective; // Keep the selected objective local to the operation that uses it below.
            long selectedPenaltySum = currentPenaltySum; // Keep the selected penalty sum local to the operation that uses it below.
            double selectedAugmented = currentAugmented; // Keep the selected augmented local to the operation that uses it below.

            while (enumerator.MoveNext(out TMove move)) // Recheck the continuation condition before performing another pass.
            { // Perform one pass while the loop condition still permits progress.
                cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

                if (_moveApplicability is not null && // Require all the stated predicates before taking this branch.
                    !_moveApplicability.IsApplicable(in solution, in move)) // Require this additional condition before taking the guarded path.
                { // Exclude the current entry from the rest of this iteration.
                    continue; // Leave this entry out of the remaining work for the current pass.
                } // Process only entries that survive this filter.

                (double candidateObjective, long candidatePenaltySum) = // Assign the returned values to their respective local slots.
                    EvaluateCandidate( // Supply the final input to EvaluateCandidate before using its outcome.
                        ref solution, // Supply the solution representation to the evaluation operation.
                        currentObjective, // Supply the incumbent objective to the evaluation operation.
                        currentPenaltySum, // Supply currentPenaltySum as input 3 to EvaluateCandidate.
                        in move, // Pass the existing move by read-only reference without copying its representation.
                        penalties, // Supply the penalties tracked by the search to the evaluation operation.
                        context.Problem); // Use context's problem as an input to EvaluateCandidate.

                if (candidatePenaltySum < 0) // Reject the invalid input or state before the remaining operation can use it.
                { // Stop at the input or state boundary when the preceding guard fails.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "A GLS penalty-delta evaluator returned a negative penalty sum."); // Supply this fixed value at argument 1 of InvalidOperationException.
                } // Continue into the operation only when the guard permits it.

                var probeState = CreateState( // Keep the probe state local to the operation that uses it below.
                    penaltyUpdates, // Carry the computed penalty updates into CreateState.
                    acceptedMoves, // Capture the accepted-move count in the state snapshot.
                    penalties, // Capture the penalties tracked by the search in the state snapshot.
                    totalPenaltyIncrements, // Carry the computed total penalty increments into CreateState.
                    currentObjective, // Record the current incumbent objective in the progress snapshot.
                    currentPenaltySum, // Carry the computed current penalty sum into CreateState.
                    context.Problem.Sense, // Capture the configured optimization direction in the state snapshot.
                    parameters.PenaltyWeight); // Use the configured penalty weight for this operation.

                long evaluationIndex = // Record the evaluation index for later lookup or update.
                    context.RegisterExternalProbeEvaluation( // Compute evaluation index from the inputs supplied in the following call.
                        candidateObjective, // Pass the proposed candidate objective to RegisterExternalProbeEvaluation.
                        probeState); // Supply probeState as input 2 to RegisterExternalProbeEvaluation.

                if (context.WouldImprove(candidateObjective)) // Use the predicate's outcome to decide whether to enter the guarded work.
                { // Keep the work that depends on this condition within the guarded path.
                    TUndo snapshotUndo = // Keep the snapshot undo local to the operation that uses it below.
                        _moveOperator.CaptureUndo(in solution, in move); // Use the result of CaptureUndo as the snapshot undo for subsequent work.
                    _moveOperator.Apply(ref solution, in move); // Apply the prepared operation through Apply at this point.

                    TSolution snapshot; // Reserve the local snapshot for the value established below.
                    try // Run the operation under its associated recovery or cleanup policy.
                    { // Protect this work with the cleanup that follows.
                        snapshot = solutionCloner.Clone(solution); // Replace the snapshot with the value returned by Clone.
                    } // Leave the protected operation through its cleanup path.
                    finally // Run this cleanup on both normal exit and exceptional exit.
                    { // Enter the cleanup path on both normal and exceptional exit.
                        _moveOperator.Undo( // Perform the undo operation before continuing with this path.
                            ref solution, // Pass the solution representation to Undo.
                            in move, // Pass the existing move by read-only reference without copying its representation.
                            in snapshotUndo); // Pass snapshotUndo by read-only reference to Undo.
                    } // Complete cleanup before control leaves the protected operation.

                    context.PromoteOwnedExternalProbeSnapshot( // Perform the promote owned external probe snapshot operation before continuing with this path.
                        snapshot, // Supply snapshot as input 1 to PromoteOwnedExternalProbeSnapshot.
                        candidateObjective, // Pass the proposed candidate objective to PromoteOwnedExternalProbeSnapshot.
                        evaluationIndex, // Use the current evaluation index for PromoteOwnedExternalProbeSnapshot.
                        probeState); // Supply probeState as input 4 to PromoteOwnedExternalProbeSnapshot.
                } // Rejoin the enclosing operation after handling this condition.

                StoppingDecision probeStop = // Keep the probe stop local to the operation that uses it below.
                    context.EvaluateStopping(probeState); // Use the result of EvaluateStopping as the probe stop for subsequent work.
                if (probeStop.ShouldStop) // Use the configured stopping decision before performing more search work.
                { // Honor the current stop decision before attempting more search work.
                    return new GuidedDescentResult( // Package this path's result using GuidedDescentResult.
                        currentObjective, // Pass the incumbent objective to GuidedDescentResult.
                        currentPenaltySum, // Supply currentPenaltySum as input 2 to GuidedDescentResult.
                        acceptedMoves, // Pass the accepted-move count to GuidedDescentResult.
                        localOptimum: false, // Set the local optimum input explicitly for GuidedDescentResult.
                        probeStop); // Supply probeStop as input 5 to GuidedDescentResult.
                } // Keep the termination handling within the positive stop branch.

                if (double.IsNaN(candidateObjective)) // Use the predicate's outcome to decide whether to enter the guarded work.
                { // Exclude the current entry from the rest of this iteration.
                    continue; // Leave this entry out of the remaining work for the current pass.
                } // Process only entries that survive this filter.

                double candidateAugmented = Augment( // Keep the candidate augmented local to the operation that uses it below.
                    candidateObjective, // Pass the proposed candidate objective to Augment.
                    candidatePenaltySum, // Supply candidatePenaltySum as input 2 to Augment.
                    context.Problem.Sense, // Pass the configured optimization direction to Augment.
                    parameters.PenaltyWeight); // Use the configured penalty weight for this operation.

                if (!context.Problem.Sense.IsBetter( // Handle the case rejected by the predicate.
                        candidateAugmented, // Supply candidateAugmented as input 1 to IsBetter.
                        currentAugmented)) // Supply currentAugmented as input 2 to IsBetter.
                { // Enter the replacement path only for a better objective under the configured sense.
                    continue; // Leave this entry out of the remaining work for the current pass.
                } // Keep the improvement update within the successful comparison branch.

                if (parameters.SelectionPolicy == // Apply the case that requires these values to match.
                    LocalSearchSelectionPolicy.FirstImprovement) // Compare the preceding value against this reference.
                { // Keep the work that depends on this condition within the guarded path.
                    selected = true; // Set the selected for later work on this path.
                    selectedMove = move; // Set the selected move for later work on this path.
                    selectedObjective = candidateObjective; // Set the selected objective for later work on this path.
                    selectedPenaltySum = candidatePenaltySum; // Set the selected penalty sum for later work on this path.
                    selectedAugmented = candidateAugmented; // Set the selected augmented for later work on this path.
                    break; // End the current traversal once this branch establishes its outcome.
                } // Rejoin the enclosing operation after handling this condition.

                if (!selected || // Take this branch when any of the stated alternatives holds.
                    context.Problem.Sense.IsBetter( // Allow this alternative condition to satisfy the check.
                        candidateAugmented, // Supply candidateAugmented as input 1 to IsBetter.
                        selectedAugmented)) // Supply selectedAugmented as input 2 to IsBetter.
                { // Enter the replacement path only for a better objective under the configured sense.
                    selected = true; // Set the selected for later work on this path.
                    selectedMove = move; // Set the selected move for later work on this path.
                    selectedObjective = candidateObjective; // Set the selected objective for later work on this path.
                    selectedPenaltySum = candidatePenaltySum; // Set the selected penalty sum for later work on this path.
                    selectedAugmented = candidateAugmented; // Set the selected augmented for later work on this path.
                } // Keep the improvement update within the successful comparison branch.
            } // Return to the condition before attempting another pass.

            if (!selected) // Handle the case rejected by the predicate.
            { // Resolve this case immediately instead of running the rest of the operation.
                return new GuidedDescentResult( // Package this path's result using GuidedDescentResult.
                    currentObjective, // Pass the incumbent objective to GuidedDescentResult.
                    currentPenaltySum, // Supply currentPenaltySum as input 2 to GuidedDescentResult.
                    acceptedMoves, // Pass the accepted-move count to GuidedDescentResult.
                    localOptimum: true, // Set the local optimum input explicitly for GuidedDescentResult.
                    StoppingDecision.Continue("GuidedLocalOptimum")); // Use the value computed by Continue as an input to GuidedDescentResult.
            } // Continue into the remaining work only when this early-return condition does not hold.

            _moveOperator.Apply(ref solution, in selectedMove); // Apply the prepared operation through Apply at this point.
            currentObjective = selectedObjective; // Update the incumbent objective for the current search step.
            currentPenaltySum = selectedPenaltySum; // Set the current penalty sum for later work on this path.
            acceptedMoves++; // Advance the accepted-move count after accounting for the current item.
            acceptedInPhase++; // Advance the accepted in phase after processing the current value.

            var state = CreateState( // Compute the current algorithm state once for the operations that follow.
                penaltyUpdates, // Carry the computed penalty updates into CreateState.
                acceptedMoves, // Capture the accepted-move count in the state snapshot.
                penalties, // Capture the penalties tracked by the search in the state snapshot.
                totalPenaltyIncrements, // Carry the computed total penalty increments into CreateState.
                currentObjective, // Record the current incumbent objective in the progress snapshot.
                currentPenaltySum, // Carry the computed current penalty sum into CreateState.
                context.Problem.Sense, // Capture the configured optimization direction in the state snapshot.
                parameters.PenaltyWeight); // Use the configured penalty weight for this operation.

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                currentObjective, // Record the current incumbent objective in the progress snapshot.
                state); // Publish the algorithm-specific state after completing this iteration.

            StoppingDecision stepStop = // Keep the step stop local to the operation that uses it below.
                context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.
            if (stepStop.ShouldStop) // Use the configured stopping decision before performing more search work.
            { // Honor the current stop decision before attempting more search work.
                return new GuidedDescentResult( // Package this path's result using GuidedDescentResult.
                    currentObjective, // Pass the incumbent objective to GuidedDescentResult.
                    currentPenaltySum, // Supply currentPenaltySum as input 2 to GuidedDescentResult.
                    acceptedMoves, // Pass the accepted-move count to GuidedDescentResult.
                    localOptimum: false, // Set the local optimum input explicitly for GuidedDescentResult.
                    stepStop); // Supply stepStop as input 5 to GuidedDescentResult.
            } // Keep the termination handling within the positive stop branch.
        } // Return to the condition before attempting another pass.

        return new GuidedDescentResult( // Package this path's result using GuidedDescentResult.
            currentObjective, // Pass the incumbent objective to GuidedDescentResult.
            currentPenaltySum, // Supply currentPenaltySum as input 2 to GuidedDescentResult.
            acceptedMoves, // Pass the accepted-move count to GuidedDescentResult.
            localOptimum: false, // Set the local optimum input explicitly for GuidedDescentResult.
            StoppingDecision.Continue( // Use the value computed by Continue as an input to GuidedDescentResult.
                "MaximumAcceptedMovesPerPenaltyPhase")); // Supply the literal text used by Continue on this path.
    } // End Descend after resolving its result or failure path.

    private (double Objective, long PenaltySum) EvaluateCandidate( // Expose the result of evaluate candidate through the (double Objective, long PenaltySum) contract.
        ref TSolution solution, // Allow this operation to update the caller's incumbent solution reference or value.
        double currentObjective, // Receive the objective already associated with the incumbent solution.
        long currentPenaltySum, // Receive the current penalty sum through the long contract.
        in TMove move, // Receive the move through the TMove contract.
        IReadOnlyDictionary<TFeature, int> penalties, // Use the penalties tracked by the search supplied by the caller.
        IOptimizationProblem<TSolution> problem) // Use the problem definition supplied by the caller.
    { // Keep the evaluation state and temporary results scoped to this call.
        double candidateObjective = default; // Keep the candidate objective local to the operation that uses it below.
        bool hasObjective = // Keep the has objective local to the operation that uses it below.
            _objectiveDeltaEvaluator is not null && // Provide the initial value for the has objective.
            _objectiveDeltaEvaluator.TryEvaluateCandidateObjective( // Require this additional condition before taking the guarded path.
                in solution, // Pass the solution representation to TryEvaluateCandidateObjective.
                currentObjective, // Pass the incumbent objective to TryEvaluateCandidateObjective.
                in move, // Pass the existing move by read-only reference without copying its representation.
                out candidateObjective); // Pass the proposed candidate objective to TryEvaluateCandidateObjective.

        long candidatePenaltySum = default; // Keep the candidate penalty sum local to the operation that uses it below.
        bool hasPenaltySum = // Keep the has penalty sum local to the operation that uses it below.
            _penaltyDeltaEvaluator is not null && // Provide the initial value for the has penalty sum.
            _penaltyDeltaEvaluator.TryEvaluateCandidatePenaltySum( // Require this additional condition before taking the guarded path.
                in solution, // Pass the solution representation to TryEvaluateCandidatePenaltySum.
                currentPenaltySum, // Supply currentPenaltySum as input 2 to TryEvaluateCandidatePenaltySum.
                in move, // Pass the existing move by read-only reference without copying its representation.
                penalties, // Pass the penalties tracked by the search to TryEvaluateCandidatePenaltySum.
                out candidatePenaltySum); // Receive candidatePenaltySum as an output of TryEvaluateCandidatePenaltySum.

        if (hasObjective && hasPenaltySum) // Require all the stated predicates before taking this branch.
        { // Resolve this case immediately instead of running the rest of the operation.
            return (candidateObjective, candidatePenaltySum); // Return the result of this expression to the caller.
        } // Continue into the remaining work only when this early-return condition does not hold.

        TUndo undo = // Keep the undo local to the operation that uses it below.
            _moveOperator.CaptureUndo(in solution, in move); // Use the result of CaptureUndo as the undo for subsequent work.
        _moveOperator.Apply(ref solution, in move); // Apply the prepared operation through Apply at this point.

        try // Run the operation under its associated recovery or cleanup policy.
        { // Protect this work with the cleanup that follows.
            if (!hasObjective) // Handle the case rejected by the predicate.
            { // Keep the work that depends on this condition within the guarded path.
                candidateObjective = problem.Evaluate(solution); // Update the proposed candidate objective for the current search step.
            } // Rejoin the enclosing operation after handling this condition.

            if (!hasPenaltySum) // Handle the case rejected by the predicate.
            { // Keep the work that depends on this condition within the guarded path.
                candidatePenaltySum = // Replace the candidate penalty sum with the value returned by ComputePenaltySum.
                    ComputePenaltySum(in solution, penalties); // Use the result of ComputePenaltySum to refresh the candidate penalty sum.
            } // Rejoin the enclosing operation after handling this condition.

            return (candidateObjective, candidatePenaltySum); // Return the result of this expression to the caller.
        } // Leave the protected operation through its cleanup path.
        finally // Run this cleanup on both normal exit and exceptional exit.
        { // Enter the cleanup path on both normal and exceptional exit.
            _moveOperator.Undo( // Perform the undo operation before continuing with this path.
                ref solution, // Pass the solution representation to Undo.
                in move, // Pass the existing move by read-only reference without copying its representation.
                in undo); // Pass undo by read-only reference to Undo.
        } // Complete cleanup before control leaves the protected operation.
    } // Finish this evaluation path before returning control to the caller.

    private long ComputePenaltySum( // Calculate the penalty sum from the supplied inputs.
        in TSolution solution, // Inspect the current solution without replacing the caller's value.
        IReadOnlyDictionary<TFeature, int> penalties) // Use the penalties tracked by the search supplied by the caller.
    { // Perform this calculation using local intermediate values.
        long sum = 0; // Initialize the running sum before accumulating contributions.
        TFeatureEnumerator enumerator = // Keep the enumerator local to the operation that uses it below.
            _featureModel.GetEnumerator(in solution); // Use the result of GetEnumerator as the enumerator for subsequent work.

        while (enumerator.MoveNext(out TFeature feature)) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            if (penalties.TryGetValue(feature, out int penalty)) // Use the predicate's outcome to decide whether to enter the guarded work.
            { // Use the lookup result only on the path that found a stored value.
                sum = checked(sum + penalty); // Update the running sum for the current search step.
            } // Finish handling the existing entry before leaving the lookup branch.
        } // Return to the condition before attempting another pass.

        return sum; // Return the running sum to the caller.
    } // Complete the calculation before returning to the surrounding algorithm.

    private double FindMaximumUtilityFeatures( // Expose the result of find maximum utility features through the double contract.
        in TSolution solution, // Inspect the current solution without replacing the caller's value.
        IReadOnlyDictionary<TFeature, int> penalties, // Use the penalties tracked by the search supplied by the caller.
        List<TFeature> maximumUtilityFeatures) // Receive the maximum utility features through the List<TFeature> contract.
    { // Prepare the local state needed to produce the result of FindMaximumUtilityFeatures.
        double maximumUtility = double.NegativeInfinity; // Keep the maximum utility local to the operation that uses it below.
        TFeatureEnumerator enumerator = // Keep the enumerator local to the operation that uses it below.
            _featureModel.GetEnumerator(in solution); // Use the result of GetEnumerator as the enumerator for subsequent work.

        while (enumerator.MoveNext(out TFeature feature)) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            double cost = // Keep the cost local to the operation that uses it below.
                _featureModel.GetFeatureCost(in solution, in feature); // Use the result of GetFeatureCost as the cost for subsequent work.

            if (!double.IsFinite(cost) || cost < 0.0) // Reject the invalid input or state before the remaining operation can use it.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "GLS feature costs must be finite and non-negative."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Keep the validation failure inside the guard condition.

            penalties.TryGetValue(feature, out int penalty); // Look up the requested key and use the success flag before reading its value.
            double utility = cost / (1.0 + penalty); // Keep the utility local to the operation that uses it below.

            if (utility > maximumUtility) // Enter this case when the value reaches the upper side of the comparison boundary.
            { // Keep the work that requires this condition separate from its alternative.
                maximumUtility = utility; // Set the maximum utility for later work on this path.
                maximumUtilityFeatures.Clear(); // Discard the previous contents before this storage is reused.
                maximumUtilityFeatures.Add(feature); // Retain the supplied entry in the destination collection.
            } // Finish the selected case before the common continuation.
            else if (utility.Equals(maximumUtility)) // Use the completed condition to select whether this branch may proceed.
            { // Keep the work that depends on this condition within the guarded path.
                maximumUtilityFeatures.Add(feature); // Retain the supplied entry in the destination collection.
            } // Rejoin the enclosing operation after handling this condition.
        } // Return to the condition before attempting another pass.

        return maximumUtility; // Pass the resulting maximum utility back to the caller.
    } // End FindMaximumUtilityFeatures after resolving its result or failure path.

    private static double Augment( // Expose the result of augment through the double contract.
        double objective, // Use the objective value supplied by the caller.
        long penaltySum, // Receive the penalty sum through the long contract.
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        double penaltyWeight) // Receive the penalty weight through the double contract.
    { // Prepare the local state needed to produce the result of Augment.
        double scaledPenalty = penaltyWeight * penaltySum; // Keep the scaled penalty local to the operation that uses it below.

        return sense == OptimizationSense.Minimize // Choose the caller-visible result according to the condition below.
            ? objective + scaledPenalty // Use this value when the preceding condition holds.
            : objective - scaledPenalty; // Use this alternative when the preceding condition fails.
    } // End Augment after resolving its result or failure path.

    private static GuidedLocalSearchState CreateState( // Construct the state consumed by the caller.
        int penaltyUpdates, // Receive the penalty updates through the int contract.
        long acceptedMoves, // Use the accepted-move count supplied by the caller.
        IReadOnlyDictionary<TFeature, int> penalties, // Use the penalties tracked by the search supplied by the caller.
        long totalPenaltyIncrements, // Receive the total penalty increments through the long contract.
        double currentObjective, // Receive the objective already associated with the incumbent solution.
        long currentPenaltySum, // Receive the current penalty sum through the long contract.
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        double penaltyWeight) => // Receive the penalty weight through the double contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            penaltyUpdates, // Supply penaltyUpdates as input 1 to the enclosing constructor.
            acceptedMoves, // Initialize the constructed value using the accepted-move count.
            penalties.Count, // Read the count value for the enclosing constructor.
            totalPenaltyIncrements, // Supply totalPenaltyIncrements as input 4 to the enclosing constructor.
            currentObjective, // Initialize the constructed value using the incumbent objective.
            Augment( // Use the value computed by Augment as argument 6.
                currentObjective, // Pass the incumbent objective to Augment.
                currentPenaltySum, // Supply currentPenaltySum as input 2 to Augment.
                sense, // Pass the objective direction to Augment.
                penaltyWeight)); // Supply penaltyWeight as input 4 to Augment.

    private readonly struct GuidedDescentResult // Carry the values associated with GuidedDescentResult in a value type.
    { // Keep the implementation and owned state for GuidedDescentResult within this type.
        public GuidedDescentResult( // Initialize a GuidedDescentResult with the state supplied by its caller.
            double objective, // Use the objective value supplied by the caller.
            long penaltySum, // Receive the penalty sum through the long contract.
            long acceptedMoves, // Use the accepted-move count supplied by the caller.
            bool localOptimum, // Receive the local optimum through the bool contract.
            StoppingDecision stoppingDecision) // Receive the stopping decision through the StoppingDecision contract.
        { // Establish the initial state of GuidedDescentResult.
            Objective = objective; // Set the objective for later work on this path.
            PenaltySum = penaltySum; // Set the penalty sum for later work on this path.
            AcceptedMoves = acceptedMoves; // Set the accepted moves for later work on this path.
            IsLocalOptimum = localOptimum; // Set the is local optimum for later work on this path.
            StoppingDecision = stoppingDecision; // Set the stopping decision for later work on this path.
        } // Complete GuidedDescentResult construction after its initialization steps.

        public double Objective { get; } // Expose the objective through this member.

        public long PenaltySum { get; } // Expose the penalty sum through this member.

        public long AcceptedMoves { get; } // Expose the accepted moves through this member.

        public bool IsLocalOptimum { get; } // Expose the is local optimum through this member.

        public StoppingDecision StoppingDecision { get; } // Expose the stopping decision through this member.
    } // End the scope of the members that make up GuidedDescentResult.
} // End the scope of the members that make up GuidedLocalSearchOptimizer.
