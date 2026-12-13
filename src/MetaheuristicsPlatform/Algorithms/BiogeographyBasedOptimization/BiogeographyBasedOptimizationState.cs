namespace MetaheuristicsPlatform.Algorithms.BiogeographyBasedOptimization;

/// <summary>Identifies the algorithm phase reported by a search checkpoint.</summary>
public enum BiogeographyBasedOptimizationPhase
{
    /// <summary>Initializes the search state before the main search loop.</summary>
    Initialization = 0,
    /// <summary>Identifies a checkpoint during the main search phase.</summary>
    Search = 1,
    /// <summary>Publishes the state after the current iteration has completed.</summary>
    CompletedIteration = 2
}

/// <summary>Captures observables reported at an algorithm checkpoint.</summary>
/// <param name="Iteration">Iteration index recorded at the checkpoint.</param>
/// <param name="Phase">Algorithm phase represented by the checkpoint.</param>
/// <param name="PopulationSize">Number of candidates recorded in the population.</param>
/// <param name="MigrationEvents">Number of migration events counted in the iteration.</param>
/// <param name="MutationEvents">Number of mutation events counted in the iteration.</param>
/// <param name="IterationBestFitness">Best fitness recorded for this iteration, when available.</param>
public readonly record struct BiogeographyBasedOptimizationState(
    int Iteration, BiogeographyBasedOptimizationPhase Phase, int PopulationSize, int MigrationEvents, int MutationEvents, double? IterationBestFitness);
