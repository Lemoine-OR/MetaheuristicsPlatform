namespace MetaheuristicsPlatform.Algorithms.PSO.ComprehensiveLearning; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.ComprehensiveLearning namespace.

internal sealed record ComprehensiveLearningPsoState(
    int CompletedIterations, // Receive the completed iterations through the int contract.
    int SwarmSize, // Use the caller's swarm size to scope this operation.
    double? BestPersonalFitness); // Receive the best personal fitness through the double? contract.
