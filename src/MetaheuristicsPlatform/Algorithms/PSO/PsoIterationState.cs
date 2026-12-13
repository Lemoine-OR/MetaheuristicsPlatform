namespace MetaheuristicsPlatform.Algorithms.PSO; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO namespace.

/// <summary>Lightweight PSO-specific state exposed to callbacks/stopping rules.</summary>
public readonly record struct PsoIterationState( // Keep the supplied values together in the PsoIterationState record.
    int SwarmSize, // Use the caller's swarm size to scope this operation.
    int Dimension, // Receive the dimension through the int contract.
    string TopologyId, // Receive the topology id through the string contract.
    string InfluencePolicyId, // Receive the influence policy id through the string contract.
    string VelocityDynamicsId); // Receive the velocity dynamics id through the string contract.