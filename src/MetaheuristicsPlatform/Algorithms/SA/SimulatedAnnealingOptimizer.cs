using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods; // Use the shared neighborhood definition and candidate enumeration contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory; // Bring the MetaheuristicsPlatform.Trajectory contracts into scope for this file.
using MetaheuristicsPlatform.Trajectory.Moves; // Use the platform contracts for proposing, evaluating, and applying moves.

namespace MetaheuristicsPlatform.Algorithms.SA; // Keep the following types in the MetaheuristicsPlatform.Algorithms.SA namespace.

/// <summary>
/// Generic high-performance Simulated Annealing optimizer.
/// </summary>
/// <typeparam name="TSolution">Arbitrary solution representation.</typeparam>
/// <typeparam name="TMove">Move description, typically a small readonly struct.</typeparam>
/// <typeparam name="TUndo">Compact reversible-move undo token.</typeparam>
/// <remarks>
/// The implementation uses the v0.17 reversible trajectory executor.
///
/// When an exact move objective evaluator is supplied:
/// - rejected moves are not applied;
/// - accepted moves are applied exactly once;
/// - no full solution clone is required per transition.
///
/// Without a delta evaluator:
/// - the move is applied;
/// - the objective is fully evaluated;
/// - rejected moves are undone.
///
/// Metropolis acceptance:
/// P(accept worsening delta) = exp(-delta/T).
///
/// Scientific references:
/// Metropolis et al. (1953), DOI 10.1063/1.1699114.
/// Kirkpatrick, Gelatt and Vecchi (1983), DOI 10.1126/science.220.4598.671.
/// </remarks>
public sealed class SimulatedAnnealingOptimizer< // Keep the state and operations for SimulatedAnnealingOptimizer together.
    TSolution, // Keep the implementation generic over TSolution.
    TMove, // Keep the implementation generic over TMove.
    TUndo> : // Keep the implementation generic over TUndo.
    IMetaheuristic< // Supply the type arguments used by IMetaheuristic.
        TSolution, // Bind IMetaheuristic's generic slot 1 to TSolution.
        SimulatedAnnealingParameters> // Bind IMetaheuristic's generic slot 2 to SimulatedAnnealingParameters.
{ // Keep the implementation and owned state for SimulatedAnnealingOptimizer within this type.
    private readonly ISimulatedAnnealingInitialSolutionGenerator<TSolution> // Keep the initial solution generator as state owned by this type.
        _initialSolutionGenerator; // Retain the initial solution generator within the owning type.

    private readonly IStochasticNeighborhood< // Keep the neighborhood as state owned by this type.
        TSolution, // Bind IStochasticNeighborhood's generic slot 1 to TSolution.
        TMove> _neighborhood; // Bind IStochasticNeighborhood's generic slot 2 to TMove.

    private readonly IReversibleMoveOperator< // Keep the move operator as state owned by this type.
        TSolution, // Bind IReversibleMoveOperator's generic slot 1 to TSolution.
        TMove, // Bind IReversibleMoveOperator's generic slot 2 to TMove.
        TUndo> _moveOperator; // Bind IReversibleMoveOperator's generic slot 3 to TUndo.

    private readonly IMoveObjectiveDeltaEvaluator< // Keep the delta evaluator as state owned by this type.
        TSolution, // Bind IMoveObjectiveDeltaEvaluator's generic slot 1 to TSolution.
        TMove>? _deltaEvaluator; // Bind IMoveObjectiveDeltaEvaluator's generic slot 2 to TMove.

    /// <summary>Composes simulated annealing with a problem-specific initializer and reversible neighborhood.</summary>
    /// <param name="initialSolutionGenerator">Creates the initial point using the run's random stream.</param>
    /// <param name="neighborhood">Samples moves against the current solution.</param>
    /// <param name="moveOperator">Applies a sampled move and supplies the information required to undo it.</param>
    /// <param name="deltaEvaluator">Optional exact evaluator for the objective at the proposed point.</param>
    /// <exception cref="ArgumentNullException">A required search component is null.</exception>
    /// <remarks>A successful delta evaluation must agree with the corresponding full objective evaluation.</remarks>
    public SimulatedAnnealingOptimizer( // Composes simulated annealing with a problem-specific initializer and reversible neighborhood.
        ISimulatedAnnealingInitialSolutionGenerator<TSolution> // Creates the initial point using the run's random stream.
            initialSolutionGenerator, // Initialize a SimulatedAnnealingOptimizer with the state supplied by its caller.
        IStochasticNeighborhood<TSolution, TMove> // Samples moves against the current solution.
            neighborhood, // Initialize a SimulatedAnnealingOptimizer with the state supplied by its caller.
        IReversibleMoveOperator< // Applies a sampled move and supplies the information required to undo it.
            TSolution, // Applies a sampled move and supplies the information required to undo it.
            TMove, // Applies a sampled move and supplies the information required to undo it.
            TUndo> moveOperator, // Bind IReversibleMoveOperator's generic slot 3 to TUndo.
        IMoveObjectiveDeltaEvaluator< // Optional exact evaluator for the objective at the proposed point.
            TSolution, // Optional exact evaluator for the objective at the proposed point.
            TMove>? deltaEvaluator = null) // Bind IMoveObjectiveDeltaEvaluator's generic slot 2 to TMove.
    { // Establish the initial state of SimulatedAnnealingOptimizer.
        _initialSolutionGenerator = // Set the initial solution generator for later work on this path.
            initialSolutionGenerator ?? // Compute the next initial solution generator from the following expression.
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(initialSolutionGenerator)); // Use the value computed by nameof as an input to ArgumentNullException.

        _neighborhood = // Set the neighborhood for later work on this path.
            neighborhood ?? // Compute the next neighborhood from the following expression.
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(neighborhood)); // Use the value computed by nameof as an input to ArgumentNullException.

        _moveOperator = // Set the move operator for later work on this path.
            moveOperator ?? // Compute the next move operator from the following expression.
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(moveOperator)); // Use the value computed by nameof as an input to ArgumentNullException.

        _deltaEvaluator = // Set the delta evaluator for later work on this path.
            deltaEvaluator; // Use this value for the delta evaluator update.
    } // Complete SimulatedAnnealingOptimizer construction after its initialization steps.

    /// <summary>Gets the catalog identity, supported search spaces, and literature for this optimizer.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the descriptor through this member.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = "simulated-annealing-metropolis", // Set the id for later work on this path.
            Name = "Simulated Annealing", // Set the constructed object's name before using it.
            Acronym = "SA", // Set the constructed object's acronym before using it.
            SolutionModel = // Set the constructed object's solution model before using it.
                MetaheuristicSolutionModel.SingleSolution, // Use this value for the solution model update.
            Families = // Group the implementation under the scientific families listed below.
                MetaheuristicFamily.TrajectoryBased | // Compute the next families from the following expression.
                MetaheuristicFamily.LocalSearch, // Include this flag alongside the other capabilities described by the mask.
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.Neighborhood | // Compute the next mechanisms from the following expression.
                MetaheuristicMechanism.Trajectory, // Include this flag alongside the other capabilities described by the mask.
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
                    SimulatedAnnealingReferences.MetropolisEtAl1953, // Set entry 0 in the ordered data supplied by this initializer.
                    SimulatedAnnealingReferences.KirkpatrickGelattVecchi1983 // Set entry 1 in the ordered data supplied by this initializer.
                } // Keep the array entries together as one ordered input.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates a fresh set of simulated-annealing parameters.</summary>
    /// <returns>Default parameters ready for per-run customization.</returns>
    public SimulatedAnnealingParameters // Creates a fresh set of simulated-annealing parameters.
        CreateDefaultParameters() => // Expose the result of create default parameters through the SimulatedAnnealingParameters contract.
        new(); // Start with a freshly constructed value using its default configuration.

    /// <summary>Runs a stochastic single-solution trajectory with Metropolis acceptance and scheduled cooling.</summary>
    /// <param name="problem">Supplies the objective and its optimization sense.</param>
    /// <param name="parameters">Configures cooling, level length, and the sampling-failure limit.</param>
    /// <param name="solutionCloner">Creates independent snapshots for the optimization context.</param>
    /// <param name="stoppingCriterion">Decides whether to continue at checkpoints exposed by the run.</param>
    /// <param name="options">Optional run configuration, including the seed and random-source factory.</param>
    /// <param name="callback">Optional observer of the optimization lifecycle.</param>
    /// <param name="cancellationToken">Token checked by the search and its trajectory executor.</param>
    /// <returns>The best tracked solution and objective, together with the reason for completion.</returns>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The configured annealing parameters are invalid.</exception>
    /// <exception cref="OperationCanceledException">Cancellation is observed during the run.</exception>
    /// <exception cref="InvalidOperationException">A cooling schedule produces an invalid temperature or statistical cooling encounters a nonfinite objective.</exception>
    /// <remarks>
    /// Initialization, move sampling, and probabilistic acceptance share the context's random stream.
    /// Replay requires the same stream factory, seed, and deterministic behavior from supplied components.
    /// The stochastic neighborhood controls reachability. Run cost depends on sampling, objective
    /// evaluation, move application and undo, best-solution cloning, and callbacks.
    /// </remarks>
    public OptimizationResult<TSolution> Optimize( // Runs a stochastic single-solution trajectory with Metropolis acceptance and scheduled cooling.
        IOptimizationProblem<TSolution> problem, // Supplies the objective and its optimization sense.
        SimulatedAnnealingParameters parameters, // Configures cooling, level length, and the sampling-failure limit.
        ISolutionCloner<TSolution> solutionCloner, // Creates independent snapshots for the optimization context.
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
            new OptimizationContext<TSolution>( // Construct the value used for the context carrying run state and services before invoking its consumers.
                Descriptor, // Supply Descriptor as input 1 to OptimizationContext<TSolution>.
                problem, // Pass the problem definition to OptimizationContext<TSolution>.
                solutionCloner, // Pass the solution snapshot policy to OptimizationContext<TSolution>.
                stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<TSolution>.
                options, // Pass the configured execution controls to OptimizationContext<TSolution>.
                callback, // Pass the progress observer to OptimizationContext<TSolution>.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        // Start the trajectory from a point drawn using the stream owned by this run.
        TSolution solution = // Compute the solution representation once for the operations that follow.
            _initialSolutionGenerator.Create( // Compute the solution representation using the operation and inputs below.
                problem, // Provide the objective and representation used to prepare the algorithm state.
                context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

        double temperature = // Keep the temperature local to the operation that uses it below.
            parameters.InitialTemperature; // Read the current initial temperature into the local temperature.

        var acceptancePolicy = // Keep the acceptance policy local to the operation that uses it below.
            new MetropolisAcceptancePolicy( // Construct the value used for acceptance policy before invoking its consumers.
                temperature); // Pass the current temperature to MetropolisAcceptancePolicy.

        ISimulatedAnnealingCoolingSchedule coolingSchedule = // Keep the cooling schedule local to the operation that uses it below.
            parameters.CreateCoolingSchedule(); // Use the result of CreateCoolingSchedule as the cooling schedule for subsequent work.

        // Skip sample accumulation for schedules that depend only on temperature or counters.
        bool collectCoolingLevelStatistics = // Keep the collect cooling level statistics local to the operation that uses it below.
            coolingSchedule is ISimulatedAnnealingStatisticalCoolingSchedule; // Provide the initial value for the collect cooling level statistics.

        var coolingLevelStatistics = // Keep the cooling level statistics local to the operation that uses it below.
            new SimulatedAnnealingLevelStatisticsAccumulator(); // Construct the value used for cooling level statistics before invoking its consumers.

        long levelAttemptStart = 0; // Keep the level attempt start local to the operation that uses it below.
        long levelAcceptedStart = 0; // Keep the level accepted start local to the operation that uses it below.

        // Keep move evaluation, acceptance, and rollback in the shared reversible executor.
        var executor = // Keep the executor local to the operation that uses it below.
            new ReversibleTrajectoryStepExecutor< // Construct the value used for executor before invoking its consumers.
                TSolution, // Bind ReversibleTrajectoryStepExecutor's generic slot 1 to TSolution.
                TMove, // Bind ReversibleTrajectoryStepExecutor's generic slot 2 to TMove.
                TUndo>( // Bind ReversibleTrajectoryStepExecutor's generic slot 3 to TUndo.
                _moveOperator, // Supply the operation that applies the proposed trajectory move.
                ( // Provide the callback that supplies this argument's behavior when invoked.
                    in TSolution candidate) => // Use the candidate solution supplied by the caller.
                    problem.Evaluate( // Evaluate this input using the supplied objective contract.
                        candidate), // Supply the candidate solution to the evaluation operation.
                acceptancePolicy, // Supply the policy that determines whether this evaluated move is retained.
                _deltaEvaluator); // Finish establishing the local executor before using it below.

        var statistics = // Keep the statistics local to the operation that uses it below.
            new TrajectoryStatisticsAccumulator(); // Construct the value used for statistics before invoking its consumers.

        long temperatureLevel = 0; // Keep the temperature level local to the operation that uses it below.
        int transitionsInLevel = 0; // Keep the transitions in level local to the operation that uses it below.
        int consecutiveSamplingFailures = 0; // Keep the consecutive sampling failures local to the operation that uses it below.

        // Publish the pre-evaluation snapshot before the context has an incumbent objective.
        var initialState = // Keep the initial state local to the operation that uses it below.
            new SimulatedAnnealingState( // Construct the value used for initial state before invoking its consumers.
                CurrentObjective: // Set the current objective input explicitly for SimulatedAnnealingState.
                    double.NaN, // Supply the SimulatedAnnealingState instance constructed for this argument.
                BestObjective: // Set the best objective input explicitly for SimulatedAnnealingState.
                    problem.Sense.WorstValue(), // Supply the SimulatedAnnealingState instance constructed for this argument.
                Temperature: // Capture the current temperature in the state snapshot.
                    temperature, // Supply the SimulatedAnnealingState instance constructed for this argument.
                TemperatureLevel: // Set the temperature level input explicitly for SimulatedAnnealingState.
                    temperatureLevel, // Supply the SimulatedAnnealingState instance constructed for this argument.
                TransitionsInCurrentLevel: // Set the transitions in current level input explicitly for SimulatedAnnealingState.
                    transitionsInLevel, // Supply the SimulatedAnnealingState instance constructed for this argument.
                AttemptedTransitions: // Set the attempted transitions input explicitly for SimulatedAnnealingState.
                    0, // Supply the SimulatedAnnealingState instance constructed for this argument.
                AcceptedTransitions: // Set the accepted transitions input explicitly for SimulatedAnnealingState.
                    0, // Supply the SimulatedAnnealingState instance constructed for this argument.
                ImprovingTransitions: // Set the improving transitions input explicitly for SimulatedAnnealingState.
                    0, // Supply the SimulatedAnnealingState instance constructed for this argument.
                EqualTransitions: // Set the equal transitions input explicitly for SimulatedAnnealingState.
                    0, // Supply the SimulatedAnnealingState instance constructed for this argument.
                WorseningTransitions: // Set the worsening transitions input explicitly for SimulatedAnnealingState.
                    0, // Supply the SimulatedAnnealingState instance constructed for this argument.
                DeltaEvaluations: // Supply the objective-call accounting for this operation or result.
                    0, // Supply the SimulatedAnnealingState instance constructed for this argument.
                FullEvaluations: // Supply the objective-call accounting for this operation or result.
                    0, // Supply the SimulatedAnnealingState instance constructed for this argument.
                ConsecutiveSamplingFailures: // Set the consecutive sampling failures input explicitly for SimulatedAnnealingState.
                    0); // Finish establishing the local initial state before using it below.

        context.Start( // Publish the initial state before recording iteration progress.
            initialState); // Supply initialState as input 1 to Start.

        double currentObjective = // Compute the incumbent objective once for the operations that follow.
            context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                solution, // Supply the solution representation to the evaluation operation.
                initialState); // Supply initialState as input 2 to Evaluate.

        SimulatedAnnealingState state = // Compute the current algorithm state once for the operations that follow.
            CreateState( // Compute the current algorithm state using the operation and inputs below.
                currentObjective, // Record the current incumbent objective in the progress snapshot.
                context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                temperature, // Capture the current temperature in the state snapshot.
                temperatureLevel, // Carry the computed temperature level into CreateState.
                transitionsInLevel, // Carry the computed transitions in level into CreateState.
                in statistics, // Pass statistics by read-only reference to CreateState.
                consecutiveSamplingFailures); // Carry the computed consecutive sampling failures into CreateState.

        // Give the caller a checkpoint after the initial objective, even for a run with no moves.
        StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
            context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                state); // Supply the algorithm's state snapshot for this lifecycle operation.

        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
        { // Take the requested termination path before starting another search step.
            return // Return the result produced by Complete directly to the caller.
                context.Complete( // Compute the value returned to the caller at this exit point.
                    stop, // Attach the current termination decision when finalizing the run.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
        } // Keep the early return scoped to a positive stop decision.

        long transitionIndex = 0; // Record the transition index for later lookup or update.

        while (true) // Use the exit checks inside the loop to determine when the work is finished.
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            if (!_neighborhood.TrySampleMove( // Handle the case rejected by the predicate.
                    in solution, // Use the solution representation when determining the next selection.
                    context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                    out TMove move)) // Receive the move produced by TrySampleMove in this scope.
            { // Keep the work that depends on this condition within the guarded path.
                // A failed sample consumes neither a transition index nor a cooling-level slot.
                consecutiveSamplingFailures++; // Advance the consecutive sampling failures after processing the current value.

                state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                    CreateState( // Use the result of CreateState to refresh the state.
                        currentObjective, // Record the current incumbent objective in the progress snapshot.
                        context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                        temperature, // Capture the current temperature in the state snapshot.
                        temperatureLevel, // Carry the computed temperature level into CreateState.
                        transitionsInLevel, // Carry the computed transitions in level into CreateState.
                        in statistics, // Pass statistics by read-only reference to CreateState.
                        consecutiveSamplingFailures); // Carry the computed consecutive sampling failures into CreateState.

                if (consecutiveSamplingFailures >= // Enter this case when the value reaches the upper side of the comparison boundary.
                    parameters.MaximumConsecutiveSamplingFailures) // Use this value on the right side of the range comparison.
                { // Resolve this case immediately instead of running the rest of the operation.
                    return // Return the result produced by Complete directly to the caller.
                        context.Complete( // Compute the value returned to the caller at this exit point.
                            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                                "NeighborhoodExhausted", // Supply the literal text used by Stop on this path.
                                "The stochastic neighborhood could not provide a move within the configured consecutive-failure limit."), // Supply the literal text used by Stop on this path.
                            state); // Supply the algorithm's state snapshot for this lifecycle operation.
                } // Continue into the remaining work only when this early-return condition does not hold.

                stop = // Update the checkpoint decision for the current search step.
                    context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                { // Take the requested termination path before starting another search step.
                    return // Return the result produced by Complete directly to the caller.
                        context.Complete( // Compute the value returned to the caller at this exit point.
                            stop, // Attach the current termination decision when finalizing the run.
                            state); // Supply the algorithm's state snapshot for this lifecycle operation.
                } // Keep the early return scoped to a positive stop decision.

                continue; // Leave this entry out of the remaining work for the current pass.
            } // Rejoin the enclosing operation after handling this condition.

            consecutiveSamplingFailures = 0; // Set the consecutive sampling failures for later work on this path.
            transitionIndex++; // Advance the transition index before processing the next candidate.

            // Use one temperature throughout a level and publish cooling only after its last step.
            acceptancePolicy.SetTemperature( // Perform the set temperature operation before continuing with this path.
                temperature); // Pass the current temperature to SetTemperature.

            TrajectoryStepResult step = // Compute the size of the proposed update once for the operations that follow.
                executor.Execute( // Compute the size of the proposed update using the operation and inputs below.
                    ref solution, // Pass the solution representation to Execute.
                    currentObjective, // Pass the incumbent objective to Execute.
                    context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                    in move, // Pass the existing move by read-only reference without copying its representation.
                    transitionIndex, // Use the current transition index for Execute.
                    problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                    context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            // Account for candidate evaluations before publishing the new trajectory snapshot.
            TrajectoryStepEvaluationAccounting.RegisterVisitedStep( // Perform the register visited step operation before continuing with this path.
                context, // Pass the context carrying run state and services to RegisterVisitedStep.
                solutionCloner, // Pass the solution snapshot policy to RegisterVisitedStep.
                in solution, // Pass the solution representation to RegisterVisitedStep.
                in step); // Pass the size of the proposed update to RegisterVisitedStep.

            currentObjective = // Update the incumbent objective for the current search step.
                step.ResultingObjective; // Use this value for the current objective update.

            statistics.Record( // Run Record at this point so subsequent work observes the recorded state.
                in step); // Pass the size of the proposed update to Record.

            if (collectCoolingLevelStatistics) // Use the collect cooling level statistics flag to select this path.
            { // Keep the work that depends on this condition within the guarded path.
                // Sample the occupied state, so a rejection contributes the retained objective.
                coolingLevelStatistics.Record( // Run Record at this point so subsequent work observes the recorded state.
                    currentObjective); // Pass the incumbent objective to Record.
            } // Rejoin the enclosing operation after handling this condition.

            transitionsInLevel++; // Advance the transitions in level after processing the current value.

            if (transitionsInLevel >= // Enter this case when the value reaches the upper side of the comparison boundary.
                parameters.TransitionsPerTemperatureLevel) // Use this value on the right side of the range comparison.
            { // Keep the work that depends on this condition within the guarded path.
                temperatureLevel++; // Advance the temperature level after processing the current value.

                // Difference cumulative counters to give adaptive schedules statistics for this level.
                var coolingContext = // Keep the cooling context local to the operation that uses it below.
                    new SimulatedAnnealingCoolingContext( // Construct the value used for cooling context before invoking its consumers.
                        CompletedTemperatureLevels: // Set the completed temperature levels input explicitly for SimulatedAnnealingCoolingContext.
                            temperatureLevel, // Supply the SimulatedAnnealingCoolingContext instance constructed for this argument.
                        AttemptedTransitions: // Set the attempted transitions input explicitly for SimulatedAnnealingCoolingContext.
                            statistics.Attempts, // Supply the SimulatedAnnealingCoolingContext instance constructed for this argument.
                        AcceptedTransitions: // Set the accepted transitions input explicitly for SimulatedAnnealingCoolingContext.
                            statistics.Accepted, // Supply the SimulatedAnnealingCoolingContext instance constructed for this argument.
                        InitialTemperature: // Use the configured initial temperature for this operation.
                            parameters.InitialTemperature, // Supply the SimulatedAnnealingCoolingContext instance constructed for this argument.
                        CurrentTemperature: // Pass the current temperature to SimulatedAnnealingCoolingContext.
                            temperature) // Finish passing the inputs required by this operation.
                    { // Supply the configuration values before the constructed object is used.
                        LevelAttemptedTransitions = // Set the constructed object's level attempted transitions before using it.
                            statistics.Attempts - // Use this value as the starting value of the difference.
                            levelAttemptStart, // Subtract the level attempt start from the first term.
                        LevelAcceptedTransitions = // Set the constructed object's level accepted transitions before using it.
                            statistics.Accepted - // Use this value as the starting value of the difference.
                            levelAcceptedStart, // Subtract the level accepted start from the first term.
                        LevelObjectiveSamples = // Set the constructed object's level objective samples before using it.
                            collectCoolingLevelStatistics // Select the next level objective samples through the condition below.
                                ? coolingLevelStatistics.Count // Use this value when the preceding condition holds.
                                : 0, // Use this alternative when the preceding condition fails.
                        LevelObjectiveMean = // Set the constructed object's level objective mean before using it.
                            collectCoolingLevelStatistics // Select the next level objective mean through the condition below.
                                ? coolingLevelStatistics.Mean // Use this value when the preceding condition holds.
                                : 0.0, // Use this alternative when the preceding condition fails.
                        LevelObjectiveVariance = // Set the constructed object's level objective variance before using it.
                            collectCoolingLevelStatistics // Select the next level objective variance through the condition below.
                                ? coolingLevelStatistics.PopulationVariance // Use this value when the preceding condition holds.
                                : 0.0 // Use this alternative when the preceding condition fails.
                    }; // Complete the initialized value before exposing it to subsequent work.

                double nextTemperature = // Keep the next temperature local to the operation that uses it below.
                    coolingSchedule.GetNextTemperature( // Compute next temperature from the inputs supplied in the following call.
                        in coolingContext); // Pass coolingContext by read-only reference to GetNextTemperature.

                if (!double.IsFinite(nextTemperature) || // Reject the invalid input or state before the remaining operation can use it.
                    nextTemperature < 0.0) // Allow this final alternative to satisfy the branch condition.
                { // Reject values that fail the numeric validity check before further arithmetic.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "The simulated-annealing cooling schedule returned a non-finite or negative temperature."); // Supply this fixed value at argument 1 of InvalidOperationException.
                } // Keep the validation failure inside the guard condition.

                // Clamp the validated schedule output to the configured minimum.
                temperature = // Update the current temperature for the current search step.
                    Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                        nextTemperature, // Use this as the first value in the max comparison.
                        parameters.MinimumTemperature); // Use the configured minimum temperature for this operation.

                // Reset the local window while retaining the run-wide trajectory statistics.
                transitionsInLevel = 0; // Set the transitions in level for later work on this path.
                coolingLevelStatistics.Reset(); // Prepare state through Reset before consuming it.
                levelAttemptStart = // Set the level attempt start for later work on this path.
                    statistics.Attempts; // Use this value for the level attempt start update.
                levelAcceptedStart = // Set the level accepted start for later work on this path.
                    statistics.Accepted; // Use this value for the level accepted start update.
            } // Rejoin the enclosing operation after handling this condition.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                CreateState( // Use the result of CreateState to refresh the state.
                    currentObjective, // Record the current incumbent objective in the progress snapshot.
                    context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                    temperature, // Capture the current temperature in the state snapshot.
                    temperatureLevel, // Carry the computed temperature level into CreateState.
                    transitionsInLevel, // Carry the computed transitions in level into CreateState.
                    in statistics, // Pass statistics by read-only reference to CreateState.
                    consecutiveSamplingFailures); // Carry the computed consecutive sampling failures into CreateState.

            // Report the completed transition before testing termination conditions.
            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                currentObjective, // Record the current incumbent objective in the progress snapshot.
                state); // Publish the algorithm-specific state after completing this iteration.

            if (parameters.StopAtMinimumTemperature && // Require all the stated predicates before taking this branch.
                temperature <= // Use the current temperature on the left side of the range comparison.
                    parameters.MinimumTemperature) // Use this value on the right side of the range comparison.
            { // Resolve this case immediately instead of running the rest of the operation.
                return // Return the result produced by Complete directly to the caller.
                    context.Complete( // Compute the value returned to the caller at this exit point.
                        StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                            "MinimumTemperature", // Supply the literal text used by Stop on this path.
                            "The simulated-annealing temperature reached the configured minimum."), // Supply the literal text used by Stop on this path.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Continue into the remaining work only when this early-return condition does not hold.

            stop = // Update the checkpoint decision for the current search step.
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return // Return the result produced by Complete directly to the caller.
                    context.Complete( // Compute the value returned to the caller at this exit point.
                        stop, // Attach the current termination decision when finalizing the run.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Keep the early return scoped to a positive stop decision.
        } // Return to the condition before attempting another pass.
    } // End the run after its result or stopping path has been resolved.

    // Capture the current trajectory point and the context-owned best point in one snapshot.
    private static SimulatedAnnealingState CreateState( // Construct the state consumed by the caller.
        double currentObjective, // Receive the objective already associated with the incumbent solution.
        double bestObjective, // Use the best objective recorded so far supplied by the caller.
        double temperature, // Use the current temperature supplied by the caller.
        long temperatureLevel, // Receive the temperature level through the long contract.
        int transitionsInLevel, // Receive the transitions in level through the int contract.
        in TrajectoryStatisticsAccumulator statistics, // Receive the statistics through the TrajectoryStatisticsAccumulator contract.
        int consecutiveSamplingFailures) => // Receive the consecutive sampling failures through the int contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            currentObjective, // Initialize the constructed value using the incumbent objective.
            bestObjective, // Initialize the constructed value using the best objective recorded so far.
            temperature, // Initialize the constructed value using the current temperature.
            temperatureLevel, // Supply temperatureLevel as input 4 to the enclosing constructor.
            transitionsInLevel, // Supply transitionsInLevel as input 5 to the enclosing constructor.
            statistics.Attempts, // Read the attempts value for the enclosing constructor.
            statistics.Accepted, // Read the accepted value for the enclosing constructor.
            statistics.Improving, // Read the improving value for the enclosing constructor.
            statistics.Equal, // Read the equal value for the enclosing constructor.
            statistics.Worsening, // Read the worsening value for the enclosing constructor.
            statistics.DeltaEvaluations, // Read the delta evaluations value for the enclosing constructor.
            statistics.FullEvaluations, // Read the full evaluations value for the enclosing constructor.
            consecutiveSamplingFailures); // Supply consecutiveSamplingFailures as input 13 to the enclosing constructor.
} // End the scope of the members that make up SimulatedAnnealingOptimizer.