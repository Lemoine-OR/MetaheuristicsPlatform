using System.Diagnostics; // Bring the System.Diagnostics contracts into scope for this file.
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Core; // Keep the following types in the MetaheuristicsPlatform.Core namespace.

/// <summary>
/// Implements the common runtime lifecycle used by every metaheuristic.
/// Algorithms keep their specific search logic but delegate common accounting,
/// random-source ownership, best-so-far management, callbacks and stopping to this context.
/// </summary>
/// <typeparam name="TSolution">Solution representation.</typeparam>
public sealed class OptimizationContext<TSolution> // Keep the state and operations for OptimizationContext together.
{ // Keep the implementation and owned state for OptimizationContext within this type.
    private readonly MetaheuristicDescriptor _descriptor; // Keep the descriptor as state owned by this type.
    private readonly IOptimizationProblem<TSolution> _problem; // Keep the problem as state owned by this type.
    private readonly ISolutionCloner<TSolution> _solutionCloner; // Keep the solution cloner as state owned by this type.
    private readonly IStoppingCriterion _stoppingCriterion; // Keep the stopping criterion as state owned by this type.
    private readonly OptimizationOptions _options; // Keep the options as state owned by this type.
    private readonly IOptimizationCallback<TSolution>? _callback; // Keep the callback as state owned by this type.
    private readonly CancellationToken _cancellationToken; // Keep the cancellation token as state owned by this type.
    // The context starts and stops once. Keep the timestamps in the context
    // and use Stopwatch's own conversion without allocating a second object.
    private long _clockTicks; // Start timestamp while running, elapsed counter ticks after completion.
    private bool _clockRunning; // Keep the clock running as state owned by this type.

    private long _iteration; // Keep the iteration as state owned by this type.
    private long _evaluations; // Keep the evaluations as state owned by this type.
    private long _lastImprovementIteration; // Keep the last improvement iteration as state owned by this type.
    private long _lastImprovementEvaluation; // Keep the last improvement evaluation as state owned by this type.
    private long _improvementCount; // Keep the improvement count as state owned by this type.
    private TimeSpan _lastImprovementElapsed; // Keep the last improvement elapsed as state owned by this type.
    private bool _hasBestSolution; // Keep the has best solution as state owned by this type.
    private bool _started; // Keep the started as state owned by this type.
    private bool _completed; // Keep the completed as state owned by this type.
    private double _bestFitness; // Keep the best fitness as state owned by this type.
    private TSolution? _bestSolution; // Keep the best solution as state owned by this type.
    private object? _algorithmState; // Keep the algorithm state as state owned by this type.

    /// <summary>Initializes a common runtime context.</summary>
    public OptimizationContext( // Initializes a common runtime context.
        MetaheuristicDescriptor descriptor, // Use the implementation descriptor supplied by the caller.
        IOptimizationProblem<TSolution> problem, // Use the problem definition supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        IStoppingCriterion stoppingCriterion, // Receive the policy that decides when to stop at a checkpoint.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        IOptimizationCallback<TSolution>? callback = null, // Use the progress observer supplied by the caller.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Establish the initial state of OptimizationContext.
        _descriptor = descriptor ?? throw new ArgumentNullException(nameof(descriptor)); // Update the implementation descriptor for the current search step.
        _problem = problem ?? throw new ArgumentNullException(nameof(problem)); // Update the problem definition for the current search step.
        _solutionCloner = solutionCloner ?? throw new ArgumentNullException(nameof(solutionCloner)); // Update the solution snapshot policy for the current search step.
        _stoppingCriterion = stoppingCriterion ?? throw new ArgumentNullException(nameof(stoppingCriterion)); // Update the configured stopping policy for the current search step.
        _options = options ?? new OptimizationOptions(); // Update the configured execution controls for the current search step.
        _options.Validate(); // Check the preconditions enforced by Validate before continuing.
        _callback = callback; // Update the progress observer for the current search step.
        _cancellationToken = cancellationToken; // Update the caller's cancellation signal for the current search step.
        _bestFitness = _problem.Sense.WorstValue(); // Update the best objective recorded so far for the current search step.
        Random = _options.RandomSourceFactory.Create(_options.Seed) // Set the random for later work on this path.
            ?? throw new InvalidOperationException("The random-source factory returned null."); // Store the updated value for later work in this operation.
    } // Complete OptimizationContext construction after its initialization steps.

