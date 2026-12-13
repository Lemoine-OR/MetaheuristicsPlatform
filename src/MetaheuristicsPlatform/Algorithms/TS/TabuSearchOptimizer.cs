using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods;
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory.Moves;

namespace MetaheuristicsPlatform.Algorithms.TS;

/// <summary>
/// Generic high-performance short-term-memory Tabu Search optimizer.
/// </summary>
/// <typeparam name="TSolution">Solution representation.</typeparam>
/// <typeparam name="TMove">Move description, preferably a compact value type.</typeparam>
/// <typeparam name="TUndo">Compact undo token for reversible candidate evaluation.</typeparam>
/// <typeparam name="TAttribute">Hashable tabu attribute.</typeparam>
/// <typeparam name="TEnumerator">Allocation-free neighborhood cursor.</typeparam>
/// <remarks>
/// The engine performs best-admissible neighborhood selection, attribute-based tabu memory,
/// aspiration, exact-delta evaluation when available, and reversible evaluate/undo otherwise.
/// Intermediate/long-term memory and Reactive Tabu Search are intentionally not approximated
/// by this foundation; their additional state belongs in later dedicated controllers.
///
/// Scientific basis: Glover (1986), Glover (1989), Glover (1990), and Glover &amp; Laguna (1997).
/// </remarks>
public sealed class TabuSearchOptimizer<
    TSolution,
    TMove,
    TUndo,
    TAttribute,
    TEnumerator> :
    IMetaheuristic<TSolution, TabuSearchParameters>
    where TAttribute : notnull
    where TEnumerator : struct, INeighborhoodEnumerator<TMove>
{ // Keep the implementation and owned state for TabuSearchOptimizer within this type.
    private readonly ITabuSearchInitialSolutionGenerator<TSolution> _initialSolutionGenerator;
    private readonly IEnumeratedNeighborhood<TSolution, TMove, TEnumerator> _neighborhood;
    private readonly IReversibleMoveOperator<TSolution, TMove, TUndo> _moveOperator;
    private readonly ITabuAttributeProvider<TSolution, TMove, TAttribute> _attributeProvider;
    private readonly IMoveObjectiveDeltaEvaluator<TSolution, TMove>? _deltaEvaluator;
    private readonly IMoveApplicability<TSolution, TMove>? _moveApplicability;
    private readonly Func<int, ITabuMemory<TAttribute>> _memoryFactory;

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="initialSolutionGenerator">Generator that supplies the initial solution for a run.</param>
    /// <param name="neighborhood">Neighborhood used to produce moves from the current solution.</param>
    /// <param name="moveOperator">Operator responsible for applying a proposed move.</param>
    /// <param name="attributeProvider">Maps proposed moves to attributes used by tabu memory.</param>
    /// <param name="deltaEvaluator">Optional evaluator for objective changes attributable to a move.</param>
    /// <param name="moveApplicability">Optional predicate that determines whether a move can be applied.</param>
    /// <param name="memoryFactory">Factory used to obtain run-local tabu memory.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public TabuSearchOptimizer( // Creates the optimizer with the components it will use to execute a run.
        ITabuSearchInitialSolutionGenerator<TSolution> initialSolutionGenerator, // Generator that supplies the initial solution for a run.
        IEnumeratedNeighborhood<TSolution, TMove, TEnumerator> neighborhood, // Neighborhood used to produce moves from the current solution.
        IReversibleMoveOperator<TSolution, TMove, TUndo> moveOperator, // Operator responsible for applying a proposed move.
        ITabuAttributeProvider<TSolution, TMove, TAttribute> attributeProvider, // Maps proposed moves to attributes used by tabu memory.
        IMoveObjectiveDeltaEvaluator<TSolution, TMove>? deltaEvaluator = null, // Optional evaluator for objective changes attributable to a move.
        IMoveApplicability<TSolution, TMove>? moveApplicability = null, // Optional predicate that determines whether a move can be applied.
        Func<int, ITabuMemory<TAttribute>>? memoryFactory = null) // Factory used to obtain run-local tabu memory.
    { // Establish the initial state of TabuSearchOptimizer.
        _initialSolutionGenerator = initialSolutionGenerator ??
            throw new ArgumentNullException(nameof(initialSolutionGenerator));
        _neighborhood = neighborhood ??
            throw new ArgumentNullException(nameof(neighborhood));
        _moveOperator = moveOperator ??
            throw new ArgumentNullException(nameof(moveOperator));
        _attributeProvider = attributeProvider ??
            throw new ArgumentNullException(nameof(attributeProvider));
        _deltaEvaluator = deltaEvaluator;
        _moveApplicability = moveApplicability;
        _memoryFactory = memoryFactory ??
            (static capacity => new ExpirationTabuMemory<TAttribute>(capacity));
    } // Complete TabuSearchOptimizer construction after its initialization steps.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        { // Supply the configuration values before the constructed object is used.
            Id = "tabu-search-glover",
            Name = "Tabu Search",
            Acronym = "TS",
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
            IsStochastic = false,
            References = new[]
            { // List the values in the order expected by the receiving operation.
                TabuSearchReferences.Glover1986,
                TabuSearchReferences.Glover1989,
                TabuSearchReferences.Glover1990,
                TabuSearchReferences.GloverLaguna1997
            } // Keep the array entries together as one ordered input.
        };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public TabuSearchParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        TabuSearchParameters parameters, // Algorithm-specific configuration for this run.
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

        TSolution solution = _initialSolutionGenerator.Create(problem, context.Random);
        ITabuTenurePolicy tenurePolicy = parameters.CreateTenurePolicy();
        ITabuAspirationCriterion aspirationCriterion = parameters.CreateAspirationCriterion();
        ITabuMemory<TAttribute> tabuMemory =
            _memoryFactory(parameters.MemoryInitialCapacity) ??
            throw new InvalidOperationException("The tabu-memory factory returned null.");

        long movesExamined = 0;
        long applicableMoves = 0;
        long candidateEvaluations = 0;
        long deltaEvaluations = 0;
        long fullEvaluations = 0;
        long tabuRejections = 0;
        long aspirationOverrides = 0;
        long selectedMoves = 0;
        long improvingMoves = 0;
        long equalMoves = 0;
        long worseningMoves = 0;
        int lastTabuTenure = 0;

        var initialState = CreateState(
            double.NaN,
            problem.Sense.WorstValue(),
            movesExamined,
            applicableMoves,
            candidateEvaluations,
            deltaEvaluations,
            fullEvaluations,
            tabuRejections,
            aspirationOverrides,
            selectedMoves,
            improvingMoves,
            equalMoves,
            worseningMoves,
            tabuMemory.Count,
            lastTabuTenure);

        context.Start(initialState);

        double currentObjective = context.Evaluate(solution, initialState);

        TabuSearchState state = CreateState(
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
            improvingMoves,
            equalMoves,
            worseningMoves,
            tabuMemory.Count,
            lastTabuTenure);

        StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
        { // Take the requested termination path before starting another search step.
            return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
        } // Keep the early return scoped to a positive stop decision.

        while (true)
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            long iteration = context.State.Iteration + 1;
            tabuMemory.Advance(iteration);

            TEnumerator enumerator = _neighborhood.GetEnumerator(in solution);

            bool selected = false;
            TMove selectedMove = default!;
            TAttribute selectedAttributeToForbid = default!;
            double selectedObjective = problem.Sense.WorstValue();
            long selectedEvaluationIndex = 0;
            int applicableThisIteration = 0;
            int admissibleThisIteration = 0;

            while (enumerator.MoveNext(out TMove move))
            { // Perform one pass while the loop condition still permits progress.
                cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
                movesExamined++;

                if (_moveApplicability is not null &&
                    !_moveApplicability.IsApplicable(in solution, in move))
                {
                    continue;
                }

                applicableMoves++;
                applicableThisIteration++;

                TAttribute candidateAttribute =
                    _attributeProvider.GetCandidateAttribute(in solution, in move);

                bool isTabu = tabuMemory.IsTabu(in candidateAttribute, iteration);
                bool aspirationGrantedBeforeEvaluation = false;

                if (isTabu && !aspirationCriterion.RequiresCandidateObjective)
                {
                    var preEvaluationAspirationContext = new TabuAspirationContext(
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

                double candidateObjective = EvaluateCandidateObjective(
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
                    context.RegisterExternalProbeEvaluation(candidateObjective);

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
                    improvingMoves,
                    equalMoves,
                    worseningMoves,
                    tabuMemory.Count,
                    lastTabuTenure);

                stop = context.EvaluateStopping(state);
                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                { // Take the requested termination path before starting another search step.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
                } // Keep the early return scoped to a positive stop decision.

                if (isTabu && !aspirationGrantedBeforeEvaluation)
                {
                    var aspirationContext = new TabuAspirationContext(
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

                if (!selected ||
                    problem.Sense.IsBetter(candidateObjective, selectedObjective))
                {
                    selected = true;
                    selectedMove = move;
                    selectedObjective = candidateObjective;
                    selectedEvaluationIndex = evaluationIndex;
                    selectedAttributeToForbid =
                        _attributeProvider.GetAttributeToForbid(in solution, in move);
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
                    improvingMoves,
                    equalMoves,
                    worseningMoves,
                    tabuMemory.Count,
                    lastTabuTenure);

                string code = applicableThisIteration == 0
                    ? "NeighborhoodExhausted"
                    : "NoAdmissibleMove";

                string message = applicableThisIteration == 0
                    ? "The enumerated neighborhood contained no applicable move."
                    : "Every applicable move was tabu and no aspiration criterion released a candidate.";

                return context.Complete(StoppingDecision.Stop(code, message), state);
            }

            if (admissibleThisIteration <= 0)
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "A selected Tabu Search move requires at least one admissible candidate.");
            } // Continue into the operation only when the guard permits it.

            double previousObjective = currentObjective;

            _moveOperator.Apply(ref solution, in selectedMove);
            currentObjective = selectedObjective;
            selectedMoves++;

            if (problem.Sense.IsBetter(currentObjective, previousObjective))
            {
                improvingMoves++;
            }
            else if (problem.Sense.IsBetter(previousObjective, currentObjective))
            {
                worseningMoves++;
            }
            else
            { // Handle the complementary case after the preceding condition failed.
                equalMoves++;
            }

            if (context.WouldImprove(currentObjective))
            {
                TSolution ownedSnapshot = solutionCloner.Clone(solution);
                context.PromoteOwnedExternalProbeSnapshot(
                    ownedSnapshot,
                    currentObjective,
                    selectedEvaluationIndex);
            }

            var tenureContext = new TabuTenureContext(
                iteration,
                previousObjective,
                currentObjective,
                context.State.BestFitness,
                movesExamined,
                tabuRejections,
                aspirationOverrides);

            int tenure = tenurePolicy.GetTenure(in tenureContext, context.Random);
            if (tenure <= 0)
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The Tabu Search tenure policy returned a non-positive tenure.");
            } // Continue into the operation only when the guard permits it.

            lastTabuTenure = tenure;
            long tabuUntilIteration = checked(iteration + tenure);
            tabuMemory.Register(in selectedAttributeToForbid, tabuUntilIteration);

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
                improvingMoves,
                equalMoves,
                worseningMoves,
                tabuMemory.Count,
                lastTabuTenure);

            context.CompleteIteration(currentObjective, state);

            stop = context.EvaluateStopping(state);
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            } // Keep the early return scoped to a positive stop decision.
        } // Return to the condition before attempting another pass.
    } // End the run after its result or stopping path has been resolved.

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
        TUndo undo = _moveOperator.CaptureUndo(in solution, in move);
        _moveOperator.Apply(ref solution, in move);

        try
        { // Protect this work with the cleanup that follows.
            return problem.Evaluate(solution);
        } // Leave the protected operation through its cleanup path.
        finally
        { // Enter the cleanup path on both normal and exceptional exit.
            _moveOperator.Undo(ref solution, in move, in undo);
        } // Complete cleanup before control leaves the protected operation.
    } // Finish this evaluation path before returning control to the caller.

    private static TabuSearchState CreateState(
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
        long improvingMoves,
        long equalMoves,
        long worseningMoves,
        int activeTabuAttributes,
        int lastTabuTenure) =>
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
            improvingMoves,
            equalMoves,
            worseningMoves,
            activeTabuAttributes,
            lastTabuTenure);
} // End the scope of the members that make up TabuSearchOptimizer.
