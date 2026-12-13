namespace MetaheuristicsPlatform.Algorithms.PSO.Scientific; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Scientific namespace.

internal sealed record ScientificCanonicalPsoState( // Keep the supplied values together in the ScientificCanonicalPsoState record.
    int CompletedIterations, // Receive the completed iterations through the int contract.
    string Variant, // Receive the variant through the string contract.
    int SwarmSize, // Use the caller's swarm size to scope this operation.
    double? BestPersonalFitness); // Receive the best personal fitness through the double? contract.