    /// <summary>Gets the optimization problem.</summary>
    public IOptimizationProblem<TSolution> Problem => _problem; // Gets the optimization problem.

    /// <summary>Gets the common options.</summary>
    public OptimizationOptions Options => _options; // Gets the common options.

    /// <summary>Gets the deterministic random source owned by this optimization run.</summary>
    public IRandomSource Random { get; } // Gets the deterministic random source owned by this optimization run.

    /// <summary>Gets the current common state.</summary>
    public OptimizationState State => new( // Expose the state through this member.
        _iteration, // Initialize the constructed value using the current iteration index.
        _evaluations, // Initialize the constructed value using the objective-evaluation count.
        Elapsed, // Supply Elapsed as input 3 to the enclosing constructor.
        _hasBestSolution, // Supply _hasBestSolution as input 4 to the enclosing constructor.
        _bestFitness, // Initialize the constructed value using the best objective recorded so far.
        _lastImprovementIteration, // Supply _lastImprovementIteration as input 6 to the enclosing constructor.
        _lastImprovementEvaluation, // Supply _lastImprovementEvaluation as input 7 to the enclosing constructor.
        _improvementCount, // Use the current improvement count for the target-typed constructor.
        _algorithmState, // Supply _algorithmState as input 9 to the enclosing constructor.
        _lastImprovementElapsed); // Supply _lastImprovementElapsed as input 10 to the enclosing constructor.

    /// <summary>Starts the common lifecycle.</summary>
    public void Start(object? algorithmState = null) // Starts the common lifecycle.
    { // Limit intermediate state for Start to the current operation.
        if (_started) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException("Optimization context has already been started."); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        _started = true; // Set the started for later work on this path.
        _algorithmState = algorithmState; // Set the algorithm state for later work on this path.
        _clockTicks = Stopwatch.GetTimestamp(); // Replace the clock ticks with the value returned by GetTimestamp.
        _clockRunning = true; // Set the clock running for later work on this path.

        Emit( // Use Emit to make the current observation available to its consumer.
            OptimizationCallbackEvents.Started, // Use OptimizationCallbackEvents's started as an input to Emit.
            OptimizationEventKind.Started, // Use OptimizationEventKind's started as an input to Emit.
            currentFitness: null, // Set the current fitness input explicitly for Emit.
            algorithmData: algorithmState); // Set the algorithm data input explicitly for Emit.
    } // Return control to the caller after Start completes.

    /// <summary>
    /// Evaluates a solution, updates common counters and best-so-far state,
    /// then returns the objective value.
    /// </summary>
    public double Evaluate(TSolution solution, object? algorithmData = null) // Compute the objective or decision for the state supplied by the caller.
    { // Keep the evaluation state and temporary results scoped to this call.
        EnsureRunning(); // Require an active run before applying this state transition.

        double fitness = _problem.Evaluate(solution); // Compute the fitness data once for the operations that follow.
        _evaluations++; // Advance the evaluations after processing the current value.

        Emit( // Use Emit to make the current observation available to its consumer.
            OptimizationCallbackEvents.EvaluationCompleted, // Use OptimizationCallbackEvents's evaluation completed as an input to Emit.
            OptimizationEventKind.EvaluationCompleted, // Use OptimizationEventKind's evaluation completed as an input to Emit.
            fitness, // Pass the fitness data to Emit.
            algorithmData); // Supply algorithmData as input 4 to Emit.

        if (!_hasBestSolution || _problem.Sense.IsBetter(fitness, _bestFitness)) // Take this branch when any of the stated alternatives holds.
        { // Enter the replacement path only for a better objective under the configured sense.
            _bestFitness = fitness; // Update the best objective recorded so far for the current search step.
            _bestSolution = _solutionCloner.Clone(solution); // Update the best solution retained so far for the current search step.
            _hasBestSolution = true; // Set the has best solution for later work on this path.
            _lastImprovementIteration = _iteration; // Set the last improvement iteration for later work on this path.
            _lastImprovementEvaluation = _evaluations; // Set the last improvement evaluation for later work on this path.
            _lastImprovementElapsed = Elapsed; // Set the last improvement elapsed for later work on this path.
            _improvementCount++; // Advance the improvement count before processing the next candidate.

            Emit( // Use Emit to make the current observation available to its consumer.
                OptimizationCallbackEvents.BestImproved, // Use OptimizationCallbackEvents's best improved as an input to Emit.
                OptimizationEventKind.BestImproved, // Use OptimizationEventKind's best improved as an input to Emit.
                fitness, // Pass the fitness data to Emit.
                algorithmData); // Supply algorithmData as input 4 to Emit.
        } // Keep the improvement update within the successful comparison branch.

        return fitness; // Return the fitness data to the caller.
    } // Finish this evaluation path before returning control to the caller.

