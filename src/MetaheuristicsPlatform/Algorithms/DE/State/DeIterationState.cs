namespace MetaheuristicsPlatform.Algorithms.DE.State; // Keep the following types in the MetaheuristicsPlatform.Algorithms.DE.State namespace.

/// <summary>Captures observables reported at an algorithm checkpoint.</summary>
/// <param name="PopulationSize">Number of candidates recorded in the population.</param>
/// <param name="Dimension">Number of coordinates in the candidate representation.</param>
/// <param name="MutationStrategy">Mutation strategy recorded for this iteration.</param>
/// <param name="CrossoverStrategy">Crossover strategy recorded for this iteration.</param>
/// <param name="AcceptedTrials">Number of differential evolution trials accepted by selection.</param>
public readonly record struct DeIterationState( // Keep the supplied values together in the DeIterationState record.
    int PopulationSize, // Number of candidates recorded in the population.
    int Dimension, // Number of coordinates in the candidate representation.
    DeMutationStrategy MutationStrategy, // Mutation strategy recorded for this iteration.
    DeCrossoverStrategy CrossoverStrategy, // Crossover strategy recorded for this iteration.
    int AcceptedTrials) // Number of differential evolution trials accepted by selection.
{ // Keep the implementation and owned state for DeIterationState within this type.
    /// <summary>Fraction of trials accepted in the recorded population, or zero when it is empty.</summary>
    public double AcceptanceRatio => // Expose the acceptance ratio through this member.
        PopulationSize == 0 // Resolve the value returned as the acceptance ratio.
            ? 0.0 // Use this value when the preceding condition holds.
            : (double)AcceptedTrials / // Use this alternative when the preceding condition fails.
              PopulationSize; // Use this denominator to scale the numerator.
} // End the scope of the members that make up DeIterationState.