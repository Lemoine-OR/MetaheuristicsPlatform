namespace MetaheuristicsPlatform.Algorithms.PSO.Speciation; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Speciation namespace.

internal sealed record SpeciesBasedPsoState( // Keep the supplied values together in the SpeciesBasedPsoState record.
    int CompletedIterations, // Receive the completed iterations through the int contract.
    int SwarmSize, // Use the caller's swarm size to scope this operation.
    int SpeciesCount, // Use the caller's species count to scope this operation.
    double? GlobalBestFitness); // Receive the global best fitness through the double? contract.
