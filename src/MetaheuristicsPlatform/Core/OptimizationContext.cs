using System.Diagnostics;
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Core;

/// <summary>
/// Implements the common runtime lifecycle used by every metaheuristic.
/// Algorithms keep their specific search logic but delegate common accounting,
/// random-source ownership, best-so-far management, callbacks and stopping to this context.
/// </summary>
/// <typeparam name="TSolution">Solution representation.</typeparam>
public sealed class OptimizationContext<TSolution>
{ // Keep the implementation and owned state for OptimizationContext within this type.
    private readonly MetaheuristicDescriptor _descriptor;
    private readonly IOptimizationProblem<TSolution> _problem;
    private readonly ISolutionCloner<TSolution> _solutionCloner;
    private readonly IStoppingCriterion _stoppingCriterion;
    private readonly OptimizationOptions _options;
    private readonly IOptimizationCallback<TSolution>? _callback;
    private readonly CancellationToken _cancellationToken;
    // The context starts and stops once. Keep the timestamps in the context
    // and use Stopwatch's own conversion without allocating a second object.
    private long _clockTicks; // Start timestamp while running, elapsed counter ticks after completion.
    private bool _clockRunning;

    private long _iteration;
    private long _evaluations;
    private long _lastImprovementIteration;
    private long _lastImprovementEvaluation;
    private long _improvementCount;
    private TimeSpan _lastImprovementElapsed;
    private bool _hasBestSolution;
    private bool _started;
    private bool _completed;
    private double _bestFitness;
    private TSolution? _bestSolution;
    private object? _algorithmState;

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
        _options.Validate();
        _callback = callback; // Update the progress observer for the current search step.
        _cancellationToken = cancellationToken; // Update the caller's cancellation signal for the current search step.
        _bestFitness = _problem.Sense.WorstValue(); // Update the best objective recorded so far for the current search step.
        Random = _options.RandomSourceFactory.Create(_options.Seed)
            ?? throw new InvalidOperationException("The random-source factory returned null.");
    } // Complete OptimizationContext construction after its initialization steps.

    /// <summary>Gets the optimization problem.</summary>
    public IOptimizationProblem<TSolution> Problem => _problem; // Gets the optimization problem.

    /// <summary>Gets the common options.</summary>
    public OptimizationOptions Options => _options; // Gets the common options.

    /// <summary>Gets the deterministic random source owned by this optimization run.</summary>
    public IRandomSource Random { get; } // Gets the deterministic random source owned by this optimization run.

    /// <summary>Gets the current common state.</summary>
    public OptimizationState State => new(
        _iteration, // Initialize the constructed value using the current iteration index.
        _evaluations, // Initialize the constructed value using the objective-evaluation count.
        Elapsed,
        _hasBestSolution,
        _bestFitness, // Initialize the constructed value using the best objective recorded so far.
        _lastImprovementIteration,
        _lastImprovementEvaluation,
        _improvementCount, // Use the current improvement count for the target-typed constructor.
        _algorithmState,
        _lastImprovementElapsed);

    /// <summary>Starts the common lifecycle.</summary>
    public void Start(object? algorithmState = null) // Starts the common lifecycle.
    { // Limit intermediate state for Start to the current operation.
        if (_started) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException("Optimization context has already been started."); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        _started = true;
        _algorithmState = algorithmState;
        _clockTicks = Stopwatch.GetTimestamp(); // Replace the clock ticks with the value returned by GetTimestamp.
        _clockRunning = true;

        Emit(
            OptimizationCallbackEvents.Started, // Use OptimizationCallbackEvents's started as an input to Emit.
            OptimizationEventKind.Started, // Use OptimizationEventKind's started as an input to Emit.
            currentFitness: null, // Set the current fitness input explicitly for Emit.
            algorithmData: algorithmState); // Set the algorithm data input explicitly for Emit.
    } // Return control to the caller after Start completes.

    /// <summary>
    /// Evaluates a solution, updates common counters and best-so-far state,
    /// then returns the objective value.
    /// </summary>
    public double Evaluate(TSolution solution, object? algorithmData = null)
    { // Keep the evaluation state and temporary results scoped to this call.
        EnsureRunning();

        double fitness = _problem.Evaluate(solution); // Compute the fitness data once for the operations that follow.
        _evaluations++;

        Emit(
            OptimizationCallbackEvents.EvaluationCompleted, // Use OptimizationCallbackEvents's evaluation completed as an input to Emit.
            OptimizationEventKind.EvaluationCompleted, // Use OptimizationEventKind's evaluation completed as an input to Emit.
            fitness, // Pass the fitness data to Emit.
            algorithmData);

        if (!_hasBestSolution || _problem.Sense.IsBetter(fitness, _bestFitness))
        { // Enter the replacement path only for a better objective under the configured sense.
            _bestFitness = fitness; // Update the best objective recorded so far for the current search step.
            _bestSolution = _solutionCloner.Clone(solution); // Update the best solution retained so far for the current search step.
            _hasBestSolution = true;
            _lastImprovementIteration = _iteration;
            _lastImprovementEvaluation = _evaluations;
            _lastImprovementElapsed = Elapsed;
            _improvementCount++; // Advance the improvement count before processing the next candidate.

            Emit(
                OptimizationCallbackEvents.BestImproved, // Use OptimizationCallbackEvents's best improved as an input to Emit.
                OptimizationEventKind.BestImproved, // Use OptimizationEventKind's best improved as an input to Emit.
                fitness, // Pass the fitness data to Emit.
                algorithmData);
        } // Keep the improvement update within the successful comparison branch.

        return fitness; // Return the fitness data to the caller.
    } // Finish this evaluation path before returning control to the caller.

    /// <summary>
    /// Returns whether <paramref name="fitness"/> would strictly improve the
    /// current best-so-far value.
    /// </summary>
    public bool WouldImprove(double fitness)
    { // Prepare the local state needed to produce the result of WouldImprove.
        EnsureRunning();

        return !_hasBestSolution ||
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
    public void RegisterExternalEvaluation(
        double fitness, // Use the fitness data supplied by the caller.
        object? algorithmData = null) // Receive the algorithm data through the object? contract.
    { // Limit intermediate state for RegisterExternalEvaluation to the current operation.
        EnsureRunning();

        if (WouldImprove(fitness)) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "An improving external evaluation must provide its candidate solution."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        _evaluations++;

        Emit(
            OptimizationCallbackEvents.EvaluationCompleted, // Use OptimizationCallbackEvents's evaluation completed as an input to Emit.
            OptimizationEventKind.EvaluationCompleted, // Use OptimizationEventKind's evaluation completed as an input to Emit.
            fitness, // Pass the fitness data to Emit.
            algorithmData);
    } // Return control to the caller after RegisterExternalEvaluation completes.

    /// <summary>
    /// Registers a candidate and its externally computed fitness.
    /// The candidate is cloned only when it strictly improves the best-so-far.
    /// </summary>
    public void RegisterExternalEvaluation(
        TSolution solution, // Use the solution representation supplied by the caller.
        double fitness, // Use the fitness data supplied by the caller.
        object? algorithmData = null) // Receive the algorithm data through the object? contract.
    { // Limit intermediate state for RegisterExternalEvaluation to the current operation.
        EnsureRunning();

        _evaluations++;

        Emit(
            OptimizationCallbackEvents.EvaluationCompleted, // Use OptimizationCallbackEvents's evaluation completed as an input to Emit.
            OptimizationEventKind.EvaluationCompleted, // Use OptimizationEventKind's evaluation completed as an input to Emit.
            fitness, // Pass the fitness data to Emit.
            algorithmData);

        if (!_hasBestSolution ||
            _problem.Sense.IsBetter( // Allow this alternative condition to satisfy the check.
                fitness, // Pass the fitness data to IsBetter.
                _bestFitness)) // Pass the best objective recorded so far to IsBetter.
        { // Enter the replacement path only for a better objective under the configured sense.
            _bestFitness = fitness; // Update the best objective recorded so far for the current search step.
            _bestSolution = // Update the best solution retained so far for the current search step.
                _solutionCloner.Clone(solution); // Capture a copy for use independently of subsequent updates.
            _hasBestSolution = true;
            _lastImprovementIteration =
                _iteration;
            _lastImprovementEvaluation =
                _evaluations;
            _lastImprovementElapsed =
                Elapsed;
            _improvementCount++; // Advance the improvement count before processing the next candidate.

            Emit(
                OptimizationCallbackEvents.BestImproved, // Use OptimizationCallbackEvents's best improved as an input to Emit.
                OptimizationEventKind.BestImproved, // Use OptimizationEventKind's best improved as an input to Emit.
                fitness, // Pass the fitness data to Emit.
                algorithmData);
        } // Keep the improvement update within the successful comparison branch.
    } // Return control to the caller after RegisterExternalEvaluation completes.
    /// <summary>
    /// Registers an externally evaluated candidate whose solution object is already
    /// an owned immutable snapshot for this optimization context. No second clone
    /// is performed.
    /// </summary>
    public void RegisterOwnedExternalEvaluationSnapshot(
        TSolution ownedSnapshot, // Receive the owned snapshot through the TSolution contract.
        double fitness, // Use the fitness data supplied by the caller.
        object? algorithmData = null) // Receive the algorithm data through the object? contract.
    { // Limit intermediate state for RegisterOwnedExternalEvaluationSnapshot to the current operation.
        EnsureRunning();

        _evaluations++;

        Emit(
            OptimizationCallbackEvents.EvaluationCompleted, // Use OptimizationCallbackEvents's evaluation completed as an input to Emit.
            OptimizationEventKind.EvaluationCompleted, // Use OptimizationEventKind's evaluation completed as an input to Emit.
            fitness, // Pass the fitness data to Emit.
            algorithmData);

        if (!_hasBestSolution ||
            _problem.Sense.IsBetter( // Allow this alternative condition to satisfy the check.
                fitness, // Pass the fitness data to IsBetter.
                _bestFitness)) // Pass the best objective recorded so far to IsBetter.
        { // Enter the replacement path only for a better objective under the configured sense.
            _bestFitness = fitness; // Update the best objective recorded so far for the current search step.
            _bestSolution = ownedSnapshot; // Update the best solution retained so far for the current search step.
            _hasBestSolution = true;
            _lastImprovementIteration =
                _iteration;
            _lastImprovementEvaluation =
                _evaluations;
            _lastImprovementElapsed =
                Elapsed;
            _improvementCount++; // Advance the improvement count before processing the next candidate.

            Emit(
                OptimizationCallbackEvents.BestImproved, // Use OptimizationCallbackEvents's best improved as an input to Emit.
                OptimizationEventKind.BestImproved, // Use OptimizationEventKind's best improved as an input to Emit.
                fitness, // Pass the fitness data to Emit.
                algorithmData);
        } // Keep the improvement update within the successful comparison branch.
    } // Return control to the caller after RegisterOwnedExternalEvaluationSnapshot completes.
    /// <summary>
    /// Registers an externally computed candidate objective as a probe evaluation without
    /// promoting the candidate to best-so-far. This supports best-candidate selection
    /// algorithms that evaluate several neighbors before deciding which solution is visited.
    /// Returns the common evaluation index assigned to the probe.
    /// </summary>
    public long RegisterExternalProbeEvaluation(
        double fitness, // Use the fitness data supplied by the caller.
        object? algorithmData = null) // Receive the algorithm data through the object? contract.
    { // Prepare the local state needed to produce the result of RegisterExternalProbeEvaluation.
        EnsureRunning();

        _evaluations++;

        Emit(
            OptimizationCallbackEvents.EvaluationCompleted, // Use OptimizationCallbackEvents's evaluation completed as an input to Emit.
            OptimizationEventKind.EvaluationCompleted, // Use OptimizationEventKind's evaluation completed as an input to Emit.
            fitness, // Pass the fitness data to Emit.
            algorithmData);

        return _evaluations; // Return the objective-evaluation count to the caller.
    } // End RegisterExternalProbeEvaluation after resolving its result or failure path.

    /// <summary>
    /// Promotes a previously registered probe evaluation to best-so-far without counting a
    /// second objective evaluation. The supplied solution must already be an owned snapshot.
    /// </summary>
    public void PromoteOwnedExternalProbeSnapshot(
        TSolution ownedSnapshot, // Receive the owned snapshot through the TSolution contract.
        double fitness, // Use the fitness data supplied by the caller.
        long evaluationIndex, // Use the caller's evaluation index to scope this operation.
        object? algorithmData = null) // Receive the algorithm data through the object? contract.
    { // Limit intermediate state for PromoteOwnedExternalProbeSnapshot to the current operation.
        EnsureRunning();

        if (evaluationIndex <= 0 || evaluationIndex > _evaluations) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(evaluationIndex)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (_hasBestSolution &&
            !_problem.Sense.IsBetter(fitness, _bestFitness)) // Require this additional condition before taking the guarded path.
        { // Enter the replacement path only for a better objective under the configured sense.
            return; // Exit this path before performing the remaining work of the operation.
        } // Keep the improvement update within the successful comparison branch.

        _bestFitness = fitness; // Update the best objective recorded so far for the current search step.
        _bestSolution = ownedSnapshot; // Update the best solution retained so far for the current search step.
        _hasBestSolution = true;
        _lastImprovementIteration = _iteration;
        _lastImprovementEvaluation = evaluationIndex;
        _lastImprovementElapsed = Elapsed;
        _improvementCount++; // Advance the improvement count before processing the next candidate.

        Emit(
            OptimizationCallbackEvents.BestImproved, // Use OptimizationCallbackEvents's best improved as an input to Emit.
            OptimizationEventKind.BestImproved, // Use OptimizationEventKind's best improved as an input to Emit.
            fitness, // Pass the fitness data to Emit.
            algorithmData);
    } // Return control to the caller after PromoteOwnedExternalProbeSnapshot completes.
    /// <summary>Marks one algorithm iteration as completed.</summary>
    public void CompleteIteration(double? currentFitness = null, object? algorithmState = null) // Marks one algorithm iteration as completed.
    { // Resolve the final state and accounting for this operation.
        EnsureRunning();

        _iteration++;
        _algorithmState = algorithmState;

        if (_callback is not null && (_iteration % _options.IterationCallbackFrequency) == 0)
        { // Keep the work that depends on this condition within the guarded path.
            Emit(
                OptimizationCallbackEvents.IterationCompleted, // Use OptimizationCallbackEvents's iteration completed as an input to Emit.
                OptimizationEventKind.IterationCompleted, // Use OptimizationEventKind's iteration completed as an input to Emit.
                currentFitness, // Pass the current fitness to Emit.
                algorithmState);
        } // Rejoin the enclosing operation after handling this condition.
    } // Finish publication of this operation's outcome.

    /// <summary>
    /// Evaluates cancellation and the configured stopping criterion.
    /// Algorithm-specific criteria use the same interface and may inspect State.AlgorithmState.
    /// </summary>
    public StoppingDecision EvaluateStopping(object? algorithmState = null)
    { // Keep the evaluation state and temporary results scoped to this call.
        EnsureRunning();
        _algorithmState = algorithmState;

        if (_cancellationToken.IsCancellationRequested)
        { // Resolve this case immediately instead of running the rest of the operation.
            return StoppingDecision.Stop("Cancellation", "Cancellation was requested.");
        } // Continue into the remaining work only when this early-return condition does not hold.

        if (_stoppingCriterion is MaxEvaluationsStoppingCriterion evaluationLimit) // Use the specialized MaxEvaluationsStoppingCriterion path when the value supports that contract.
        { // Keep the work that depends on this condition within the guarded path.
            // Capture the count before invoking the user-supplied Sense getter,
            // as the full state snapshot does for all other criteria.
            long evaluations = _evaluations;
            _ = _problem.Sense;
            return evaluationLimit.EvaluateEvaluations(evaluations);
        } // Rejoin the enclosing operation after handling this condition.

        OptimizationState state = State;
        return _stoppingCriterion.Evaluate(in state, _problem.Sense);
    } // Finish this evaluation path before returning control to the caller.

    /// <summary>Completes the lifecycle and creates the common result.</summary>
    public OptimizationResult<TSolution> Complete(StoppingDecision stopDecision, object? algorithmData = null) // Completes the lifecycle and creates the common result.
    { // Resolve the final state and accounting for this operation.
        EnsureRunning();

        if (!stopDecision.ShouldStop) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException("A completed optimization requires a stopping decision.", nameof(stopDecision)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (!_hasBestSolution || _bestSolution is null) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException("The optimization completed without evaluating a valid best solution."); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        _completed = true;
        _clockTicks = Stopwatch.GetTimestamp() - _clockTicks;
        _clockRunning = false;

        Emit(
            OptimizationCallbackEvents.Completed, // Use OptimizationCallbackEvents's completed as an input to Emit.
            OptimizationEventKind.Completed, // Use OptimizationEventKind's completed as an input to Emit.
            _bestFitness, // Pass the best objective recorded so far to Emit.
            algorithmData);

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
                Elapsed,
                _lastImprovementIteration,
                _lastImprovementEvaluation,
                _lastImprovementElapsed)
        }; // Complete the initialized value before exposing it to subsequent work.
    } // Finish publication of this operation's outcome.

    private void Emit(
        OptimizationCallbackEvents requiredFlag, // Receive the required flag through the OptimizationCallbackEvents contract.
        OptimizationEventKind kind, // Receive the kind through the OptimizationEventKind contract.
        double? currentFitness, // Use the current fitness supplied by the caller.
        object? algorithmData) // Receive the algorithm data through the object? contract.
    { // Limit intermediate state for Emit to the current operation.
        if (_callback is null ||
            (_options.CallbackEvents & requiredFlag) == 0 ||
            (_callback.Events & requiredFlag) == 0)
        { // Resolve this case immediately instead of running the rest of the operation.
            return; // Exit this path before performing the remaining work of the operation.
        } // Continue into the remaining work only when this early-return condition does not hold.

        OptimizationEvent<TSolution> optimizationEvent = new(
            kind,
            State,
            _hasBestSolution ? _bestSolution : default,
            currentFitness, // Initialize the constructed value using the current fitness.
            algorithmData);

        _callback.OnEvent(in optimizationEvent);
    } // Return control to the caller after Emit completes.

    private TimeSpan Elapsed =>
        _clockRunning ? Stopwatch.GetElapsedTime(_clockTicks) : Stopwatch.GetElapsedTime(0, _clockTicks);

    private void EnsureRunning()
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