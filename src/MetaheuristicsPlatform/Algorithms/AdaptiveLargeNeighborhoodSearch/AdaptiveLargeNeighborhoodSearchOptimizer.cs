using MetaheuristicsPlatform.Algorithms.LargeNeighborhoodSearch;
using MetaheuristicsPlatform.Algorithms.Neighborhood;
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.AdaptiveLargeNeighborhoodSearch;

/// <summary>Runs adaptive large neighborhood search using selected destroy and repair operators.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
/// <typeparam name="TRemoved">Information removed during destruction and retained for repair.</typeparam>
public sealed class AdaptiveLargeNeighborhoodSearchOptimizer<TSolution,TRemoved> :
    IMetaheuristic<TSolution,AdaptiveLargeNeighborhoodSearchParameters>
{
    private readonly INeighborhoodSearchInitialSolutionGenerator<TSolution> _initial;
    private readonly AdaptiveLargeNeighborhoodDestroyOperator<TSolution,TRemoved>[] _destroyOperators;
    private readonly AdaptiveLargeNeighborhoodRepairOperator<TSolution,TRemoved>[] _repairOperators;
    private readonly IEqualityComparer<TSolution> _solutionComparer;
    private readonly ILargeNeighborhoodAcceptancePolicy? _acceptanceOverride;
    private readonly IAdaptiveLargeNeighborhoodOperatorSelectionStrategy _selectionStrategy;

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="initialSolutionGenerator">Generator that supplies the initial solution for a run.</param>
    /// <param name="destroyOperators">Destroy operations available to the adaptive selection policy.</param>
    /// <param name="repairOperators">Repair operations available to the adaptive selection policy.</param>
    /// <param name="solutionComparer">Comparer used when deciding whether solutions are equivalent.</param>
    public AdaptiveLargeNeighborhoodSearchOptimizer( // Creates the optimizer with the components it will use to execute a run.
        INeighborhoodSearchInitialSolutionGenerator<TSolution> initialSolutionGenerator, // Generator that supplies the initial solution for a run.
        IEnumerable<AdaptiveLargeNeighborhoodDestroyOperator<TSolution,TRemoved>> destroyOperators, // Destroy operations available to the adaptive selection policy.
        IEnumerable<AdaptiveLargeNeighborhoodRepairOperator<TSolution,TRemoved>> repairOperators, // Repair operations available to the adaptive selection policy.
        IEqualityComparer<TSolution> solutionComparer) // Comparer used when deciding whether solutions are equivalent.
        : this(
            initialSolutionGenerator,
            destroyOperators,
            repairOperators,
            solutionComparer,
            acceptanceOverride: null,
            selectionStrategy: null)
    { // Establish the initial state of AdaptiveLargeNeighborhoodSearchOptimizer.
    } // Complete AdaptiveLargeNeighborhoodSearchOptimizer construction after its initialization steps.

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="initialSolutionGenerator">Generator that supplies the initial solution for a run.</param>
    /// <param name="destroyOperators">Destroy operations available to the adaptive selection policy.</param>
    /// <param name="repairOperators">Repair operations available to the adaptive selection policy.</param>
    /// <param name="solutionComparer">Comparer used when deciding whether solutions are equivalent.</param>
    /// <param name="acceptanceOverride">Optional acceptance component that replaces the default policy.</param>
    public AdaptiveLargeNeighborhoodSearchOptimizer( // Creates the optimizer with the components it will use to execute a run.
        INeighborhoodSearchInitialSolutionGenerator<TSolution> initialSolutionGenerator, // Generator that supplies the initial solution for a run.
        IEnumerable<AdaptiveLargeNeighborhoodDestroyOperator<TSolution,TRemoved>> destroyOperators, // Destroy operations available to the adaptive selection policy.
        IEnumerable<AdaptiveLargeNeighborhoodRepairOperator<TSolution,TRemoved>> repairOperators, // Repair operations available to the adaptive selection policy.
        IEqualityComparer<TSolution> solutionComparer, // Comparer used when deciding whether solutions are equivalent.
        ILargeNeighborhoodAcceptancePolicy? acceptanceOverride) // Optional acceptance component that replaces the default policy.
        : this(
            initialSolutionGenerator,
            destroyOperators,
            repairOperators,
            solutionComparer,
            acceptanceOverride,
            selectionStrategy: null)
    { // Establish the initial state of AdaptiveLargeNeighborhoodSearchOptimizer.
    } // Complete AdaptiveLargeNeighborhoodSearchOptimizer construction after its initialization steps.

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="initialSolutionGenerator">Generator that supplies the initial solution for a run.</param>
    /// <param name="destroyOperators">Destroy operations available to the adaptive selection policy.</param>
    /// <param name="repairOperators">Repair operations available to the adaptive selection policy.</param>
    /// <param name="solutionComparer">Comparer used when deciding whether solutions are equivalent.</param>
    /// <param name="acceptanceOverride">Optional acceptance component that replaces the default policy.</param>
    /// <param name="selectionStrategy">Policy that selects the next operator or operator pair.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public AdaptiveLargeNeighborhoodSearchOptimizer( // Creates the optimizer with the components it will use to execute a run.
        INeighborhoodSearchInitialSolutionGenerator<TSolution> initialSolutionGenerator, // Generator that supplies the initial solution for a run.
        IEnumerable<AdaptiveLargeNeighborhoodDestroyOperator<TSolution,TRemoved>> destroyOperators, // Destroy operations available to the adaptive selection policy.
        IEnumerable<AdaptiveLargeNeighborhoodRepairOperator<TSolution,TRemoved>> repairOperators, // Repair operations available to the adaptive selection policy.
        IEqualityComparer<TSolution> solutionComparer, // Comparer used when deciding whether solutions are equivalent.
        ILargeNeighborhoodAcceptancePolicy? acceptanceOverride, // Optional acceptance component that replaces the default policy.
        IAdaptiveLargeNeighborhoodOperatorSelectionStrategy? selectionStrategy) // Policy that selects the next operator or operator pair.
    { // Establish the initial state of AdaptiveLargeNeighborhoodSearchOptimizer.
        _initial =
            initialSolutionGenerator ??
            throw new ArgumentNullException(nameof(initialSolutionGenerator));

        ArgumentNullException.ThrowIfNull(destroyOperators);
        ArgumentNullException.ThrowIfNull(repairOperators);

        _destroyOperators = destroyOperators.ToArray();
        _repairOperators = repairOperators.ToArray();

        _solutionComparer =
            solutionComparer ??
            throw new ArgumentNullException(nameof(solutionComparer));

        _acceptanceOverride =
            acceptanceOverride;

        _selectionStrategy =
            selectionStrategy ??
            IndependentSegmentedRouletteOperatorSelectionStrategy.Instance;

        ValidateOperatorPool(
            _destroyOperators.Select(item => item.Id),
            "destroy");

        ValidateOperatorPool(
            _repairOperators.Select(item => item.Id),
            "repair");
    } // Complete AdaptiveLargeNeighborhoodSearchOptimizer construction after its initialization steps.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        {
            Id = MetaheuristicAlgorithmIds.AdaptiveLargeNeighborhoodSearch,
            Name = "Adaptive Large Neighborhood Search - Ropke-Pisinger",
            Acronym = "ALNS",
            SolutionModel = MetaheuristicSolutionModel.SingleSolution,
            Families = MetaheuristicFamily.TrajectoryBased,
            Mechanisms =
                MetaheuristicMechanism.Neighborhood |
                MetaheuristicMechanism.Trajectory |
                MetaheuristicMechanism.Constructive |
                MetaheuristicMechanism.MemoryBased |
                MetaheuristicMechanism.Adaptive,
            SearchSpaces =
                SearchSpaceKind.Binary |
                SearchSpaceKind.Integer |
                SearchSpaceKind.Permutation |
                SearchSpaceKind.Combinatorial |
                SearchSpaceKind.Mixed,
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References =
            [
                AdaptiveLargeNeighborhoodSearchReferences.RopkePisinger2006,
                AdaptiveLargeNeighborhoodSearchReferences.PisingerRopke2007
            ]
        };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public AdaptiveLargeNeighborhoodSearchParameters CreateDefaultParameters() => // Expose the default configuration separately from the active run.
        new();

    /// <summary>Runs this optimizer against the supplied problem using the configured search and stopping policies.</summary>
    /// <param name="problem">Problem that supplies the objective and its optimization direction.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="solutionCloner">Cloner used to capture independent solution snapshots.</param>
    /// <param name="stoppingCriterion">Criterion evaluated at the checkpoints defined by the implementation.</param>
    /// <param name="options">Optional run-wide settings such as the random seed.</param>
    /// <param name="callback">Optional observer of the optimization lifecycle.</param>
    /// <param name="cancellationToken">Token the run can observe when cancellation is requested.</param>
    /// <returns>The optimization result, including the best solution tracked by the run.</returns>
    public OptimizationResult<TSolution> Optimize( // Start the platform lifecycle with the problem and policies chosen by the caller.
        IOptimizationProblem<TSolution> problem, // Problem that supplies the objective and its optimization direction.
        AdaptiveLargeNeighborhoodSearchParameters parameters, // Algorithm-specific configuration for this run.
        ISolutionCloner<TSolution> solutionCloner, // Cloner used to capture independent solution snapshots.
        IStoppingCriterion stoppingCriterion, // Receive the policy that decides when to stop at a checkpoint.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        IOptimizationCallback<TSolution>? callback = null, // Optional observer of the optimization lifecycle.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    {
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.
        ArgumentNullException.ThrowIfNull(stoppingCriterion); // Require the policy that controls termination at search checkpoints.

        parameters.Validate(); // Reject inconsistent search settings before using them.

        var context =
            new OptimizationContext<TSolution>(
                Descriptor,
                problem,
                solutionCloner,
                stoppingCriterion,
                options,
                callback,
                cancellationToken);

        ILargeNeighborhoodAcceptancePolicy acceptance =
            _acceptanceOverride ??
            new GeometricSimulatedAnnealingLargeNeighborhoodAcceptancePolicy(
                parameters.InitialTemperature,
                parameters.CoolingRate);

        IAdaptiveLargeNeighborhoodOperatorSelectionSession selectionSession =
            _selectionStrategy.CreateSession(
                _destroyOperators.Length,
                _repairOperators.Length,
                parameters);

        var visited =
            new HashSet<TSolution>(
                _solutionComparer);

        long destroyInvocations = 0;
        long repairInvocations = 0;
        long acceptedCandidates = 0;
        long rejectedCandidates = 0;
        long segmentWeightUpdates = 0;

        var initialState =
            CreateState(
                iterationsCompleted: 0,
                segment: 1,
                iterationInSegment: 0,
                currentObjective: double.NaN,
                bestObjective: problem.Sense.WorstValue(),
                lastCandidateObjective: double.NaN,
                destroyOperatorId: null,
                repairOperatorId: null,
                destroyOperatorWeight: double.NaN,
                repairOperatorWeight: double.NaN,
                lastReward: 0.0,
                lastCandidateAccepted: false,
                lastCandidateNovel: true,
                destroyInvocations,
                repairInvocations,
                acceptedCandidates,
                rejectedCandidates,
                segmentWeightUpdates);

        context.Start(initialState);

        TSolution current =
            _initial.Create(
                problem,
                context.Random);

        double currentObjective =
            context.Evaluate(
                current,
                initialState);

        RequireFiniteObjective(currentObjective);

        visited.Add(
            solutionCloner.Clone(
                current));

        AdaptiveLargeNeighborhoodSearchState state =
            CreateState(
                iterationsCompleted: 0,
                segment: 1,
                iterationInSegment: 0,
                currentObjective,
                bestObjective: context.State.BestFitness,
                lastCandidateObjective: currentObjective,
                destroyOperatorId: null,
                repairOperatorId: null,
                destroyOperatorWeight: double.NaN,
                repairOperatorWeight: double.NaN,
                lastReward: 0.0,
                lastCandidateAccepted: true,
                lastCandidateNovel: true,
                destroyInvocations,
                repairInvocations,
                acceptedCandidates,
                rejectedCandidates,
                segmentWeightUpdates);

        StoppingDecision stop =
            context.EvaluateStopping(
                state);

        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
        {
            return context.Complete( // Finalize the run using the stop decision and state supplied below.
                stop,
                state);
        }

        for (int iteration = 1;
             iteration <= parameters.MaximumIterations;
             iteration++)
        {
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            AdaptiveLargeNeighborhoodOperatorSelection selection =
                selectionSession.Select(
                    context.Random,
                    iteration);

            int destroyIndex =
                selection.DestroyIndex;

            int repairIndex =
                selection.RepairIndex;

            AdaptiveLargeNeighborhoodDestroyOperator<TSolution,TRemoved> destroy =
                _destroyOperators[destroyIndex];

            AdaptiveLargeNeighborhoodRepairOperator<TSolution,TRemoved> repair =
                _repairOperators[repairIndex];

            double bestBefore =
                context.State.BestFitness;

            TSolution candidate =
                solutionCloner.Clone(
                    current);

            TRemoved removed =
                destroy.Operator.Destroy(
                    ref candidate,
                    parameters.DestructionSize,
                    problem,
                    context.Random);

            destroyInvocations++;

            repair.Operator.Repair(
                ref candidate,
                in removed,
                problem,
                context.Random);

            repairInvocations++;

            int segment =
                ((iteration - 1) /
                 parameters.SegmentLength) +
                1;

            int iterationInSegment =
                ((iteration - 1) %
                 parameters.SegmentLength) +
                1;

            state =
                CreateState(
                    iterationsCompleted: iteration - 1,
                    segment,
                    iterationInSegment,
                    currentObjective,
                    bestObjective: bestBefore,
                    lastCandidateObjective: double.NaN,
                    destroyOperatorId: destroy.Id,
                    repairOperatorId: repair.Id,
                    destroyOperatorWeight: selection.DestroySelectionMetric,
                    repairOperatorWeight: selection.RepairSelectionMetric,
                    lastReward: 0.0,
                    lastCandidateAccepted: false,
                    lastCandidateNovel: false,
                    destroyInvocations,
                    repairInvocations,
                    acceptedCandidates,
                    rejectedCandidates,
                    segmentWeightUpdates);

            double candidateObjective =
                context.Evaluate(
                    candidate,
                    state);

            RequireFiniteObjective(candidateObjective);

            bool isNovel =
                visited.Add(
                    solutionCloner.Clone(
                        candidate));

            bool isNewGlobalBest =
                problem.Sense.IsBetter(
                    candidateObjective,
                    bestBefore);

            bool improvesCurrent =
                problem.Sense.IsBetter(
                    candidateObjective,
                    currentObjective);

            state =
                state with
                {
                    BestObjective = context.State.BestFitness,
                    LastCandidateObjective = candidateObjective,
                    LastCandidateNovel = isNovel
                };

            stop =
                context.EvaluateStopping(
                    state);

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            {
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    stop,
                    state);
            }

            var acceptanceContext =
                new LargeNeighborhoodAcceptanceContext(
                    problem.Sense,
                    iteration,
                    currentObjective,
                    candidateObjective,
                    bestBefore);

            bool accepted =
                acceptance.ShouldAccept(
                    in acceptanceContext,
                    context.Random);

            double reward =
                AdaptiveLargeNeighborhoodAdaptation.DetermineReward(
                    isNovel,
                    isNewGlobalBest,
                    improvesCurrent,
                    accepted,
                    parameters);

            selectionSession.RecordOutcome(
                in selection,
                reward);

            if (accepted)
            {
                current = candidate;
                currentObjective = candidateObjective;
                acceptedCandidates++;
            }
            else
            { // Handle the complementary case after the preceding condition failed.
                rejectedCandidates++;
            }

            selectionSession.CompleteIteration(
                iteration);

            segmentWeightUpdates =
                selectionSession.SegmentUpdateCount;

            AdaptiveLargeNeighborhoodOperatorSelection currentSelectionMetrics =
                selectionSession.GetCurrentSelectionMetrics(
                    in selection,
                    iteration);

            state =
                CreateState(
                    iterationsCompleted: iteration,
                    segment,
                    iterationInSegment,
                    currentObjective,
                    bestObjective: context.State.BestFitness,
                    lastCandidateObjective: candidateObjective,
                    destroyOperatorId: destroy.Id,
                    repairOperatorId: repair.Id,
                    destroyOperatorWeight: currentSelectionMetrics.DestroySelectionMetric,
                    repairOperatorWeight: currentSelectionMetrics.RepairSelectionMetric,
                    lastReward: reward,
                    lastCandidateAccepted: accepted,
                    lastCandidateNovel: isNovel,
                    destroyInvocations,
                    repairInvocations,
                    acceptedCandidates,
                    rejectedCandidates,
                    segmentWeightUpdates);

            context.CompleteIteration(
                currentObjective,
                state);

            stop =
                context.EvaluateStopping(
                    state);

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            {
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    stop,
                    state);
            }
        }

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                "MaximumAdaptiveLargeNeighborhoodSearchIterations",
                "The configured Adaptive Large Neighborhood Search iteration limit was reached."),
            state);
    }

    private static void ValidateOperatorPool(
        IEnumerable<string> ids,
        string poolName)
    { // Check the preconditions handled by ValidateOperatorPool.
        string[] materialized =
            ids.ToArray();

        if (materialized.Length == 0)
        {
            throw new ArgumentException(
                $"Adaptive LNS {poolName} operator pool must be non-empty.");
        }

        var seen =
            new HashSet<string>(
                StringComparer.Ordinal);

        foreach (string id in materialized)
        { // Handle the current id from the input sequence.
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException(
                    $"Adaptive LNS {poolName} operator IDs must be non-empty.");
            }

            if (!seen.Add(id))
            {
                throw new ArgumentException(
                    $"Adaptive LNS {poolName} operator ID '{id}' is duplicated.");
            }
        } // Finish the current id before advancing the sequence.
    } // Return normally once the applicable validation checks have passed.

    private static AdaptiveLargeNeighborhoodSearchState CreateState(
        int iterationsCompleted,
        int segment,
        int iterationInSegment,
        double currentObjective,
        double bestObjective,
        double lastCandidateObjective,
        string? destroyOperatorId,
        string? repairOperatorId,
        double destroyOperatorWeight,
        double repairOperatorWeight,
        double lastReward,
        bool lastCandidateAccepted,
        bool lastCandidateNovel,
        long destroyInvocations,
        long repairInvocations,
        long acceptedCandidates,
        long rejectedCandidates,
        long segmentWeightUpdates) =>
        new(
            iterationsCompleted,
            segment,
            iterationInSegment,
            currentObjective,
            bestObjective,
            lastCandidateObjective,
            destroyOperatorId,
            repairOperatorId,
            destroyOperatorWeight,
            repairOperatorWeight,
            lastReward,
            lastCandidateAccepted,
            lastCandidateNovel,
            destroyInvocations,
            repairInvocations,
            acceptedCandidates,
            rejectedCandidates,
            segmentWeightUpdates);

    private static void RequireFiniteObjective(
        double objective)
    {
        if (!double.IsFinite(objective))
        {
            throw new InvalidOperationException(
                "Adaptive Large Neighborhood Search requires finite objective values.");
        }
    }
}
