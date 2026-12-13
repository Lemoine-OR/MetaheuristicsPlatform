namespace MetaheuristicsPlatform.Algorithms.PSO.Standard2007;

internal sealed record StandardPso2007State(
    int CompletedIterations, // Receive the completed iterations through the int contract.
    int SwarmSize, // Use the caller's swarm size to scope this operation.
    int ExpectedInformerCount, // Use the caller's expected informer count to scope this operation.
    double? GlobalBestFitness); // Receive the global best fitness through the double? contract.
