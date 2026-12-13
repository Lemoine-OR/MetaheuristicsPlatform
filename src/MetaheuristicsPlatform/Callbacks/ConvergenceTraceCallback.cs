namespace MetaheuristicsPlatform.Callbacks;

/// <summary>
/// Optional reusable convergence recorder.
/// No convergence history is allocated by the Core unless this callback is attached.
/// </summary>
public sealed class ConvergenceTraceCallback<TSolution> : IOptimizationCallback<TSolution>
{ // Keep the implementation and owned state for ConvergenceTraceCallback within this type.
    private readonly List<ConvergencePoint> _points = [];
    private readonly object _gate = new();
    private readonly int? _maxPoints;

    /// <summary>
    /// Initializes a recorder.
    /// </summary>
    /// <param name="events">Events to record.</param>
    /// <param name="maxPoints">Optional hard cap on stored points.</param>
    public ConvergenceTraceCallback( // Initializes a recorder.
        OptimizationCallbackEvents events = // Events to record.
            OptimizationCallbackEvents.BestImproved | // Events to record.
            OptimizationCallbackEvents.IterationCompleted | // Events to record.
            OptimizationCallbackEvents.Completed,
        int? maxPoints = null) // Optional hard cap on stored points.
    { // Establish the initial state of ConvergenceTraceCallback.
        if (maxPoints.HasValue && maxPoints.Value <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(maxPoints)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        Events = events;
        _maxPoints = maxPoints;
    } // Complete ConvergenceTraceCallback construction after its initialization steps.

    /// <inheritdoc />
    public OptimizationCallbackEvents Events { get; }

    /// <summary>Gets a snapshot of recorded convergence points.</summary>
    public IReadOnlyList<ConvergencePoint> GetSnapshot() // Gets a snapshot of recorded convergence points.
    { // Resolve the requested value from the available inputs and state.
        lock (_gate)
        { // Keep the critical section under the acquired lock.
            return _points.ToArray();
        } // Release exclusive access after the protected work.
    } // End the lookup after resolving the requested value or its failure path.

    /// <inheritdoc />
    public void OnEvent(in OptimizationEvent<TSolution> optimizationEvent)
    { // Limit intermediate state for OnEvent to the current operation.
        if (!optimizationEvent.State.HasBestSolution)
        { // Resolve this case immediately instead of running the rest of the operation.
            return; // Exit this path before performing the remaining work of the operation.
        } // Continue into the remaining work only when this early-return condition does not hold.

        lock (_gate)
        { // Keep the critical section under the acquired lock.
            if (_maxPoints.HasValue && _points.Count >= _maxPoints.Value)
            { // Apply the case selected by the size of the inputs or current state.
                return; // Exit this path before performing the remaining work of the operation.
            } // Finish processing the size-dependent case.

            _points.Add(new ConvergencePoint(
                optimizationEvent.Kind,
                optimizationEvent.State.Iteration,
                optimizationEvent.State.Evaluations,
                optimizationEvent.State.Elapsed,
                optimizationEvent.State.BestFitness, // Pass the best recorded fitness to ConvergencePoint.
                optimizationEvent.CurrentFitness));
        } // Release exclusive access after the protected work.
    } // Return control to the caller after OnEvent completes.
} // End the scope of the members that make up ConvergenceTraceCallback.