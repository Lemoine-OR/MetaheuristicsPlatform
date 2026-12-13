namespace MetaheuristicsPlatform.Algorithms.EquilibriumOptimizer; // Keep the following types in the MetaheuristicsPlatform.Algorithms.EquilibriumOptimizer namespace.
/// <summary>Identifies the algorithm phase reported by a search checkpoint.</summary>
public enum EquilibriumOptimizerPhase { // Identifies the algorithm phase reported by a search checkpoint.
    /// <summary>Initializes the search state before the main search loop.</summary>
    Initialization=0, // Initializes the search state before the main search loop.
        /// <summary>Identifies a checkpoint during the main search phase.</summary>
        Search=1, // Identifies a checkpoint during the main search phase.
    /// <summary>Publishes the state after the current iteration has completed.</summary>
    CompletedIteration=2 } // Publishes the state after the current iteration has completed.
/// <summary>Snapshot of the associated algorithm at a search checkpoint.</summary>
/// <param name="Iteration">Iteration index recorded at this checkpoint.</param>
/// <param name="Phase">Algorithm phase represented by this checkpoint.</param>
/// <param name="BestFitness">Best fitness recorded at this checkpoint.</param>
public readonly record struct EquilibriumOptimizerState(int Iteration, EquilibriumOptimizerPhase Phase, double? BestFitness); // Snapshot of the associated algorithm at a search checkpoint.
