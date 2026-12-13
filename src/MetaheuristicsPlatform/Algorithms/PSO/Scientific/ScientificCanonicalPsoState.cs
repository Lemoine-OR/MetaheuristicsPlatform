namespace MetaheuristicsPlatform.Algorithms.PSO.Scientific;

internal sealed record ScientificCanonicalPsoState(
    int CompletedIterations,
    string Variant,
    int SwarmSize, // Use the caller's swarm size to scope this operation.
    double? BestPersonalFitness);
