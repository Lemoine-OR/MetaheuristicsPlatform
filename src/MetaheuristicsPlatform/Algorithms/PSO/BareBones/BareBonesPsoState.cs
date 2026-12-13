namespace MetaheuristicsPlatform.Algorithms.PSO.BareBones;

internal sealed record BareBonesPsoState(
    int CompletedIterations, // Receive the completed iterations through the int contract.
    int SwarmSize, // Use the caller's swarm size to scope this operation.
    double? GlobalBestFitness); // Receive the global best fitness through the double? contract.
