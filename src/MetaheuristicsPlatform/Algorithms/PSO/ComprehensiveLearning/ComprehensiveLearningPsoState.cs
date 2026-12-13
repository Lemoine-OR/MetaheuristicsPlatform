namespace MetaheuristicsPlatform.Algorithms.PSO.ComprehensiveLearning;

internal sealed record ComprehensiveLearningPsoState(
    int CompletedIterations,
    int SwarmSize, // Use the caller's swarm size to scope this operation.
    double? BestPersonalFitness);
