namespace MetaheuristicsPlatform.Algorithms.BlackHole;
/// <summary>Identifies the algorithm phase reported by a search checkpoint.</summary>
public enum BlackHolePhase {
    /// <summary>Initializes the search state before the main search loop.</summary>
    Initialization=0, Attraction=1, EventHorizon=2,
    /// <summary>Publishes the state after the current iteration has completed.</summary>
    CompletedIteration=3 }
public readonly record struct BlackHoleState(int Iteration, BlackHolePhase Phase, int PopulationSize, double? BlackHoleFitness, double? EventHorizonRadius);