    /// <summary>
    /// Returns whether <paramref name="fitness"/> would strictly improve the
    /// current best-so-far value.
    /// </summary>
    public bool WouldImprove(double fitness) // Expose the result of would improve through the bool contract.
    { // Prepare the local state needed to produce the result of WouldImprove.
        EnsureRunning(); // Require an active run before applying this state transition.

        return !_hasBestSolution || // Allow this condition as an alternative to the preceding predicate.
            _problem.Sense.IsBetter( // Allow this alternative condition to satisfy the check.
                fitness, // Pass the fitness data to IsBetter.
                _bestFitness); // Pass the best objective recorded so far to IsBetter.
    } // End WouldImprove after resolving its result or failure path.

    /// <summary>
    /// Registers a fitness value evaluated externally, without supplying a
    /// candidate solution. This overload is valid only when the value cannot
    /// improve the current best; it therefore avoids creating a candidate
    /// snapshot for non-improving batched evaluations.
    /// </summary>
    public void RegisterExternalEvaluation( // Perform register external evaluation using the supplied inputs.
        double fitness, // Use the fitness data supplied by the caller.
        object? algorithmData = null) // Receive the algorithm data through the object? contract.
    { // Limit intermediate state for RegisterExternalEvaluation to the current operation.
        EnsureRunning(); // Require an active run before applying this state transition.

        if (WouldImprove(fitness)) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "An improving external evaluation must provide its candidate solution."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        _evaluations++; // Advance the evaluations after processing the current value.

        Emit( // Use Emit to make the current observation available to its consumer.
            OptimizationCallbackEvents.EvaluationCompleted, // Use OptimizationCallbackEvents's evaluation completed as an input to Emit.
            OptimizationEventKind.EvaluationCompleted, // Use OptimizationEventKind's evaluation completed as an input to Emit.
            fitness, // Pass the fitness data to Emit.
            algorithmData); // Supply algorithmData as input 4 to Emit.
    } // Return control to the caller after RegisterExternalEvaluation completes.

    /// <summary>
    /// Registers a candidate and its externally computed fitness.
    /// The candidate is cloned only when it strictly improves the best-so-far.
    /// </summary>
    public void RegisterExternalEvaluation( // Perform register external evaluation using the supplied inputs.
        TSolution solution, // Use the solution representation supplied by the caller.
        double fitness, // Use the fitness data supplied by the caller.
        object? algorithmData = null) // Receive the algorithm data through the object? contract.
    { // Limit intermediate state for RegisterExternalEvaluation to the current operation.
        EnsureRunning(); // Require an active run before applying this state transition.

        _evaluations++; // Advance the evaluations after processing the current value.

        Emit( // Use Emit to make the current observation available to its consumer.
            OptimizationCallbackEvents.EvaluationCompleted, // Use OptimizationCallbackEvents's evaluation completed as an input to Emit.
            OptimizationEventKind.EvaluationCompleted, // Use OptimizationEventKind's evaluation completed as an input to Emit.
            fitness, // Pass the fitness data to Emit.
            algorithmData); // Supply algorithmData as input 4 to Emit.

