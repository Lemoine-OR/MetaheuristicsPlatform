namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>Snapshot of the associated algorithm at a search checkpoint.</summary>
/// <param name="PopulationSize">Number of candidates recorded in the population at this checkpoint.</param>
/// <param name="Dimension">Number of coordinates in the candidate representation.</param>
/// <param name="SuccessfulTrials">Number of successful trial candidates.</param>
/// <param name="ArchiveCount">Number of entries retained in the archive.</param>
/// <param name="MeanDifferentialWeight">Mean differential weight recorded by the adaptation policy.</param>
/// <param name="MeanCrossoverProbability">Mean crossover probability recorded by the adaptation policy.</param>
public readonly record struct JadeIterationState( // Keep the supplied values together in the JadeIterationState record.
    int PopulationSize, // Number of candidates recorded in the population at this checkpoint.
    int Dimension, // Number of coordinates in the candidate representation.
    int SuccessfulTrials, // Number of successful trial candidates.
    int ArchiveCount, // Number of entries retained in the archive.
    double MeanDifferentialWeight, // Mean differential weight recorded by the adaptation policy.
    double MeanCrossoverProbability) // Mean crossover probability recorded by the adaptation policy.
{ // Keep the implementation and owned state for JadeIterationState within this type.
    /// <summary>Fraction of trials classified as successful.</summary>
    public double SuccessRatio => // Expose the success ratio through this member.
        PopulationSize == 0 // Resolve the value returned as the success ratio.
            ? 0.0 // Use this value when the preceding condition holds.
            : (double)SuccessfulTrials / // Use this alternative when the preceding condition fails.
              PopulationSize; // Use this denominator to scale the numerator.
} // End the scope of the members that make up JadeIterationState.