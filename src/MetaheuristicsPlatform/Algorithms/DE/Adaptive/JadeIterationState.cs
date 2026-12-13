namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive;

/// <summary>Snapshot of the associated algorithm at a search checkpoint.</summary>
/// <param name="PopulationSize">Number of candidates recorded in the population at this checkpoint.</param>
/// <param name="Dimension">Number of coordinates in the candidate representation.</param>
/// <param name="SuccessfulTrials">Number of successful trial candidates.</param>
/// <param name="ArchiveCount">Number of entries retained in the archive.</param>
/// <param name="MeanDifferentialWeight">Mean differential weight recorded by the adaptation policy.</param>
/// <param name="MeanCrossoverProbability">Mean crossover probability recorded by the adaptation policy.</param>
public readonly record struct JadeIterationState(
    int PopulationSize,
    int Dimension,
    int SuccessfulTrials,
    int ArchiveCount,
    double MeanDifferentialWeight,
    double MeanCrossoverProbability)
{
    /// <summary>Fraction of trials classified as successful.</summary>
    public double SuccessRatio =>
        PopulationSize == 0
            ? 0.0
            : (double)SuccessfulTrials /
              PopulationSize;
}