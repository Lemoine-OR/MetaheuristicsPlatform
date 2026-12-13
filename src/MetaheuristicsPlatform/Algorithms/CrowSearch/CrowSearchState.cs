namespace MetaheuristicsPlatform.Algorithms.CrowSearch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.CrowSearch namespace.

/// <summary>Identifies the algorithm phase reported by a search checkpoint.</summary>
public enum CrowSearchPhase { // Identifies the algorithm phase reported by a search checkpoint.
    /// <summary>Initializes the search state before the main search loop.</summary>
    Initialization = 0, // Initializes the search state before the main search loop.
        /// <summary>Identifies a checkpoint during the main search phase.</summary>
        Search = 1, // Identifies a checkpoint during the main search phase.
    /// <summary>Publishes the state after the current iteration has completed.</summary>
    CompletedIteration = 2 } // Publishes the state after the current iteration has completed.

/// <summary>Captures observables reported at an algorithm checkpoint.</summary>
/// <param name="Iteration">Iteration index recorded at the checkpoint.</param>
/// <param name="Phase">Algorithm phase represented by the checkpoint.</param>
/// <param name="PopulationSize">Number of candidates recorded in the population.</param>
/// <param name="RandomRelocations">Number of candidates relocated by the random branch.</param>
/// <param name="BestMemoryFitness">Best fitness recorded in the candidates&apos; memory, when available.</param>
public readonly record struct CrowSearchState(int Iteration, CrowSearchPhase Phase, int PopulationSize, int RandomRelocations, double? BestMemoryFitness); // Captures observables reported at an algorithm checkpoint.
