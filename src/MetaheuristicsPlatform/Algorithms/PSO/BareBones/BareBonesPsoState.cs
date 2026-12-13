namespace MetaheuristicsPlatform.Algorithms.PSO.BareBones;

internal sealed record BareBonesPsoState(
    int CompletedIterations,
    int SwarmSize, // Use the caller's swarm size to scope this operation.
    double? GlobalBestFitness);
