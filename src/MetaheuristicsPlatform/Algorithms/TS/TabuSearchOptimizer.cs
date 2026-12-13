using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods; // Use the shared neighborhood definition and candidate enumeration contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory.Moves; // Use the platform contracts for proposing, evaluating, and applying moves.

namespace MetaheuristicsPlatform.Algorithms.TS; // Keep tabu search policies and trajectory implementations in the same family.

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
public sealed class TabuSearchOptimizer< // Keep the state and operations for TabuSearchOptimizer together.
    TSolution, // Keep the implementation generic over TSolution.
    TMove, // Keep the implementation generic over TMove.
    TUndo, // Keep the implementation generic over TUndo.
    TAttribute, // Keep the implementation generic over TAttribute.
    TEnumerator> : // Keep the implementation generic over TEnumerator.
    IMetaheuristic<TSolution, TabuSearchParameters> // Provide the IMetaheuristic<TSolution, TabuSearchParameters> contract through this implementation.
    where TAttribute : notnull // Require TAttribute to satisfy the operations used by this generic implementation.
    where TEnumerator : struct, INeighborhoodEnumerator<TMove> // Require TEnumerator to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for TabuSearchOptimizer within this type.
    private readonly ITabuSearchInitialSolutionGenerator<TSolution> _initialSolutionGenerator; // Keep the initial solution generator as state owned by this type.
    private readonly IEnumeratedNeighborhood<TSolution, TMove, TEnumerator> _neighborhood; // Keep the neighborhood as state owned by this type.
    private readonly IReversibleMoveOperator<TSolution, TMove, TUndo> _moveOperator; // Keep the move operator as state owned by this type.
    private readonly ITabuAttributeProvider<TSolution, TMove, TAttribute> _attributeProvider; // Keep the attribute provider as state owned by this type.
    private readonly IMoveObjectiveDeltaEvaluator<TSolution, TMove>? _deltaEvaluator; // Keep the delta evaluator as state owned by this type.
    private readonly IMoveApplicability<TSolution, TMove>? _moveApplicability; // Keep the move applicability as state owned by this type.
    private readonly Func<int, ITabuMemory<TAttribute>> _memoryFactory; // Keep the memory factory as state owned by this type.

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
        _initialSolutionGenerator = initialSolutionGenerator ?? // Set the initial solution generator for later work on this path.
            throw new ArgumentNullException(nameof(initialSolutionGenerator)); // Supply the fallback when the preferred value is unavailable.
        _neighborhood = neighborhood ?? // Set the neighborhood for later work on this path.
            throw new ArgumentNullException(nameof(neighborhood)); // Supply the fallback when the preferred value is unavailable.
        _moveOperator = moveOperator ?? // Set the move operator for later work on this path.
            throw new ArgumentNullException(nameof(moveOperator)); // Supply the fallback when the preferred value is unavailable.
        _attributeProvider = attributeProvider ?? // Set the attribute provider for later work on this path.
            throw new ArgumentNullException(nameof(attributeProvider)); // Supply the fallback when the preferred value is unavailable.
        _deltaEvaluator = deltaEvaluator; // Set the delta evaluator for later work on this path.
        _moveApplicability = moveApplicability; // Set the move applicability for later work on this path.
        _memoryFactory = memoryFactory ?? // Set the memory factory for later work on this path.
            (static capacity => new ExpirationTabuMemory<TAttribute>(capacity)); // Supply the fallback when the preferred value is unavailable.
    } // Complete TabuSearchOptimizer construction after its initialization steps.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = "tabu-search-glover", // Set the id for later work on this path.
            Name = "Tabu Search", // Set the constructed object's name before using it.
            Acronym = "TS", // Set the constructed object's acronym before using it.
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
            IsStochastic = false, // Set the constructed object's is stochastic before using it.
            References = new[] // Set the constructed object's references before using it.
            { // List the values in the order expected by the receiving operation.
                TabuSearchReferences.Glover1986, // Set entry 0 in the ordered data supplied by this initializer.
                TabuSearchReferences.Glover1989, // Set entry 1 in the ordered data supplied by this initializer.
                TabuSearchReferences.Glover1990, // Set entry 2 in the ordered data supplied by this initializer.
                TabuSearchReferences.GloverLaguna1997 // Set entry 3 in the ordered data supplied by this initializer.
            } // Keep the array entries together as one ordered input.
        }; // Complete the initialized value before exposing it to subsequent work.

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

        var context = new OptimizationContext<TSolution>( // Keep the context local to the operation that uses it below.
            Descriptor, // Supply Descriptor as input 1 to OptimizationContext<TSolution>.
            problem, // Pass the problem definition to OptimizationContext<TSolution>.
            solutionCloner, // Pass the solution snapshot policy to OptimizationContext<TSolution>.
            stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<TSolution>.
            options, // Pass the configured execution controls to OptimizationContext<TSolution>.
            callback, // Pass the progress observer to OptimizationContext<TSolution>.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        TSolution solution = _initialSolutionGenerator.Create(problem, context.Random); // Compute the solution representation once for the operations that follow.
        ITabuTenurePolicy tenurePolicy = parameters.CreateTenurePolicy(); // Keep the tenure policy local to the operation that uses it below.
        ITabuAspirationCriterion aspirationCriterion = parameters.CreateAspirationCriterion(); // Keep the aspiration criterion local to the operation that uses it below.
        ITabuMemory<TAttribute> tabuMemory = // Keep the tabu memory local to the operation that uses it below.
            _memoryFactory(parameters.MemoryInitialCapacity) ?? // Provide the initial value for the tabu memory.
            throw new InvalidOperationException("The tabu-memory factory returned null."); // Supply the fallback when the preferred value is unavailable.

        long movesExamined = 0; // Keep the moves examined local to the operation that uses it below.
        long applicableMoves = 0; // Keep the applicable moves local to the operation that uses it below.
        long candidateEvaluations = 0; // Initialize the number of candidate objective calls before accumulating contributions.
        long deltaEvaluations = 0; // Keep the delta evaluations local to the operation that uses it below.
        long fullEvaluations = 0; // Keep the full evaluations local to the operation that uses it below.
        long tabuRejections = 0; // Keep the tabu rejections local to the operation that uses it below.
        long aspirationOverrides = 0; // Keep the aspiration overrides local to the operation that uses it below.
        long selectedMoves = 0; // Keep the selected moves local to the operation that uses it below.
        long improvingMoves = 0; // Keep the improving moves local to the operation that uses it below.
        long equalMoves = 0; // Keep the equal moves local to the operation that uses it below.
        long worseningMoves = 0; // Keep the worsening moves local to the operation that uses it below.
        int lastTabuTenure = 0; // Keep the last tabu tenure local to the operation that uses it below.

        var initialState = CreateState( // Keep the initial state local to the operation that uses it below.
            double.NaN, // Read the na n value for CreateState.
            problem.Sense.WorstValue(), // Use the value computed by WorstValue as an input to CreateState.
            movesExamined, // Carry the computed moves examined into CreateState.
            applicableMoves, // Carry the computed applicable moves into CreateState.
            candidateEvaluations, // Capture the number of candidate objective calls in the state snapshot.
            deltaEvaluations, // Carry the computed delta evaluations into CreateState.
            fullEvaluations, // Carry the computed full evaluations into CreateState.
            tabuRejections, // Carry the computed tabu rejections into CreateState.
            aspirationOverrides, // Carry the computed aspiration overrides into CreateState.
            selectedMoves, // Carry the computed selected moves into CreateState.
            improvingMoves, // Carry the computed improving moves into CreateState.
            equalMoves, // Carry the computed equal moves into CreateState.
            worseningMoves, // Carry the computed worsening moves into CreateState.
            tabuMemory.Count, // Use tabuMemory's count as an input to CreateState.
            lastTabuTenure); // Carry the computed last tabu tenure into CreateState.

        context.Start(initialState); // Publish the initial algorithm state before recording search progress.

        double currentObjective = context.Evaluate(solution, initialState); // Compute the incumbent objective once for the operations that follow.

        TabuSearchState state = CreateState( // Compute the current algorithm state once for the operations that follow.
            currentObjective, // Record the current incumbent objective in the progress snapshot.
            context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
            movesExamined, // Carry the computed moves examined into CreateState.
            applicableMoves, // Carry the computed applicable moves into CreateState.
            candidateEvaluations, // Capture the number of candidate objective calls in the state snapshot.
            deltaEvaluations, // Carry the computed delta evaluations into CreateState.
            fullEvaluations, // Carry the computed full evaluations into CreateState.
            tabuRejections, // Carry the computed tabu rejections into CreateState.
            aspirationOverrides, // Carry the computed aspiration overrides into CreateState.
            selectedMoves, // Carry the computed selected moves into CreateState.
            improvingMoves, // Carry the computed improving moves into CreateState.
            equalMoves, // Carry the computed equal moves into CreateState.
            worseningMoves, // Carry the computed worsening moves into CreateState.
            tabuMemory.Count, // Use tabuMemory's count as an input to CreateState.
            lastTabuTenure); // Carry the computed last tabu tenure into CreateState.

        StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
        { // Take the requested termination path before starting another search step.
            return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
        } // Keep the early return scoped to a positive stop decision.

        while (true) // Use the exit checks inside the loop to determine when the work is finished.
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            long iteration = context.State.Iteration + 1; // Keep the iteration local to the operation that uses it below.
            tabuMemory.Advance(iteration); // Perform the advance operation before continuing with this path.

            TEnumerator enumerator = _neighborhood.GetEnumerator(in solution); // Keep the enumerator local to the operation that uses it below.

            bool selected = false; // Keep the selected local to the operation that uses it below.
            TMove selectedMove = default!; // Keep the selected move local to the operation that uses it below.
            TAttribute selectedAttributeToForbid = default!; // Keep the selected attribute to forbid local to the operation that uses it below.
            double selectedObjective = problem.Sense.WorstValue(); // Keep the selected objective local to the operation that uses it below.
            long selectedEvaluationIndex = 0; // Record the selected evaluation index for later lookup or update.
            int applicableThisIteration = 0; // Keep the applicable this iteration local to the operation that uses it below.
            int admissibleThisIteration = 0; // Keep the admissible this iteration local to the operation that uses it below.

            while (enumerator.MoveNext(out TMove move)) // Recheck the continuation condition before performing another pass.
            { // Perform one pass while the loop condition still permits progress.
                cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
                movesExamined++; // Advance the moves examined after processing the current value.

                if (_moveApplicability is not null && // Require all the stated predicates before taking this branch.
                    !_moveApplicability.IsApplicable(in solution, in move)) // Require this additional condition before taking the guarded path.
                { // Exclude the current entry from the rest of this iteration.
                    continue; // Leave this entry out of the remaining work for the current pass.
                } // Process only entries that survive this filter.

                applicableMoves++; // Advance the applicable moves after processing the current value.
                applicableThisIteration++; // Advance the applicable this iteration after processing the current value.

                TAttribute candidateAttribute = // Keep the candidate attribute local to the operation that uses it below.
                    _attributeProvider.GetCandidateAttribute(in solution, in move); // Use the result of GetCandidateAttribute as the candidate attribute for subsequent work.

                bool isTabu = tabuMemory.IsTabu(in candidateAttribute, iteration); // Keep the is tabu local to the operation that uses it below.
                bool aspirationGrantedBeforeEvaluation = false; // Keep the aspiration granted before evaluation local to the operation that uses it below.

                if (isTabu && !aspirationCriterion.RequiresCandidateObjective) // Require all the stated predicates before taking this branch.
                { // Keep the work that depends on this condition within the guarded path.
                    var preEvaluationAspirationContext = new TabuAspirationContext( // Keep the pre evaluation aspiration context local to the operation that uses it below.
                        iteration, // Pass the current iteration index to TabuAspirationContext.
                        evaluationIndex: 0, // Set the evaluation index input explicitly for TabuAspirationContext.
                        currentObjective, // Pass the incumbent objective to TabuAspirationContext.
                        context.State.BestFitness, // Pass the best recorded fitness to TabuAspirationContext.
                        candidateObjective: double.NaN); // Set the candidate objective input explicitly for TabuAspirationContext.

                    if (!aspirationCriterion.IsAspirational( // Handle the case rejected by the predicate.
                            in preEvaluationAspirationContext, // Pass preEvaluationAspirationContext by read-only reference to IsAspirational.
                            problem.Sense)) // Carry the problem's minimize or maximize direction into this operation.
                    { // Keep the work that depends on this condition within the guarded path.
                        tabuRejections++; // Advance the tabu rejections after processing the current value.
                        continue; // Leave this entry out of the remaining work for the current pass.
                    } // Rejoin the enclosing operation after handling this condition.

                    aspirationGrantedBeforeEvaluation = true; // Set the aspiration granted before evaluation for later work on this path.
                    aspirationOverrides++; // Advance the aspiration overrides after processing the current value.
                } // Rejoin the enclosing operation after handling this condition.

                double candidateObjective = EvaluateCandidateObjective( // Compute the proposed candidate objective once for the operations that follow.
                    problem, // Supply the problem definition to the evaluation operation.
                    ref solution, // Supply the solution representation to the evaluation operation.
                    currentObjective, // Supply the incumbent objective to the evaluation operation.
                    in move, // Pass the existing move by read-only reference without copying its representation.
                    out bool usedDelta); // Receive the used delta produced by EvaluateCandidateObjective in this scope.

                if (usedDelta) // Use the used delta flag to select this path.
                { // Keep the work that requires this condition separate from its alternative.
                    deltaEvaluations++; // Advance the delta evaluations after processing the current value.
                } // Finish the selected case before the common continuation.
                else // Select the alternative path when the preceding guard does not hold.
                { // Handle the complementary case after the preceding condition failed.
                    fullEvaluations++; // Advance the full evaluations after processing the current value.
                } // Finish the alternative path before continuing.

                candidateEvaluations++; // Advance the number of candidate objective calls after accounting for the current item.
                long evaluationIndex = // Record the evaluation index for later lookup or update.
                    context.RegisterExternalProbeEvaluation(candidateObjective); // Use the result of RegisterExternalProbeEvaluation as the evaluation index for subsequent work.

                state = CreateState( // Update the current algorithm state for the current search step.
                    currentObjective, // Record the current incumbent objective in the progress snapshot.
                    context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                    movesExamined, // Carry the computed moves examined into CreateState.
                    applicableMoves, // Carry the computed applicable moves into CreateState.
                    candidateEvaluations, // Capture the number of candidate objective calls in the state snapshot.
                    deltaEvaluations, // Carry the computed delta evaluations into CreateState.
                    fullEvaluations, // Carry the computed full evaluations into CreateState.
                    tabuRejections, // Carry the computed tabu rejections into CreateState.
                    aspirationOverrides, // Carry the computed aspiration overrides into CreateState.
                    selectedMoves, // Carry the computed selected moves into CreateState.
                    improvingMoves, // Carry the computed improving moves into CreateState.
                    equalMoves, // Carry the computed equal moves into CreateState.
                    worseningMoves, // Carry the computed worsening moves into CreateState.
                    tabuMemory.Count, // Use tabuMemory's count as an input to CreateState.
                    lastTabuTenure); // Carry the computed last tabu tenure into CreateState.

                stop = context.EvaluateStopping(state); // Update the checkpoint decision for the current search step.
                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                { // Take the requested termination path before starting another search step.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
                } // Keep the early return scoped to a positive stop decision.

                if (isTabu && !aspirationGrantedBeforeEvaluation) // Require all the stated predicates before taking this branch.
                { // Keep the work that depends on this condition within the guarded path.
                    var aspirationContext = new TabuAspirationContext( // Keep the aspiration context local to the operation that uses it below.
                        iteration, // Pass the current iteration index to TabuAspirationContext.
                        evaluationIndex, // Use the current evaluation index for TabuAspirationContext.
                        currentObjective, // Pass the incumbent objective to TabuAspirationContext.
                        context.State.BestFitness, // Pass the best recorded fitness to TabuAspirationContext.
                        candidateObjective); // Pass the proposed candidate objective to TabuAspirationContext.

                    if (!aspirationCriterion.IsAspirational( // Handle the case rejected by the predicate.
                            in aspirationContext, // Pass aspirationContext by read-only reference to IsAspirational.
                            problem.Sense)) // Carry the problem's minimize or maximize direction into this operation.
                    { // Keep the work that depends on this condition within the guarded path.
                        tabuRejections++; // Advance the tabu rejections after processing the current value.
                        continue; // Leave this entry out of the remaining work for the current pass.
                    } // Rejoin the enclosing operation after handling this condition.

                    aspirationOverrides++; // Advance the aspiration overrides after processing the current value.
                } // Rejoin the enclosing operation after handling this condition.

                admissibleThisIteration++; // Advance the admissible this iteration after processing the current value.

                if (!selected || // Take this branch when any of the stated alternatives holds.
                    problem.Sense.IsBetter(candidateObjective, selectedObjective)) // Allow this alternative condition to satisfy the check.
                { // Enter the replacement path only for a better objective under the configured sense.
                    selected = true; // Set the selected for later work on this path.
                    selectedMove = move; // Set the selected move for later work on this path.
                    selectedObjective = candidateObjective; // Set the selected objective for later work on this path.
                    selectedEvaluationIndex = evaluationIndex; // Set the selected evaluation index for later work on this path.
                    selectedAttributeToForbid = // Replace the selected attribute to forbid with the value returned by GetAttributeToForbid.
                        _attributeProvider.GetAttributeToForbid(in solution, in move); // Use the result of GetAttributeToForbid to refresh the selected attribute to forbid.
                } // Keep the improvement update within the successful comparison branch.
            } // Return to the condition before attempting another pass.

            if (!selected) // Handle the case rejected by the predicate.
            { // Keep the work that depends on this condition within the guarded path.
                state = CreateState( // Update the current algorithm state for the current search step.
                    currentObjective, // Record the current incumbent objective in the progress snapshot.
                    context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                    movesExamined, // Carry the computed moves examined into CreateState.
                    applicableMoves, // Carry the computed applicable moves into CreateState.
                    candidateEvaluations, // Capture the number of candidate objective calls in the state snapshot.
                    deltaEvaluations, // Carry the computed delta evaluations into CreateState.
                    fullEvaluations, // Carry the computed full evaluations into CreateState.
                    tabuRejections, // Carry the computed tabu rejections into CreateState.
                    aspirationOverrides, // Carry the computed aspiration overrides into CreateState.
                    selectedMoves, // Carry the computed selected moves into CreateState.
                    improvingMoves, // Carry the computed improving moves into CreateState.
                    equalMoves, // Carry the computed equal moves into CreateState.
                    worseningMoves, // Carry the computed worsening moves into CreateState.
                    tabuMemory.Count, // Use tabuMemory's count as an input to CreateState.
                    lastTabuTenure); // Carry the computed last tabu tenure into CreateState.

                string code = applicableThisIteration == 0 // Keep the code local to the operation that uses it below.
                    ? "NeighborhoodExhausted" // Use this value when the preceding condition holds.
                    : "NoAdmissibleMove"; // Use this alternative when the preceding condition fails.

                string message = applicableThisIteration == 0 // Keep the message local to the operation that uses it below.
                    ? "The enumerated neighborhood contained no applicable move." // Use this value when the preceding condition holds.
                    : "Every applicable move was tabu and no aspiration criterion released a candidate."; // Use this alternative when the preceding condition fails.

                return context.Complete(StoppingDecision.Stop(code, message), state); // Finalize optimization through the shared context so its accounting is retained.
            } // Rejoin the enclosing operation after handling this condition.

            if (admissibleThisIteration <= 0) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "A selected Tabu Search move requires at least one admissible candidate."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Continue into the operation only when the guard permits it.

            double previousObjective = currentObjective; // Keep the previous objective local to the operation that uses it below.

            _moveOperator.Apply(ref solution, in selectedMove); // Apply the prepared operation through Apply at this point.
            currentObjective = selectedObjective; // Update the incumbent objective for the current search step.
            selectedMoves++; // Advance the selected moves after processing the current value.

            if (problem.Sense.IsBetter(currentObjective, previousObjective)) // Use the predicate's outcome to decide whether to enter the guarded work.
            { // Enter the replacement path only for a better objective under the configured sense.
                improvingMoves++; // Advance the improving moves after processing the current value.
            } // Keep the improvement update within the successful comparison branch.
            else if (problem.Sense.IsBetter(previousObjective, currentObjective)) // Use the completed condition to select whether this branch may proceed.
            { // Enter the replacement path only for a better objective under the configured sense.
                worseningMoves++; // Advance the worsening moves after processing the current value.
            } // Keep the improvement update within the successful comparison branch.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                equalMoves++; // Advance the equal moves after processing the current value.
            } // Finish the alternative path before continuing.

            if (context.WouldImprove(currentObjective)) // Use the predicate's outcome to decide whether to enter the guarded work.
            { // Keep the work that depends on this condition within the guarded path.
                TSolution ownedSnapshot = solutionCloner.Clone(solution); // Keep the owned snapshot local to the operation that uses it below.
                context.PromoteOwnedExternalProbeSnapshot( // Perform the promote owned external probe snapshot operation before continuing with this path.
                    ownedSnapshot, // Supply ownedSnapshot as input 1 to PromoteOwnedExternalProbeSnapshot.
                    currentObjective, // Pass the incumbent objective to PromoteOwnedExternalProbeSnapshot.
                    selectedEvaluationIndex); // Use the current selected evaluation index for PromoteOwnedExternalProbeSnapshot.
            } // Rejoin the enclosing operation after handling this condition.

            var tenureContext = new TabuTenureContext( // Keep the tenure context local to the operation that uses it below.
                iteration, // Pass the current iteration index to TabuTenureContext.
                previousObjective, // Supply previousObjective as input 2 to TabuTenureContext.
                currentObjective, // Pass the incumbent objective to TabuTenureContext.
                context.State.BestFitness, // Pass the best recorded fitness to TabuTenureContext.
                movesExamined, // Supply movesExamined as input 5 to TabuTenureContext.
                tabuRejections, // Supply tabuRejections as input 6 to TabuTenureContext.
                aspirationOverrides); // Supply aspirationOverrides as input 7 to TabuTenureContext.

            int tenure = tenurePolicy.GetTenure(in tenureContext, context.Random); // Keep the tenure local to the operation that uses it below.
            if (tenure <= 0) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The Tabu Search tenure policy returned a non-positive tenure."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Continue into the operation only when the guard permits it.

            lastTabuTenure = tenure; // Set the last tabu tenure for later work on this path.
            long tabuUntilIteration = checked(iteration + tenure); // Keep the tabu until iteration local to the operation that uses it below.
            tabuMemory.Register(in selectedAttributeToForbid, tabuUntilIteration); // Perform the register operation before continuing with this path.

            state = CreateState( // Update the current algorithm state for the current search step.
                currentObjective, // Record the current incumbent objective in the progress snapshot.
                context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                movesExamined, // Carry the computed moves examined into CreateState.
                applicableMoves, // Carry the computed applicable moves into CreateState.
                candidateEvaluations, // Capture the number of candidate objective calls in the state snapshot.
                deltaEvaluations, // Carry the computed delta evaluations into CreateState.
                fullEvaluations, // Carry the computed full evaluations into CreateState.
                tabuRejections, // Carry the computed tabu rejections into CreateState.
                aspirationOverrides, // Carry the computed aspiration overrides into CreateState.
                selectedMoves, // Carry the computed selected moves into CreateState.
                improvingMoves, // Carry the computed improving moves into CreateState.
                equalMoves, // Carry the computed equal moves into CreateState.
                worseningMoves, // Carry the computed worsening moves into CreateState.
                tabuMemory.Count, // Use tabuMemory's count as an input to CreateState.
                lastTabuTenure); // Carry the computed last tabu tenure into CreateState.

            context.CompleteIteration(currentObjective, state); // Perform the complete iteration operation before continuing with this path.

            stop = context.EvaluateStopping(state); // Update the checkpoint decision for the current search step.
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            } // Keep the early return scoped to a positive stop decision.
        } // Return to the condition before attempting another pass.
    } // End the run after its result or stopping path has been resolved.

    private double EvaluateCandidateObjective( // Expose the result of evaluate candidate objective through the double contract.
        IOptimizationProblem<TSolution> problem, // Use the problem definition supplied by the caller.
        ref TSolution solution, // Allow this operation to update the caller's incumbent solution reference or value.
        double currentObjective, // Receive the objective already associated with the incumbent solution.
        in TMove move, // Receive the move through the TMove contract.
        out bool usedDelta) // Return the used delta through this output parameter.
    { // Keep the evaluation state and temporary results scoped to this call.
        if (_deltaEvaluator is not null && // Require all the stated predicates before taking this branch.
            _deltaEvaluator.TryEvaluateCandidateObjective( // Require this additional condition before taking the guarded path.
                in solution, // Pass the solution representation to TryEvaluateCandidateObjective.
                currentObjective, // Pass the incumbent objective to TryEvaluateCandidateObjective.
                in move, // Pass the existing move by read-only reference without copying its representation.
                out double candidateObjective)) // Receive the candidate objective produced by TryEvaluateCandidateObjective in this scope.
        { // Keep the work that depends on this condition within the guarded path.
            usedDelta = true; // Set the used delta for later work on this path.
            return candidateObjective; // Return the proposed candidate objective to the caller.
        } // Rejoin the enclosing operation after handling this condition.

        usedDelta = false; // Set the used delta for later work on this path.
        TUndo undo = _moveOperator.CaptureUndo(in solution, in move); // Keep the undo local to the operation that uses it below.
        _moveOperator.Apply(ref solution, in move); // Apply the prepared operation through Apply at this point.

        try // Run the operation under its associated recovery or cleanup policy.
        { // Protect this work with the cleanup that follows.
            return problem.Evaluate(solution); // Return the result produced by Evaluate directly to the caller.
        } // Leave the protected operation through its cleanup path.
        finally // Run this cleanup on both normal exit and exceptional exit.
        { // Enter the cleanup path on both normal and exceptional exit.
            _moveOperator.Undo(ref solution, in move, in undo); // Perform the undo operation before continuing with this path.
        } // Complete cleanup before control leaves the protected operation.
    } // Finish this evaluation path before returning control to the caller.

    private static TabuSearchState CreateState( // Construct the state consumed by the caller.
        double currentObjective, // Receive the objective already associated with the incumbent solution.
        double bestObjective, // Use the best objective recorded so far supplied by the caller.
        long movesExamined, // Receive the moves examined through the long contract.
        long applicableMoves, // Receive the applicable moves through the long contract.
        long candidateEvaluations, // Use the number of candidate objective calls supplied by the caller.
        long deltaEvaluations, // Receive the delta evaluations through the long contract.
        long fullEvaluations, // Receive the full evaluations through the long contract.
        long tabuRejections, // Receive the tabu rejections through the long contract.
        long aspirationOverrides, // Receive the aspiration overrides through the long contract.
        long selectedMoves, // Receive the selected moves through the long contract.
        long improvingMoves, // Receive the improving moves through the long contract.
        long equalMoves, // Receive the equal moves through the long contract.
        long worseningMoves, // Receive the worsening moves through the long contract.
        int activeTabuAttributes, // Receive the active tabu attributes through the int contract.
        int lastTabuTenure) => // Receive the last tabu tenure through the int contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            currentObjective, // Initialize the constructed value using the incumbent objective.
            bestObjective, // Initialize the constructed value using the best objective recorded so far.
            movesExamined, // Supply movesExamined as input 3 to the enclosing constructor.
            applicableMoves, // Supply applicableMoves as input 4 to the enclosing constructor.
            candidateEvaluations, // Initialize the constructed value using the number of candidate objective calls.
            deltaEvaluations, // Supply deltaEvaluations as input 6 to the enclosing constructor.
            fullEvaluations, // Supply fullEvaluations as input 7 to the enclosing constructor.
            tabuRejections, // Supply tabuRejections as input 8 to the enclosing constructor.
            aspirationOverrides, // Supply aspirationOverrides as input 9 to the enclosing constructor.
            selectedMoves, // Supply selectedMoves as input 10 to the enclosing constructor.
            improvingMoves, // Supply improvingMoves as input 11 to the enclosing constructor.
            equalMoves, // Supply equalMoves as input 12 to the enclosing constructor.
            worseningMoves, // Supply worseningMoves as input 13 to the enclosing constructor.
            activeTabuAttributes, // Supply activeTabuAttributes as input 14 to the enclosing constructor.
            lastTabuTenure); // Supply lastTabuTenure as input 15 to the enclosing constructor.
} // End the scope of the members that make up TabuSearchOptimizer.
