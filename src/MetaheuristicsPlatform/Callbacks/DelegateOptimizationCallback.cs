namespace MetaheuristicsPlatform.Callbacks;

/// <summary>
/// Adapts a delegate to the standard optimization callback contract.
/// </summary>
public sealed class DelegateOptimizationCallback<TSolution> : IOptimizationCallback<TSolution>
{ // Keep the implementation and owned state for DelegateOptimizationCallback within this type.
    private readonly OptimizationEventHandler<TSolution> _handler;

    /// <summary>Initializes a delegate callback.</summary>
    public DelegateOptimizationCallback( // Initializes a delegate callback.
        OptimizationEventHandler<TSolution> handler, // Receive the handler through the OptimizationEventHandler<TSolution> contract.
        OptimizationCallbackEvents events = OptimizationCallbackEvents.All) // Receive the events through the OptimizationCallbackEvents contract.
    { // Establish the initial state of DelegateOptimizationCallback.
        _handler = handler ?? throw new ArgumentNullException(nameof(handler));
        Events = events;
    } // Complete DelegateOptimizationCallback construction after its initialization steps.

    /// <inheritdoc />
    public OptimizationCallbackEvents Events { get; }

    /// <inheritdoc />
    public void OnEvent(in OptimizationEvent<TSolution> optimizationEvent) =>
        _handler(in optimizationEvent);
} // End the scope of the members that make up DelegateOptimizationCallback.