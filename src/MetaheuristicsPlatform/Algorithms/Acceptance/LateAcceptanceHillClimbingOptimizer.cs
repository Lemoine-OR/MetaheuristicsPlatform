using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods; // Use the shared neighborhood definition and candidate enumeration contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory; // Bring the MetaheuristicsPlatform.Trajectory contracts into scope for this file.
using MetaheuristicsPlatform.Trajectory.Moves; // Use the platform contracts for proposing, evaluating, and applying moves.

namespace MetaheuristicsPlatform.Algorithms.Acceptance; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Acceptance namespace.

/// <summary>
/// High-performance final-form Late Acceptance Hill-Climbing optimizer.
/// Scientific basis: Burke &amp; Bykov (2017), DOI 10.1016/j.ejor.2016.07.012.
/// </summary>
public sealed class LateAcceptanceHillClimbingOptimizer<TSolution,TMove,TUndo> : // Keep the state and operations for LateAcceptanceHillClimbingOptimizer together.
    IMetaheuristic<TSolution,LateAcceptanceParameters> // Provide the IMetaheuristic<TSolution,LateAcceptanceParameters> contract through this implementation.
{ // Keep the implementation and owned state for LateAcceptanceHillClimbingOptimizer within this type.
    private readonly IAcceptanceTrajectoryInitialSolutionGenerator<TSolution> _initial; // Keep the initial as state owned by this type.
    private readonly IStochasticNeighborhood<TSolution,TMove> _neighborhood; // Keep the neighborhood as state owned by this type.
    private readonly IReversibleMoveOperator<TSolution,TMove,TUndo> _moveOperator; // Keep the move operator as state owned by this type.
    private readonly IMoveObjectiveDeltaEvaluator<TSolution,TMove>? _delta; // Keep the delta as state owned by this type.

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="initialSolutionGenerator">Generator that supplies the initial solution for a run.</param>
    /// <param name="neighborhood">Neighborhood used to produce moves from the current solution.</param>
    /// <param name="moveOperator">Operator responsible for applying a proposed move.</param>
    /// <param name="deltaEvaluator">Optional evaluator for objective changes attributable to a move.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public LateAcceptanceHillClimbingOptimizer( // Creates the optimizer with the components it will use to execute a run.
        IAcceptanceTrajectoryInitialSolutionGenerator<TSolution> initialSolutionGenerator, // Generator that supplies the initial solution for a run.
        IStochasticNeighborhood<TSolution,TMove> neighborhood, // Neighborhood used to produce moves from the current solution.
        IReversibleMoveOperator<TSolution,TMove,TUndo> moveOperator, // Operator responsible for applying a proposed move.
        IMoveObjectiveDeltaEvaluator<TSolution,TMove>? deltaEvaluator = null) // Optional evaluator for objective changes attributable to a move.
    { // Establish the initial state of LateAcceptanceHillClimbingOptimizer.
        _initial = initialSolutionGenerator ?? throw new ArgumentNullException(nameof(initialSolutionGenerator)); // Set the initial for later work on this path.
        _neighborhood = neighborhood ?? throw new ArgumentNullException(nameof(neighborhood)); // Set the neighborhood for later work on this path.
        _moveOperator = moveOperator ?? throw new ArgumentNullException(nameof(moveOperator)); // Set the move operator for later work on this path.
        _delta = deltaEvaluator; // Set the delta for later work on this path.
    } // Complete LateAcceptanceHillClimbingOptimizer construction after its initialization steps.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = "late-acceptance-hill-climbing-burke-bykov-2017", // Set the id for later work on this path.
        Name = "Late Acceptance Hill Climbing", // Set the constructed object's name before using it.
        Acronym = "LAHC", // Set the constructed object's acronym before using it.
        SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
        Families = MetaheuristicFamily.TrajectoryBased | MetaheuristicFamily.LocalSearch, // Set the constructed object's families before using it.
        Mechanisms = MetaheuristicMechanism.Neighborhood | MetaheuristicMechanism.Trajectory, // Set the constructed object's mechanisms before using it.
        SearchSpaces = // Declare the search-space representations supported by this catalog descriptor.
            SearchSpaceKind.Continuous | SearchSpaceKind.Binary | SearchSpaceKind.Integer | // Include this representation in the descriptor's supported-space mask.
            SearchSpaceKind.Permutation | SearchSpaceKind.Combinatorial | SearchSpaceKind.Mixed, // Include this flag alongside the other capabilities described by the mask.
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References = [ LateAcceptanceReferences.BurkeBykov2017 ] // Set the constructed object's references before using it.
    }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public LateAcceptanceParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        LateAcceptanceParameters parameters, // Algorithm-specific configuration for this run.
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
            Descriptor, problem, solutionCloner, stoppingCriterion, options, callback, cancellationToken); // Supply Descriptor as input 1 to OptimizationContext<TSolution>.

        TSolution solution = _initial.Create(problem, context.Random); // Compute the solution representation once for the operations that follow.
        var statistics = new TrajectoryStatisticsAccumulator(); // Keep the statistics local to the operation that uses it below.
        int failures = 0; // Keep the failures local to the operation that uses it below.

        var initialState = new LateAcceptanceState( // Keep the initial state local to the operation that uses it below.
            double.NaN, // Read the na n value for LateAcceptanceState.
            problem.Sense.WorstValue(), // Use the value computed by WorstValue as an input to LateAcceptanceState.
            double.NaN, // Read the na n value for LateAcceptanceState.
            parameters.HistoryLength, // Use the configured history length for this operation.
            0, // Supply this fixed value at argument 5 of LateAcceptanceState.
            0,0,0,0,0,0,0,0); // Supply this fixed value at argument 6 of LateAcceptanceState.

        context.Start(initialState); // Publish the initial algorithm state before recording search progress.
        double current = context.Evaluate(solution, initialState); // Compute the incumbent solution once for the operations that follow.

        var policy = new LateAcceptancePolicy(parameters.HistoryLength, current); // Keep the policy local to the operation that uses it below.
        var executor = new ReversibleTrajectoryStepExecutor<TSolution,TMove,TUndo>( // Keep the executor local to the operation that uses it below.
            _moveOperator, // Supply _moveOperator as input 1 to ReversibleTrajectoryStepExecutor<TSolution,TMove,TUndo>.
            (in TSolution candidate) => problem.Evaluate(candidate), // Provide the callback that supplies this argument's behavior when invoked.
            policy, // Supply policy as input 3 to ReversibleTrajectoryStepExecutor<TSolution,TMove,TUndo>.
            _delta); // Supply _delta as input 4 to ReversibleTrajectoryStepExecutor<TSolution,TMove,TUndo>.

        LateAcceptanceState state = CreateState( // Compute the current algorithm state once for the operations that follow.
            current, // Capture the incumbent solution in the state snapshot.
            context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
            policy, // Carry the computed policy into CreateState.
            in statistics, // Pass statistics by read-only reference to CreateState.
            failures); // Carry the computed failures into CreateState.

        StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.

        long transition = 0; // Keep the transition local to the operation that uses it below.

        while (true) // Use the exit checks inside the loop to determine when the work is finished.
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            if (!_neighborhood.TrySampleMove(in solution, context.Random, out TMove move)) // Handle the case rejected by the predicate.
            { // Keep the work that depends on this condition within the guarded path.
                failures++; // Advance the failures after processing the current value.
                state = CreateState( // Update the current algorithm state for the current search step.
                    current, // Capture the incumbent solution in the state snapshot.
                    context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                    policy, // Carry the computed policy into CreateState.
                    in statistics, // Pass statistics by read-only reference to CreateState.
                    failures); // Carry the computed failures into CreateState.

                if (failures >= parameters.MaximumConsecutiveSamplingFailures) // Enter this case when the value reaches the upper side of the comparison boundary.
                { // Resolve this case immediately instead of running the rest of the operation.
                    return context.Complete( // Finalize the run using the stop decision and state supplied below.
                        StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                            "NeighborhoodExhausted", // Supply the literal text used by Stop on this path.
                            "The stochastic neighborhood could not provide a move within the configured consecutive-failure limit."), // Supply the literal text used by Stop on this path.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.
                } // Continue into the remaining work only when this early-return condition does not hold.

                stop = context.EvaluateStopping(state); // Update the checkpoint decision for the current search step.
                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.

                continue; // Leave this entry out of the remaining work for the current pass.
            } // Rejoin the enclosing operation after handling this condition.

            failures = 0; // Set the failures for later work on this path.
            transition++; // Advance the transition after processing the current value.

            TrajectoryStepResult step = executor.Execute( // Compute the size of the proposed update once for the operations that follow.
                ref solution, // Pass the solution representation to Execute.
                current, // Pass the incumbent solution to Execute.
                context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                in move, // Pass the existing move by read-only reference without copying its representation.
                transition, // Supply transition as input 5 to Execute.
                problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            TrajectoryStepEvaluationAccounting.RegisterVisitedStep( // Perform the register visited step operation before continuing with this path.
                context, // Pass the context carrying run state and services to RegisterVisitedStep.
                solutionCloner, // Pass the solution snapshot policy to RegisterVisitedStep.
                in solution, // Pass the solution representation to RegisterVisitedStep.
                in step); // Pass the size of the proposed update to RegisterVisitedStep.

            current = step.ResultingObjective; // Update the incumbent solution for the current search step.
            statistics.Record(in step); // Run Record at this point so subsequent work observes the recorded state.

            // Burke-Bykov final form: update only by strict history improvement,
            // but advance the circular history position after every sampled candidate.
            policy.CompleteTransition(problem.Sense, current); // Perform the complete transition operation before continuing with this path.

            state = CreateState( // Update the current algorithm state for the current search step.
                current, // Capture the incumbent solution in the state snapshot.
                context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                policy, // Carry the computed policy into CreateState.
                in statistics, // Pass statistics by read-only reference to CreateState.
                failures); // Carry the computed failures into CreateState.

            context.CompleteIteration(current, state); // Perform the complete iteration operation before continuing with this path.
            stop = context.EvaluateStopping(state); // Update the checkpoint decision for the current search step.
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
        } // Return to the condition before attempting another pass.
    } // End the run after its result or stopping path has been resolved.

    private static LateAcceptanceState CreateState( // Construct the state consumed by the caller.
        double current, // Use the incumbent solution supplied by the caller.
        double best, // Use the best solution retained so far supplied by the caller.
        LateAcceptancePolicy policy, // Receive the policy through the LateAcceptancePolicy contract.
        in TrajectoryStatisticsAccumulator statistics, // Receive the statistics through the TrajectoryStatisticsAccumulator contract.
        int failures) => // Receive the failures through the int contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            current, // Initialize the constructed value using the incumbent solution.
            best, // Initialize the constructed value using the best solution retained so far.
            policy.CurrentReference, // Read the current reference value for the enclosing constructor.
            policy.HistoryLength, // Read the history length value for the enclosing constructor.
            policy.CurrentIndex, // Read the current index value for the enclosing constructor.
            statistics.Attempts, // Read the attempts value for the enclosing constructor.
            statistics.Accepted, // Read the accepted value for the enclosing constructor.
            statistics.Improving, // Read the improving value for the enclosing constructor.
            statistics.Equal, // Read the equal value for the enclosing constructor.
            statistics.Worsening, // Read the worsening value for the enclosing constructor.
            statistics.DeltaEvaluations, // Read the delta evaluations value for the enclosing constructor.
            statistics.FullEvaluations, // Read the full evaluations value for the enclosing constructor.
            failures); // Supply failures as input 13 to the enclosing constructor.
} // End the scope of the members that make up LateAcceptanceHillClimbingOptimizer.
