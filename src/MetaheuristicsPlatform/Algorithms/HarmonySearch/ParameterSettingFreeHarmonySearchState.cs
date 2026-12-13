namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>
/// Operation type recorded by the PSF-HS Operation Type Matrix (OTM).
/// </summary>
public enum ParameterSettingFreeHarmonySearchOperationType
{ // Group the supported values of ParameterSettingFreeHarmonySearchOperationType.
    /// <summary>Chooses a coordinate using the random sampling operation.</summary>
    RandomSelection = 0, // Chooses a coordinate using the random sampling operation.
    /// <summary>Selects a value from harmony memory.</summary>
    MemoryConsideration = 1, // Selects a value from harmony memory.
    /// <summary>Uses the pitch adjustment operation.</summary>
    PitchAdjustment = 2 // Uses the pitch adjustment operation.
} // Close the set of named values used by this enumeration.

/// <summary>
/// Execution stage of Parameter-Setting-Free Harmony Search.
/// </summary>
public enum ParameterSettingFreeHarmonySearchStage
{ // Group the supported values of ParameterSettingFreeHarmonySearchStage.
    /// <summary>Collects tuning information using randomized choices.</summary>
    RandomTuning = 0, // Collects tuning information using randomized choices.
    /// <summary>Collects or uses rehearsal information before performance.</summary>
    Rehearsal = 1, // Collects or uses rehearsal information before performance.
    /// <summary>Uses the performance stage of the configured search schedule.</summary>
    Performance = 2 // Uses the performance stage of the configured search schedule.
} // Close the set of named values used by this enumeration.

/// <summary>
/// Observable state of Parameter-Setting-Free Harmony Search.
/// </summary>
public readonly record struct ParameterSettingFreeHarmonySearchState(
    int Iteration,
    HarmonySearchPhase Phase,
    ParameterSettingFreeHarmonySearchStage Stage,
    int HarmonyMemorySize, // Use the caller's harmony memory size to scope this operation.
    int TotalImprovisations,
    int RehearsalImprovisations,
    int RandomOperationCount, // Use the caller's random operation count to scope this operation.
    int MemoryOperationCount, // Use the caller's memory operation count to scope this operation.
    int PitchOperationCount, // Use the caller's pitch operation count to scope this operation.
    double MinimumHarmonyMemoryConsiderationRate,
    double MaximumHarmonyMemoryConsiderationRate,
    double MinimumPitchAdjustmentRate,
    double MaximumPitchAdjustmentRate,
    bool ReplacedWorstHarmony,
    double? MemoryBestFitness,
    double? MemoryWorstFitness);
