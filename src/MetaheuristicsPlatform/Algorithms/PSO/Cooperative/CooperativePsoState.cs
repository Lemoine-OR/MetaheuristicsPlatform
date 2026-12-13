namespace MetaheuristicsPlatform.Algorithms.PSO.Cooperative;

internal sealed record CooperativePsoState(
    int CompletedIterations,
    int SubswarmCount, // Use the caller's subswarm count to scope this operation.
    int SubswarmSize, // Use the caller's subswarm size to scope this operation.
    double? ContextFitness);