        if (!_hasBestSolution || // Take this branch when any of the stated alternatives holds.
            _problem.Sense.IsBetter( // Allow this alternative condition to satisfy the check.
                fitness, // Pass the fitness data to IsBetter.
                _bestFitness)) // Pass the best objective recorded so far to IsBetter.
        { // Enter the replacement path only for a better objective under the configured sense.
            _bestFitness = fitness; // Update the best objective recorded so far for the current search step.
            _bestSolution = // Update the best solution retained so far for the current search step.
                _solutionCloner.Clone(solution); // Capture a copy for use independently of subsequent updates.
            _hasBestSolution = true; // Set the has best solution for later work on this path.
            _lastImprovementIteration = // Set the last improvement iteration for later work on this path.
                _iteration; // Use this value for the last improvement iteration update.
            _lastImprovementEvaluation = // Set the last improvement evaluation for later work on this path.
                _evaluations; // Use this value for the last improvement evaluation update.
            _lastImprovementElapsed = // Set the last improvement elapsed for later work on this path.
                Elapsed; // Use this value for the last improvement elapsed update.
            _improvementCount++; // Advance the improvement count before processing the next candidate.

            Emit( // Use Emit to make the current observation available to its consumer.
                OptimizationCallbackEvents.BestImproved, // Use OptimizationCallbackEvents's best improved as an input to Emit.
                OptimizationEventKind.BestImproved, // Use OptimizationEventKind's best improved as an input to Emit.
                fitness, // Pass the fitness data to Emit.
                algorithmData); // Supply algorithmData as input 4 to Emit.
        } // Keep the improvement update within the successful comparison branch.
    } // Return control to the caller after RegisterExternalEvaluation completes.
    /// <summary>
    /// Registers an externally evaluated candidate whose solution object is already
    /// an owned immutable snapshot for this optimization context. No second clone
    /// is performed.
    /// </summary>
    public void RegisterOwnedExternalEvaluationSnapshot( // Perform register owned external evaluation snapshot using the supplied inputs.
        TSolution ownedSnapshot, // Receive the owned snapshot through the TSolution contract.
        double fitness, // Use the fitness data supplied by the caller.
        object? algorithmData = null) // Receive the algorithm data through the object? contract.
    { // Limit intermediate state for RegisterOwnedExternalEvaluationSnapshot to the current operation.
        EnsureRunning(); // Require an active run before applying this state transition.

        _evaluations++; // Advance the evaluations after processing the current value.

        Emit( // Use Emit to make the current observation available to its consumer.
            OptimizationCallbackEvents.EvaluationCompleted, // Use OptimizationCallbackEvents's evaluation completed as an input to Emit.
            OptimizationEventKind.EvaluationCompleted, // Use OptimizationEventKind's evaluation completed as an input to Emit.
            fitness, // Pass the fitness data to Emit.
            algorithmData); // Supply algorithmData as input 4 to Emit.

