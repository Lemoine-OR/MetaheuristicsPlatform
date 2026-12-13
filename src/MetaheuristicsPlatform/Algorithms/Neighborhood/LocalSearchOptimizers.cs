using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods; // Use the shared neighborhood definition and candidate enumeration contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory.Moves; // Use the platform contracts for proposing, evaluating, and applying moves.

namespace MetaheuristicsPlatform.Algorithms.Neighborhood; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Neighborhood namespace.

/// <summary>Shares trajectory execution and progress accounting between move-based local search optimizers.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
/// <typeparam name="TMove">Representation of a proposed move.</typeparam>
/// <typeparam name="TUndo">Undo token produced when applying a move.</typeparam>
/// <typeparam name="TEnumerator">Value-type cursor over proposed moves.</typeparam>
public abstract class LocalSearchOptimizerBase< // Keep the state and operations for LocalSearchOptimizerBase together.
    TSolution, // Keep the implementation generic over TSolution.
    TMove, // Keep the implementation generic over TMove.
    TUndo, // Keep the implementation generic over TUndo.
    TEnumerator> : IMetaheuristic<TSolution, LocalSearchParameters> // Keep the implementation generic over TEnumerator.
    where TEnumerator : struct, INeighborhoodEnumerator<TMove> // Require TEnumerator to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for LocalSearchOptimizerBase within this type.
    private readonly INeighborhoodSearchInitialSolutionGenerator<TSolution> _initialGenerator; // Keep the initial generator as state owned by this type.
    private readonly IEnumeratedNeighborhood<TSolution, TMove, TEnumerator> _neighborhood; // Keep the neighborhood as state owned by this type.
    private readonly IReversibleMoveOperator<TSolution, TMove, TUndo> _moveOperator; // Keep the move operator as state owned by this type.
    private readonly IMoveObjectiveDeltaEvaluator<TSolution, TMove>? _deltaEvaluator; // Keep the delta evaluator as state owned by this type.
    private readonly IMoveApplicability<TSolution, TMove>? _moveApplicability; // Keep the move applicability as state owned by this type.
    private readonly LocalSearchSelectionPolicy _selectionPolicy; // Keep the selection policy as state owned by this type.

    /// <summary>Initializes the neighborhood, move, and selection services shared by local search.</summary>
    /// <param name="initialGenerator">The factory for generating the initial candidate.</param>
    /// <param name="neighborhood">The source of candidate moves for the current solution.</param>
    /// <param name="moveOperator">The operation used to apply candidate moves.</param>
    /// <param name="selectionPolicy">The policy that selects a move from the evaluated neighborhood.</param>
    /// <param name="deltaEvaluator">The optional evaluator for incremental objective changes.</param>
    /// <param name="moveApplicability">The optional predicate used to test whether a move can be applied.</param>
    protected LocalSearchOptimizerBase( // Initializes the neighborhood, move, and selection services shared by local search.
        INeighborhoodSearchInitialSolutionGenerator<TSolution> initialGenerator, // The factory for generating the initial candidate.
        IEnumeratedNeighborhood<TSolution, TMove, TEnumerator> neighborhood, // The source of candidate moves for the current solution.
        IReversibleMoveOperator<TSolution, TMove, TUndo> moveOperator, // The operation used to apply candidate moves.
        LocalSearchSelectionPolicy selectionPolicy, // The policy that selects a move from the evaluated neighborhood.
        IMoveObjectiveDeltaEvaluator<TSolution, TMove>? deltaEvaluator = null, // The optional evaluator for incremental objective changes.
        IMoveApplicability<TSolution, TMove>? moveApplicability = null) // The optional predicate used to test whether a move can be applied.
    { // Establish the initial state of LocalSearchOptimizerBase.
        _initialGenerator = initialGenerator ?? throw new ArgumentNullException(nameof(initialGenerator)); // Set the initial generator for later work on this path.
        _neighborhood = neighborhood ?? throw new ArgumentNullException(nameof(neighborhood)); // Set the neighborhood for later work on this path.
        _moveOperator = moveOperator ?? throw new ArgumentNullException(nameof(moveOperator)); // Set the move operator for later work on this path.
        _selectionPolicy = selectionPolicy; // Set the selection policy for later work on this path.
        _deltaEvaluator = deltaEvaluator; // Set the delta evaluator for later work on this path.
        _moveApplicability = moveApplicability; // Set the move applicability for later work on this path.
    } // Complete LocalSearchOptimizerBase construction after its initialization steps.

    /// <summary>Gets metadata and scientific classification for this algorithm implementation.</summary>
    public abstract MetaheuristicDescriptor Descriptor { get; } // Gets metadata and scientific classification for this algorithm implementation.
    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public LocalSearchParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        LocalSearchParameters parameters, // Algorithm-specific configuration for this run.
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
            Descriptor, problem, solutionCloner, stoppingCriterion, // Supply Descriptor as input 1 to OptimizationContext<TSolution>.
            options, callback, cancellationToken); // Pass the configured execution controls to OptimizationContext<TSolution>.

        context.Start(); // Publish the start of the run before its search steps proceed.
        TSolution solution = _initialGenerator.Create(problem, context.Random); // Compute the solution representation once for the operations that follow.
        double fitness = context.Evaluate(solution); // Compute the fitness data once for the operations that follow.

        StoppingDecision stop = context.EvaluateStopping(); // Check whether the current evaluation counters or state require termination.
        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            return context.Complete(stop); // Finalize optimization through the shared context so its accounting is retained.

        var procedure = new MoveLocalSearchProcedure<TSolution, TMove, TUndo, TEnumerator>( // Keep the procedure local to the operation that uses it below.
            _neighborhood, // Supply _neighborhood as input 1 to MoveLocalSearchProcedure<TSolution, TMove, TUndo, TEnumerator>.
            _moveOperator, // Supply _moveOperator as input 2 to MoveLocalSearchProcedure<TSolution, TMove, TUndo, TEnumerator>.
            _selectionPolicy, // Supply _selectionPolicy as input 3 to MoveLocalSearchProcedure<TSolution, TMove, TUndo, TEnumerator>.
            _deltaEvaluator, // Supply _deltaEvaluator as input 4 to MoveLocalSearchProcedure<TSolution, TMove, TUndo, TEnumerator>.
            _moveApplicability, // Supply _moveApplicability as input 5 to MoveLocalSearchProcedure<TSolution, TMove, TUndo, TEnumerator>.
            parameters.MaximumAcceptedMoves); // Use the configured maximum accepted moves for this operation.

        LocalSearchProcedureResult result = procedure.Improve( // Keep the result local to the operation that uses it below.
            ref solution, // Pass the solution representation to Improve.
            fitness, // Pass the fitness data to Improve.
            context, // Pass the context carrying run state and services to Improve.
            solutionCloner, // Pass the solution snapshot policy to Improve.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        if (result.StoppingDecision.ShouldStop) // Use the configured stopping decision before performing more search work.
            return context.Complete(result.StoppingDecision); // Finalize optimization through the shared context so its accounting is retained.

        string criterion = result.IsLocalOptimum ? "LocalOptimum" : "MaximumAcceptedMoves"; // Keep the criterion local to the operation that uses it below.
        string message = result.IsLocalOptimum // Keep the message local to the operation that uses it below.
            ? "No strictly improving move remains in the configured neighborhood." // Use this value when the preceding condition holds.
            : "The configured accepted-move limit was reached."; // Use this alternative when the preceding condition fails.
        return context.Complete(StoppingDecision.Stop(criterion, message)); // Finalize optimization through the shared context so its accounting is retained.
    } // End the run after its result or stopping path has been resolved.
} // End the scope of the members that make up LocalSearchOptimizerBase.

