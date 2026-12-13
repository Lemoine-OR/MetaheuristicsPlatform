namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>
/// Observable state of iteration-dependent Advanced PSF-HS.
/// </summary>
public readonly record struct AdvancedParameterSettingFreeHarmonySearchIterationState( // Keep the supplied values together in the AdvancedParameterSettingFreeHarmonySearchIterationState record.
    int Iteration, // Receive the iteration through the int contract.
    HarmonySearchPhase Phase, // Receive the phase through the HarmonySearchPhase contract.
    int HarmonyMemorySize, // Use the caller's harmony memory size to scope this operation.
    int TotalImprovisations, // Receive the total improvisations through the int contract.
    double HarmonyMemoryConsiderationRate, // Receive the harmony memory consideration rate through the double contract.
    double PitchAdjustmentRate, // Receive the pitch adjustment rate through the double contract.
    double MinimumPitchAdjustmentBandwidth, // Receive the minimum pitch adjustment bandwidth through the double contract.
    double MaximumPitchAdjustmentBandwidth, // Receive the maximum pitch adjustment bandwidth through the double contract.
    bool ReplacedWorstHarmony, // Receive the replaced worst harmony through the bool contract.
    double? MemoryBestFitness, // Receive the memory best fitness through the double? contract.
    double? MemoryWorstFitness); // Receive the memory worst fitness through the double? contract.
