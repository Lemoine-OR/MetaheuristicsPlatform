namespace MetaheuristicsPlatform.Algorithms.MultiVerseOptimizer;
/// <summary>Identifies the algorithm phase reported by a search checkpoint.</summary>
public enum MultiVerseOptimizerPhase {
    /// <summary>Initializes the search state before the main search loop.</summary>
    Initialization=0,
        /// <summary>Processes white-hole exchange and wormhole motion.</summary>
        WhiteHoleAndWormhole=1,
    /// <summary>Publishes the state after the current iteration has completed.</summary>
    CompletedIteration=2 }
/// <summary>Captures observables reported at an algorithm checkpoint.</summary>
/// <param name="Iteration">Iteration index recorded at the checkpoint.</param>
/// <param name="Phase">Algorithm phase represented by the checkpoint.</param>
/// <param name="WormholeExistenceProbability">Current probability used by the wormhole update.</param>
/// <param name="TravellingDistanceRate">Current scale of the wormhole travelling distance.</param>
/// <param name="BestInflationRate">Best recorded inflation rate, when available.</param>
public readonly record struct MultiVerseOptimizerState(int Iteration, MultiVerseOptimizerPhase Phase, double WormholeExistenceProbability, double TravellingDistanceRate, double? BestInflationRate);
