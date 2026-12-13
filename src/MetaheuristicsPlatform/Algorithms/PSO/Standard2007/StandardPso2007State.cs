namespace MetaheuristicsPlatform.Algorithms.PSO.Standard2007;

internal sealed record StandardPso2007State(
    int CompletedIterations,
    int SwarmSize, // Use the caller's swarm size to scope this operation.
    int ExpectedInformerCount, // Use the caller's expected informer count to scope this operation.
    double? GlobalBestFitness);
