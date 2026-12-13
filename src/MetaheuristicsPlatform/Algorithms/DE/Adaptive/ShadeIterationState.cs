namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>Captures observables reported at an algorithm checkpoint.</summary>
/// <param name="PopulationSize">Number of candidates recorded in the population.</param>
/// <param name="Dimension">Number of coordinates in the candidate representation.</param>
/// <param name="SuccessfulTrials">Number of trials classified as successful.</param>
/// <param name="ArchiveCount">Current number of entries retained in the archive.</param>
/// <param name="MemoryPosition">Current index in the adaptation memory.</param>
/// <param name="MeanMemoryDifferentialWeight">Mean differential weight in adaptation memory.</param>
/// <param name="MeanMemoryCrossoverProbability">Mean crossover probability in adaptation memory.</param>
public readonly record struct ShadeIterationState( // Keep the supplied values together in the ShadeIterationState record.
    int PopulationSize, // Number of candidates recorded in the population.
    int Dimension, // Number of coordinates in the candidate representation.
    int SuccessfulTrials, // Number of trials classified as successful.
    int ArchiveCount, // Current number of entries retained in the archive.
    int MemoryPosition, // Current index in the adaptation memory.
    double MeanMemoryDifferentialWeight, // Mean differential weight in adaptation memory.
    double MeanMemoryCrossoverProbability) // Mean crossover probability in adaptation memory.
{ // Keep the implementation and owned state for ShadeIterationState within this type.
    /// <summary>Fraction of trials classified as successful.</summary>
    public double SuccessRatio => // Expose the success ratio through this member.
        PopulationSize == 0 // Resolve the value returned as the success ratio.
            ? 0.0 // Use this value when the preceding condition holds.
            : (double)SuccessfulTrials / // Use this alternative when the preceding condition fails.
              PopulationSize; // Use this denominator to scale the numerator.
} // End the scope of the members that make up ShadeIterationState.