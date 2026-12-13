namespace MetaheuristicsPlatform.Callbacks; // Keep the following types in the MetaheuristicsPlatform.Callbacks namespace.

/// <summary>
/// Strongly typed zero-boxing callback delegate for optimization events.
/// </summary>
public delegate void OptimizationEventHandler<TSolution>( // Declare the input and result contract for OptimizationEventHandler callbacks.
    in OptimizationEvent<TSolution> optimizationEvent); // Receive the optimization event through the OptimizationEvent<TSolution> contract.