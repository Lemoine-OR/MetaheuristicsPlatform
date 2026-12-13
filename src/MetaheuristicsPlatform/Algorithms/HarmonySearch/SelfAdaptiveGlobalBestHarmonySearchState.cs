namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>
/// Observable state of Self-Adaptive Global-best Harmony Search.
/// </summary>
public readonly record struct SelfAdaptiveGlobalBestHarmonySearchState(
    int Iteration,
    HarmonySearchPhase Phase,
    int HarmonyMemorySize, // Use the caller's harmony memory size to scope this operation.
    int TotalImprovisations,
    bool ReplacedWorstHarmony,
    double HarmonyMemoryConsiderationRate,
    double PitchAdjustmentRate,
    double MeanHarmonyMemoryConsiderationRate,
    double MeanPitchAdjustmentRate,
    int LearningPeriodPosition,
    int SuccessfulSamplesInCurrentLearningPeriod,
    int LearningUpdates,
    int LastCompletedLearningPeriodSuccessfulSamples,
    double MinimumCurrentBandwidth,
    double MaximumCurrentBandwidth,
    double? MemoryBestFitness,
    double? MemoryWorstFitness);
