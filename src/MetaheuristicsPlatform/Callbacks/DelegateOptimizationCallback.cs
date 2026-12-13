namespace MetaheuristicsPlatform.Callbacks; // Keep the following types in the MetaheuristicsPlatform.Callbacks namespace.

/// <summary>
/// Adapts a delegate to the standard optimization callback contract.
/// </summary>
public sealed class DelegateOptimizationCallback<TSolution> : IOptimizationCallback<TSolution> // Provide the IOptimizationCallback<TSolution> contract through DelegateOptimizationCallback.
{ // Keep the implementation and owned state for DelegateOptimizationCallback within this type.
    private readonly OptimizationEventHandler<TSolution> _handler; // Keep the handler as state owned by this type.

    /// <summary>Initializes a delegate callback.</summary>
    public DelegateOptimizationCallback( // Initializes a delegate callback.
        OptimizationEventHandler<TSolution> handler, // Receive the handler through the OptimizationEventHandler<TSolution> contract.
        OptimizationCallbackEvents events = OptimizationCallbackEvents.All) // Receive the events through the OptimizationCallbackEvents contract.
    { // Establish the initial state of DelegateOptimizationCallback.
        _handler = handler ?? throw new ArgumentNullException(nameof(handler)); // Set the handler for later work on this path.
        Events = events; // Set the events for later work on this path.
    } // Complete DelegateOptimizationCallback construction after its initialization steps.

    /// <inheritdoc />
    public OptimizationCallbackEvents Events { get; } // Expose the events through this member.

    /// <inheritdoc />
    public void OnEvent(in OptimizationEvent<TSolution> optimizationEvent) => // Perform on event using the supplied inputs.
        _handler(in optimizationEvent); // Produce the result of OnEvent from this expression.
} // End the scope of the members that make up DelegateOptimizationCallback.