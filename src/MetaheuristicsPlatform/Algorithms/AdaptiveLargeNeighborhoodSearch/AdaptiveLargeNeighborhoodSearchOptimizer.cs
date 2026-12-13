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
{ // Keep the implementation and owned state for AdaptiveLargeNeighborhoodSearchOptimizer within this type.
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
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.AdaptiveLargeNeighborhoodSearch,
            Name = "Adaptive Large Neighborhood Search - Ropke-Pisinger",
            Acronym = "ALNS",
            SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
            Families = MetaheuristicFamily.TrajectoryBased,
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.Neighborhood |
                MetaheuristicMechanism.Trajectory |
                MetaheuristicMechanism.Constructive |
                MetaheuristicMechanism.MemoryBased | // Advertise the algorithm's use of retained search history.
                MetaheuristicMechanism.Adaptive,
            SearchSpaces = // Declare the search-space representations supported by this catalog descriptor.
                SearchSpaceKind.Binary | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Integer | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Permutation | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Combinatorial | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Mixed, // Include mixed variable representations in the supported-space mask.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
            [ // Provide the following sequence in the order expected by its consumer.
                AdaptiveLargeNeighborhoodSearchReferences.RopkePisinger2006,
                AdaptiveLargeNeighborhoodSearchReferences.PisingerRopke2007
            ] // Complete the sequence before passing its elements to the next operation.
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
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.
        ArgumentNullException.ThrowIfNull(stoppingCriterion); // Require the policy that controls termination at search checkpoints.

        parameters.Validate(); // Reject inconsistent search settings before using them.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<TSolution>(
                Descriptor,
                problem, // Pass the problem definition to OptimizationContext<TSolution>.
                solutionCloner, // Pass the solution snapshot policy to OptimizationContext<TSolution>.
                stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<TSolution>.
                options, // Pass the configured execution controls to OptimizationContext<TSolution>.
                callback, // Pass the progress observer to OptimizationContext<TSolution>.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        ILargeNeighborhoodAcceptancePolicy acceptance =
            _acceptanceOverride ??
            new GeometricSimulatedAnnealingLargeNeighborhoodAcceptancePolicy(
                parameters.InitialTemperature, // Use the configured initial temperature for this operation.
                parameters.CoolingRate); // Use the configured cooling rate for this operation.

        IAdaptiveLargeNeighborhoodOperatorSelectionSession selectionSession =
            _selectionStrategy.CreateSession(
                _destroyOperators.Length,
                _repairOperators.Length,
                parameters); // Use the method-specific settings when building the requested state or component.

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
                iterationsCompleted: 0, // Supply the iteration value explicitly at this interface boundary.
                segment: 1,
                iterationInSegment: 0, // Supply the iteration value explicitly at this interface boundary.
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

        TSolution current = // Compute the incumbent solution once for the operations that follow.
            _initial.Create( // Compute the incumbent solution using the operation and inputs below.
                problem, // Provide the objective and representation used to prepare the algorithm state.
                context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

        double currentObjective = // Compute the incumbent objective once for the operations that follow.
            context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                current, // Supply the incumbent solution to the evaluation operation.
                initialState);

        RequireFiniteObjective(currentObjective);

        visited.Add(
            solutionCloner.Clone(
                current)); // Pass the incumbent solution to Clone.

        AdaptiveLargeNeighborhoodSearchState state = // Compute the current algorithm state once for the operations that follow.
            CreateState( // Compute the current algorithm state using the operation and inputs below.
                iterationsCompleted: 0, // Supply the iteration value explicitly at this interface boundary.
                segment: 1,
                iterationInSegment: 0, // Supply the iteration value explicitly at this interface boundary.
                currentObjective, // Record the current incumbent objective in the progress snapshot.
                bestObjective: context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                lastCandidateObjective: currentObjective, // Record the current incumbent objective in the progress snapshot.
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

        StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
            context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                state); // Supply the algorithm's state snapshot for this lifecycle operation.

        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
        { // Take the requested termination path before starting another search step.
            return context.Complete( // Finalize the run using the stop decision and state supplied below.
                stop, // Attach the current termination decision when finalizing the run.
                state); // Supply the algorithm's state snapshot for this lifecycle operation.
        } // Keep the early return scoped to a positive stop decision.

        for (int iteration = 1; // Index this pass using the configured iteration limit as its boundary.
             iteration <= parameters.MaximumIterations;
             iteration++) // Advance the current iteration index after accounting for the current item.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            AdaptiveLargeNeighborhoodOperatorSelection selection =
                selectionSession.Select(
                    context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                    iteration); // Use the current iteration index when determining the next selection.

            int destroyIndex = // Record the destroy index for later lookup or update.
                selection.DestroyIndex;

            int repairIndex = // Record the repair index for later lookup or update.
                selection.RepairIndex;

            AdaptiveLargeNeighborhoodDestroyOperator<TSolution,TRemoved> destroy =
                _destroyOperators[destroyIndex];

            AdaptiveLargeNeighborhoodRepairOperator<TSolution,TRemoved> repair =
                _repairOperators[repairIndex];

            double bestBefore = // Keep the best before available while comparing subsequent candidates.
                context.State.BestFitness;

            TSolution candidate = // Compute the candidate solution once for the operations that follow.
                solutionCloner.Clone( // Compute the candidate solution using the operation and inputs below.
                    current); // Pass the incumbent solution to Clone.

            TRemoved removed =
                destroy.Operator.Destroy(
                    ref candidate, // Pass the candidate solution to Destroy.
                    parameters.DestructionSize, // Use the configured destruction size for this operation.
                    problem, // Pass the problem definition to Destroy.
                    context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

            destroyInvocations++;

            repair.Operator.Repair(
                ref candidate, // Pass the candidate solution to the update or repair operation.
                in removed,
                problem, // Pass the problem definition to the update or repair operation.
                context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

            repairInvocations++;

            int segment =
                ((iteration - 1) /
                 parameters.SegmentLength) +
                1;

            int iterationInSegment =
                ((iteration - 1) %
                 parameters.SegmentLength) +
                1;

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                CreateState(
                    iterationsCompleted: iteration - 1, // Supply the iteration value explicitly at this interface boundary.
                    segment,
                    iterationInSegment,
                    currentObjective, // Record the current incumbent objective in the progress snapshot.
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

            double candidateObjective = // Compute the proposed candidate objective once for the operations that follow.
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    candidate, // Evaluate the proposed candidate through the run's accounting context.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            RequireFiniteObjective(candidateObjective);

            bool isNovel =
                visited.Add(
                    solutionCloner.Clone(
                        candidate)); // Pass the candidate solution to Clone.

            bool isNewGlobalBest =
                problem.Sense.IsBetter(
                    candidateObjective, // Pass the proposed candidate objective to IsBetter.
                    bestBefore);

            bool improvesCurrent =
                problem.Sense.IsBetter(
                    candidateObjective, // Pass the proposed candidate objective to IsBetter.
                    currentObjective); // Pass the incumbent objective to IsBetter.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                state with
                {
                    BestObjective = context.State.BestFitness,
                    LastCandidateObjective = candidateObjective,
                    LastCandidateNovel = isNovel
                };

            stop = // Update the checkpoint decision for the current search step.
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    stop, // Attach the current termination decision when finalizing the run.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Keep the early return scoped to a positive stop decision.

            var acceptanceContext =
                new LargeNeighborhoodAcceptanceContext(
                    problem.Sense, // Pass the configured optimization direction to LargeNeighborhoodAcceptanceContext.
                    iteration, // Pass the current iteration index to LargeNeighborhoodAcceptanceContext.
                    currentObjective, // Pass the incumbent objective to LargeNeighborhoodAcceptanceContext.
                    candidateObjective, // Pass the proposed candidate objective to LargeNeighborhoodAcceptanceContext.
                    bestBefore);

            bool accepted =
                acceptance.ShouldAccept(
                    in acceptanceContext,
                    context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

            double reward =
                AdaptiveLargeNeighborhoodAdaptation.DetermineReward(
                    isNovel,
                    isNewGlobalBest,
                    improvesCurrent,
                    accepted,
                    parameters); // Pass the method-specific settings to DetermineReward.

            selectionSession.RecordOutcome(
                in selection,
                reward);

            if (accepted)
            { // Keep the work that requires this condition separate from its alternative.
                current = candidate; // Update the incumbent solution for the current search step.
                currentObjective = candidateObjective; // Update the incumbent objective for the current search step.
                acceptedCandidates++;
            } // Finish the selected case before the common continuation.
            else
            { // Handle the complementary case after the preceding condition failed.
                rejectedCandidates++;
            } // Finish the alternative path before continuing.

            selectionSession.CompleteIteration(
                iteration); // Carry the current iteration index across the search step boundary.

            segmentWeightUpdates =
                selectionSession.SegmentUpdateCount;

            AdaptiveLargeNeighborhoodOperatorSelection currentSelectionMetrics =
                selectionSession.GetCurrentSelectionMetrics(
                    in selection,
                    iteration); // Use the current iteration index when determining the next selection.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                CreateState(
                    iterationsCompleted: iteration, // Capture the current iteration index in the state snapshot.
                    segment,
                    iterationInSegment,
                    currentObjective, // Record the current incumbent objective in the progress snapshot.
                    bestObjective: context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                    lastCandidateObjective: candidateObjective, // Capture the proposed candidate objective in the state snapshot.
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

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                currentObjective, // Record the current incumbent objective in the progress snapshot.
                state); // Publish the algorithm-specific state after completing this iteration.

            stop = // Update the checkpoint decision for the current search step.
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    stop, // Attach the current termination decision when finalizing the run.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Keep the early return scoped to a positive stop decision.
        } // Finish the current indexed update before advancing iteration.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                "MaximumAdaptiveLargeNeighborhoodSearchIterations",
                "The configured Adaptive Large Neighborhood Search iteration limit was reached."),
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static void ValidateOperatorPool(
        IEnumerable<string> ids,
        string poolName)
    { // Check the preconditions handled by ValidateOperatorPool.
        string[] materialized =
            ids.ToArray();

        if (materialized.Length == 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                $"Adaptive LNS {poolName} operator pool must be non-empty.");
        } // Continue into the operation only when the guard permits it.

        var seen =
            new HashSet<string>(
                StringComparer.Ordinal);

        foreach (string id in materialized)
        { // Handle the current id from the input sequence.
            if (string.IsNullOrWhiteSpace(id))
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    $"Adaptive LNS {poolName} operator IDs must be non-empty.");
            } // Continue into the operation only when the guard permits it.

            if (!seen.Add(id))
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    $"Adaptive LNS {poolName} operator ID '{id}' is duplicated.");
            } // Continue into the operation only when the guard permits it.
        } // Finish the current id before advancing the sequence.
    } // Return normally once the applicable validation checks have passed.

    private static AdaptiveLargeNeighborhoodSearchState CreateState(
        int iterationsCompleted,
        int segment,
        int iterationInSegment,
        double currentObjective, // Receive the objective already associated with the incumbent solution.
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
            currentObjective, // Initialize the constructed value using the incumbent objective.
            bestObjective, // Initialize the constructed value using the best objective recorded so far.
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
    { // Limit intermediate state for RequireFiniteObjective to the current operation.
        if (!double.IsFinite(objective))
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Adaptive Large Neighborhood Search requires finite objective values.");
        } // Keep the validation failure inside the guard condition.
    } // Return control to the caller after RequireFiniteObjective completes.
} // End the scope of the members that make up AdaptiveLargeNeighborhoodSearchOptimizer.
