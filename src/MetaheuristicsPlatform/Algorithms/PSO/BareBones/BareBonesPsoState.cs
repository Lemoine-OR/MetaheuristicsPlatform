namespace MetaheuristicsPlatform.Algorithms.PSO.BareBones; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.BareBones namespace.

internal sealed record BareBonesPsoState( // Keep the supplied values together in the BareBonesPsoState record.
    int CompletedIterations, // Receive the completed iterations through the int contract.
    int SwarmSize, // Use the caller's swarm size to scope this operation.
    double? GlobalBestFitness); // Receive the global best fitness through the double? contract.
