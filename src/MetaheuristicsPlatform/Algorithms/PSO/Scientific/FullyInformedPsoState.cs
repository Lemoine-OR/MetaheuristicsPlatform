namespace MetaheuristicsPlatform.Algorithms.PSO.Scientific;

internal sealed record FullyInformedPsoState(
    int CompletedIterations,
    int SwarmSize, // Use the caller's swarm size to scope this operation.
    double? BestPersonalFitness);
