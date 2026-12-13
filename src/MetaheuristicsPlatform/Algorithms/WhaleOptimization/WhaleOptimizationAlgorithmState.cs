namespace MetaheuristicsPlatform.Algorithms.WhaleOptimization; // Keep the following types in the MetaheuristicsPlatform.Algorithms.WhaleOptimization namespace.
/// <summary>Identifies the algorithm phase reported by a search checkpoint.</summary>
public enum WhaleOptimizationAlgorithmPhase { // Identifies the algorithm phase reported by a search checkpoint.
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
/// <param name="A">Current value of the algorithm&apos;s control coefficient A.</param>
/// <param name="BestFitness">Best fitness recorded at the checkpoint.</param>
public readonly record struct WhaleOptimizationAlgorithmState(int Iteration, WhaleOptimizationAlgorithmPhase Phase, int PopulationSize, double A, double? BestFitness); // Captures observables reported at an algorithm checkpoint.