/// <summary>Steepest-descent / best-improvement local search.</summary>
public sealed class BestImprovementLocalSearchOptimizer< // Keep the state and operations for BestImprovementLocalSearchOptimizer together.
    TSolution, // Keep the implementation generic over TSolution.
    TMove, // Keep the implementation generic over TMove.
    TUndo, // Keep the implementation generic over TUndo.
    TEnumerator> : LocalSearchOptimizerBase<TSolution, TMove, TUndo, TEnumerator> // Keep the implementation generic over TEnumerator.
    where TEnumerator : struct, INeighborhoodEnumerator<TMove> // Require TEnumerator to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for BestImprovementLocalSearchOptimizer within this type.
    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="initialGenerator">Generator that supplies the initial solution for a run.</param>
    /// <param name="neighborhood">Neighborhood used to produce moves from the current solution.</param>
    /// <param name="moveOperator">Operator responsible for applying a proposed move.</param>
    /// <param name="deltaEvaluator">Optional evaluator for objective changes attributable to a move.</param>
    /// <param name="moveApplicability">Optional predicate that determines whether a move can be applied.</param>
    public BestImprovementLocalSearchOptimizer( // Creates the optimizer with the components it will use to execute a run.
        INeighborhoodSearchInitialSolutionGenerator<TSolution> initialGenerator, // Generator that supplies the initial solution for a run.
        IEnumeratedNeighborhood<TSolution, TMove, TEnumerator> neighborhood, // Neighborhood used to produce moves from the current solution.
        IReversibleMoveOperator<TSolution, TMove, TUndo> moveOperator, // Operator responsible for applying a proposed move.
        IMoveObjectiveDeltaEvaluator<TSolution, TMove>? deltaEvaluator = null, // Optional evaluator for objective changes attributable to a move.
        IMoveApplicability<TSolution, TMove>? moveApplicability = null) // Optional predicate that determines whether a move can be applied.
        : base(initialGenerator, neighborhood, moveOperator, // Pass the shared construction inputs to the base implementation.
            LocalSearchSelectionPolicy.BestImprovement, // Use the best improvement value for input 4 to the delegated constructor.
            deltaEvaluator, moveApplicability) { } // Provide deltaEvaluator at input 5 to the delegated constructor.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public override MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = "local-search-best-improvement", // Set the id for later work on this path.
        Name = "Local Search - Best Improvement", // Set the constructed object's name before using it.
        Acronym = "LS-BI", // Set the constructed object's acronym before using it.
        SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
        Families = MetaheuristicFamily.TrajectoryBased | MetaheuristicFamily.LocalSearch, // Set the constructed object's families before using it.
        Mechanisms = MetaheuristicMechanism.Neighborhood | MetaheuristicMechanism.Trajectory, // Set the constructed object's mechanisms before using it.
        SearchSpaces = SearchSpaceKind.Continuous | SearchSpaceKind.Binary | SearchSpaceKind.Integer | // Set the constructed object's search spaces before using it.
                       SearchSpaceKind.Permutation | SearchSpaceKind.Combinatorial | SearchSpaceKind.Mixed, // Include this flag alongside the other capabilities described by the mask.
        IsStochastic = false, // Set the constructed object's is stochastic before using it.
        References = new[] { NeighborhoodSearchReferences.Talbi2009 } // Set the constructed object's references before using it.
    }; // Complete the initialized value before exposing it to subsequent work.
} // End the scope of the members that make up BestImprovementLocalSearchOptimizer.

