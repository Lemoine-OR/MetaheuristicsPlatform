namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>
/// Observable state of iteration-dependent Advanced PSF-HS.
/// </summary>
public readonly record struct AdvancedParameterSettingFreeHarmonySearchIterationState(
    int Iteration,
    HarmonySearchPhase Phase,
    int HarmonyMemorySize, // Use the caller's harmony memory size to scope this operation.
    int TotalImprovisations,
    double HarmonyMemoryConsiderationRate,
    double PitchAdjustmentRate,
    double MinimumPitchAdjustmentBandwidth,
    double MaximumPitchAdjustmentBandwidth,
    bool ReplacedWorstHarmony,
    double? MemoryBestFitness,
    double? MemoryWorstFitness);