        if (!_hasBestSolution || // Take this branch when any of the stated alternatives holds.
            _problem.Sense.IsBetter( // Allow this alternative condition to satisfy the check.
                fitness, // Pass the fitness data to IsBetter.
                _bestFitness)) // Pass the best objective recorded so far to IsBetter.
        { // Enter the replacement path only for a better objective under the configured sense.
            _bestFitness = fitness; // Update the best objective recorded so far for the current search step.
            _bestSolution = ownedSnapshot; // Update the best solution retained so far for the current search step.
            _hasBestSolution = true; // Set the has best solution for later work on this path.
            _lastImprovementIteration = // Set the last improvement iteration for later work on this path.
                _iteration; // Use this value for the last improvement iteration update.
            _lastImprovementEvaluation = // Set the last improvement evaluation for later work on this path.
                _evaluations; // Use this value for the last improvement evaluation update.
            _lastImprovementElapsed = // Set the last improvement elapsed for later work on this path.
                Elapsed; // Use this value for the last improvement elapsed update.
            _improvementCount++; // Advance the improvement count before processing the next candidate.

            Emit( // Use Emit to make the current observation available to its consumer.
                OptimizationCallbackEvents.BestImproved, // Use OptimizationCallbackEvents's best improved as an input to Emit.
                OptimizationEventKind.BestImproved, // Use OptimizationEventKind's best improved as an input to Emit.
                fitness, // Pass the fitness data to Emit.
                algorithmData); // Supply algorithmData as input 4 to Emit.
        } // Keep the improvement update within the successful comparison branch.
    } // Return control to the caller after RegisterOwnedExternalEvaluationSnapshot completes.
    /// <summary>
    /// Registers an externally computed candidate objective as a probe evaluation without
    /// promoting the candidate to best-so-far. This supports best-candidate selection
    /// algorithms that evaluate several neighbors before deciding which solution is visited.
    /// Returns the common evaluation index assigned to the probe.
    /// </summary>
    public long RegisterExternalProbeEvaluation( // Expose the result of register external probe evaluation through the long contract.
        double fitness, // Use the fitness data supplied by the caller.
        object? algorithmData = null) // Receive the algorithm data through the object? contract.
    { // Prepare the local state needed to produce the result of RegisterExternalProbeEvaluation.
        EnsureRunning(); // Require an active run before applying this state transition.

        _evaluations++; // Advance the evaluations after processing the current value.

        Emit( // Use Emit to make the current observation available to its consumer.
            OptimizationCallbackEvents.EvaluationCompleted, // Use OptimizationCallbackEvents's evaluation completed as an input to Emit.
            OptimizationEventKind.EvaluationCompleted, // Use OptimizationEventKind's evaluation completed as an input to Emit.
            fitness, // Pass the fitness data to Emit.
            algorithmData); // Supply algorithmData as input 4 to Emit.

        return _evaluations; // Return the objective-evaluation count to the caller.
    } // End RegisterExternalProbeEvaluation after resolving its result or failure path.

    /// <summary>
    /// Promotes a previously registered probe evaluation to best-so-far without counting a
    /// second objective evaluation. The supplied solution must already be an owned snapshot.
    /// </summary>
    public void PromoteOwnedExternalProbeSnapshot( // Perform promote owned external probe snapshot using the supplied inputs.
        TSolution ownedSnapshot, // Receive the owned snapshot through the TSolution contract.
        double fitness, // Use the fitness data supplied by the caller.
        long evaluationIndex, // Use the caller's evaluation index to scope this operation.
        object? algorithmData = null) // Receive the algorithm data through the object? contract.
    { // Limit intermediate state for PromoteOwnedExternalProbeSnapshot to the current operation.
        EnsureRunning(); // Require an active run before applying this state transition.

        if (evaluationIndex <= 0 || evaluationIndex > _evaluations) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(evaluationIndex)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (_hasBestSolution && // Require all the stated predicates before taking this branch.
            !_problem.Sense.IsBetter(fitness, _bestFitness)) // Require this additional condition before taking the guarded path.
        { // Enter the replacement path only for a better objective under the configured sense.
            return; // Exit this path before performing the remaining work of the operation.
        } // Keep the improvement update within the successful comparison branch.

        _bestFitness = fitness; // Update the best objective recorded so far for the current search step.
        _bestSolution = ownedSnapshot; // Update the best solution retained so far for the current search step.
        _hasBestSolution = true; // Set the has best solution for later work on this path.
        _lastImprovementIteration = _iteration; // Set the last improvement iteration for later work on this path.
        _lastImprovementEvaluation = evaluationIndex; // Set the last improvement evaluation for later work on this path.
        _lastImprovementElapsed = Elapsed; // Set the last improvement elapsed for later work on this path.
        _improvementCount++; // Advance the improvement count before processing the next candidate.

