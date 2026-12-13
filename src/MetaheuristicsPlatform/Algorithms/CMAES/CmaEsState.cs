namespace MetaheuristicsPlatform.Algorithms.CMAES;

/// <summary>Observable state of one completed CMA-ES generation.</summary>
public readonly record struct CmaEsState(
    int Generation,
    int PopulationSize, // Use the caller's population size to scope this operation.
    int ParentCount, // Use the caller's parent count to scope this operation.
    double StepSize, // Use the caller's step size to scope this operation.
    double ConditionNumberEstimate,
    double? GenerationBestFitness);
