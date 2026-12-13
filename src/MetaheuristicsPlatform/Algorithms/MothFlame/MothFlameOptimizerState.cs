namespace MetaheuristicsPlatform.Algorithms.MothFlame;
/// <summary>Identifies the algorithm phase reported by a search checkpoint.</summary>
public enum MothFlameOptimizerPhase {
    /// <summary>Initializes the search state before the main search loop.</summary>
    Initialization = 0,
        /// <summary>Identifies a checkpoint during the main search phase.</summary>
        Search = 1,
    /// <summary>Publishes the state after the current iteration has completed.</summary>
    CompletedIteration = 2 }
public readonly record struct MothFlameOptimizerState(int Iteration, MothFlameOptimizerPhase Phase, int PopulationSize, int FlameCount, double A, double? BestFlameFitness);
