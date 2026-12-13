namespace MetaheuristicsPlatform.Algorithms.PSO.Scientific; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Scientific namespace.

internal sealed record FullyInformedPsoState( // Keep the supplied values together in the FullyInformedPsoState record.
    int CompletedIterations, // Receive the completed iterations through the int contract.
    int SwarmSize, // Use the caller's swarm size to scope this operation.
    double? BestPersonalFitness); // Receive the best personal fitness through the double? contract.
