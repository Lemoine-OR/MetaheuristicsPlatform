namespace MetaheuristicsPlatform.Algorithms.HarmonySearch;

/// <summary>Identifies the algorithm phase reported by a search checkpoint.</summary>
public enum HarmonySearchPhase
{
    /// <summary>Initializes the search state before the main search loop.</summary>
    Initialization = 0,
    /// <summary>Constructs a candidate harmony.</summary>
    Improvisation = 1,
    /// <summary>Reports the state after one harmony has been improvised.</summary>
    CompletedImprovisation = 2
}

/// <summary>Captures observables reported at an algorithm checkpoint.</summary>
/// <param name="Iteration">Iteration index recorded at the checkpoint.</param>
/// <param name="Phase">Algorithm phase represented by the checkpoint.</param>
/// <param name="HarmonyMemorySize">Number of harmonies represented by the memory.</param>
/// <param name="TotalImprovisations">Number of harmony improvisations recorded so far.</param>
/// <param name="ReplacedWorstHarmony">Whether the new harmony replaced the worst memory entry.</param>
/// <param name="HarmonyMemoryConsiderationRate">Memory consideration rate reported for the current search state.</param>
/// <param name="PitchAdjustmentRate">Pitch-adjustment rate reported for the current search state.</param>
/// <param name="PitchAdjustmentBandwidth">Pitch-adjustment bandwidth reported for the current search state.</param>
/// <param name="MemoryBestFitness">Best fitness in harmony memory, when available.</param>
/// <param name="MemoryWorstFitness">Worst fitness in harmony memory, when available.</param>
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