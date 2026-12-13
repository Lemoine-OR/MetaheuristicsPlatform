namespace MetaheuristicsPlatform.Algorithms.PSO.Speciation;

internal sealed record SpeciesBasedPsoState(
    int CompletedIterations,
    int SwarmSize, // Use the caller's swarm size to scope this operation.
    int SpeciesCount, // Use the caller's species count to scope this operation.
    double? GlobalBestFitness);
