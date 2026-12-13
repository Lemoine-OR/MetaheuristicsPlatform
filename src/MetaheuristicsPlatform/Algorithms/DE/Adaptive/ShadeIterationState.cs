namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive;

/// <summary>Captures observables reported at an algorithm checkpoint.</summary>
/// <param name="PopulationSize">Number of candidates recorded in the population.</param>
/// <param name="Dimension">Number of coordinates in the candidate representation.</param>
/// <param name="SuccessfulTrials">Number of trials classified as successful.</param>
/// <param name="ArchiveCount">Current number of entries retained in the archive.</param>
/// <param name="MemoryPosition">Current index in the adaptation memory.</param>
/// <param name="MeanMemoryDifferentialWeight">Mean differential weight in adaptation memory.</param>
/// <param name="MeanMemoryCrossoverProbability">Mean crossover probability in adaptation memory.</param>
public readonly record struct ShadeIterationState(
    int PopulationSize,
    int Dimension,
    int SuccessfulTrials,
    int ArchiveCount,
    int MemoryPosition,
    double MeanMemoryDifferentialWeight,
    double MeanMemoryCrossoverProbability)
{
    /// <summary>Fraction of trials classified as successful.</summary>
    public double SuccessRatio =>
        PopulationSize == 0
            ? 0.0
            : (double)SuccessfulTrials /
              PopulationSize;
}