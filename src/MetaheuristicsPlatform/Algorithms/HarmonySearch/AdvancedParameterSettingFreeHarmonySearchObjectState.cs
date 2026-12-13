namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>
/// Observable state of object-dependent Advanced PSF-HS.
/// </summary>
public readonly record struct AdvancedParameterSettingFreeHarmonySearchObjectState( // Keep the supplied values together in the AdvancedParameterSettingFreeHarmonySearchObjectState record.
    int Iteration, // Receive the iteration through the int contract.
    HarmonySearchPhase Phase, // Receive the phase through the HarmonySearchPhase contract.
    bool IsRehearsal, // Receive the is rehearsal through the bool contract.
    int HarmonyMemorySize, // Use the caller's harmony memory size to scope this operation.
    int TotalImprovisations, // Receive the total improvisations through the int contract.
    int CompletedAdaptiveBandwidthBlocks, // Receive the completed adaptive bandwidth blocks through the int contract.
    double TargetObjective, // Receive the target objective through the double contract.
    double HarmonyMemoryConsiderationRate, // Receive the harmony memory consideration rate through the double contract.
    double PitchAdjustmentRate, // Receive the pitch adjustment rate through the double contract.
    double CurrentHarmonyMemoryMean, // Receive the current harmony memory mean through the double contract.
    double? LossStart, // Receive the loss start through the double? contract.
    double CurrentBandwidthFractionOfRange, // Receive the current bandwidth fraction of range through the double contract.
    bool ReplacedWorstHarmony, // Receive the replaced worst harmony through the bool contract.
    double? MemoryBestFitness, // Receive the memory best fitness through the double? contract.
    double? MemoryWorstFitness); // Receive the memory worst fitness through the double? contract.
