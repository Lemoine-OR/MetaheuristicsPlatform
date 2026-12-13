namespace MetaheuristicsPlatform.Algorithms.MultiVerseOptimizer;
/// <summary>Identifies the algorithm phase reported by a search checkpoint.</summary>
public enum MultiVerseOptimizerPhase {
    /// <summary>Initializes the search state before the main search loop.</summary>
    Initialization=0, WhiteHoleAndWormhole=1,
    /// <summary>Publishes the state after the current iteration has completed.</summary>
    CompletedIteration=2 }
public readonly record struct MultiVerseOptimizerState(int Iteration, MultiVerseOptimizerPhase Phase, double WormholeExistenceProbability, double TravellingDistanceRate, double? BestInflationRate);
