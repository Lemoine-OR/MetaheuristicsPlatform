namespace MetaheuristicsPlatform.Algorithms.CuckooSearch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.CuckooSearch namespace.

/// <summary>Identifies the algorithm phase reported by a search checkpoint.</summary>
public enum CuckooSearchPhase // Identifies the algorithm phase reported by a search checkpoint.
{ // Group the supported values of CuckooSearchPhase.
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
/// <param name="NestCount">Number of nests represented by the state.</param>
/// <param name="LevyFlights">Number of Lévy-flight proposals recorded in the iteration.</param>
/// <param name="AbandonedNests">Number of nests abandoned in the iteration.</param>
/// <param name="IterationBestFitness">Best fitness recorded for this iteration, when available.</param>
public readonly record struct CuckooSearchState( // Keep the supplied values together in the CuckooSearchState record.
    int Iteration, CuckooSearchPhase Phase, int NestCount, int LevyFlights, int AbandonedNests, double? IterationBestFitness); // Iteration index recorded at the checkpoint.
