namespace MetaheuristicsPlatform.Algorithms.SalpSwarm; // Keep the following types in the MetaheuristicsPlatform.Algorithms.SalpSwarm namespace.
/// <summary>Identifies the algorithm phase reported by a search checkpoint.</summary>
public enum SalpSwarmAlgorithmPhase { // Identifies the algorithm phase reported by a search checkpoint.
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
/// <param name="C1">Current leader movement coefficient in the salp update.</param>
/// <param name="FoodFitness">Fitness of the food-source guide, when available.</param>
public readonly record struct SalpSwarmAlgorithmState(int Iteration, SalpSwarmAlgorithmPhase Phase, int PopulationSize, double C1, double? FoodFitness); // Captures observables reported at an algorithm checkpoint.
