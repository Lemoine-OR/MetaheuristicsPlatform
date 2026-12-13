namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>
/// Observable state of Global-best Harmony Search.
/// </summary>
/// <remarks>
/// GHS has no bandwidth parameter. A dedicated state type avoids representing an absent
/// scientific parameter as a numerical zero in the public runtime state.
/// </remarks>
public readonly record struct GlobalBestHarmonySearchState( // Keep the supplied values together in the GlobalBestHarmonySearchState record.
    int Iteration, // Receive the iteration through the int contract.
    HarmonySearchPhase Phase, // Receive the phase through the HarmonySearchPhase contract.
    int HarmonyMemorySize, // Use the caller's harmony memory size to scope this operation.
    int TotalImprovisations, // Receive the total improvisations through the int contract.
    bool ReplacedWorstHarmony, // Receive the replaced worst harmony through the bool contract.
    double HarmonyMemoryConsiderationRate, // Receive the harmony memory consideration rate through the double contract.
    double PitchAdjustmentRate, // Receive the pitch adjustment rate through the double contract.
    double? MemoryBestFitness, // Receive the memory best fitness through the double? contract.
    double? MemoryWorstFitness); // Receive the memory worst fitness through the double? contract.
