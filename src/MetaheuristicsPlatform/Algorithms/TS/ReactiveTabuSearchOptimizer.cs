using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods; // Use the shared neighborhood definition and candidate enumeration contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory.Moves; // Use the platform contracts for proposing, evaluating, and applying moves.

namespace MetaheuristicsPlatform.Algorithms.TS; // Keep tabu search policies and trajectory implementations in the same family.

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
public sealed class ReactiveTabuSearchOptimizer< // Keep the state and operations for ReactiveTabuSearchOptimizer together.
    TSolution, // Keep the implementation generic over TSolution.
    TMove, // Keep the implementation generic over TMove.
    TUndo, // Keep the implementation generic over TUndo.
    TAttribute, // Keep the implementation generic over TAttribute.
    TEnumerator> : // Keep the implementation generic over TEnumerator.
    IMetaheuristic<TSolution, ReactiveTabuSearchParameters> // Provide the IMetaheuristic<TSolution, ReactiveTabuSearchParameters> contract through this implementation.
    where TAttribute : notnull // Require TAttribute to satisfy the operations used by this generic implementation.
    where TEnumerator : struct, INeighborhoodEnumerator<TMove> // Require TEnumerator to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for ReactiveTabuSearchOptimizer within this type.
    private readonly ITabuSearchInitialSolutionGenerator<TSolution> // Keep the initial solution generator as state owned by this type.
        _initialSolutionGenerator; // Retain the initial solution generator within the owning type.
    private readonly IEnumeratedNeighborhood<TSolution, TMove, TEnumerator> // Keep the neighborhood as state owned by this type.
        _neighborhood; // Retain the neighborhood within the owning type.
    private readonly IReversibleMoveOperator<TSolution, TMove, TUndo> // Keep the move operator as state owned by this type.
        _moveOperator; // Retain the move operator within the owning type.
    private readonly ITabuAttributeProvider<TSolution, TMove, TAttribute> // Keep the attribute provider as state owned by this type.
        _attributeProvider; // Retain the attribute provider within the owning type.
    private readonly ITabuSearchSolutionSignatureProvider<TSolution> // Keep the signature provider as state owned by this type.
        _signatureProvider; // Retain the signature provider within the owning type.
    private readonly IMoveObjectiveDeltaEvaluator<TSolution, TMove>? // Keep the delta evaluator as state owned by this type.
        _deltaEvaluator; // Retain the delta evaluator within the owning type.
    private readonly IMoveApplicability<TSolution, TMove>? // Keep the move applicability as state owned by this type.
        _moveApplicability; // Retain the move applicability within the owning type.
    private readonly Func<int, ITabuMemory<TAttribute>> // Keep the memory factory as state owned by this type.
        _memoryFactory; // Retain the memory factory within the owning type.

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
        _initialSolutionGenerator = initialSolutionGenerator ?? // Set the initial solution generator for later work on this path.
            throw new ArgumentNullException(nameof(initialSolutionGenerator)); // Supply the fallback when the preferred value is unavailable.
        _neighborhood = neighborhood ?? // Set the neighborhood for later work on this path.
            throw new ArgumentNullException(nameof(neighborhood)); // Supply the fallback when the preferred value is unavailable.
        _moveOperator = moveOperator ?? // Set the move operator for later work on this path.
            throw new ArgumentNullException(nameof(moveOperator)); // Supply the fallback when the preferred value is unavailable.
        _attributeProvider = attributeProvider ?? // Set the attribute provider for later work on this path.
            throw new ArgumentNullException(nameof(attributeProvider)); // Supply the fallback when the preferred value is unavailable.
        _signatureProvider = signatureProvider ?? // Set the signature provider for later work on this path.
            throw new ArgumentNullException(nameof(signatureProvider)); // Supply the fallback when the preferred value is unavailable.
        _deltaEvaluator = deltaEvaluator; // Set the delta evaluator for later work on this path.
        _moveApplicability = moveApplicability; // Set the move applicability for later work on this path.
        _memoryFactory = memoryFactory ?? // Set the memory factory for later work on this path.
            (static capacity => new ExpirationTabuMemory<TAttribute>(capacity)); // Supply the fallback when the preferred value is unavailable.
    } // Complete ReactiveTabuSearchOptimizer construction after its initialization steps.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = "reactive-tabu-search-battiti-tecchiolli-1994", // Set the id for later work on this path.
            Name = "Reactive Tabu Search", // Set the constructed object's name before using it.
            Acronym = "RTS", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
            Families = // Group the implementation under the scientific families listed below.
                MetaheuristicFamily.TrajectoryBased | // Compute the next families from the following expression.
                MetaheuristicFamily.LocalSearch, // Include this flag alongside the other capabilities described by the mask.
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.Neighborhood | // Compute the next mechanisms from the following expression.
                MetaheuristicMechanism.Trajectory | // Include this flag alongside the other capabilities described by the mask.
                MetaheuristicMechanism.MemoryBased | // Advertise the algorithm's use of retained search history.
                MetaheuristicMechanism.Adaptive, // Include this flag alongside the other capabilities described by the mask.
            SearchSpaces = // Declare the search-space representations supported by this catalog descriptor.
                SearchSpaceKind.Continuous | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Binary | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Integer | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Permutation | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Combinatorial | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Mixed, // Include mixed variable representations in the supported-space mask.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    TabuSearchReferences.BattitiTecchiolli1994, // Set entry 0 in the ordered data supplied by this initializer.
                    TabuSearchReferences.Glover1989, // Set entry 1 in the ordered data supplied by this initializer.
                    TabuSearchReferences.Glover1990, // Set entry 2 in the ordered data supplied by this initializer.
                    TabuSearchReferences.GloverLaguna1997 // Set entry 3 in the ordered data supplied by this initializer.
                } // Keep the array entries together as one ordered input.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public ReactiveTabuSearchParameters CreateDefaultParameters() => // Expose the default configuration separately from the active run.
        new(); // Start with a freshly constructed value using its default configuration.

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

        var context = new OptimizationContext<TSolution>( // Keep the context local to the operation that uses it below.
            Descriptor, // Supply Descriptor as input 1 to OptimizationContext<TSolution>.
            problem, // Pass the problem definition to OptimizationContext<TSolution>.
            solutionCloner, // Pass the solution snapshot policy to OptimizationContext<TSolution>.
            stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<TSolution>.
            options, // Pass the configured execution controls to OptimizationContext<TSolution>.
            callback, // Pass the progress observer to OptimizationContext<TSolution>.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        TSolution solution = // Compute the solution representation once for the operations that follow.
            _initialSolutionGenerator.Create(problem, context.Random); // Compute the solution representation using the operation and inputs below.

        IReactiveTabuTenurePolicy reactivePolicy = // Keep the reactive policy local to the operation that uses it below.
            parameters.CreateReactiveTenurePolicy(); // Use the result of CreateReactiveTenurePolicy as the reactive policy for subsequent work.

        ITabuAspirationCriterion aspirationCriterion = // Keep the aspiration criterion local to the operation that uses it below.
            parameters.CreateAspirationCriterion(); // Use the result of CreateAspirationCriterion as the aspiration criterion for subsequent work.

        ITabuMemory<TAttribute> tabuMemory = // Keep the tabu memory local to the operation that uses it below.
            CreateMemory(parameters.MemoryInitialCapacity); // Use the result of CreateMemory as the tabu memory for subsequent work.

        var repetitionMemory = // Keep the repetition memory local to the operation that uses it below.
            new ConfigurationRepetitionMemory( // Construct the value used for repetition memory before invoking its consumers.
                parameters.MemoryInitialCapacity); // Use the configured memory initial capacity for this operation.

        AttributeFrequencyMemory<TAttribute>? frequencyMemory = // Keep the frequency memory local to the operation that uses it below.
            parameters.FrequencyPenaltyWeight > 0.0 // Resolve frequency memory using the condition that selects the appropriate value.
                ? new AttributeFrequencyMemory<TAttribute>( // Use this value when the preceding condition holds.
                    parameters.MemoryInitialCapacity) // Use the configured memory initial capacity for this operation.
                : null; // Use this alternative when the preceding condition fails.

        bool intensificationEnabled = // Keep the intensification enabled local to the operation that uses it below.
            parameters.IntensificationAfterIterationsWithoutImprovement > 0; // Provide the initial value for the intensification enabled.

        long movesExamined = 0; // Keep the moves examined local to the operation that uses it below.
        long applicableMoves = 0; // Keep the applicable moves local to the operation that uses it below.
        long candidateEvaluations = 0; // Initialize the number of candidate objective calls before accumulating contributions.
        long deltaEvaluations = 0; // Keep the delta evaluations local to the operation that uses it below.
        long fullEvaluations = 0; // Keep the full evaluations local to the operation that uses it below.
        long tabuRejections = 0; // Keep the tabu rejections local to the operation that uses it below.
        long aspirationOverrides = 0; // Keep the aspiration overrides local to the operation that uses it below.
        long selectedMoves = 0; // Keep the selected moves local to the operation that uses it below.
        long repeatedConfigurations = 0; // Keep the repeated configurations local to the operation that uses it below.
        long lastCycleLength = 0; // Keep the last cycle length local to the operation that uses it below.
        long tenureChanges = 0; // Keep the tenure changes local to the operation that uses it below.
        long intensificationRestarts = 0; // Keep the intensification restarts local to the operation that uses it below.
        long diversificationPhases = 0; // Keep the diversification phases local to the operation that uses it below.
        long diversificationMoves = 0; // Keep the diversification moves local to the operation that uses it below.
        int diversificationMovesRemaining = 0; // Keep the diversification moves remaining local to the operation that uses it below.
        long iterationsSinceBestImprovement = 0; // Keep the iterations since best improvement local to the operation that uses it below.

        var initialState = CreateState( // Keep the initial state local to the operation that uses it below.
            currentObjective: double.NaN, // Set the current objective input explicitly for CreateState.
            bestObjective: problem.Sense.WorstValue(), // Set the best objective input explicitly for CreateState.
            movesExamined, // Carry the computed moves examined into CreateState.
            applicableMoves, // Carry the computed applicable moves into CreateState.
            candidateEvaluations, // Capture the number of candidate objective calls in the state snapshot.
            deltaEvaluations, // Carry the computed delta evaluations into CreateState.
            fullEvaluations, // Carry the computed full evaluations into CreateState.
            tabuRejections, // Carry the computed tabu rejections into CreateState.
            aspirationOverrides, // Carry the computed aspiration overrides into CreateState.
            selectedMoves, // Carry the computed selected moves into CreateState.
            activeTabuAttributes: tabuMemory.Count, // Set the active tabu attributes input explicitly for CreateState.
            currentTabuTenure: reactivePolicy.CurrentTenure, // Set the current tabu tenure input explicitly for CreateState.
            trackedConfigurations: repetitionMemory.Count, // Set the tracked configurations input explicitly for CreateState.
            repeatedConfigurations, // Carry the computed repeated configurations into CreateState.
            lastCycleLength, // Carry the computed last cycle length into CreateState.
            movingAverageCycleLength: reactivePolicy.MovingAverageCycleLength, // Set the moving average cycle length input explicitly for CreateState.
            tenureChanges, // Carry the computed tenure changes into CreateState.
            frequencyTrackedAttributes: frequencyMemory?.Count ?? 0, // Set the frequency tracked attributes input explicitly for CreateState.
            intensificationRestarts, // Carry the computed intensification restarts into CreateState.
            diversificationPhases, // Carry the computed diversification phases into CreateState.
            diversificationMoves, // Carry the computed diversification moves into CreateState.
            diversificationMovesRemaining, // Carry the computed diversification moves remaining into CreateState.
            iterationsSinceBestImprovement); // Carry the computed iterations since best improvement into CreateState.

        context.Start(initialState); // Publish the initial algorithm state before recording search progress.

        double currentObjective = // Compute the incumbent objective once for the operations that follow.
            context.Evaluate(solution, initialState); // Compute the incumbent objective using the operation and inputs below.

        TSolution eliteSolution = // Keep the elite solution local to the operation that uses it below.
            intensificationEnabled // Resolve elite solution using the condition that selects the appropriate value.
                ? solutionCloner.Clone(solution) // Use this value when the preceding condition holds.
                : solution; // Use this alternative when the preceding condition fails.
        double eliteObjective = // Keep the elite objective local to the operation that uses it below.
            currentObjective; // Keep currentObjective as the initial elite objective for this operation.

        ulong initialSignature = // Keep the initial signature local to the operation that uses it below.
            _signatureProvider.GetSignature(in solution); // Use the result of GetSignature as the initial signature for subsequent work.
        repetitionMemory.Observe(initialSignature, iteration: 0); // Perform the observe operation before continuing with this path.

        ReactiveTabuSearchState state = CreateState( // Compute the current algorithm state once for the operations that follow.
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
            tabuMemory.Count, // Use tabuMemory's count as an input to CreateState.
            reactivePolicy.CurrentTenure, // Use reactivePolicy's current tenure as an input to CreateState.
            repetitionMemory.Count, // Use repetitionMemory's count as an input to CreateState.
            repeatedConfigurations, // Carry the computed repeated configurations into CreateState.
            lastCycleLength, // Carry the computed last cycle length into CreateState.
            reactivePolicy.MovingAverageCycleLength, // Use reactivePolicy's moving average cycle length as an input to CreateState.
            tenureChanges, // Carry the computed tenure changes into CreateState.
            frequencyMemory?.Count ?? 0, // Supply the final input to CreateState before using its outcome.
            intensificationRestarts, // Carry the computed intensification restarts into CreateState.
            diversificationPhases, // Carry the computed diversification phases into CreateState.
            diversificationMoves, // Carry the computed diversification moves into CreateState.
            diversificationMovesRemaining, // Carry the computed diversification moves remaining into CreateState.
            iterationsSinceBestImprovement); // Carry the computed iterations since best improvement into CreateState.

        StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
            context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
        { // Take the requested termination path before starting another search step.
            return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
        } // Keep the early return scoped to a positive stop decision.

        while (true) // Use the exit checks inside the loop to determine when the work is finished.
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            long iteration = // Keep the iteration local to the operation that uses it below.
                context.State.Iteration + 1; // Provide the initial value for the iteration.

            tabuMemory.Advance(iteration); // Perform the advance operation before continuing with this path.

            if (diversificationMovesRemaining > 0) // Enter this case when the value reaches the upper side of the comparison boundary.
            { // Keep the work that depends on this condition within the guarded path.
                bool moved = TryExecuteDiversificationMove( // Keep the moved local to the operation that uses it below.
                    problem, // Pass the problem definition to TryExecuteDiversificationMove.
                    ref solution, // Pass the solution representation to TryExecuteDiversificationMove.
                    currentObjective, // Pass the incumbent objective to TryExecuteDiversificationMove.
                    iteration, // Pass the current iteration index to TryExecuteDiversificationMove.
                    context, // Pass the context carrying run state and services to TryExecuteDiversificationMove.
                    solutionCloner, // Pass the solution snapshot policy to TryExecuteDiversificationMove.
                    ref eliteSolution, // Allow TryExecuteDiversificationMove to update eliteSolution in the caller's storage.
                    ref eliteObjective, // Allow TryExecuteDiversificationMove to update eliteObjective in the caller's storage.
                    reactivePolicy, // Supply reactivePolicy as input 9 to TryExecuteDiversificationMove.
                    repetitionMemory, // Supply repetitionMemory as input 10 to TryExecuteDiversificationMove.
                    frequencyMemory, // Supply frequencyMemory as input 11 to TryExecuteDiversificationMove.
                    intensificationEnabled, // Supply intensificationEnabled as input 12 to TryExecuteDiversificationMove.
                    ref tabuMemory, // Allow TryExecuteDiversificationMove to update tabuMemory in the caller's storage.
                    ref movesExamined, // Allow TryExecuteDiversificationMove to update movesExamined in the caller's storage.
                    ref applicableMoves, // Allow TryExecuteDiversificationMove to update applicableMoves in the caller's storage.
                    ref candidateEvaluations, // Pass the number of candidate objective calls to TryExecuteDiversificationMove.
                    ref deltaEvaluations, // Allow TryExecuteDiversificationMove to update deltaEvaluations in the caller's storage.
                    ref fullEvaluations, // Allow TryExecuteDiversificationMove to update fullEvaluations in the caller's storage.
                    ref selectedMoves, // Allow TryExecuteDiversificationMove to update selectedMoves in the caller's storage.
                    ref repeatedConfigurations, // Allow TryExecuteDiversificationMove to update repeatedConfigurations in the caller's storage.
                    ref lastCycleLength, // Allow TryExecuteDiversificationMove to update lastCycleLength in the caller's storage.
                    ref tenureChanges, // Allow TryExecuteDiversificationMove to update tenureChanges in the caller's storage.
                    ref diversificationMoves, // Allow TryExecuteDiversificationMove to update diversificationMoves in the caller's storage.
                    ref diversificationMovesRemaining, // Allow TryExecuteDiversificationMove to update diversificationMovesRemaining in the caller's storage.
                    ref iterationsSinceBestImprovement, // Allow TryExecuteDiversificationMove to update iterationsSinceBestImprovement in the caller's storage.
                    cancellationToken, // Pass the caller's cancellation signal to TryExecuteDiversificationMove.
                    out currentObjective); // Pass the incumbent objective to TryExecuteDiversificationMove.

                if (!moved) // Handle the case rejected by the predicate.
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
                        tabuMemory.Count, // Use tabuMemory's count as an input to CreateState.
                        reactivePolicy.CurrentTenure, // Use reactivePolicy's current tenure as an input to CreateState.
                        repetitionMemory.Count, // Use repetitionMemory's count as an input to CreateState.
                        repeatedConfigurations, // Carry the computed repeated configurations into CreateState.
                        lastCycleLength, // Carry the computed last cycle length into CreateState.
                        reactivePolicy.MovingAverageCycleLength, // Use reactivePolicy's moving average cycle length as an input to CreateState.
                        tenureChanges, // Carry the computed tenure changes into CreateState.
                        frequencyMemory?.Count ?? 0, // Supply the final input to CreateState before using its outcome.
                        intensificationRestarts, // Carry the computed intensification restarts into CreateState.
                        diversificationPhases, // Carry the computed diversification phases into CreateState.
                        diversificationMoves, // Carry the computed diversification moves into CreateState.
                        diversificationMovesRemaining, // Carry the computed diversification moves remaining into CreateState.
                        iterationsSinceBestImprovement); // Carry the computed iterations since best improvement into CreateState.

                    return context.Complete( // Finalize the run using the stop decision and state supplied below.
                        StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                            "NeighborhoodExhausted", // Supply the literal text used by Stop on this path.
                            "The diversification neighborhood contained no applicable move."), // Supply the literal text used by Stop on this path.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.
                } // Rejoin the enclosing operation after handling this condition.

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
                    tabuMemory.Count, // Use tabuMemory's count as an input to CreateState.
                    reactivePolicy.CurrentTenure, // Use reactivePolicy's current tenure as an input to CreateState.
                    repetitionMemory.Count, // Use repetitionMemory's count as an input to CreateState.
                    repeatedConfigurations, // Carry the computed repeated configurations into CreateState.
                    lastCycleLength, // Carry the computed last cycle length into CreateState.
                    reactivePolicy.MovingAverageCycleLength, // Use reactivePolicy's moving average cycle length as an input to CreateState.
                    tenureChanges, // Carry the computed tenure changes into CreateState.
                    frequencyMemory?.Count ?? 0, // Supply the final input to CreateState before using its outcome.
                    intensificationRestarts, // Carry the computed intensification restarts into CreateState.
                    diversificationPhases, // Carry the computed diversification phases into CreateState.
                    diversificationMoves, // Carry the computed diversification moves into CreateState.
                    diversificationMovesRemaining, // Carry the computed diversification moves remaining into CreateState.
                    iterationsSinceBestImprovement); // Carry the computed iterations since best improvement into CreateState.

                context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                    currentObjective, // Record the current incumbent objective in the progress snapshot.
                    state); // Publish the algorithm-specific state after completing this iteration.

                stop = // Update the checkpoint decision for the current search step.
                    context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                { // Take the requested termination path before starting another search step.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
                } // Keep the early return scoped to a positive stop decision.

                continue; // Leave this entry out of the remaining work for the current pass.
            } // Rejoin the enclosing operation after handling this condition.

            TEnumerator enumerator = // Keep the enumerator local to the operation that uses it below.
                _neighborhood.GetEnumerator(in solution); // Use the result of GetEnumerator as the enumerator for subsequent work.

            bool selected = false; // Keep the selected local to the operation that uses it below.
            TMove selectedMove = default!; // Keep the selected move local to the operation that uses it below.
            TAttribute selectedCandidateAttribute = default!; // Keep the selected candidate attribute local to the operation that uses it below.
            TAttribute selectedAttributeToForbid = default!; // Keep the selected attribute to forbid local to the operation that uses it below.
            double selectedObjective = // Keep the selected objective local to the operation that uses it below.
                problem.Sense.WorstValue(); // Use the result of WorstValue as the selected objective for subsequent work.
            double selectedScore = // Keep the selected score local to the operation that uses it below.
                problem.Sense.WorstValue(); // Use the result of WorstValue as the selected score for subsequent work.
            long selectedEvaluationIndex = 0; // Record the selected evaluation index for later lookup or update.
            int applicableThisIteration = 0; // Keep the applicable this iteration local to the operation that uses it below.
            int admissibleThisIteration = 0; // Keep the admissible this iteration local to the operation that uses it below.

            while (enumerator.MoveNext(out TMove move)) // Recheck the continuation condition before performing another pass.
            { // Perform one pass while the loop condition still permits progress.
                cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
                movesExamined++; // Advance the moves examined after processing the current value.

                if (_moveApplicability is not null && // Require all the stated predicates before taking this branch.
                    !_moveApplicability.IsApplicable( // Require this additional condition before taking the guarded path.
                        in solution, // Pass the solution representation to IsApplicable.
                        in move)) // Pass move by read-only reference to IsApplicable.
                { // Exclude the current entry from the rest of this iteration.
                    continue; // Leave this entry out of the remaining work for the current pass.
                } // Process only entries that survive this filter.

                applicableMoves++; // Advance the applicable moves after processing the current value.
                applicableThisIteration++; // Advance the applicable this iteration after processing the current value.

                TAttribute candidateAttribute = // Keep the candidate attribute local to the operation that uses it below.
                    _attributeProvider.GetCandidateAttribute( // Compute candidate attribute from the inputs supplied in the following call.
                        in solution, // Pass the solution representation to GetCandidateAttribute.
                        in move); // Pass move by read-only reference to GetCandidateAttribute.

                bool isTabu = // Keep the is tabu local to the operation that uses it below.
                    tabuMemory.IsTabu( // Compute is tabu from the inputs supplied in the following call.
                        in candidateAttribute, // Pass candidateAttribute by read-only reference to IsTabu.
                        iteration); // Pass the current iteration index to IsTabu.

                bool aspirationGrantedBeforeEvaluation = false; // Keep the aspiration granted before evaluation local to the operation that uses it below.

                if (isTabu && // Require all the stated predicates before taking this branch.
                    !aspirationCriterion.RequiresCandidateObjective) // Require this additional condition before taking the guarded path.
                { // Keep the work that depends on this condition within the guarded path.
                    var preEvaluationAspirationContext = // Keep the pre evaluation aspiration context local to the operation that uses it below.
                        new TabuAspirationContext( // Construct the value used for pre evaluation aspiration context before invoking its consumers.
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

                double candidateObjective = // Compute the proposed candidate objective once for the operations that follow.
                    EvaluateCandidateObjective( // Compute the proposed candidate objective using the operation and inputs below.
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
                    context.RegisterExternalProbeEvaluation( // Compute evaluation index from the inputs supplied in the following call.
                        candidateObjective); // Pass the proposed candidate objective to RegisterExternalProbeEvaluation.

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
                    tabuMemory.Count, // Use tabuMemory's count as an input to CreateState.
                    reactivePolicy.CurrentTenure, // Use reactivePolicy's current tenure as an input to CreateState.
                    repetitionMemory.Count, // Use repetitionMemory's count as an input to CreateState.
                    repeatedConfigurations, // Carry the computed repeated configurations into CreateState.
                    lastCycleLength, // Carry the computed last cycle length into CreateState.
                    reactivePolicy.MovingAverageCycleLength, // Use reactivePolicy's moving average cycle length as an input to CreateState.
                    tenureChanges, // Carry the computed tenure changes into CreateState.
                    frequencyMemory?.Count ?? 0, // Supply the final input to CreateState before using its outcome.
                    intensificationRestarts, // Carry the computed intensification restarts into CreateState.
                    diversificationPhases, // Carry the computed diversification phases into CreateState.
                    diversificationMoves, // Carry the computed diversification moves into CreateState.
                    diversificationMovesRemaining, // Carry the computed diversification moves remaining into CreateState.
                    iterationsSinceBestImprovement); // Carry the computed iterations since best improvement into CreateState.

                stop = // Update the checkpoint decision for the current search step.
                    context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                { // Take the requested termination path before starting another search step.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
                } // Keep the early return scoped to a positive stop decision.

                if (isTabu && // Require all the stated predicates before taking this branch.
                    !aspirationGrantedBeforeEvaluation) // Require this additional condition before taking the guarded path.
                { // Keep the work that depends on this condition within the guarded path.
                    var aspirationContext = // Keep the aspiration context local to the operation that uses it below.
                        new TabuAspirationContext( // Construct the value used for aspiration context before invoking its consumers.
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

                long candidateFrequency = // Keep the candidate frequency local to the operation that uses it below.
                    frequencyMemory is null // Resolve candidate frequency using the condition that selects the appropriate value.
                        ? 0L // Use this value when the preceding condition holds.
                        : frequencyMemory.GetFrequency( // Use this alternative when the preceding condition fails.
                            in candidateAttribute); // Pass candidateAttribute by read-only reference to GetFrequency.

                double candidateScore = // Keep the candidate score local to the operation that uses it below.
                    ApplyFrequencyPenalty( // Compute candidate score from the inputs supplied in the following call.
                        candidateObjective, // Pass the proposed candidate objective to the update or repair operation.
                        candidateFrequency, // Supply candidateFrequency as input 2 to ApplyFrequencyPenalty.
                        parameters.FrequencyPenaltyWeight, // Use the configured frequency penalty weight for this operation.
                        problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

                if (!selected || // Take this branch when any of the stated alternatives holds.
                    problem.Sense.IsBetter( // Allow this alternative condition to satisfy the check.
                        candidateScore, // Supply candidateScore as input 1 to IsBetter.
                        selectedScore) || // Supply selectedScore as input 2 to IsBetter.
                    (candidateScore == selectedScore && // Allow this alternative condition to satisfy the check.
                     problem.Sense.IsBetter( // Require this additional condition before taking the guarded path.
                         candidateObjective, // Pass the proposed candidate objective to IsBetter.
                         selectedObjective))) // Supply selectedObjective as input 2 to IsBetter.
                { // Enter the replacement path only for a better objective under the configured sense.
                    selected = true; // Set the selected for later work on this path.
                    selectedMove = move; // Set the selected move for later work on this path.
                    selectedCandidateAttribute = // Set the selected candidate attribute for later work on this path.
                        candidateAttribute; // Use this value for the selected candidate attribute update.
                    selectedObjective = // Set the selected objective for later work on this path.
                        candidateObjective; // Use this value for the selected objective update.
                    selectedScore = // Set the selected score for later work on this path.
                        candidateScore; // Use this value for the selected score update.
                    selectedEvaluationIndex = // Set the selected evaluation index for later work on this path.
                        evaluationIndex; // Use this value for the selected evaluation index update.
                    selectedAttributeToForbid = // Replace the selected attribute to forbid with the value returned by GetAttributeToForbid.
                        _attributeProvider.GetAttributeToForbid( // Use the result of GetAttributeToForbid to refresh the selected attribute to forbid.
                            in solution, // Pass the solution representation to GetAttributeToForbid.
                            in move); // Pass move by read-only reference to GetAttributeToForbid.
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
                    tabuMemory.Count, // Use tabuMemory's count as an input to CreateState.
                    reactivePolicy.CurrentTenure, // Use reactivePolicy's current tenure as an input to CreateState.
                    repetitionMemory.Count, // Use repetitionMemory's count as an input to CreateState.
                    repeatedConfigurations, // Carry the computed repeated configurations into CreateState.
                    lastCycleLength, // Carry the computed last cycle length into CreateState.
                    reactivePolicy.MovingAverageCycleLength, // Use reactivePolicy's moving average cycle length as an input to CreateState.
                    tenureChanges, // Carry the computed tenure changes into CreateState.
                    frequencyMemory?.Count ?? 0, // Supply the final input to CreateState before using its outcome.
                    intensificationRestarts, // Carry the computed intensification restarts into CreateState.
                    diversificationPhases, // Carry the computed diversification phases into CreateState.
                    diversificationMoves, // Carry the computed diversification moves into CreateState.
                    diversificationMovesRemaining, // Carry the computed diversification moves remaining into CreateState.
                    iterationsSinceBestImprovement); // Carry the computed iterations since best improvement into CreateState.

                string code = // Keep the code local to the operation that uses it below.
                    applicableThisIteration == 0 // Resolve code using the condition that selects the appropriate value.
                        ? "NeighborhoodExhausted" // Use this value when the preceding condition holds.
                        : "NoAdmissibleMove"; // Use this alternative when the preceding condition fails.

                string message = // Keep the message local to the operation that uses it below.
                    applicableThisIteration == 0 // Resolve message using the condition that selects the appropriate value.
                        ? "The enumerated neighborhood contained no applicable move." // Use this value when the preceding condition holds.
                        : "Every applicable move was tabu and no aspiration criterion released a candidate."; // Use this alternative when the preceding condition fails.

                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                        code, // Supply code as input 1 to Stop.
                        message), // Supply message as input 2 to Stop.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Rejoin the enclosing operation after handling this condition.

            if (admissibleThisIteration <= 0) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "A selected Reactive Tabu Search move requires at least one admissible candidate."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Continue into the operation only when the guard permits it.

            _moveOperator.Apply( // Apply the prepared operation through Apply at this point.
                ref solution, // Pass the solution representation to the update or repair operation.
                in selectedMove); // Pass selectedMove by read-only reference to Apply.

            currentObjective = // Update the incumbent objective for the current search step.
                selectedObjective; // Use this value for the current objective update.
            selectedMoves++; // Advance the selected moves after processing the current value.

            bool improvedGlobalBest = // Keep the improved global best local to the operation that uses it below.
                context.WouldImprove(currentObjective); // Use the result of WouldImprove as the improved global best for subsequent work.

            if (improvedGlobalBest) // Use the improved global best flag to select this path.
            { // Keep the work that requires this condition separate from its alternative.
                TSolution ownedSnapshot = // Keep the owned snapshot local to the operation that uses it below.
                    solutionCloner.Clone(solution); // Capture a copy for use independently of subsequent updates.

                context.PromoteOwnedExternalProbeSnapshot( // Perform the promote owned external probe snapshot operation before continuing with this path.
                    ownedSnapshot, // Supply ownedSnapshot as input 1 to PromoteOwnedExternalProbeSnapshot.
                    currentObjective, // Pass the incumbent objective to PromoteOwnedExternalProbeSnapshot.
                    selectedEvaluationIndex); // Use the current selected evaluation index for PromoteOwnedExternalProbeSnapshot.

                if (intensificationEnabled) // Use the intensification enabled flag to select this path.
                { // Keep the work that depends on this condition within the guarded path.
                    eliteSolution = // Replace the elite solution with the value returned by Clone.
                        solutionCloner.Clone(solution); // Capture a copy for use independently of subsequent updates.
                    eliteObjective = // Set the elite objective for later work on this path.
                        currentObjective; // Use this value for the elite objective update.
                } // Rejoin the enclosing operation after handling this condition.
                iterationsSinceBestImprovement = 0; // Set the iterations since best improvement for later work on this path.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                iterationsSinceBestImprovement++; // Advance the iterations since best improvement after processing the current value.
            } // Finish the alternative path before continuing.

            if (frequencyMemory is not null) // Use the completed condition to select whether this branch may proceed.
            { // Use the optional input only after verifying that it was supplied.
                frequencyMemory.Record( // Run Record at this point so subsequent work observes the recorded state.
                    in selectedCandidateAttribute); // Pass selectedCandidateAttribute by read-only reference to Record.
            } // Rejoin the common path after processing the available optional input.

            TabuSearchRepetitionObservation repetition = // Keep the repetition local to the operation that uses it below.
                ObserveConfiguration( // Compute repetition from the inputs supplied in the following call.
                    solution, // Pass the solution representation to ObserveConfiguration.
                    iteration, // Pass the current iteration index to ObserveConfiguration.
                    repetitionMemory, // Supply repetitionMemory as input 3 to ObserveConfiguration.
                    ref repeatedConfigurations, // Allow ObserveConfiguration to update repeatedConfigurations in the caller's storage.
                    ref lastCycleLength); // Allow ObserveConfiguration to update lastCycleLength in the caller's storage.

            ReactiveTabuReaction reaction = // Keep the reaction local to the operation that uses it below.
                ObserveReactivePolicy( // Compute reaction from the inputs supplied in the following call.
                    reactivePolicy, // Supply reactivePolicy as input 1 to ObserveReactivePolicy.
                    iteration, // Pass the current iteration index to ObserveReactivePolicy.
                    in repetition, // Pass repetition by read-only reference to ObserveReactivePolicy.
                    currentObjective, // Pass the incumbent objective to ObserveReactivePolicy.
                    context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                    ref tenureChanges); // Allow ObserveReactivePolicy to update tenureChanges in the caller's storage.

            RegisterTabuAttribute( // Perform the register tabu attribute operation before continuing with this path.
                tabuMemory, // Supply tabuMemory as input 1 to RegisterTabuAttribute.
                in selectedAttributeToForbid, // Pass selectedAttributeToForbid by read-only reference to RegisterTabuAttribute.
                iteration, // Pass the current iteration index to RegisterTabuAttribute.
                reaction.TabuTenure); // Use reaction's tabu tenure as an input to RegisterTabuAttribute.

            if (reaction.DiversificationRequested) // Use the completed condition to select whether this branch may proceed.
            { // Keep the work that depends on this condition within the guarded path.
                diversificationMovesRemaining = // Replace the diversification moves remaining with the value returned by Max.
                    Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                        diversificationMovesRemaining, // Use this as the first value in the max comparison.
                        reaction.DiversificationMoves); // Compare against this second value before choosing the max.

                diversificationPhases++; // Advance the diversification phases after processing the current value.
                reactivePolicy.AcknowledgeDiversification(); // Perform the acknowledge diversification operation before continuing with this path.
            } // Rejoin the enclosing operation after handling this condition.

            if (intensificationEnabled && // Require all the stated predicates before taking this branch.
                diversificationMovesRemaining == 0 && // Require this check together with the preceding predicate.
                iterationsSinceBestImprovement >= // Use the iterations since best improvement on the left side of the range comparison.
                    parameters.IntensificationAfterIterationsWithoutImprovement) // Use this value on the right side of the range comparison.
            { // Keep the work that depends on this condition within the guarded path.
                solution = // Update the solution representation for the current search step.
                    solutionCloner.Clone(eliteSolution); // Capture a copy for use independently of subsequent updates.
                currentObjective = // Update the incumbent objective for the current search step.
                    eliteObjective; // Use this value for the current objective update.
                tabuMemory = // Replace the tabu memory with the value returned by CreateMemory.
                    CreateMemory(parameters.MemoryInitialCapacity); // Use the result of CreateMemory to refresh the tabu memory.
                intensificationRestarts++; // Advance the intensification restarts after processing the current value.
                iterationsSinceBestImprovement = 0; // Set the iterations since best improvement for later work on this path.
            } // Rejoin the enclosing operation after handling this condition.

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
                tabuMemory.Count, // Use tabuMemory's count as an input to CreateState.
                reactivePolicy.CurrentTenure, // Use reactivePolicy's current tenure as an input to CreateState.
                repetitionMemory.Count, // Use repetitionMemory's count as an input to CreateState.
                repeatedConfigurations, // Carry the computed repeated configurations into CreateState.
                lastCycleLength, // Carry the computed last cycle length into CreateState.
                reactivePolicy.MovingAverageCycleLength, // Use reactivePolicy's moving average cycle length as an input to CreateState.
                tenureChanges, // Carry the computed tenure changes into CreateState.
                frequencyMemory?.Count ?? 0, // Supply the final input to CreateState before using its outcome.
                intensificationRestarts, // Carry the computed intensification restarts into CreateState.
                diversificationPhases, // Carry the computed diversification phases into CreateState.
                diversificationMoves, // Carry the computed diversification moves into CreateState.
                diversificationMovesRemaining, // Carry the computed diversification moves remaining into CreateState.
                iterationsSinceBestImprovement); // Carry the computed iterations since best improvement into CreateState.

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                currentObjective, // Record the current incumbent objective in the progress snapshot.
                state); // Publish the algorithm-specific state after completing this iteration.

            stop = // Update the checkpoint decision for the current search step.
                context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    stop, // Attach the current termination decision when finalizing the run.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Keep the early return scoped to a positive stop decision.
        } // Return to the condition before attempting another pass.
    } // End the run after its result or stopping path has been resolved.

    private bool TryExecuteDiversificationMove( // Attempt execute diversification move and expose the outcome to the caller.
        IOptimizationProblem<TSolution> problem, // Use the problem definition supplied by the caller.
        ref TSolution solution, // Allow this operation to update the caller's incumbent solution reference or value.
        double currentObjective, // Receive the objective already associated with the incumbent solution.
        long iteration, // Use the current iteration index supplied by the caller.
        OptimizationContext<TSolution> context, // Use the context carrying run state and services supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        ref TSolution eliteSolution, // Receive the elite solution through the TSolution contract.
        ref double eliteObjective, // Receive the elite objective through the double contract.
        IReactiveTabuTenurePolicy reactivePolicy, // Receive the reactive policy through the IReactiveTabuTenurePolicy contract.
        ConfigurationRepetitionMemory repetitionMemory, // Receive the repetition memory through the ConfigurationRepetitionMemory contract.
        AttributeFrequencyMemory<TAttribute>? frequencyMemory, // Receive the frequency memory through the AttributeFrequencyMemory<TAttribute>? contract.
        bool intensificationEnabled, // Receive the intensification enabled through the bool contract.
        ref ITabuMemory<TAttribute> tabuMemory, // Receive the tabu memory through the ITabuMemory<TAttribute> contract.
        ref long movesExamined, // Receive the moves examined through the long contract.
        ref long applicableMoves, // Receive the applicable moves through the long contract.
        ref long candidateEvaluations, // Allow this operation to update the number of candidate objective calls in the caller.
        ref long deltaEvaluations, // Receive the delta evaluations through the long contract.
        ref long fullEvaluations, // Receive the full evaluations through the long contract.
        ref long selectedMoves, // Receive the selected moves through the long contract.
        ref long repeatedConfigurations, // Receive the repeated configurations through the long contract.
        ref long lastCycleLength, // Receive the last cycle length through the long contract.
        ref long tenureChanges, // Receive the tenure changes through the long contract.
        ref long diversificationMoves, // Receive the diversification moves through the long contract.
        ref int diversificationMovesRemaining, // Receive the diversification moves remaining through the int contract.
        ref long iterationsSinceBestImprovement, // Receive the iterations since best improvement through the long contract.
        CancellationToken cancellationToken, // Receive the cancellation signal owned by the caller.
        out double resultingObjective) // Return the resulting objective through this output parameter.
    { // Attempt the operation while keeping an explicit outcome for the caller.
        TEnumerator enumerator = // Keep the enumerator local to the operation that uses it below.
            _neighborhood.GetEnumerator(in solution); // Use the result of GetEnumerator as the enumerator for subsequent work.

        bool selected = false; // Keep the selected local to the operation that uses it below.
        int applicableCount = 0; // Track the applicable count separately from the candidate data.
        TMove selectedMove = default!; // Keep the selected move local to the operation that uses it below.
        TAttribute selectedCandidateAttribute = default!; // Keep the selected candidate attribute local to the operation that uses it below.
        TAttribute selectedAttributeToForbid = default!; // Keep the selected attribute to forbid local to the operation that uses it below.

        while (enumerator.MoveNext(out TMove move)) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
            movesExamined++; // Advance the moves examined after processing the current value.

            if (_moveApplicability is not null && // Require all the stated predicates before taking this branch.
                !_moveApplicability.IsApplicable( // Require this additional condition before taking the guarded path.
                    in solution, // Pass the solution representation to IsApplicable.
                    in move)) // Pass move by read-only reference to IsApplicable.
            { // Exclude the current entry from the rest of this iteration.
                continue; // Leave this entry out of the remaining work for the current pass.
            } // Process only entries that survive this filter.

            applicableMoves++; // Advance the applicable moves after processing the current value.
            applicableCount++; // Advance the applicable count before processing the next candidate.

            if (context.Random.NextInt32( // Handle the case where the compared values differ.
                    applicableCount) != 0) // Set the exclusive upper endpoint of the integer draw.
            { // Apply the case selected by the size of the inputs or current state.
                continue; // Leave this entry out of the remaining work for the current pass.
            } // Finish processing the size-dependent case.

            selected = true; // Set the selected for later work on this path.
            selectedMove = move; // Set the selected move for later work on this path.
            selectedCandidateAttribute = // Replace the selected candidate attribute with the value returned by GetCandidateAttribute.
                _attributeProvider.GetCandidateAttribute( // Use the result of GetCandidateAttribute to refresh the selected candidate attribute.
                    in solution, // Pass the solution representation to GetCandidateAttribute.
                    in move); // Pass move by read-only reference to GetCandidateAttribute.
            selectedAttributeToForbid = // Replace the selected attribute to forbid with the value returned by GetAttributeToForbid.
                _attributeProvider.GetAttributeToForbid( // Use the result of GetAttributeToForbid to refresh the selected attribute to forbid.
                    in solution, // Pass the solution representation to GetAttributeToForbid.
                    in move); // Pass move by read-only reference to GetAttributeToForbid.
        } // Return to the condition before attempting another pass.

        if (!selected) // Handle the case rejected by the predicate.
        { // Keep the work that depends on this condition within the guarded path.
            resultingObjective = currentObjective; // Set the resulting objective for later work on this path.
            return false; // Report that this attempt could not produce a usable result.
        } // Rejoin the enclosing operation after handling this condition.

        double candidateObjective; // Reserve the local candidate objective for the value established below.

        if (_deltaEvaluator is not null && // Require all the stated predicates before taking this branch.
            _deltaEvaluator.TryEvaluateCandidateObjective( // Require this additional condition before taking the guarded path.
                in solution, // Pass the solution representation to TryEvaluateCandidateObjective.
                currentObjective, // Pass the incumbent objective to TryEvaluateCandidateObjective.
                in selectedMove, // Pass selectedMove by read-only reference to TryEvaluateCandidateObjective.
                out candidateObjective)) // Pass the proposed candidate objective to TryEvaluateCandidateObjective.
        { // Keep the work that requires this condition separate from its alternative.
            deltaEvaluations++; // Advance the delta evaluations after processing the current value.
            _moveOperator.Apply( // Apply the prepared operation through Apply at this point.
                ref solution, // Pass the solution representation to the update or repair operation.
                in selectedMove); // Pass selectedMove by read-only reference to Apply.
        } // Finish the selected case before the common continuation.
        else // Select the alternative path when the preceding guard does not hold.
        { // Handle the complementary case after the preceding condition failed.
            _moveOperator.Apply( // Apply the prepared operation through Apply at this point.
                ref solution, // Pass the solution representation to the update or repair operation.
                in selectedMove); // Pass selectedMove by read-only reference to Apply.
            candidateObjective = // Update the proposed candidate objective for the current search step.
                problem.Evaluate(solution); // Use the result of Evaluate to refresh the candidate objective.
            fullEvaluations++; // Advance the full evaluations after processing the current value.
        } // Finish the alternative path before continuing.

        candidateEvaluations++; // Advance the number of candidate objective calls after accounting for the current item.
        selectedMoves++; // Advance the selected moves after processing the current value.
        diversificationMoves++; // Advance the diversification moves after processing the current value.
        diversificationMovesRemaining--; // Reduce the diversification moves remaining after the current step.

        bool improvedGlobalBest = // Keep the improved global best local to the operation that uses it below.
            context.WouldImprove(candidateObjective); // Use the result of WouldImprove as the improved global best for subsequent work.

        context.RegisterExternalEvaluation( // Update run accounting for an objective that was evaluated outside the context's own evaluator.
            solution, // Pass the solution representation to RegisterExternalEvaluation.
            candidateObjective); // Pass the proposed candidate objective to RegisterExternalEvaluation.

        if (improvedGlobalBest) // Use the improved global best flag to select this path.
        { // Keep the work that requires this condition separate from its alternative.
            if (intensificationEnabled) // Use the intensification enabled flag to select this path.
            { // Keep the work that depends on this condition within the guarded path.
                eliteSolution = // Replace the elite solution with the value returned by Clone.
                    solutionCloner.Clone(solution); // Capture a copy for use independently of subsequent updates.
                eliteObjective = // Set the elite objective for later work on this path.
                    candidateObjective; // Use this value for the elite objective update.
            } // Rejoin the enclosing operation after handling this condition.
            iterationsSinceBestImprovement = 0; // Set the iterations since best improvement for later work on this path.
        } // Finish the selected case before the common continuation.
        else // Select the alternative path when the preceding guard does not hold.
        { // Handle the complementary case after the preceding condition failed.
            iterationsSinceBestImprovement++; // Advance the iterations since best improvement after processing the current value.
        } // Finish the alternative path before continuing.

        if (frequencyMemory is not null) // Use the completed condition to select whether this branch may proceed.
        { // Use the optional input only after verifying that it was supplied.
            frequencyMemory.Record( // Run Record at this point so subsequent work observes the recorded state.
                in selectedCandidateAttribute); // Pass selectedCandidateAttribute by read-only reference to Record.
        } // Rejoin the common path after processing the available optional input.

        TabuSearchRepetitionObservation repetition = // Keep the repetition local to the operation that uses it below.
            ObserveConfiguration( // Compute repetition from the inputs supplied in the following call.
                solution, // Pass the solution representation to ObserveConfiguration.
                iteration, // Pass the current iteration index to ObserveConfiguration.
                repetitionMemory, // Supply repetitionMemory as input 3 to ObserveConfiguration.
                ref repeatedConfigurations, // Allow ObserveConfiguration to update repeatedConfigurations in the caller's storage.
                ref lastCycleLength); // Allow ObserveConfiguration to update lastCycleLength in the caller's storage.

        ReactiveTabuReaction reaction = // Keep the reaction local to the operation that uses it below.
            ObserveReactivePolicy( // Compute reaction from the inputs supplied in the following call.
                reactivePolicy, // Supply reactivePolicy as input 1 to ObserveReactivePolicy.
                iteration, // Pass the current iteration index to ObserveReactivePolicy.
                in repetition, // Pass repetition by read-only reference to ObserveReactivePolicy.
                candidateObjective, // Pass the proposed candidate objective to ObserveReactivePolicy.
                context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                ref tenureChanges); // Allow ObserveReactivePolicy to update tenureChanges in the caller's storage.

        RegisterTabuAttribute( // Perform the register tabu attribute operation before continuing with this path.
            tabuMemory, // Supply tabuMemory as input 1 to RegisterTabuAttribute.
            in selectedAttributeToForbid, // Pass selectedAttributeToForbid by read-only reference to RegisterTabuAttribute.
            iteration, // Pass the current iteration index to RegisterTabuAttribute.
            reaction.TabuTenure); // Use reaction's tabu tenure as an input to RegisterTabuAttribute.

        if (reaction.DiversificationRequested) // Use the completed condition to select whether this branch may proceed.
        { // Keep the work that depends on this condition within the guarded path.
            diversificationMovesRemaining = // Replace the diversification moves remaining with the value returned by Max.
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    diversificationMovesRemaining, // Use this as the first value in the max comparison.
                    reaction.DiversificationMoves); // Compare against this second value before choosing the max.
            reactivePolicy.AcknowledgeDiversification(); // Perform the acknowledge diversification operation before continuing with this path.
        } // Rejoin the enclosing operation after handling this condition.

        resultingObjective = // Set the resulting objective for later work on this path.
            candidateObjective; // Use this value for the resulting objective update.

        return true; // Report that the attempted operation succeeded.
    } // Return the outcome after resolving the method's success and failure paths.

    private TabuSearchRepetitionObservation ObserveConfiguration( // Expose the result of observe configuration through the TabuSearchRepetitionObservation contract.
        in TSolution solution, // Inspect the current solution without replacing the caller's value.
        long iteration, // Use the current iteration index supplied by the caller.
        ConfigurationRepetitionMemory repetitionMemory, // Receive the repetition memory through the ConfigurationRepetitionMemory contract.
        ref long repeatedConfigurations, // Receive the repeated configurations through the long contract.
        ref long lastCycleLength) // Receive the last cycle length through the long contract.
    { // Prepare the local state needed to produce the result of ObserveConfiguration.
        ulong signature = // Keep the signature local to the operation that uses it below.
            _signatureProvider.GetSignature( // Compute signature from the inputs supplied in the following call.
                in solution); // Pass the solution representation to GetSignature.

        TabuSearchRepetitionObservation observation = // Keep the observation local to the operation that uses it below.
            repetitionMemory.Observe( // Compute observation from the inputs supplied in the following call.
                signature, // Supply signature as input 1 to Observe.
                iteration); // Pass the current iteration index to Observe.

        if (observation.IsRepetition) // Use the completed condition to select whether this branch may proceed.
        { // Keep the work that depends on this condition within the guarded path.
            repeatedConfigurations++; // Advance the repeated configurations after processing the current value.
            lastCycleLength = // Set the last cycle length for later work on this path.
                observation.CycleLength; // Use this value for the last cycle length update.
        } // Rejoin the enclosing operation after handling this condition.

        return observation; // Pass the resulting observation back to the caller.
    } // End ObserveConfiguration after resolving its result or failure path.

    private static ReactiveTabuReaction ObserveReactivePolicy( // Expose the result of observe reactive policy through the ReactiveTabuReaction contract.
        IReactiveTabuTenurePolicy reactivePolicy, // Receive the reactive policy through the IReactiveTabuTenurePolicy contract.
        long iteration, // Use the current iteration index supplied by the caller.
        in TabuSearchRepetitionObservation repetition, // Receive the repetition through the TabuSearchRepetitionObservation contract.
        double currentObjective, // Receive the objective already associated with the incumbent solution.
        double bestObjective, // Use the best objective recorded so far supplied by the caller.
        ref long tenureChanges) // Receive the tenure changes through the long contract.
    { // Prepare the local state needed to produce the result of ObserveReactivePolicy.
        var reactiveContext = // Keep the reactive context local to the operation that uses it below.
            new ReactiveTabuTenureContext( // Construct the value used for reactive context before invoking its consumers.
                iteration, // Pass the current iteration index to ReactiveTabuTenureContext.
                in repetition, // Pass repetition by read-only reference to ReactiveTabuTenureContext.
                currentObjective, // Pass the incumbent objective to ReactiveTabuTenureContext.
                bestObjective); // Pass the best objective recorded so far to ReactiveTabuTenureContext.

        ReactiveTabuReaction reaction = // Keep the reaction local to the operation that uses it below.
            reactivePolicy.Observe( // Compute reaction from the inputs supplied in the following call.
                in reactiveContext); // Pass reactiveContext by read-only reference to Observe.

        if (reaction.TabuTenure <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "The reactive tabu-tenure policy returned a non-positive tenure."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        if (reaction.DiversificationRequested && // Reject the invalid input or state before the remaining operation can use it.
            reaction.DiversificationMoves <= 0) // Require this additional predicate before entering the guarded branch.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "A reactive diversification request must contain a positive move count."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        if (reaction.TenureChanged) // Use the completed condition to select whether this branch may proceed.
        { // Keep the work that depends on this condition within the guarded path.
            tenureChanges++; // Advance the tenure changes after processing the current value.
        } // Rejoin the enclosing operation after handling this condition.

        return reaction; // Pass the resulting reaction back to the caller.
    } // End ObserveReactivePolicy after resolving its result or failure path.

    private static void RegisterTabuAttribute( // Perform register tabu attribute using the supplied inputs.
        ITabuMemory<TAttribute> tabuMemory, // Receive the tabu memory through the ITabuMemory<TAttribute> contract.
        in TAttribute attribute, // Receive the attribute through the TAttribute contract.
        long iteration, // Use the current iteration index supplied by the caller.
        int tenure) // Receive the tenure through the int contract.
    { // Limit intermediate state for RegisterTabuAttribute to the current operation.
        long tabuUntilIteration = // Keep the tabu until iteration local to the operation that uses it below.
            checked(iteration + tenure); // Provide the initial value for the tabu until iteration.

        tabuMemory.Register( // Perform the register operation before continuing with this path.
            in attribute, // Pass attribute by read-only reference to Register.
            tabuUntilIteration); // Supply tabuUntilIteration as input 2 to Register.
    } // Return control to the caller after RegisterTabuAttribute completes.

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

        TUndo undo = // Keep the undo local to the operation that uses it below.
            _moveOperator.CaptureUndo( // Compute undo from the inputs supplied in the following call.
                in solution, // Pass the solution representation to CaptureUndo.
                in move); // Pass move by read-only reference to CaptureUndo.

        _moveOperator.Apply( // Apply the prepared operation through Apply at this point.
            ref solution, // Pass the solution representation to the update or repair operation.
            in move); // Pass move by read-only reference to Apply.

        try // Run the operation under its associated recovery or cleanup policy.
        { // Protect this work with the cleanup that follows.
            return problem.Evaluate(solution); // Return the result produced by Evaluate directly to the caller.
        } // Leave the protected operation through its cleanup path.
        finally // Run this cleanup on both normal exit and exceptional exit.
        { // Enter the cleanup path on both normal and exceptional exit.
            _moveOperator.Undo( // Perform the undo operation before continuing with this path.
                ref solution, // Pass the solution representation to Undo.
                in move, // Pass the existing move by read-only reference without copying its representation.
                in undo); // Pass undo by read-only reference to Undo.
        } // Complete cleanup before control leaves the protected operation.
    } // Finish this evaluation path before returning control to the caller.

    private ITabuMemory<TAttribute> CreateMemory( // Construct the memory consumed by the caller.
        int initialCapacity) => // Receive the initial capacity through the int contract.
        _memoryFactory(initialCapacity) ?? // Produce the result of CreateMemory from this expression.
        throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
            "The tabu-memory factory returned null."); // Supply this fixed value at argument 1 of InvalidOperationException.

    private static double ApplyFrequencyPenalty( // Expose the result of apply frequency penalty through the double contract.
        double candidateObjective, // Use the proposed candidate objective supplied by the caller.
        long frequency, // Receive the frequency through the long contract.
        double penaltyWeight, // Receive the penalty weight through the double contract.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Apply the proposed operation to the supplied candidate or state.
        if (penaltyWeight <= 0.0 || // Take this branch when any of the stated alternatives holds.
            frequency <= 0) // Allow this final alternative to satisfy the branch condition.
        { // Resolve this case immediately instead of running the rest of the operation.
            return candidateObjective; // Return the proposed candidate objective to the caller.
        } // Continue into the remaining work only when this early-return condition does not hold.

        double penalty = // Keep the penalty local to the operation that uses it below.
            penaltyWeight * frequency; // Provide the initial value for the penalty.

        double score = // Keep the score local to the operation that uses it below.
            sense == OptimizationSense.Minimize // Resolve score using the condition that selects the appropriate value.
                ? candidateObjective + penalty // Use this value when the preceding condition holds.
                : candidateObjective - penalty; // Use this alternative when the preceding condition fails.

        if (!double.IsFinite(score)) // Reject the invalid input or state before the remaining operation can use it.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "The frequency-diversification score became non-finite."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.

        return score; // Pass the resulting score back to the caller.
    } // End the update before the surrounding search consumes the resulting state.

    private static ReactiveTabuSearchState CreateState( // Construct the state consumed by the caller.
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
        int activeTabuAttributes, // Receive the active tabu attributes through the int contract.
        int currentTabuTenure, // Receive the current tabu tenure through the int contract.
        int trackedConfigurations, // Receive the tracked configurations through the int contract.
        long repeatedConfigurations, // Receive the repeated configurations through the long contract.
        long lastCycleLength, // Receive the last cycle length through the long contract.
        double movingAverageCycleLength, // Receive the moving average cycle length through the double contract.
        long tenureChanges, // Receive the tenure changes through the long contract.
        int frequencyTrackedAttributes, // Receive the frequency tracked attributes through the int contract.
        long intensificationRestarts, // Receive the intensification restarts through the long contract.
        long diversificationPhases, // Receive the diversification phases through the long contract.
        long diversificationMoves, // Receive the diversification moves through the long contract.
        int diversificationMovesRemaining, // Receive the diversification moves remaining through the int contract.
        long iterationsSinceBestImprovement) => // Receive the iterations since best improvement through the long contract.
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
            activeTabuAttributes, // Supply activeTabuAttributes as input 11 to the enclosing constructor.
            currentTabuTenure, // Supply currentTabuTenure as input 12 to the enclosing constructor.
            trackedConfigurations, // Supply trackedConfigurations as input 13 to the enclosing constructor.
            repeatedConfigurations, // Supply repeatedConfigurations as input 14 to the enclosing constructor.
            lastCycleLength, // Supply lastCycleLength as input 15 to the enclosing constructor.
            movingAverageCycleLength, // Supply movingAverageCycleLength as input 16 to the enclosing constructor.
            tenureChanges, // Supply tenureChanges as input 17 to the enclosing constructor.
            frequencyTrackedAttributes, // Supply frequencyTrackedAttributes as input 18 to the enclosing constructor.
            intensificationRestarts, // Supply intensificationRestarts as input 19 to the enclosing constructor.
            diversificationPhases, // Supply diversificationPhases as input 20 to the enclosing constructor.
            diversificationMoves, // Supply diversificationMoves as input 21 to the enclosing constructor.
            diversificationMovesRemaining, // Supply diversificationMovesRemaining as input 22 to the enclosing constructor.
            iterationsSinceBestImprovement); // Supply iterationsSinceBestImprovement as input 23 to the enclosing constructor.
} // End the scope of the members that make up ReactiveTabuSearchOptimizer.
