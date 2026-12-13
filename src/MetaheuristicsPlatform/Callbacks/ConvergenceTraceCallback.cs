namespace MetaheuristicsPlatform.Callbacks; // Keep the following types in the MetaheuristicsPlatform.Callbacks namespace.

/// <summary>
/// Optional reusable convergence recorder.
/// No convergence history is allocated by the Core unless this callback is attached.
/// </summary>
public sealed class ConvergenceTraceCallback<TSolution> : IOptimizationCallback<TSolution> // Provide the IOptimizationCallback<TSolution> contract through ConvergenceTraceCallback.
{ // Keep the implementation and owned state for ConvergenceTraceCallback within this type.
    private readonly List<ConvergencePoint> _points = []; // Keep the points as state owned by this type.
    private readonly object _gate = new(); // Keep the gate as state owned by this type.
    private readonly int? _maxPoints; // Keep the max points as state owned by this type.

    /// <summary>
    /// Initializes a recorder.
    /// </summary>
    /// <param name="events">Events to record.</param>
    /// <param name="maxPoints">Optional hard cap on stored points.</param>
    public ConvergenceTraceCallback( // Initializes a recorder.
        OptimizationCallbackEvents events = // Events to record.
            OptimizationCallbackEvents.BestImproved | // Events to record.
            OptimizationCallbackEvents.IterationCompleted | // Events to record.
            OptimizationCallbackEvents.Completed, // Combine the enabled bits from both operands.
        int? maxPoints = null) // Optional hard cap on stored points.
    { // Establish the initial state of ConvergenceTraceCallback.
        if (maxPoints.HasValue && maxPoints.Value <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(maxPoints)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        Events = events; // Set the events for later work on this path.
        _maxPoints = maxPoints; // Set the max points for later work on this path.
    } // Complete ConvergenceTraceCallback construction after its initialization steps.

    /// <inheritdoc />
    public OptimizationCallbackEvents Events { get; } // Expose the events through this member.

    /// <summary>Gets a snapshot of recorded convergence points.</summary>
    public IReadOnlyList<ConvergencePoint> GetSnapshot() // Gets a snapshot of recorded convergence points.
    { // Resolve the requested value from the available inputs and state.
        lock (_gate) // Serialize the protected state access on the selected synchronization object.
        { // Keep the critical section under the acquired lock.
            return _points.ToArray(); // Return the result produced by ToArray directly to the caller.
        } // Release exclusive access after the protected work.
    } // End the lookup after resolving the requested value or its failure path.

    /// <inheritdoc />
    public void OnEvent(in OptimizationEvent<TSolution> optimizationEvent) // Perform on event using the supplied inputs.
    { // Limit intermediate state for OnEvent to the current operation.
        if (!optimizationEvent.State.HasBestSolution) // Handle the case rejected by the predicate.
        { // Resolve this case immediately instead of running the rest of the operation.
            return; // Exit this path before performing the remaining work of the operation.
        } // Continue into the remaining work only when this early-return condition does not hold.

        lock (_gate) // Serialize the protected state access on the selected synchronization object.
        { // Keep the critical section under the acquired lock.
            if (_maxPoints.HasValue && _points.Count >= _maxPoints.Value) // Require all the stated predicates before taking this branch.
            { // Apply the case selected by the size of the inputs or current state.
                return; // Exit this path before performing the remaining work of the operation.
            } // Finish processing the size-dependent case.

            _points.Add(new ConvergencePoint( // Retain the supplied entry in the destination collection.
                optimizationEvent.Kind, // Read the kind value for ConvergencePoint.
                optimizationEvent.State.Iteration, // Read the iteration value for ConvergencePoint.
                optimizationEvent.State.Evaluations, // Read the evaluations value for ConvergencePoint.
                optimizationEvent.State.Elapsed, // Read the elapsed value for ConvergencePoint.
                optimizationEvent.State.BestFitness, // Pass the best recorded fitness to ConvergencePoint.
                optimizationEvent.CurrentFitness)); // Read the current fitness value for ConvergencePoint.
        } // Release exclusive access after the protected work.
    } // Return control to the caller after OnEvent completes.
} // End the scope of the members that make up ConvergenceTraceCallback.