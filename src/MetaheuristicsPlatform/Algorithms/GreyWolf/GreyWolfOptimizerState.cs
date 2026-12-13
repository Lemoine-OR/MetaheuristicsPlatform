namespace MetaheuristicsPlatform.Algorithms.GreyWolf; // Keep the following types in the MetaheuristicsPlatform.Algorithms.GreyWolf namespace.

/// <summary>Identifies the algorithm phase reported by a search checkpoint.</summary>
public enum GreyWolfOptimizerPhase // Identifies the algorithm phase reported by a search checkpoint.
{ // Group the supported values of GreyWolfOptimizerPhase.
    /// <summary>Initializes the search state before the main search loop.</summary>
    Initialization = 0, // Initializes the search state before the main search loop.
    /// <summary>Identifies a checkpoint during the main search phase.</summary>
    Search = 1, // Identifies a checkpoint during the main search phase.
    /// <summary>Publishes the state after the current iteration has completed.</summary>
    CompletedIteration = 2 // Publishes the state after the current iteration has completed.
} // Close the set of named values used by this enumeration.

/// <summary>Captures observables reported at an algorithm checkpoint.</summary>
/// <param name="Iteration">Iteration index recorded at the checkpoint.</param>
/// <param name="Phase">Algorithm phase represented by the checkpoint.</param>
/// <param name="PopulationSize">Number of candidates recorded in the population.</param>
/// <param name="A">Current value of the algorithm&apos;s control coefficient A.</param>
/// <param name="AlphaFitness">Fitness of the alpha guide, when available.</param>
/// <param name="BetaFitness">Fitness of the beta guide, when available.</param>
/// <param name="DeltaFitness">Fitness of the delta guide, when available.</param>
public readonly record struct GreyWolfOptimizerState( // Keep the supplied values together in the GreyWolfOptimizerState record.
    int Iteration, GreyWolfOptimizerPhase Phase, int PopulationSize, double A, double? AlphaFitness, double? BetaFitness, double? DeltaFitness); // Iteration index recorded at the checkpoint.
