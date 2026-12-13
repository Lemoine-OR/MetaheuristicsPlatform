namespace MetaheuristicsPlatform.Algorithms.FlowerPollination; // Keep the following types in the MetaheuristicsPlatform.Algorithms.FlowerPollination namespace.

/// <summary>Identifies the algorithm phase reported by a search checkpoint.</summary>
public enum FlowerPollinationPhase // Identifies the algorithm phase reported by a search checkpoint.
{ // Group the supported values of FlowerPollinationPhase.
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
/// <param name="GlobalPollinations">Number of global-pollination proposals in the iteration.</param>
/// <param name="LocalPollinations">Number of local-pollination proposals in the iteration.</param>
/// <param name="IterationBestFitness">Best fitness recorded for this iteration, when available.</param>
public readonly record struct FlowerPollinationState( // Keep the supplied values together in the FlowerPollinationState record.
    int Iteration, FlowerPollinationPhase Phase, int PopulationSize, int GlobalPollinations, int LocalPollinations, double? IterationBestFitness); // Iteration index recorded at the checkpoint.