/// <summary>First-descent / first-improvement local search.</summary>
public sealed class FirstImprovementLocalSearchOptimizer< // Keep the state and operations for FirstImprovementLocalSearchOptimizer together.
    TSolution, // Keep the implementation generic over TSolution.
    TMove, // Keep the implementation generic over TMove.
    TUndo, // Keep the implementation generic over TUndo.
    TEnumerator> : LocalSearchOptimizerBase<TSolution, TMove, TUndo, TEnumerator> // Keep the implementation generic over TEnumerator.
    where TEnumerator : struct, INeighborhoodEnumerator<TMove> // Require TEnumerator to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for FirstImprovementLocalSearchOptimizer within this type.
    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="initialGenerator">Generator that supplies the initial solution for a run.</param>
    /// <param name="neighborhood">Neighborhood used to produce moves from the current solution.</param>
    /// <param name="moveOperator">Operator responsible for applying a proposed move.</param>
    /// <param name="deltaEvaluator">Optional evaluator for objective changes attributable to a move.</param>
    /// <param name="moveApplicability">Optional predicate that determines whether a move can be applied.</param>
    public FirstImprovementLocalSearchOptimizer( // Creates the optimizer with the components it will use to execute a run.
        INeighborhoodSearchInitialSolutionGenerator<TSolution> initialGenerator, // Generator that supplies the initial solution for a run.
        IEnumeratedNeighborhood<TSolution, TMove, TEnumerator> neighborhood, // Neighborhood used to produce moves from the current solution.
        IReversibleMoveOperator<TSolution, TMove, TUndo> moveOperator, // Operator responsible for applying a proposed move.
        IMoveObjectiveDeltaEvaluator<TSolution, TMove>? deltaEvaluator = null, // Optional evaluator for objective changes attributable to a move.
        IMoveApplicability<TSolution, TMove>? moveApplicability = null) // Optional predicate that determines whether a move can be applied.
        : base(initialGenerator, neighborhood, moveOperator, // Pass the shared construction inputs to the base implementation.
            LocalSearchSelectionPolicy.FirstImprovement, // Use the first improvement value for input 4 to the delegated constructor.
            deltaEvaluator, moveApplicability) { } // Provide deltaEvaluator at input 5 to the delegated constructor.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public override MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = "local-search-first-improvement", // Set the id for later work on this path.
        Name = "Local Search - First Improvement", // Set the constructed object's name before using it.
        Acronym = "LS-FI", // Set the constructed object's acronym before using it.
        SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
        Families = MetaheuristicFamily.TrajectoryBased | MetaheuristicFamily.LocalSearch, // Set the constructed object's families before using it.
        Mechanisms = MetaheuristicMechanism.Neighborhood | MetaheuristicMechanism.Trajectory, // Set the constructed object's mechanisms before using it.
        SearchSpaces = SearchSpaceKind.Continuous | SearchSpaceKind.Binary | SearchSpaceKind.Integer | // Set the constructed object's search spaces before using it.
                       SearchSpaceKind.Permutation | SearchSpaceKind.Combinatorial | SearchSpaceKind.Mixed, // Include this flag alongside the other capabilities described by the mask.
        IsStochastic = false, // Set the constructed object's is stochastic before using it.
        References = new[] { NeighborhoodSearchReferences.Talbi2009 } // Set the constructed object's references before using it.
    }; // Complete the initialized value before exposing it to subsequent work.
} // End the scope of the members that make up FirstImprovementLocalSearchOptimizer.
