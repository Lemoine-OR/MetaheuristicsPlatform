namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>Captures observables reported at an algorithm checkpoint.</summary>
/// <param name="PopulationSize">Number of candidates recorded in the population.</param>
/// <param name="Dimension">Number of coordinates in the candidate representation.</param>
/// <param name="AcceptedTrials">Number of differential evolution trials accepted by selection.</param>
/// <param name="MeanDifferentialWeight">Mean differential weight recorded for the iteration.</param>
/// <param name="MeanCrossoverProbability">Mean crossover probability recorded for the iteration.</param>
public readonly record struct JdeIterationState( // Keep the supplied values together in the JdeIterationState record.
    int PopulationSize, // Number of candidates recorded in the population.
    int Dimension, // Number of coordinates in the candidate representation.
    int AcceptedTrials, // Number of differential evolution trials accepted by selection.
    double MeanDifferentialWeight, // Mean differential weight recorded for the iteration.
    double MeanCrossoverProbability) // Mean crossover probability recorded for the iteration.
{ // Keep the implementation and owned state for JdeIterationState within this type.
    /// <summary>Fraction of trials accepted in the recorded population, or zero when it is empty.</summary>
    public double AcceptanceRatio => // Expose the acceptance ratio through this member.
        PopulationSize == 0 // Resolve the value returned as the acceptance ratio.
            ? 0.0 // Use this value when the preceding condition holds.
            : (double)AcceptedTrials / // Use this alternative when the preceding condition fails.
              PopulationSize; // Use this denominator to scale the numerator.
} // End the scope of the members that make up JdeIterationState.