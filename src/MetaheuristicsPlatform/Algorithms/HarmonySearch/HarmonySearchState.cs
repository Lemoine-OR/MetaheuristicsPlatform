namespace MetaheuristicsPlatform.Algorithms.HarmonySearch;

/// <summary>Identifies the algorithm phase reported by a search checkpoint.</summary>
public enum HarmonySearchPhase
{
    /// <summary>Initializes the search state before the main search loop.</summary>
    Initialization = 0,
    Improvisation = 1,
    CompletedImprovisation = 2
}

public readonly record struct HarmonySearchState(
    int Iteration,
    HarmonySearchPhase Phase,
    int HarmonyMemorySize,
    int TotalImprovisations,
    bool ReplacedWorstHarmony,
    double HarmonyMemoryConsiderationRate,
    double PitchAdjustmentRate,
    double PitchAdjustmentBandwidth,
    double? MemoryBestFitness,
    double? MemoryWorstFitness);