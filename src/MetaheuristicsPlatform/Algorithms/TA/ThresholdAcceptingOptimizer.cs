using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods; // Use the shared neighborhood definition and candidate enumeration contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory; // Bring the MetaheuristicsPlatform.Trajectory contracts into scope for this file.
using MetaheuristicsPlatform.Trajectory.Moves; // Use the platform contracts for proposing, evaluating, and applying moves.

namespace MetaheuristicsPlatform.Algorithms.TA; // Keep the following types in the MetaheuristicsPlatform.Algorithms.TA namespace.

/// <summary>
/// Generic high-performance Dueck-Scheuer Threshold Accepting optimizer.
/// </summary>
/// <remarks>
/// The method reuses the generic reversible trajectory executor. With an exact move
/// objective evaluator, rejected moves are never applied and accepted moves are applied
/// exactly once. Acceptance itself is deterministic:
///
/// degradation(candidate,current) &lt;= threshold.
///
/// Scientific basis: Dueck &amp; Scheuer (1990),
/// DOI 10.1016/0021-9991(90)90201-B.
/// </remarks>
public sealed class ThresholdAcceptingOptimizer< // Keep the state and operations for ThresholdAcceptingOptimizer together.
    TSolution, // Keep the implementation generic over TSolution.
    TMove, // Keep the implementation generic over TMove.
    TUndo> : // Keep the implementation generic over TUndo.
    IMetaheuristic< // Supply the type arguments used by IMetaheuristic.
        TSolution, // Bind IMetaheuristic's generic slot 1 to TSolution.
        ThresholdAcceptingParameters> // Bind IMetaheuristic's generic slot 2 to ThresholdAcceptingParameters.
{ // Keep the implementation and owned state for ThresholdAcceptingOptimizer within this type.
    private readonly IThresholdAcceptingInitialSolutionGenerator<TSolution> // Keep the initial solution generator as state owned by this type.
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

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="initialSolutionGenerator">Generator that supplies the initial solution for a run.</param>
    /// <param name="neighborhood">Neighborhood used to produce moves from the current solution.</param>
    /// <param name="moveOperator">Operator responsible for applying a proposed move.</param>
    /// <param name="deltaEvaluator">Optional evaluator for objective changes attributable to a move.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public ThresholdAcceptingOptimizer( // Creates the optimizer with the components it will use to execute a run.
        IThresholdAcceptingInitialSolutionGenerator<TSolution> // Generator that supplies the initial solution for a run.
            initialSolutionGenerator, // Initialize a ThresholdAcceptingOptimizer with the state supplied by its caller.
        IStochasticNeighborhood<TSolution, TMove> // Neighborhood used to produce moves from the current solution.
            neighborhood, // Initialize a ThresholdAcceptingOptimizer with the state supplied by its caller.
        IReversibleMoveOperator< // Operator responsible for applying a proposed move.
            TSolution, // Operator responsible for applying a proposed move.
            TMove, // Operator responsible for applying a proposed move.
            TUndo> moveOperator, // Bind IReversibleMoveOperator's generic slot 3 to TUndo.
        IMoveObjectiveDeltaEvaluator< // Optional evaluator for objective changes attributable to a move.
            TSolution, // Optional evaluator for objective changes attributable to a move.
            TMove>? deltaEvaluator = null) // Bind IMoveObjectiveDeltaEvaluator's generic slot 2 to TMove.
    { // Establish the initial state of ThresholdAcceptingOptimizer.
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
    } // Complete ThresholdAcceptingOptimizer construction after its initialization steps.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = // Set the id for later work on this path.
                "threshold-accepting-dueck-scheuer-1990", // Use this value for the id update.
            Name = // Set the constructed object's name before using it.
                "Threshold Accepting", // Use this value for the name update.
            Acronym = // Set the constructed object's acronym before using it.
                "TA", // Use this value for the acronym update.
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
            IsStochastic = // Set the constructed object's is stochastic before using it.
                true, // Use this value for the is stochastic update.
            References = // Associate the descriptor with its existing scientific reference records.
            [ // Provide the following sequence in the order expected by its consumer.
                ThresholdAcceptingReferences.DueckScheuer1990, // Include this entry in the order expected by the collection's consumer.
                ThresholdAcceptingReferences.WinkerFang1997 // Include this entry in the order expected by the collection's consumer.
            ] // Complete the sequence before passing its elements to the next operation.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public ThresholdAcceptingParameters // Expose the default configuration separately from the active run.
        CreateDefaultParameters() => // Expose the result of create default parameters through the ThresholdAcceptingParameters contract.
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
        ThresholdAcceptingParameters parameters, // Algorithm-specific configuration for this run.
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
            new OptimizationContext<TSolution>( // Construct the value used for the context carrying run state and services before invoking its consumers.
                Descriptor, // Supply Descriptor as input 1 to OptimizationContext<TSolution>.
                problem, // Pass the problem definition to OptimizationContext<TSolution>.
                solutionCloner, // Pass the solution snapshot policy to OptimizationContext<TSolution>.
                stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<TSolution>.
                options, // Pass the configured execution controls to OptimizationContext<TSolution>.
                callback, // Pass the progress observer to OptimizationContext<TSolution>.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        TSolution solution = // Compute the solution representation once for the operations that follow.
            _initialSolutionGenerator.Create( // Compute the solution representation using the operation and inputs below.
                problem, // Provide the objective and representation used to prepare the algorithm state.
                context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

        double threshold = // Keep the threshold local to the operation that uses it below.
            parameters.InitialThreshold; // Read the current initial threshold into the local threshold.

        var acceptancePolicy = // Keep the acceptance policy local to the operation that uses it below.
            new ThresholdAcceptancePolicy( // Construct the value used for acceptance policy before invoking its consumers.
                threshold); // Pass the decision threshold to ThresholdAcceptancePolicy.

        IThresholdAcceptingSchedule thresholdSchedule = // Keep the threshold schedule local to the operation that uses it below.
            parameters.CreateThresholdSchedule(); // Use the result of CreateThresholdSchedule as the threshold schedule for subsequent work.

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

        long thresholdLevel = 0; // Keep the threshold level local to the operation that uses it below.
        int transitionsInLevel = 0; // Keep the transitions in level local to the operation that uses it below.
        int consecutiveSamplingFailures = 0; // Keep the consecutive sampling failures local to the operation that uses it below.

        var initialState = // Keep the initial state local to the operation that uses it below.
            new ThresholdAcceptingState( // Construct the value used for initial state before invoking its consumers.
                CurrentObjective: // Set the current objective input explicitly for ThresholdAcceptingState.
                    double.NaN, // Supply the ThresholdAcceptingState instance constructed for this argument.
                BestObjective: // Set the best objective input explicitly for ThresholdAcceptingState.
                    problem.Sense.WorstValue(), // Supply the ThresholdAcceptingState instance constructed for this argument.
                Threshold: // Capture the decision threshold in the state snapshot.
                    threshold, // Supply the ThresholdAcceptingState instance constructed for this argument.
                ThresholdLevel: // Set the threshold level input explicitly for ThresholdAcceptingState.
                    thresholdLevel, // Supply the ThresholdAcceptingState instance constructed for this argument.
                TransitionsInCurrentLevel: // Set the transitions in current level input explicitly for ThresholdAcceptingState.
                    transitionsInLevel, // Supply the ThresholdAcceptingState instance constructed for this argument.
                AttemptedTransitions: // Set the attempted transitions input explicitly for ThresholdAcceptingState.
                    0, // Supply the ThresholdAcceptingState instance constructed for this argument.
                AcceptedTransitions: // Set the accepted transitions input explicitly for ThresholdAcceptingState.
                    0, // Supply the ThresholdAcceptingState instance constructed for this argument.
                ImprovingTransitions: // Set the improving transitions input explicitly for ThresholdAcceptingState.
                    0, // Supply the ThresholdAcceptingState instance constructed for this argument.
                EqualTransitions: // Set the equal transitions input explicitly for ThresholdAcceptingState.
                    0, // Supply the ThresholdAcceptingState instance constructed for this argument.
                WorseningTransitions: // Set the worsening transitions input explicitly for ThresholdAcceptingState.
                    0, // Supply the ThresholdAcceptingState instance constructed for this argument.
                DeltaEvaluations: // Supply the objective-call accounting for this operation or result.
                    0, // Supply the ThresholdAcceptingState instance constructed for this argument.
                FullEvaluations: // Supply the objective-call accounting for this operation or result.
                    0, // Supply the ThresholdAcceptingState instance constructed for this argument.
                ConsecutiveSamplingFailures: // Set the consecutive sampling failures input explicitly for ThresholdAcceptingState.
                    0); // Finish establishing the local initial state before using it below.

        context.Start( // Publish the initial state before recording iteration progress.
            initialState); // Supply initialState as input 1 to Start.

        double currentObjective = // Compute the incumbent objective once for the operations that follow.
            context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                solution, // Supply the solution representation to the evaluation operation.
                initialState); // Supply initialState as input 2 to Evaluate.

        ThresholdAcceptingState state = // Compute the current algorithm state once for the operations that follow.
            CreateState( // Compute the current algorithm state using the operation and inputs below.
                currentObjective, // Record the current incumbent objective in the progress snapshot.
                context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                threshold, // Capture the decision threshold in the state snapshot.
                thresholdLevel, // Carry the computed threshold level into CreateState.
                transitionsInLevel, // Carry the computed transitions in level into CreateState.
                in statistics, // Pass statistics by read-only reference to CreateState.
                consecutiveSamplingFailures); // Carry the computed consecutive sampling failures into CreateState.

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

        if (parameters.StopAtMinimumThreshold && // Require all the stated predicates before taking this branch.
            threshold <= parameters.MinimumThreshold) // Require this additional predicate before entering the guarded branch.
        { // Resolve this case immediately instead of running the rest of the operation.
            return // Return the result produced by Complete directly to the caller.
                context.Complete( // Compute the value returned to the caller at this exit point.
                    StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                        "MinimumThreshold", // Supply the literal text used by Stop on this path.
                        "The Threshold Accepting threshold is already at the configured minimum."), // Supply the literal text used by Stop on this path.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
        } // Continue into the remaining work only when this early-return condition does not hold.

        long transitionIndex = 0; // Record the transition index for later lookup or update.

        while (true) // Use the exit checks inside the loop to determine when the work is finished.
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            if (!_neighborhood.TrySampleMove( // Handle the case rejected by the predicate.
                    in solution, // Use the solution representation when determining the next selection.
                    context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                    out TMove move)) // Receive the move produced by TrySampleMove in this scope.
            { // Keep the work that depends on this condition within the guarded path.
                consecutiveSamplingFailures++; // Advance the consecutive sampling failures after processing the current value.

                state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                    CreateState( // Use the result of CreateState to refresh the state.
                        currentObjective, // Record the current incumbent objective in the progress snapshot.
                        context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                        threshold, // Capture the decision threshold in the state snapshot.
                        thresholdLevel, // Carry the computed threshold level into CreateState.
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

            acceptancePolicy.SetThreshold( // Perform the set threshold operation before continuing with this path.
                threshold); // Pass the decision threshold to SetThreshold.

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

            TrajectoryStepEvaluationAccounting.RegisterVisitedStep( // Perform the register visited step operation before continuing with this path.
                context, // Pass the context carrying run state and services to RegisterVisitedStep.
                solutionCloner, // Pass the solution snapshot policy to RegisterVisitedStep.
                in solution, // Pass the solution representation to RegisterVisitedStep.
                in step); // Pass the size of the proposed update to RegisterVisitedStep.

            currentObjective = // Update the incumbent objective for the current search step.
                step.ResultingObjective; // Use this value for the current objective update.

            statistics.Record( // Run Record at this point so subsequent work observes the recorded state.
                in step); // Pass the size of the proposed update to Record.

            transitionsInLevel++; // Advance the transitions in level after processing the current value.

            if (transitionsInLevel >= // Enter this case when the value reaches the upper side of the comparison boundary.
                parameters.TransitionsPerThresholdLevel) // Use this value on the right side of the range comparison.
            { // Keep the work that depends on this condition within the guarded path.
                thresholdLevel++; // Advance the threshold level after processing the current value.

                var scheduleContext = // Keep the schedule context local to the operation that uses it below.
                    new ThresholdAcceptingScheduleContext( // Construct the value used for schedule context before invoking its consumers.
                        CompletedThresholdLevels: // Set the completed threshold levels input explicitly for ThresholdAcceptingScheduleContext.
                            thresholdLevel, // Supply the ThresholdAcceptingScheduleContext instance constructed for this argument.
                        AttemptedTransitions: // Set the attempted transitions input explicitly for ThresholdAcceptingScheduleContext.
                            statistics.Attempts, // Supply the ThresholdAcceptingScheduleContext instance constructed for this argument.
                        AcceptedTransitions: // Set the accepted transitions input explicitly for ThresholdAcceptingScheduleContext.
                            statistics.Accepted, // Supply the ThresholdAcceptingScheduleContext instance constructed for this argument.
                        InitialThreshold: // Use the configured initial threshold for this operation.
                            parameters.InitialThreshold, // Supply the ThresholdAcceptingScheduleContext instance constructed for this argument.
                        CurrentThreshold: // Pass the decision threshold to ThresholdAcceptingScheduleContext.
                            threshold); // Finish establishing the local schedule context before using it below.

                double nextThreshold = // Keep the next threshold local to the operation that uses it below.
                    thresholdSchedule.GetNextThreshold( // Compute next threshold from the inputs supplied in the following call.
                        in scheduleContext); // Pass scheduleContext by read-only reference to GetNextThreshold.

                if (!double.IsFinite(nextThreshold) || // Reject the invalid input or state before the remaining operation can use it.
                    nextThreshold < 0.0) // Allow this final alternative to satisfy the branch condition.
                { // Reject values that fail the numeric validity check before further arithmetic.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "The Threshold Accepting schedule returned a non-finite or negative threshold."); // Supply this fixed value at argument 1 of InvalidOperationException.
                } // Keep the validation failure inside the guard condition.

                if (nextThreshold > threshold) // Reject the invalid input or state before the remaining operation can use it.
                { // Stop at the input or state boundary when the preceding guard fails.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "The v0.33 monotone Threshold Accepting schedule returned a threshold larger than the current threshold. Non-monotone threshold control is reserved for dedicated acceptance methods."); // Supply this fixed value at argument 1 of InvalidOperationException.
                } // Continue into the operation only when the guard permits it.

                threshold = // Update the decision threshold for the current search step.
                    Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                        nextThreshold, // Use this as the first value in the max comparison.
                        parameters.MinimumThreshold); // Use the configured minimum threshold for this operation.

                transitionsInLevel = 0; // Set the transitions in level for later work on this path.
            } // Rejoin the enclosing operation after handling this condition.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                CreateState( // Use the result of CreateState to refresh the state.
                    currentObjective, // Record the current incumbent objective in the progress snapshot.
                    context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                    threshold, // Capture the decision threshold in the state snapshot.
                    thresholdLevel, // Carry the computed threshold level into CreateState.
                    transitionsInLevel, // Carry the computed transitions in level into CreateState.
                    in statistics, // Pass statistics by read-only reference to CreateState.
                    consecutiveSamplingFailures); // Carry the computed consecutive sampling failures into CreateState.

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                currentObjective, // Record the current incumbent objective in the progress snapshot.
                state); // Publish the algorithm-specific state after completing this iteration.

            if (parameters.StopAtMinimumThreshold && // Require all the stated predicates before taking this branch.
                threshold <= // Use the decision threshold on the left side of the range comparison.
                    parameters.MinimumThreshold) // Use this value on the right side of the range comparison.
            { // Resolve this case immediately instead of running the rest of the operation.
                return // Return the result produced by Complete directly to the caller.
                    context.Complete( // Compute the value returned to the caller at this exit point.
                        StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                            "MinimumThreshold", // Supply the literal text used by Stop on this path.
                            "The Threshold Accepting threshold reached the configured minimum."), // Supply the literal text used by Stop on this path.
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

    private static ThresholdAcceptingState CreateState( // Construct the state consumed by the caller.
        double currentObjective, // Receive the objective already associated with the incumbent solution.
        double bestObjective, // Use the best objective recorded so far supplied by the caller.
        double threshold, // Use the decision threshold supplied by the caller.
        long thresholdLevel, // Receive the threshold level through the long contract.
        int transitionsInLevel, // Receive the transitions in level through the int contract.
        in TrajectoryStatisticsAccumulator statistics, // Receive the statistics through the TrajectoryStatisticsAccumulator contract.
        int consecutiveSamplingFailures) => // Receive the consecutive sampling failures through the int contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            currentObjective, // Initialize the constructed value using the incumbent objective.
            bestObjective, // Initialize the constructed value using the best objective recorded so far.
            threshold, // Initialize the constructed value using the decision threshold.
            thresholdLevel, // Supply thresholdLevel as input 4 to the enclosing constructor.
            transitionsInLevel, // Supply transitionsInLevel as input 5 to the enclosing constructor.
            statistics.Attempts, // Read the attempts value for the enclosing constructor.
            statistics.Accepted, // Read the accepted value for the enclosing constructor.
            statistics.Improving, // Read the improving value for the enclosing constructor.
            statistics.Equal, // Read the equal value for the enclosing constructor.
            statistics.Worsening, // Read the worsening value for the enclosing constructor.
            statistics.DeltaEvaluations, // Read the delta evaluations value for the enclosing constructor.
            statistics.FullEvaluations, // Read the full evaluations value for the enclosing constructor.
            consecutiveSamplingFailures); // Supply consecutiveSamplingFailures as input 13 to the enclosing constructor.
} // End the scope of the members that make up ThresholdAcceptingOptimizer.
