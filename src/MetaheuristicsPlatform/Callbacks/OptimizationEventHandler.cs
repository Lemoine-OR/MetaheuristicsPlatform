namespace MetaheuristicsPlatform.Callbacks; // Keep the following types in the MetaheuristicsPlatform.Callbacks namespace.

/// <summary>
/// Strongly typed zero-boxing callback delegate for optimization events.
/// </summary>
public delegate void OptimizationEventHandler<TSolution>(
    in OptimizationEvent<TSolution> optimizationEvent); // Receive the optimization event through the OptimizationEvent<TSolution> contract.