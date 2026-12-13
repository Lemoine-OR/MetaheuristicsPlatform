namespace MetaheuristicsPlatform.Algorithms.PSO.Cooperative; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Cooperative namespace.

internal sealed record CooperativePsoState( // Keep the supplied values together in the CooperativePsoState record.
    int CompletedIterations, // Receive the completed iterations through the int contract.
    int SubswarmCount, // Use the caller's subswarm count to scope this operation.
    int SubswarmSize, // Use the caller's subswarm size to scope this operation.
    double? ContextFitness); // Receive the context fitness through the double? contract.