        Emit( // Use Emit to make the current observation available to its consumer.
            OptimizationCallbackEvents.BestImproved, // Use OptimizationCallbackEvents's best improved as an input to Emit.
            OptimizationEventKind.BestImproved, // Use OptimizationEventKind's best improved as an input to Emit.
            fitness, // Pass the fitness data to Emit.
            algorithmData); // Supply algorithmData as input 4 to Emit.
    } // Return control to the caller after PromoteOwnedExternalProbeSnapshot completes.
    /// <summary>Marks one algorithm iteration as completed.</summary>
    public void CompleteIteration(double? currentFitness = null, object? algorithmState = null) // Marks one algorithm iteration as completed.
    { // Resolve the final state and accounting for this operation.
        EnsureRunning(); // Require an active run before applying this state transition.

        _iteration++; // Advance the iteration after processing the current value.
        _algorithmState = algorithmState; // Set the algorithm state for later work on this path.

        if (_callback is not null && (_iteration % _options.IterationCallbackFrequency) == 0) // Require all the stated predicates before taking this branch.
        { // Keep the work that depends on this condition within the guarded path.
            Emit( // Use Emit to make the current observation available to its consumer.
                OptimizationCallbackEvents.IterationCompleted, // Use OptimizationCallbackEvents's iteration completed as an input to Emit.
                OptimizationEventKind.IterationCompleted, // Use OptimizationEventKind's iteration completed as an input to Emit.
                currentFitness, // Pass the current fitness to Emit.
                algorithmState); // Supply algorithmState as input 4 to Emit.
        } // Rejoin the enclosing operation after handling this condition.
    } // Finish publication of this operation's outcome.

    /// <summary>
    /// Evaluates cancellation and the configured stopping criterion.
    /// Algorithm-specific criteria use the same interface and may inspect State.AlgorithmState.
    /// </summary>
    public StoppingDecision EvaluateStopping(object? algorithmState = null) // Expose the result of evaluate stopping through the StoppingDecision contract.
    { // Keep the evaluation state and temporary results scoped to this call.
        EnsureRunning(); // Require an active run before applying this state transition.
        _algorithmState = algorithmState; // Set the algorithm state for later work on this path.

        if (_cancellationToken.IsCancellationRequested) // Use the completed condition to select whether this branch may proceed.
        { // Resolve this case immediately instead of running the rest of the operation.
            return StoppingDecision.Stop("Cancellation", "Cancellation was requested."); // Return the result produced by Stop directly to the caller.
        } // Continue into the remaining work only when this early-return condition does not hold.

        if (_stoppingCriterion is MaxEvaluationsStoppingCriterion evaluationLimit) // Use the specialized MaxEvaluationsStoppingCriterion path when the value supports that contract.
        { // Keep the work that depends on this condition within the guarded path.
            // Capture the count before invoking the user-supplied Sense getter,
            // as the full state snapshot does for all other criteria.
            long evaluations = _evaluations; // Keep the evaluations local to the operation that uses it below.
            _ = _problem.Sense; // Set the  for later work on this path.
            return evaluationLimit.EvaluateEvaluations(evaluations); // Return the result produced by EvaluateEvaluations directly to the caller.
        } // Rejoin the enclosing operation after handling this condition.

        OptimizationState state = State; // Keep the state local to the operation that uses it below.
        return _stoppingCriterion.Evaluate(in state, _problem.Sense); // Return the result produced by Evaluate directly to the caller.
    } // Finish this evaluation path before returning control to the caller.

