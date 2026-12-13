using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods;
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory.Moves;

namespace MetaheuristicsPlatform.Algorithms.TS;

/// <summary>
/// Generic Reactive Tabu Search optimizer following Battiti and Tecchiolli (1994).
/// </summary>
/// <typeparam name="TSolution">Solution representation.</typeparam>
/// <typeparam name="TMove">Move description, preferably a compact value type.</typeparam>
/// <typeparam name="TUndo">Compact undo token for reversible candidate evaluation.</typeparam>
/// <typeparam name="TAttribute">Hashable tabu attribute.</typeparam>
/// <typeparam name="TEnumerator">Allocation-free neighborhood cursor.</typeparam>
/// <remarks>
/// The implementation adds explicit configuration-repetition memory to the Glover-style
/// short-term Tabu Search foundation. The prohibition period reacts to detected cycles and
/// decreases when repetition evidence disappears. Persistent repetition activates an escape
/// phase composed of uniformly sampled applicable moves, with requested length proportional
/// to the moving average of observed cycle lengths.
///
/// Optional long-term frequency bias and elite intensification are generic Glover-style
/// components layered on the same trajectory. They are disabled by default so the canonical
/// reactive mechanism remains independently observable.
///
/// Scientific basis:
/// Battiti and Tecchiolli (1994), DOI 10.1287/ijoc.6.2.126;
/// Glover (1989), DOI 10.1287/ijoc.1.3.190;
/// Glover (1990), DOI 10.1287/ijoc.2.1.4.
/// </remarks>
public sealed class ReactiveTabuSearchOptimizer<
    TSolution,
    TMove,
    TUndo,
    TAttribute,
    TEnumerator> :
    IMetaheuristic<TSolution, ReactiveTabuSearchParameters>
    where TAttribute : notnull
    where TEnumerator : struct, INeighborhoodEnumerator<TMove>
{ // Keep the implementation and owned state for ReactiveTabuSearchOptimizer within this type.
    private readonly ITabuSearchInitialSolutionGenerator<TSolution>
        _initialSolutionGenerator;
    private readonly IEnumeratedNeighborhood<TSolution, TMove, TEnumerator>
        _neighborhood;
    private readonly IReversibleMoveOperator<TSolution, TMove, TUndo>
        _moveOperator;
    private readonly ITabuAttributeProvider<TSolution, TMove, TAttribute>
        _attributeProvider;
    private readonly ITabuSearchSolutionSignatureProvider<TSolution>
        _signatureProvider;
    private readonly IMoveObjectiveDeltaEvaluator<TSolution, TMove>?
        _deltaEvaluator;
    private readonly IMoveApplicability<TSolution, TMove>?
        _moveApplicability;
    private readonly Func<int, ITabuMemory<TAttribute>>
        _memoryFactory;

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="initialSolutionGenerator">Generator that supplies the initial solution for a run.</param>
    /// <param name="neighborhood">Neighborhood used to produce moves from the current solution.</param>
    /// <param name="moveOperator">Operator responsible for applying a proposed move.</param>
    /// <param name="attributeProvider">Maps proposed moves to attributes used by tabu memory.</param>
    /// <param name="signatureProvider">Computes repetition keys for visited configurations.</param>
    /// <param name="deltaEvaluator">Optional evaluator for objective changes attributable to a move.</param>
    /// <param name="moveApplicability">Optional predicate that determines whether a move can be applied.</param>
    /// <param name="memoryFactory">Factory used to obtain run-local tabu memory.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public ReactiveTabuSearchOptimizer( // Creates the optimizer with the components it will use to execute a run.
        ITabuSearchInitialSolutionGenerator<TSolution> initialSolutionGenerator, // Generator that supplies the initial solution for a run.
        IEnumeratedNeighborhood<TSolution, TMove, TEnumerator> neighborhood, // Neighborhood used to produce moves from the current solution.
        IReversibleMoveOperator<TSolution, TMove, TUndo> moveOperator, // Operator responsible for applying a proposed move.
        ITabuAttributeProvider<TSolution, TMove, TAttribute> attributeProvider, // Maps proposed moves to attributes used by tabu memory.
        ITabuSearchSolutionSignatureProvider<TSolution> signatureProvider, // Computes repetition keys for visited configurations.
        IMoveObjectiveDeltaEvaluator<TSolution, TMove>? deltaEvaluator = null, // Optional evaluator for objective changes attributable to a move.
        IMoveApplicability<TSolution, TMove>? moveApplicability = null, // Optional predicate that determines whether a move can be applied.
        Func<int, ITabuMemory<TAttribute>>? memoryFactory = null) // Factory used to obtain run-local tabu memory.
    { // Establish the initial state of ReactiveTabuSearchOptimizer.
        _initialSolutionGenerator = initialSolutionGenerator ??
            throw new ArgumentNullException(nameof(initialSolutionGenerator));
        _neighborhood = neighborhood ??
            throw new ArgumentNullException(nameof(neighborhood));
        _moveOperator = moveOperator ??
            throw new ArgumentNullException(nameof(moveOperator));
        _attributeProvider = attributeProvider ??
            throw new ArgumentNullException(nameof(attributeProvider));
        _signatureProvider = signatureProvider ??
            throw new ArgumentNullException(nameof(signatureProvider));
        _deltaEvaluator = deltaEvaluator;
        _moveApplicability = moveApplicability;
        _memoryFactory = memoryFactory ??
            (static capacity => new ExpirationTabuMemory<TAttribute>(capacity));
    } // Complete ReactiveTabuSearchOptimizer construction after its initialization steps.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        { // Supply the configuration values before the constructed object is used.
            Id = "reactive-tabu-search-battiti-tecchiolli-1994",
            Name = "Reactive Tabu Search",
            Acronym = "RTS",
            SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
            Families = // Group the implementation under the scientific families listed below.
                MetaheuristicFamily.TrajectoryBased |
                MetaheuristicFamily.LocalSearch,
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.Neighborhood |
                MetaheuristicMechanism.Trajectory |
                MetaheuristicMechanism.MemoryBased |
                MetaheuristicMechanism.Adaptive,
            SearchSpaces = // Declare the search-space representations supported by this catalog descriptor.
                SearchSpaceKind.Continuous | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Binary | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Integer | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Permutation | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Combinatorial | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Mixed,
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
                new[]
                { // List the values in the order expected by the receiving operation.
                    TabuSearchReferences.BattitiTecchiolli1994,
                    TabuSearchReferences.Glover1989,
                    TabuSearchReferences.Glover1990,
                    TabuSearchReferences.GloverLaguna1997
                } // Keep the array entries together as one ordered input.
        };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public ReactiveTabuSearchParameters CreateDefaultParameters() => // Expose the default configuration separately from the active run.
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
        ReactiveTabuSearchParameters parameters, // Algorithm-specific configuration for this run.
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

        var context = new OptimizationContext<TSolution>(
            Descriptor,
            problem,
            solutionCloner,
            stoppingCriterion,
            options,
            callback,
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        TSolution solution =
            _initialSolutionGenerator.Create(problem, context.Random);

        IReactiveTabuTenurePolicy reactivePolicy =
            parameters.CreateReactiveTenurePolicy();

        ITabuAspirationCriterion aspirationCriterion =
            parameters.CreateAspirationCriterion();

        ITabuMemory<TAttribute> tabuMemory =
            CreateMemory(parameters.MemoryInitialCapacity);

        var repetitionMemory =
            new ConfigurationRepetitionMemory(
                parameters.MemoryInitialCapacity);

        AttributeFrequencyMemory<TAttribute>? frequencyMemory =
            parameters.FrequencyPenaltyWeight > 0.0
                ? new AttributeFrequencyMemory<TAttribute>(
                    parameters.MemoryInitialCapacity)
                : null;

        bool intensificationEnabled =
            parameters.IntensificationAfterIterationsWithoutImprovement > 0;

        long movesExamined = 0;
        long applicableMoves = 0;
        long candidateEvaluations = 0;
        long deltaEvaluations = 0;
        long fullEvaluations = 0;
        long tabuRejections = 0;
        long aspirationOverrides = 0;
        long selectedMoves = 0;
        long repeatedConfigurations = 0;
        long lastCycleLength = 0;
        long tenureChanges = 0;
        long intensificationRestarts = 0;
        long diversificationPhases = 0;
        long diversificationMoves = 0;
        int diversificationMovesRemaining = 0;
        long iterationsSinceBestImprovement = 0;

        var initialState = CreateState(
            currentObjective: double.NaN,
            bestObjective: problem.Sense.WorstValue(),
            movesExamined,
            applicableMoves,
            candidateEvaluations,
            deltaEvaluations,
            fullEvaluations,
            tabuRejections,
            aspirationOverrides,
            selectedMoves,
            activeTabuAttributes: tabuMemory.Count,
            currentTabuTenure: reactivePolicy.CurrentTenure,
            trackedConfigurations: repetitionMemory.Count,
            repeatedConfigurations,
            lastCycleLength,
            movingAverageCycleLength: reactivePolicy.MovingAverageCycleLength,
            tenureChanges,
            frequencyTrackedAttributes: frequencyMemory?.Count ?? 0,
            intensificationRestarts,
            diversificationPhases,
            diversificationMoves,
            diversificationMovesRemaining,
            iterationsSinceBestImprovement);

        context.Start(initialState);

        double currentObjective =
            context.Evaluate(solution, initialState);

        TSolution eliteSolution =
            intensificationEnabled
                ? solutionCloner.Clone(solution)
                : solution;
        double eliteObjective =
            currentObjective;

        ulong initialSignature =
            _signatureProvider.GetSignature(in solution);
        repetitionMemory.Observe(initialSignature, iteration: 0);

        ReactiveTabuSearchState state = CreateState(
            currentObjective,
            context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
            movesExamined,
            applicableMoves,
            candidateEvaluations,
            deltaEvaluations,
            fullEvaluations,
            tabuRejections,
            aspirationOverrides,
            selectedMoves,
            tabuMemory.Count,
            reactivePolicy.CurrentTenure,
            repetitionMemory.Count,
            repeatedConfigurations,
            lastCycleLength,
            reactivePolicy.MovingAverageCycleLength,
            tenureChanges,
            frequencyMemory?.Count ?? 0,
            intensificationRestarts,
            diversificationPhases,
            diversificationMoves,
            diversificationMovesRemaining,
            iterationsSinceBestImprovement);

        StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
            context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
        { // Take the requested termination path before starting another search step.
            return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
        } // Keep the early return scoped to a positive stop decision.

        while (true)
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            long iteration =
                context.State.Iteration + 1;

            tabuMemory.Advance(iteration);

            if (diversificationMovesRemaining > 0)
            {
                bool moved = TryExecuteDiversificationMove(
                    problem,
                    ref solution,
                    currentObjective,
                    iteration,
                    context,
                    solutionCloner,
                    ref eliteSolution,
                    ref eliteObjective,
                    reactivePolicy,
                    repetitionMemory,
                    frequencyMemory,
                    intensificationEnabled,
                    ref tabuMemory,
                    ref movesExamined,
                    ref applicableMoves,
                    ref candidateEvaluations,
                    ref deltaEvaluations,
                    ref fullEvaluations,
                    ref selectedMoves,
                    ref repeatedConfigurations,
                    ref lastCycleLength,
                    ref tenureChanges,
                    ref diversificationMoves,
                    ref diversificationMovesRemaining,
                    ref iterationsSinceBestImprovement,
                    cancellationToken,
                    out currentObjective);

                if (!moved)
                {
                    state = CreateState(
                        currentObjective,
                        context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                        movesExamined,
                        applicableMoves,
                        candidateEvaluations,
                        deltaEvaluations,
                        fullEvaluations,
                        tabuRejections,
                        aspirationOverrides,
                        selectedMoves,
                        tabuMemory.Count,
                        reactivePolicy.CurrentTenure,
                        repetitionMemory.Count,
                        repeatedConfigurations,
                        lastCycleLength,
                        reactivePolicy.MovingAverageCycleLength,
                        tenureChanges,
                        frequencyMemory?.Count ?? 0,
                        intensificationRestarts,
                        diversificationPhases,
                        diversificationMoves,
                        diversificationMovesRemaining,
                        iterationsSinceBestImprovement);

                    return context.Complete( // Finalize the run using the stop decision and state supplied below.
                        StoppingDecision.Stop(
                            "NeighborhoodExhausted",
                            "The diversification neighborhood contained no applicable move."),
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.
                }

                state = CreateState(
                    currentObjective,
                    context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                    movesExamined,
                    applicableMoves,
                    candidateEvaluations,
                    deltaEvaluations,
                    fullEvaluations,
                    tabuRejections,
                    aspirationOverrides,
                    selectedMoves,
                    tabuMemory.Count,
                    reactivePolicy.CurrentTenure,
                    repetitionMemory.Count,
                    repeatedConfigurations,
                    lastCycleLength,
                    reactivePolicy.MovingAverageCycleLength,
                    tenureChanges,
                    frequencyMemory?.Count ?? 0,
                    intensificationRestarts,
                    diversificationPhases,
                    diversificationMoves,
                    diversificationMovesRemaining,
                    iterationsSinceBestImprovement);

                context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                    currentObjective,
                    state); // Publish the algorithm-specific state after completing this iteration.

                stop =
                    context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                { // Take the requested termination path before starting another search step.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
                } // Keep the early return scoped to a positive stop decision.

                continue;
            }

            TEnumerator enumerator =
                _neighborhood.GetEnumerator(in solution);

            bool selected = false;
            TMove selectedMove = default!;
            TAttribute selectedCandidateAttribute = default!;
            TAttribute selectedAttributeToForbid = default!;
            double selectedObjective =
                problem.Sense.WorstValue();
            double selectedScore =
                problem.Sense.WorstValue();
            long selectedEvaluationIndex = 0;
            int applicableThisIteration = 0;
            int admissibleThisIteration = 0;

            while (enumerator.MoveNext(out TMove move))
            { // Perform one pass while the loop condition still permits progress.
                cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
                movesExamined++;

                if (_moveApplicability is not null &&
                    !_moveApplicability.IsApplicable(
                        in solution,
                        in move))
                {
                    continue;
                }

                applicableMoves++;
                applicableThisIteration++;

                TAttribute candidateAttribute =
                    _attributeProvider.GetCandidateAttribute(
                        in solution,
                        in move);

                bool isTabu =
                    tabuMemory.IsTabu(
                        in candidateAttribute,
                        iteration);

                bool aspirationGrantedBeforeEvaluation = false;

                if (isTabu &&
                    !aspirationCriterion.RequiresCandidateObjective)
                {
                    var preEvaluationAspirationContext =
                        new TabuAspirationContext(
                            iteration,
                            evaluationIndex: 0,
                            currentObjective,
                            context.State.BestFitness,
                            candidateObjective: double.NaN);

                    if (!aspirationCriterion.IsAspirational(
                            in preEvaluationAspirationContext,
                            problem.Sense)) // Carry the problem's minimize or maximize direction into this operation.
                    {
                        tabuRejections++;
                        continue;
                    }

                    aspirationGrantedBeforeEvaluation = true;
                    aspirationOverrides++;
                }

                double candidateObjective =
                    EvaluateCandidateObjective(
                        problem,
                        ref solution,
                        currentObjective,
                        in move,
                        out bool usedDelta);

                if (usedDelta)
                {
                    deltaEvaluations++;
                }
                else
                { // Handle the complementary case after the preceding condition failed.
                    fullEvaluations++;
                }

                candidateEvaluations++;

                long evaluationIndex =
                    context.RegisterExternalProbeEvaluation(
                        candidateObjective);

                state = CreateState(
                    currentObjective,
                    context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                    movesExamined,
                    applicableMoves,
                    candidateEvaluations,
                    deltaEvaluations,
                    fullEvaluations,
                    tabuRejections,
                    aspirationOverrides,
                    selectedMoves,
                    tabuMemory.Count,
                    reactivePolicy.CurrentTenure,
                    repetitionMemory.Count,
                    repeatedConfigurations,
                    lastCycleLength,
                    reactivePolicy.MovingAverageCycleLength,
                    tenureChanges,
                    frequencyMemory?.Count ?? 0,
                    intensificationRestarts,
                    diversificationPhases,
                    diversificationMoves,
                    diversificationMovesRemaining,
                    iterationsSinceBestImprovement);

                stop =
                    context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                { // Take the requested termination path before starting another search step.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
                } // Keep the early return scoped to a positive stop decision.

                if (isTabu &&
                    !aspirationGrantedBeforeEvaluation)
                {
                    var aspirationContext =
                        new TabuAspirationContext(
                            iteration,
                            evaluationIndex,
                            currentObjective,
                            context.State.BestFitness,
                            candidateObjective);

                    if (!aspirationCriterion.IsAspirational(
                            in aspirationContext,
                            problem.Sense)) // Carry the problem's minimize or maximize direction into this operation.
                    {
                        tabuRejections++;
                        continue;
                    }

                    aspirationOverrides++;
                }

                admissibleThisIteration++;

                long candidateFrequency =
                    frequencyMemory is null
                        ? 0L
                        : frequencyMemory.GetFrequency(
                            in candidateAttribute);

                double candidateScore =
                    ApplyFrequencyPenalty(
                        candidateObjective,
                        candidateFrequency,
                        parameters.FrequencyPenaltyWeight,
                        problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

                if (!selected ||
                    problem.Sense.IsBetter(
                        candidateScore,
                        selectedScore) ||
                    (candidateScore == selectedScore &&
                     problem.Sense.IsBetter(
                         candidateObjective,
                         selectedObjective)))
                {
                    selected = true;
                    selectedMove = move;
                    selectedCandidateAttribute =
                        candidateAttribute;
                    selectedObjective =
                        candidateObjective;
                    selectedScore =
                        candidateScore;
                    selectedEvaluationIndex =
                        evaluationIndex;
                    selectedAttributeToForbid =
                        _attributeProvider.GetAttributeToForbid(
                            in solution,
                            in move);
                }
            } // Return to the condition before attempting another pass.

            if (!selected)
            {
                state = CreateState(
                    currentObjective,
                    context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                    movesExamined,
                    applicableMoves,
                    candidateEvaluations,
                    deltaEvaluations,
                    fullEvaluations,
                    tabuRejections,
                    aspirationOverrides,
                    selectedMoves,
                    tabuMemory.Count,
                    reactivePolicy.CurrentTenure,
                    repetitionMemory.Count,
                    repeatedConfigurations,
                    lastCycleLength,
                    reactivePolicy.MovingAverageCycleLength,
                    tenureChanges,
                    frequencyMemory?.Count ?? 0,
                    intensificationRestarts,
                    diversificationPhases,
                    diversificationMoves,
                    diversificationMovesRemaining,
                    iterationsSinceBestImprovement);

                string code =
                    applicableThisIteration == 0
                        ? "NeighborhoodExhausted"
                        : "NoAdmissibleMove";

                string message =
                    applicableThisIteration == 0
                        ? "The enumerated neighborhood contained no applicable move."
                        : "Every applicable move was tabu and no aspiration criterion released a candidate.";

                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    StoppingDecision.Stop(
                        code,
                        message),
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            }

            if (admissibleThisIteration <= 0)
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "A selected Reactive Tabu Search move requires at least one admissible candidate.");
            } // Continue into the operation only when the guard permits it.

            _moveOperator.Apply(
                ref solution,
                in selectedMove);

            currentObjective =
                selectedObjective;
            selectedMoves++;

            bool improvedGlobalBest =
                context.WouldImprove(currentObjective);

            if (improvedGlobalBest)
            {
                TSolution ownedSnapshot =
                    solutionCloner.Clone(solution);

                context.PromoteOwnedExternalProbeSnapshot(
                    ownedSnapshot,
                    currentObjective,
                    selectedEvaluationIndex);

                if (intensificationEnabled)
                {
                    eliteSolution =
                        solutionCloner.Clone(solution);
                    eliteObjective =
                        currentObjective;
                }
                iterationsSinceBestImprovement = 0;
            }
            else
            { // Handle the complementary case after the preceding condition failed.
                iterationsSinceBestImprovement++;
            }

            if (frequencyMemory is not null)
            {
                frequencyMemory.Record(
                    in selectedCandidateAttribute);
            }

            TabuSearchRepetitionObservation repetition =
                ObserveConfiguration(
                    solution,
                    iteration,
                    repetitionMemory,
                    ref repeatedConfigurations,
                    ref lastCycleLength);

            ReactiveTabuReaction reaction =
                ObserveReactivePolicy(
                    reactivePolicy,
                    iteration,
                    in repetition,
                    currentObjective,
                    context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                    ref tenureChanges);

            RegisterTabuAttribute(
                tabuMemory,
                in selectedAttributeToForbid,
                iteration,
                reaction.TabuTenure);

            if (reaction.DiversificationRequested)
            {
                diversificationMovesRemaining =
                    Math.Max(
                        diversificationMovesRemaining,
                        reaction.DiversificationMoves);

                diversificationPhases++;
                reactivePolicy.AcknowledgeDiversification();
            }

            if (intensificationEnabled &&
                diversificationMovesRemaining == 0 &&
                iterationsSinceBestImprovement >=
                    parameters.IntensificationAfterIterationsWithoutImprovement)
            {
                solution =
                    solutionCloner.Clone(eliteSolution);
                currentObjective =
                    eliteObjective;
                tabuMemory =
                    CreateMemory(parameters.MemoryInitialCapacity);
                intensificationRestarts++;
                iterationsSinceBestImprovement = 0;
            }

            state = CreateState(
                currentObjective,
                context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                movesExamined,
                applicableMoves,
                candidateEvaluations,
                deltaEvaluations,
                fullEvaluations,
                tabuRejections,
                aspirationOverrides,
                selectedMoves,
                tabuMemory.Count,
                reactivePolicy.CurrentTenure,
                repetitionMemory.Count,
                repeatedConfigurations,
                lastCycleLength,
                reactivePolicy.MovingAverageCycleLength,
                tenureChanges,
                frequencyMemory?.Count ?? 0,
                intensificationRestarts,
                diversificationPhases,
                diversificationMoves,
                diversificationMovesRemaining,
                iterationsSinceBestImprovement);

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                currentObjective,
                state); // Publish the algorithm-specific state after completing this iteration.

            stop =
                context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    stop, // Attach the current termination decision when finalizing the run.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Keep the early return scoped to a positive stop decision.
        } // Return to the condition before attempting another pass.
    } // End the run after its result or stopping path has been resolved.

    private bool TryExecuteDiversificationMove(
        IOptimizationProblem<TSolution> problem,
        ref TSolution solution,
        double currentObjective,
        long iteration,
        OptimizationContext<TSolution> context,
        ISolutionCloner<TSolution> solutionCloner,
        ref TSolution eliteSolution,
        ref double eliteObjective,
        IReactiveTabuTenurePolicy reactivePolicy,
        ConfigurationRepetitionMemory repetitionMemory,
        AttributeFrequencyMemory<TAttribute>? frequencyMemory,
        bool intensificationEnabled,
        ref ITabuMemory<TAttribute> tabuMemory,
        ref long movesExamined,
        ref long applicableMoves,
        ref long candidateEvaluations,
        ref long deltaEvaluations,
        ref long fullEvaluations,
        ref long selectedMoves,
        ref long repeatedConfigurations,
        ref long lastCycleLength,
        ref long tenureChanges,
        ref long diversificationMoves,
        ref int diversificationMovesRemaining,
        ref long iterationsSinceBestImprovement,
        CancellationToken cancellationToken, // Receive the cancellation signal owned by the caller.
        out double resultingObjective)
    {
        TEnumerator enumerator =
            _neighborhood.GetEnumerator(in solution);

        bool selected = false;
        int applicableCount = 0;
        TMove selectedMove = default!;
        TAttribute selectedCandidateAttribute = default!;
        TAttribute selectedAttributeToForbid = default!;

        while (enumerator.MoveNext(out TMove move))
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
            movesExamined++;

            if (_moveApplicability is not null &&
                !_moveApplicability.IsApplicable(
                    in solution,
                    in move))
            {
                continue;
            }

            applicableMoves++;
            applicableCount++;

            if (context.Random.NextInt32(
                    applicableCount) != 0)
            {
                continue;
            }

            selected = true;
            selectedMove = move;
            selectedCandidateAttribute =
                _attributeProvider.GetCandidateAttribute(
                    in solution,
                    in move);
            selectedAttributeToForbid =
                _attributeProvider.GetAttributeToForbid(
                    in solution,
                    in move);
        } // Return to the condition before attempting another pass.

        if (!selected)
        {
            resultingObjective = currentObjective;
            return false;
        }

        double candidateObjective;

        if (_deltaEvaluator is not null &&
            _deltaEvaluator.TryEvaluateCandidateObjective(
                in solution,
                currentObjective,
                in selectedMove,
                out candidateObjective))
        {
            deltaEvaluations++;
            _moveOperator.Apply(
                ref solution,
                in selectedMove);
        }
        else
        { // Handle the complementary case after the preceding condition failed.
            _moveOperator.Apply(
                ref solution,
                in selectedMove);
            candidateObjective =
                problem.Evaluate(solution);
            fullEvaluations++;
        }

        candidateEvaluations++;
        selectedMoves++;
        diversificationMoves++;
        diversificationMovesRemaining--;

        bool improvedGlobalBest =
            context.WouldImprove(candidateObjective);

        context.RegisterExternalEvaluation(
            solution,
            candidateObjective);

        if (improvedGlobalBest)
        {
            if (intensificationEnabled)
            {
                eliteSolution =
                    solutionCloner.Clone(solution);
                eliteObjective =
                    candidateObjective;
            }
            iterationsSinceBestImprovement = 0;
        }
        else
        { // Handle the complementary case after the preceding condition failed.
            iterationsSinceBestImprovement++;
        }

        if (frequencyMemory is not null)
        {
            frequencyMemory.Record(
                in selectedCandidateAttribute);
        }

        TabuSearchRepetitionObservation repetition =
            ObserveConfiguration(
                solution,
                iteration,
                repetitionMemory,
                ref repeatedConfigurations,
                ref lastCycleLength);

        ReactiveTabuReaction reaction =
            ObserveReactivePolicy(
                reactivePolicy,
                iteration,
                in repetition,
                candidateObjective,
                context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                ref tenureChanges);

        RegisterTabuAttribute(
            tabuMemory,
            in selectedAttributeToForbid,
            iteration,
            reaction.TabuTenure);

        if (reaction.DiversificationRequested)
        {
            diversificationMovesRemaining =
                Math.Max(
                    diversificationMovesRemaining,
                    reaction.DiversificationMoves);
            reactivePolicy.AcknowledgeDiversification();
        }

        resultingObjective =
            candidateObjective;

        return true;
    }

    private TabuSearchRepetitionObservation ObserveConfiguration(
        in TSolution solution,
        long iteration,
        ConfigurationRepetitionMemory repetitionMemory,
        ref long repeatedConfigurations,
        ref long lastCycleLength)
    {
        ulong signature =
            _signatureProvider.GetSignature(
                in solution);

        TabuSearchRepetitionObservation observation =
            repetitionMemory.Observe(
                signature,
                iteration);

        if (observation.IsRepetition)
        {
            repeatedConfigurations++;
            lastCycleLength =
                observation.CycleLength;
        }

        return observation;
    }

    private static ReactiveTabuReaction ObserveReactivePolicy(
        IReactiveTabuTenurePolicy reactivePolicy,
        long iteration,
        in TabuSearchRepetitionObservation repetition,
        double currentObjective,
        double bestObjective,
        ref long tenureChanges)
    {
        var reactiveContext =
            new ReactiveTabuTenureContext(
                iteration,
                in repetition,
                currentObjective,
                bestObjective);

        ReactiveTabuReaction reaction =
            reactivePolicy.Observe(
                in reactiveContext);

        if (reaction.TabuTenure <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "The reactive tabu-tenure policy returned a non-positive tenure.");
        } // Continue into the operation only when the guard permits it.

        if (reaction.DiversificationRequested &&
            reaction.DiversificationMoves <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "A reactive diversification request must contain a positive move count.");
        } // Continue into the operation only when the guard permits it.

        if (reaction.TenureChanged)
        {
            tenureChanges++;
        }

        return reaction;
    }

    private static void RegisterTabuAttribute(
        ITabuMemory<TAttribute> tabuMemory,
        in TAttribute attribute,
        long iteration,
        int tenure)
    {
        long tabuUntilIteration =
            checked(iteration + tenure);

        tabuMemory.Register(
            in attribute,
            tabuUntilIteration);
    }

    private double EvaluateCandidateObjective(
        IOptimizationProblem<TSolution> problem,
        ref TSolution solution,
        double currentObjective,
        in TMove move,
        out bool usedDelta)
    { // Keep the evaluation state and temporary results scoped to this call.
        if (_deltaEvaluator is not null &&
            _deltaEvaluator.TryEvaluateCandidateObjective(
                in solution,
                currentObjective,
                in move,
                out double candidateObjective))
        {
            usedDelta = true;
            return candidateObjective;
        }

        usedDelta = false;

        TUndo undo =
            _moveOperator.CaptureUndo(
                in solution,
                in move);

        _moveOperator.Apply(
            ref solution,
            in move);

        try
        { // Protect this work with the cleanup that follows.
            return problem.Evaluate(solution);
        } // Leave the protected operation through its cleanup path.
        finally
        { // Enter the cleanup path on both normal and exceptional exit.
            _moveOperator.Undo(
                ref solution,
                in move,
                in undo);
        } // Complete cleanup before control leaves the protected operation.
    } // Finish this evaluation path before returning control to the caller.

    private ITabuMemory<TAttribute> CreateMemory(
        int initialCapacity) =>
        _memoryFactory(initialCapacity) ??
        throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
            "The tabu-memory factory returned null.");

    private static double ApplyFrequencyPenalty(
        double candidateObjective,
        long frequency,
        double penaltyWeight,
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    {
        if (penaltyWeight <= 0.0 ||
            frequency <= 0)
        {
            return candidateObjective;
        }

        double penalty =
            penaltyWeight * frequency;

        double score =
            sense == OptimizationSense.Minimize
                ? candidateObjective + penalty
                : candidateObjective - penalty;

        if (!double.IsFinite(score))
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "The frequency-diversification score became non-finite.");
        } // Keep the validation failure inside the guard condition.

        return score;
    }

    private static ReactiveTabuSearchState CreateState(
        double currentObjective,
        double bestObjective,
        long movesExamined,
        long applicableMoves,
        long candidateEvaluations,
        long deltaEvaluations,
        long fullEvaluations,
        long tabuRejections,
        long aspirationOverrides,
        long selectedMoves,
        int activeTabuAttributes,
        int currentTabuTenure,
        int trackedConfigurations,
        long repeatedConfigurations,
        long lastCycleLength,
        double movingAverageCycleLength,
        long tenureChanges,
        int frequencyTrackedAttributes,
        long intensificationRestarts,
        long diversificationPhases,
        long diversificationMoves,
        int diversificationMovesRemaining,
        long iterationsSinceBestImprovement) =>
        new(
            currentObjective,
            bestObjective,
            movesExamined,
            applicableMoves,
            candidateEvaluations,
            deltaEvaluations,
            fullEvaluations,
            tabuRejections,
            aspirationOverrides,
            selectedMoves,
            activeTabuAttributes,
            currentTabuTenure,
            trackedConfigurations,
            repeatedConfigurations,
            lastCycleLength,
            movingAverageCycleLength,
            tenureChanges,
            frequencyTrackedAttributes,
            intensificationRestarts,
            diversificationPhases,
            diversificationMoves,
            diversificationMovesRemaining,
            iterationsSinceBestImprovement);
} // End the scope of the members that make up ReactiveTabuSearchOptimizer.
