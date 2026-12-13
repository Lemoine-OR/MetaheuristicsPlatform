namespace MetaheuristicsPlatform.Callbacks; // Keep the following types in the MetaheuristicsPlatform.Callbacks namespace.

/// <summary>
/// Receives standardized optimization events.
/// </summary>
/// <typeparam name="TSolution">Solution representation.</typeparam>
public interface IOptimizationCallback<TSolution> // Define the contract that implementations of IOptimizationCallback must supply.
{ // Keep the implementation and owned state for IOptimizationCallback within this type.
    /// <summary>
    /// Gets the event types consumed by this callback.
    /// The common runtime avoids invoking the callback for other event types.
    /// </summary>
    OptimizationCallbackEvents Events => OptimizationCallbackEvents.All; // Expose the events through this member.

    /// <summary>Processes one optimization lifecycle event.</summary>
    void OnEvent(in OptimizationEvent<TSolution> optimizationEvent); // Processes one optimization lifecycle event.
} // End the scope of the members that make up IOptimizationCallback.