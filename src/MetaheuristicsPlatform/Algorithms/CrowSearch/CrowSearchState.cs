namespace MetaheuristicsPlatform.Algorithms.CrowSearch;

/// <summary>Identifies the algorithm phase reported by a search checkpoint.</summary>
public enum CrowSearchPhase {
    /// <summary>Initializes the search state before the main search loop.</summary>
    Initialization = 0,
        /// <summary>Identifies a checkpoint during the main search phase.</summary>
        Search = 1,
    /// <summary>Publishes the state after the current iteration has completed.</summary>
    CompletedIteration = 2 }

/// <summary>Captures observables reported at an algorithm checkpoint.</summary>
/// <param name="Iteration">Iteration index recorded at the checkpoint.</param>
/// <param name="Phase">Algorithm phase represented by the checkpoint.</param>
/// <param name="PopulationSize">Number of candidates recorded in the population.</param>
/// <param name="RandomRelocations">Number of candidates relocated by the random branch.</param>
/// <param name="BestMemoryFitness">Best fitness recorded in the candidates&apos; memory, when available.</param>
public readonly record struct CrowSearchState(int Iteration, CrowSearchPhase Phase, int PopulationSize, int RandomRelocations, double? BestMemoryFitness);
