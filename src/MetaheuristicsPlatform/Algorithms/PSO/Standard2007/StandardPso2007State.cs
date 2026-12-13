namespace MetaheuristicsPlatform.Algorithms.PSO.Standard2007; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Standard2007 namespace.

internal sealed record StandardPso2007State( // Keep the supplied values together in the StandardPso2007State record.
    int CompletedIterations, // Receive the completed iterations through the int contract.
    int SwarmSize, // Use the caller's swarm size to scope this operation.
    int ExpectedInformerCount, // Use the caller's expected informer count to scope this operation.
    double? GlobalBestFitness); // Receive the global best fitness through the double? contract.
