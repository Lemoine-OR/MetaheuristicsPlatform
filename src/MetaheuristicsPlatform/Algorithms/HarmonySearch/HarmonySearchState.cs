namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>Identifies the algorithm phase reported by a search checkpoint.</summary>
public enum HarmonySearchPhase // Identifies the algorithm phase reported by a search checkpoint.
{ // Group the supported values of HarmonySearchPhase.
    /// <summary>Initializes the search state before the main search loop.</summary>
    Initialization = 0, // Initializes the search state before the main search loop.
    /// <summary>Constructs a candidate harmony.</summary>
    Improvisation = 1, // Constructs a candidate harmony.
    /// <summary>Reports the state after one harmony has been improvised.</summary>
    CompletedImprovisation = 2 // Reports the state after one harmony has been improvised.
} // Close the set of named values used by this enumeration.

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
public readonly record struct HarmonySearchState( // Keep the supplied values together in the HarmonySearchState record.
    int Iteration, // Iteration index recorded at the checkpoint.
    HarmonySearchPhase Phase, // Algorithm phase represented by the checkpoint.
    int HarmonyMemorySize, // Number of harmonies represented by the memory.
    int TotalImprovisations, // Number of harmony improvisations recorded so far.
    bool ReplacedWorstHarmony, // Whether the new harmony replaced the worst memory entry.
    double HarmonyMemoryConsiderationRate, // Memory consideration rate reported for the current search state.
    double PitchAdjustmentRate, // Pitch-adjustment rate reported for the current search state.
    double PitchAdjustmentBandwidth, // Pitch-adjustment bandwidth reported for the current search state.
    double? MemoryBestFitness, // Best fitness in harmony memory, when available.
    double? MemoryWorstFitness); // Worst fitness in harmony memory, when available.