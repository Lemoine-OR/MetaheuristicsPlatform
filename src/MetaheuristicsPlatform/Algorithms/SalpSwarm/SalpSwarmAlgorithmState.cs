namespace MetaheuristicsPlatform.Algorithms.SalpSwarm;
/// <summary>Identifies the algorithm phase reported by a search checkpoint.</summary>
public enum SalpSwarmAlgorithmPhase {
    /// <summary>Initializes the search state before the main search loop.</summary>
    Initialization = 0,
        /// <summary>Identifies a checkpoint during the main search phase.</summary>
        Search = 1,
    /// <summary>Publishes the state after the current iteration has completed.</summary>
    CompletedIteration = 2 }
public readonly record struct SalpSwarmAlgorithmState(int Iteration, SalpSwarmAlgorithmPhase Phase, int PopulationSize, double C1, double? FoodFitness);
