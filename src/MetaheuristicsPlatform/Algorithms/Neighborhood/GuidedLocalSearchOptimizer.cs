using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods;
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory.Moves;

namespace MetaheuristicsPlatform.Algorithms.Neighborhood;

/// <summary>
/// Canonical Guided Local Search (GLS) of Voudouris and Tsang.
/// Local descent is performed on an augmented objective while the common
/// <see cref="OptimizationContext{TSolution}"/> continues to own the original
/// objective, best-so-far state, accounting, callbacks and stopping.
/// </summary>
public sealed class GuidedLocalSearchOptimizer<
    TSolution,
    TMove,
    TUndo,
    TMoveEnumerator,
    TFeature,
    TFeatureEnumerator> :
    IMetaheuristic<TSolution, GuidedLocalSearchParameters>
    where TMoveEnumerator : struct, INeighborhoodEnumerator<TMove>
    where TFeature : notnull
    where TFeatureEnumerator : struct, IGuidedLocalSearchFeatureEnumerator<TFeature>
{ // Keep the implementation and owned state for GuidedLocalSearchOptimizer within this type.
    private readonly INeighborhoodSearchInitialSolutionGenerator<TSolution> _initialGenerator;
    private readonly IEnumeratedNeighborhood<TSolution, TMove, TMoveEnumerator> _neighborhood;
    private readonly IReversibleMoveOperator<TSolution, TMove, TUndo> _moveOperator;
    private readonly IGuidedLocalSearchFeatureModel<
        TSolution,
        TFeature,
        TFeatureEnumerator> _featureModel;
    private readonly IMoveObjectiveDeltaEvaluator<TSolution, TMove>? _objectiveDeltaEvaluator;
    private readonly IGuidedLocalSearchPenaltyDeltaEvaluator<
        TSolution,
        TMove,
        TFeature>? _penaltyDeltaEvaluator;
    private readonly IMoveApplicability<TSolution, TMove>? _moveApplicability;
    private readonly IEqualityComparer<TFeature>? _featureComparer;

    /// <summary>Creates a canonical generic Guided Local Search optimizer.</summary>
    public GuidedLocalSearchOptimizer( // Creates a canonical generic Guided Local Search optimizer.
        INeighborhoodSearchInitialSolutionGenerator<TSolution> initialGenerator,
        IEnumeratedNeighborhood<TSolution, TMove, TMoveEnumerator> neighborhood,
        IReversibleMoveOperator<TSolution, TMove, TUndo> moveOperator,
        IGuidedLocalSearchFeatureModel<
            TSolution,
            TFeature,
            TFeatureEnumerator> featureModel,
        IMoveObjectiveDeltaEvaluator<TSolution, TMove>? objectiveDeltaEvaluator = null,
        IGuidedLocalSearchPenaltyDeltaEvaluator<
            TSolution,
            TMove,
            TFeature>? penaltyDeltaEvaluator = null,
        IMoveApplicability<TSolution, TMove>? moveApplicability = null,
        IEqualityComparer<TFeature>? featureComparer = null)
    { // Establish the initial state of GuidedLocalSearchOptimizer.
        _initialGenerator =
            initialGenerator ?? throw new ArgumentNullException(nameof(initialGenerator));
        _neighborhood =
            neighborhood ?? throw new ArgumentNullException(nameof(neighborhood));
        _moveOperator =
            moveOperator ?? throw new ArgumentNullException(nameof(moveOperator));
        _featureModel =
            featureModel ?? throw new ArgumentNullException(nameof(featureModel));
        _objectiveDeltaEvaluator = objectiveDeltaEvaluator;
        _penaltyDeltaEvaluator = penaltyDeltaEvaluator;
        _moveApplicability = moveApplicability;
        _featureComparer = featureComparer;
    } // Complete GuidedLocalSearchOptimizer construction after its initialization steps.

    /// <inheritdoc />
    public MetaheuristicDescriptor Descriptor { get; } = new()
    { // Supply the configuration values before the constructed object is used.
        Id = "guided-local-search-voudouris-tsang-1999",
        Name = "Guided Local Search - Voudouris-Tsang",
        Acronym = "GLS",
        SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
        Families = MetaheuristicFamily.TrajectoryBased | MetaheuristicFamily.LocalSearch,
        Mechanisms = MetaheuristicMechanism.Neighborhood |
                     MetaheuristicMechanism.Trajectory |
                     MetaheuristicMechanism.MemoryBased,
        SearchSpaces = SearchSpaceKind.Continuous |
                       SearchSpaceKind.Binary | // Include this representation in the descriptor's supported-space mask.
                       SearchSpaceKind.Integer | // Include this representation in the descriptor's supported-space mask.
                       SearchSpaceKind.Permutation | // Include this representation in the descriptor's supported-space mask.
                       SearchSpaceKind.Combinatorial | // Include this representation in the descriptor's supported-space mask.
                       SearchSpaceKind.Mixed,
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References = new[]
        { // List the values in the order expected by the receiving operation.
            GuidedLocalSearchReferences.TsangVoudouris1997,
            GuidedLocalSearchReferences.VoudourisTsang1999
        } // Keep the array entries together as one ordered input.
    };

    /// <inheritdoc />
    public GuidedLocalSearchParameters CreateDefaultParameters() => new();

    /// <inheritdoc />
    public OptimizationResult<TSolution> Optimize(
        IOptimizationProblem<TSolution> problem,
        GuidedLocalSearchParameters parameters,
        ISolutionCloner<TSolution> solutionCloner,
        IStoppingCriterion stoppingCriterion, // Receive the policy that decides when to stop at a checkpoint.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        IOptimizationCallback<TSolution>? callback = null,
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.
        ArgumentNullException.ThrowIfNull(stoppingCriterion); // Require the policy that controls termination at search checkpoints.
        parameters.Validate(); // Reject inconsistent search settings before using them.

        var context = new OptimizationContext<TSolution>(
            Descriptor,
            problem,
            solutionCloner,
            stoppingCriterion,
            options,
            callback,
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        context.Start();

        TSolution current = _initialGenerator.Create(problem, context.Random);
        double currentObjective = context.Evaluate(current);

        var penalties = _featureComparer is null
            ? new Dictionary<TFeature, int>()
            : new Dictionary<TFeature, int>(_featureComparer);

        var maximumUtilityFeatures = new List<TFeature>();

        long currentPenaltySum = 0;
        long acceptedMoves = 0;
        long totalPenaltyIncrements = 0;

        StoppingDecision stop = context.EvaluateStopping( // Check whether the current evaluation counters or state require termination.
            CreateState(
                0,
                acceptedMoves,
                penalties,
                totalPenaltyIncrements,
                currentObjective,
                currentPenaltySum,
                problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                parameters.PenaltyWeight));

        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
        { // Take the requested termination path before starting another search step.
            return context.Complete(stop);
        } // Keep the early return scoped to a positive stop decision.

        GuidedDescentResult initialDescent = Descend(
            ref current,
            currentObjective,
            currentPenaltySum,
            penaltyUpdates: 0,
            acceptedMoves,
            totalPenaltyIncrements,
            penalties,
            parameters,
            context,
            solutionCloner,
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        currentObjective = initialDescent.Objective;
        currentPenaltySum = initialDescent.PenaltySum;
        acceptedMoves = initialDescent.AcceptedMoves;

        if (initialDescent.StoppingDecision.ShouldStop)
        {
            return context.Complete(initialDescent.StoppingDecision);
        }

        for (int penaltyUpdate = 1;
             penaltyUpdate <= parameters.MaximumPenaltyUpdates;
             penaltyUpdate++)
        { // Process the current item selected by the penaltyUpdate index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            maximumUtilityFeatures.Clear();
            double maximumUtility = FindMaximumUtilityFeatures(
                in current,
                penalties,
                maximumUtilityFeatures);

            if (maximumUtilityFeatures.Count == 0 || maximumUtility <= 0.0)
            {
                var state = CreateState(
                    penaltyUpdate - 1,
                    acceptedMoves,
                    penalties,
                    totalPenaltyIncrements,
                    currentObjective,
                    currentPenaltySum,
                    problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                    parameters.PenaltyWeight);

                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    StoppingDecision.Stop(
                        "NoPenalizableFeatures",
                        "No active feature with strictly positive GLS utility remains."),
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            }

            foreach (TFeature feature in maximumUtilityFeatures)
            { // Handle the current feature from the input sequence.
                penalties.TryGetValue(feature, out int existingPenalty);
                penalties[feature] = checked(existingPenalty + 1);
            } // Finish the current feature before advancing the sequence.

            currentPenaltySum = checked(
                currentPenaltySum + maximumUtilityFeatures.Count);
            totalPenaltyIncrements = checked(
                totalPenaltyIncrements + maximumUtilityFeatures.Count);

            var penaltyState = CreateState(
                penaltyUpdate,
                acceptedMoves,
                penalties,
                totalPenaltyIncrements,
                currentObjective,
                currentPenaltySum,
                problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                parameters.PenaltyWeight);

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                currentObjective,
                penaltyState);

            stop = context.EvaluateStopping(penaltyState);
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return context.Complete(stop, penaltyState);
            } // Keep the early return scoped to a positive stop decision.

            GuidedDescentResult descent = Descend(
                ref current,
                currentObjective,
                currentPenaltySum,
                penaltyUpdate,
                acceptedMoves,
                totalPenaltyIncrements,
                penalties,
                parameters,
                context,
                solutionCloner,
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            currentObjective = descent.Objective;
            currentPenaltySum = descent.PenaltySum;
            acceptedMoves = descent.AcceptedMoves;

            if (descent.StoppingDecision.ShouldStop)
            {
                return context.Complete(descent.StoppingDecision);
            }
        } // Finish the current indexed update before advancing penaltyUpdate.

        var finalState = CreateState(
            parameters.MaximumPenaltyUpdates,
            acceptedMoves,
            penalties,
            totalPenaltyIncrements,
            currentObjective,
            currentPenaltySum,
            problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
            parameters.PenaltyWeight);

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                "MaximumGuidedPenaltyUpdates",
                "The configured Guided Local Search penalty-update limit was reached."),
            finalState);
    } // End the run after its result or stopping path has been resolved.

    private GuidedDescentResult Descend(
        ref TSolution solution,
        double currentObjective,
        long currentPenaltySum,
        int penaltyUpdates,
        long acceptedMoves,
        long totalPenaltyIncrements,
        Dictionary<TFeature, int> penalties,
        GuidedLocalSearchParameters parameters,
        OptimizationContext<TSolution> context,
        ISolutionCloner<TSolution> solutionCloner,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    {
        int acceptedInPhase = 0;

        while (acceptedInPhase < parameters.MaximumAcceptedMovesPerPenaltyPhase)
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            double currentAugmented = Augment(
                currentObjective,
                currentPenaltySum,
                context.Problem.Sense,
                parameters.PenaltyWeight);

            TMoveEnumerator enumerator = _neighborhood.GetEnumerator(in solution);

            bool selected = false;
            TMove selectedMove = default!;
            double selectedObjective = currentObjective;
            long selectedPenaltySum = currentPenaltySum;
            double selectedAugmented = currentAugmented;

            while (enumerator.MoveNext(out TMove move))
            { // Perform one pass while the loop condition still permits progress.
                cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

                if (_moveApplicability is not null &&
                    !_moveApplicability.IsApplicable(in solution, in move))
                {
                    continue;
                }

                (double candidateObjective, long candidatePenaltySum) =
                    EvaluateCandidate(
                        ref solution,
                        currentObjective,
                        currentPenaltySum,
                        in move,
                        penalties,
                        context.Problem);

                if (candidatePenaltySum < 0)
                { // Stop at the input or state boundary when the preceding guard fails.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "A GLS penalty-delta evaluator returned a negative penalty sum.");
                } // Continue into the operation only when the guard permits it.

                var probeState = CreateState(
                    penaltyUpdates,
                    acceptedMoves,
                    penalties,
                    totalPenaltyIncrements,
                    currentObjective,
                    currentPenaltySum,
                    context.Problem.Sense,
                    parameters.PenaltyWeight);

                long evaluationIndex =
                    context.RegisterExternalProbeEvaluation(
                        candidateObjective,
                        probeState);

                if (context.WouldImprove(candidateObjective))
                {
                    TUndo snapshotUndo =
                        _moveOperator.CaptureUndo(in solution, in move);
                    _moveOperator.Apply(ref solution, in move);

                    TSolution snapshot;
                    try
                    { // Protect this work with the cleanup that follows.
                        snapshot = solutionCloner.Clone(solution);
                    } // Leave the protected operation through its cleanup path.
                    finally
                    { // Enter the cleanup path on both normal and exceptional exit.
                        _moveOperator.Undo(
                            ref solution,
                            in move,
                            in snapshotUndo);
                    } // Complete cleanup before control leaves the protected operation.

                    context.PromoteOwnedExternalProbeSnapshot(
                        snapshot,
                        candidateObjective,
                        evaluationIndex,
                        probeState);
                }

                StoppingDecision probeStop =
                    context.EvaluateStopping(probeState);
                if (probeStop.ShouldStop)
                {
                    return new GuidedDescentResult(
                        currentObjective,
                        currentPenaltySum,
                        acceptedMoves,
                        localOptimum: false,
                        probeStop);
                }

                if (double.IsNaN(candidateObjective))
                {
                    continue;
                }

                double candidateAugmented = Augment(
                    candidateObjective,
                    candidatePenaltySum,
                    context.Problem.Sense,
                    parameters.PenaltyWeight);

                if (!context.Problem.Sense.IsBetter(
                        candidateAugmented,
                        currentAugmented))
                {
                    continue;
                }

                if (parameters.SelectionPolicy ==
                    LocalSearchSelectionPolicy.FirstImprovement)
                {
                    selected = true;
                    selectedMove = move;
                    selectedObjective = candidateObjective;
                    selectedPenaltySum = candidatePenaltySum;
                    selectedAugmented = candidateAugmented;
                    break;
                }

                if (!selected ||
                    context.Problem.Sense.IsBetter(
                        candidateAugmented,
                        selectedAugmented))
                {
                    selected = true;
                    selectedMove = move;
                    selectedObjective = candidateObjective;
                    selectedPenaltySum = candidatePenaltySum;
                    selectedAugmented = candidateAugmented;
                }
            } // Return to the condition before attempting another pass.

            if (!selected)
            {
                return new GuidedDescentResult(
                    currentObjective,
                    currentPenaltySum,
                    acceptedMoves,
                    localOptimum: true,
                    StoppingDecision.Continue("GuidedLocalOptimum"));
            }

            _moveOperator.Apply(ref solution, in selectedMove);
            currentObjective = selectedObjective;
            currentPenaltySum = selectedPenaltySum;
            acceptedMoves++;
            acceptedInPhase++;

            var state = CreateState(
                penaltyUpdates,
                acceptedMoves,
                penalties,
                totalPenaltyIncrements,
                currentObjective,
                currentPenaltySum,
                context.Problem.Sense,
                parameters.PenaltyWeight);

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                currentObjective,
                state); // Publish the algorithm-specific state after completing this iteration.

            StoppingDecision stepStop =
                context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.
            if (stepStop.ShouldStop)
            {
                return new GuidedDescentResult(
                    currentObjective,
                    currentPenaltySum,
                    acceptedMoves,
                    localOptimum: false,
                    stepStop);
            }
        } // Return to the condition before attempting another pass.

        return new GuidedDescentResult(
            currentObjective,
            currentPenaltySum,
            acceptedMoves,
            localOptimum: false,
            StoppingDecision.Continue(
                "MaximumAcceptedMovesPerPenaltyPhase"));
    }

    private (double Objective, long PenaltySum) EvaluateCandidate(
        ref TSolution solution,
        double currentObjective,
        long currentPenaltySum,
        in TMove move,
        IReadOnlyDictionary<TFeature, int> penalties,
        IOptimizationProblem<TSolution> problem)
    { // Keep the evaluation state and temporary results scoped to this call.
        double candidateObjective = default;
        bool hasObjective =
            _objectiveDeltaEvaluator is not null &&
            _objectiveDeltaEvaluator.TryEvaluateCandidateObjective(
                in solution,
                currentObjective,
                in move,
                out candidateObjective);

        long candidatePenaltySum = default;
        bool hasPenaltySum =
            _penaltyDeltaEvaluator is not null &&
            _penaltyDeltaEvaluator.TryEvaluateCandidatePenaltySum(
                in solution,
                currentPenaltySum,
                in move,
                penalties,
                out candidatePenaltySum);

        if (hasObjective && hasPenaltySum)
        {
            return (candidateObjective, candidatePenaltySum);
        }

        TUndo undo =
            _moveOperator.CaptureUndo(in solution, in move);
        _moveOperator.Apply(ref solution, in move);

        try
        { // Protect this work with the cleanup that follows.
            if (!hasObjective)
            {
                candidateObjective = problem.Evaluate(solution);
            }

            if (!hasPenaltySum)
            {
                candidatePenaltySum =
                    ComputePenaltySum(in solution, penalties);
            }

            return (candidateObjective, candidatePenaltySum);
        } // Leave the protected operation through its cleanup path.
        finally
        { // Enter the cleanup path on both normal and exceptional exit.
            _moveOperator.Undo(
                ref solution,
                in move,
                in undo);
        } // Complete cleanup before control leaves the protected operation.
    } // Finish this evaluation path before returning control to the caller.

    private long ComputePenaltySum(
        in TSolution solution,
        IReadOnlyDictionary<TFeature, int> penalties)
    {
        long sum = 0;
        TFeatureEnumerator enumerator =
            _featureModel.GetEnumerator(in solution);

        while (enumerator.MoveNext(out TFeature feature))
        { // Perform one pass while the loop condition still permits progress.
            if (penalties.TryGetValue(feature, out int penalty))
            {
                sum = checked(sum + penalty);
            }
        } // Return to the condition before attempting another pass.

        return sum;
    }

    private double FindMaximumUtilityFeatures(
        in TSolution solution,
        IReadOnlyDictionary<TFeature, int> penalties,
        List<TFeature> maximumUtilityFeatures)
    {
        double maximumUtility = double.NegativeInfinity;
        TFeatureEnumerator enumerator =
            _featureModel.GetEnumerator(in solution);

        while (enumerator.MoveNext(out TFeature feature))
        { // Perform one pass while the loop condition still permits progress.
            double cost =
                _featureModel.GetFeatureCost(in solution, in feature);

            if (!double.IsFinite(cost) || cost < 0.0)
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "GLS feature costs must be finite and non-negative.");
            } // Keep the validation failure inside the guard condition.

            penalties.TryGetValue(feature, out int penalty);
            double utility = cost / (1.0 + penalty);

            if (utility > maximumUtility)
            {
                maximumUtility = utility;
                maximumUtilityFeatures.Clear();
                maximumUtilityFeatures.Add(feature);
            }
            else if (utility.Equals(maximumUtility))
            {
                maximumUtilityFeatures.Add(feature);
            }
        } // Return to the condition before attempting another pass.

        return maximumUtility;
    }

    private static double Augment(
        double objective,
        long penaltySum,
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        double penaltyWeight)
    {
        double scaledPenalty = penaltyWeight * penaltySum;

        return sense == OptimizationSense.Minimize
            ? objective + scaledPenalty
            : objective - scaledPenalty;
    }

    private static GuidedLocalSearchState CreateState(
        int penaltyUpdates,
        long acceptedMoves,
        IReadOnlyDictionary<TFeature, int> penalties,
        long totalPenaltyIncrements,
        double currentObjective,
        long currentPenaltySum,
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        double penaltyWeight) =>
        new(
            penaltyUpdates,
            acceptedMoves,
            penalties.Count,
            totalPenaltyIncrements,
            currentObjective,
            Augment(
                currentObjective,
                currentPenaltySum,
                sense,
                penaltyWeight));

    private readonly struct GuidedDescentResult
    { // Keep the implementation and owned state for GuidedDescentResult within this type.
        public GuidedDescentResult(
            double objective,
            long penaltySum,
            long acceptedMoves,
            bool localOptimum,
            StoppingDecision stoppingDecision)
        { // Establish the initial state of GuidedDescentResult.
            Objective = objective;
            PenaltySum = penaltySum;
            AcceptedMoves = acceptedMoves;
            IsLocalOptimum = localOptimum;
            StoppingDecision = stoppingDecision;
        } // Complete GuidedDescentResult construction after its initialization steps.

        public double Objective { get; }

        public long PenaltySum { get; }

        public long AcceptedMoves { get; }

        public bool IsLocalOptimum { get; }

        public StoppingDecision StoppingDecision { get; }
    } // End the scope of the members that make up GuidedDescentResult.
} // End the scope of the members that make up GuidedLocalSearchOptimizer.
