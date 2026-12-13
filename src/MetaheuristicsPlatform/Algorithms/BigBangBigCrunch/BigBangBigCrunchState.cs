namespace MetaheuristicsPlatform.Algorithms.BigBangBigCrunch;

/// <summary>Identifies the algorithm phase reported by a search checkpoint.</summary>
public enum BigBangBigCrunchPhase {
    /// <summary>Initializes the search state before the main search loop.</summary>
    Initialization = 0, BigBang = 1,
    /// <summary>Publishes the state after the current iteration has completed.</summary>
    CompletedIteration = 2 }

public readonly record struct BigBangBigCrunchState(int Iteration, BigBangBigCrunchPhase Phase, int PopulationSize, double RadiusFactor, double? RepresentativeFitness);