    /// <summary>Completes the lifecycle and creates the common result.</summary>
    public OptimizationResult<TSolution> Complete(StoppingDecision stopDecision, object? algorithmData = null) // Completes the lifecycle and creates the common result.
    { // Resolve the final state and accounting for this operation.
        EnsureRunning(); // Require an active run before applying this state transition.

        if (!stopDecision.ShouldStop) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException("A completed optimization requires a stopping decision.", nameof(stopDecision)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (!_hasBestSolution || _bestSolution is null) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException("The optimization completed without evaluating a valid best solution."); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        _completed = true; // Set the completed for later work on this path.
        _clockTicks = Stopwatch.GetTimestamp() - _clockTicks; // Set the clock ticks for later work on this path.
        _clockRunning = false; // Set the clock running for later work on this path.

        Emit( // Use Emit to make the current observation available to its consumer.
            OptimizationCallbackEvents.Completed, // Use OptimizationCallbackEvents's completed as an input to Emit.
            OptimizationEventKind.Completed, // Use OptimizationEventKind's completed as an input to Emit.
            _bestFitness, // Pass the best objective recorded so far to Emit.
            algorithmData); // Supply algorithmData as input 4 to Emit.

        return new OptimizationResult<TSolution> // Package this path's result using OptimizationResult<TSolution>.
        { // Supply the configuration values before the constructed object is used.
            Algorithm = _descriptor, // Set the constructed object's algorithm before using it.
            BestSolution = _bestSolution, // Set the constructed object's best solution before using it.
            BestFitness = _bestFitness, // Set the constructed object's best fitness before using it.
            StopDecision = stopDecision, // Set the constructed object's stop decision before using it.
            Seed = _options.Seed, // Set the constructed object's seed before using it.
            RandomSourceId = _options.RandomSourceFactory.Id, // Set the constructed object's random source id before using it.
            Statistics = new OptimizationRunStatistics( // Set the constructed object's statistics before using it.
                _iteration, // Pass the current iteration index to OptimizationRunStatistics.
                _evaluations, // Pass the objective-evaluation count to OptimizationRunStatistics.
                _improvementCount, // Use the current improvement count for OptimizationRunStatistics.
                Elapsed, // Supply Elapsed as input 4 to OptimizationRunStatistics.
                _lastImprovementIteration, // Supply _lastImprovementIteration as input 5 to OptimizationRunStatistics.
                _lastImprovementEvaluation, // Supply _lastImprovementEvaluation as input 6 to OptimizationRunStatistics.
                _lastImprovementElapsed) // Supply _lastImprovementElapsed as input 7 to OptimizationRunStatistics.
        }; // Complete the initialized value before exposing it to subsequent work.
    } // Finish publication of this operation's outcome.

    private void Emit( // Perform emit using the supplied inputs.
        OptimizationCallbackEvents requiredFlag, // Receive the required flag through the OptimizationCallbackEvents contract.
        OptimizationEventKind kind, // Receive the kind through the OptimizationEventKind contract.
        double? currentFitness, // Use the current fitness supplied by the caller.
        object? algorithmData) // Receive the algorithm data through the object? contract.
    { // Limit intermediate state for Emit to the current operation.
        if (_callback is null || // Take this branch when any of the stated alternatives holds.
            (_options.CallbackEvents & requiredFlag) == 0 || // Allow this condition as an alternative to the preceding predicate.
            (_callback.Events & requiredFlag) == 0) // Allow this final alternative to satisfy the branch condition.
        { // Resolve this case immediately instead of running the rest of the operation.
            return; // Exit this path before performing the remaining work of the operation.
        } // Continue into the remaining work only when this early-return condition does not hold.

        OptimizationEvent<TSolution> optimizationEvent = new( // Keep the optimization event local to the operation that uses it below.
            kind, // Supply kind as input 1 to the enclosing constructor.
            State, // Supply State as input 2 to the enclosing constructor.
            _hasBestSolution ? _bestSolution : default, // Select the argument value according to the condition of this call path.
            currentFitness, // Initialize the constructed value using the current fitness.
            algorithmData); // Supply algorithmData as input 5 to the enclosing constructor.

        _callback.OnEvent(in optimizationEvent); // Perform the on event operation before continuing with this path.
    } // Return control to the caller after Emit completes.

    private TimeSpan Elapsed => // Expose the elapsed through this member.
        _clockRunning ? Stopwatch.GetElapsedTime(_clockTicks) : Stopwatch.GetElapsedTime(0, _clockTicks); // Resolve the value returned as the elapsed.

    private void EnsureRunning() // Perform ensure running using the supplied inputs.
    { // Limit intermediate state for EnsureRunning to the current operation.
        if (!_started) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException("Optimization context has not been started."); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (_completed) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException("Optimization context has already been completed."); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.
    } // Return control to the caller after EnsureRunning completes.
} // End the scope of the members that make up OptimizationContext.