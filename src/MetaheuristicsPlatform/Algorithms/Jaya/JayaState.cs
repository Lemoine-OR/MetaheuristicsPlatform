namespace MetaheuristicsPlatform.Algorithms.Jaya;

/// <summary>Identifies the algorithm phase reported by a search checkpoint.</summary>
public enum JayaPhase {
    /// <summary>Initializes the search state before the main search loop.</summary>
    Initialization = 0,
        /// <summary>Identifies a checkpoint during the main search phase.</summary>
        Search = 1,
    /// <summary>Publishes the state after the current iteration has completed.</summary>
    CompletedIteration = 2 }

public readonly record struct JayaState(int Iteration, JayaPhase Phase, int PopulationSize, double? BestFitness, double? WorstFitness);
