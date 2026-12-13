namespace MetaheuristicsPlatform.Algorithms.CMAES; // Keep the following types in the MetaheuristicsPlatform.Algorithms.CMAES namespace.

/// <summary>Observable state of one completed CMA-ES generation.</summary>
public readonly record struct CmaEsState( // Keep the supplied values together in the CmaEsState record.
    int Generation, // Receive the generation through the int contract.
    int PopulationSize, // Use the caller's population size to scope this operation.
    int ParentCount, // Use the caller's parent count to scope this operation.
    double StepSize, // Use the caller's step size to scope this operation.
    double ConditionNumberEstimate, // Receive the condition number estimate through the double contract.
    double? GenerationBestFitness); // Receive the generation best fitness through the double? contract.
