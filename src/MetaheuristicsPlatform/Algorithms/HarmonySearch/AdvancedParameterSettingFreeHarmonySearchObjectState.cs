namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>
/// Observable state of object-dependent Advanced PSF-HS.
/// </summary>
public readonly record struct AdvancedParameterSettingFreeHarmonySearchObjectState(
    int Iteration,
    HarmonySearchPhase Phase,
    bool IsRehearsal,
    int HarmonyMemorySize, // Use the caller's harmony memory size to scope this operation.
    int TotalImprovisations,
    int CompletedAdaptiveBandwidthBlocks,
    double TargetObjective,
    double HarmonyMemoryConsiderationRate,
    double PitchAdjustmentRate,
    double CurrentHarmonyMemoryMean,
    double? LossStart,
    double CurrentBandwidthFractionOfRange,
    bool ReplacedWorstHarmony,
    double? MemoryBestFitness,
    double? MemoryWorstFitness);
