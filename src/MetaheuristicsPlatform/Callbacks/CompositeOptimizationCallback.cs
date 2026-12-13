namespace MetaheuristicsPlatform.Callbacks; // Keep the following types in the MetaheuristicsPlatform.Callbacks namespace.

/// <summary>
/// Fans one standardized event out to several callbacks.
/// </summary>
/// <typeparam name="TSolution">Solution representation.</typeparam>
public sealed class CompositeOptimizationCallback<TSolution> : IOptimizationCallback<TSolution> // Provide the IOptimizationCallback<TSolution> contract through CompositeOptimizationCallback.
{ // Keep the implementation and owned state for CompositeOptimizationCallback within this type.
    private readonly IReadOnlyList<IOptimizationCallback<TSolution>> _callbacks; // Keep the callbacks as state owned by this type.

    /// <summary>Initializes the composite callback.</summary>
    public CompositeOptimizationCallback(params IOptimizationCallback<TSolution>[] callbacks) // Initializes the composite callback.
    { // Establish the initial state of CompositeOptimizationCallback.
        ArgumentNullException.ThrowIfNull(callbacks); // Apply the ThrowIfNull guard before using the current inputs.
        if (callbacks.Any(static callback => callback is null)) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException("Callback collection cannot contain null elements.", nameof(callbacks)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        _callbacks = callbacks; // Set the callbacks for later work on this path.

        OptimizationCallbackEvents events = OptimizationCallbackEvents.None; // Keep the events local to the operation that uses it below.
        foreach (IOptimizationCallback<TSolution> callback in callbacks) // Process each callback from the supplied sequence.
        { // Handle the current callback from the input sequence.
            events |= callback.Events; // Store the updated value for later work in this operation.
        } // Finish the current callback before advancing the sequence.

        Events = events; // Set the events for later work on this path.
    } // Complete CompositeOptimizationCallback construction after its initialization steps.

    /// <inheritdoc />
    public OptimizationCallbackEvents Events { get; } // Expose the events through this member.

    /// <inheritdoc />
    public void OnEvent(in OptimizationEvent<TSolution> optimizationEvent) // Perform on event using the supplied inputs.
    { // Limit intermediate state for OnEvent to the current operation.
        OptimizationCallbackEvents eventFlag = optimizationEvent.Kind.ToCallbackFlag(); // Keep the event flag local to the operation that uses it below.

        foreach (IOptimizationCallback<TSolution> callback in _callbacks) // Process each callback from the supplied sequence.
        { // Handle the current callback from the input sequence.
            if ((callback.Events & eventFlag) != 0) // Handle the case where the compared values differ.
            { // Keep the work that depends on this condition within the guarded path.
                callback.OnEvent(in optimizationEvent); // Perform the on event operation before continuing with this path.
            } // Rejoin the enclosing operation after handling this condition.
        } // Finish the current callback before advancing the sequence.
    } // Return control to the caller after OnEvent completes.
} // End the scope of the members that make up CompositeOptimizationCallback.