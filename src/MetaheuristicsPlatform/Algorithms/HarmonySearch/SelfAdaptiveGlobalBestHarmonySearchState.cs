namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>
/// Observable state of Self-Adaptive Global-best Harmony Search.
/// </summary>
public readonly record struct SelfAdaptiveGlobalBestHarmonySearchState( // Keep the supplied values together in the SelfAdaptiveGlobalBestHarmonySearchState record.
    int Iteration, // Receive the iteration through the int contract.
    HarmonySearchPhase Phase, // Receive the phase through the HarmonySearchPhase contract.
    int HarmonyMemorySize, // Use the caller's harmony memory size to scope this operation.
    int TotalImprovisations, // Receive the total improvisations through the int contract.
    bool ReplacedWorstHarmony, // Receive the replaced worst harmony through the bool contract.
    double HarmonyMemoryConsiderationRate, // Receive the harmony memory consideration rate through the double contract.
    double PitchAdjustmentRate, // Receive the pitch adjustment rate through the double contract.
    double MeanHarmonyMemoryConsiderationRate, // Receive the mean harmony memory consideration rate through the double contract.
    double MeanPitchAdjustmentRate, // Receive the mean pitch adjustment rate through the double contract.
    int LearningPeriodPosition, // Receive the learning period position through the int contract.
    int SuccessfulSamplesInCurrentLearningPeriod, // Receive the successful samples in current learning period through the int contract.
    int LearningUpdates, // Receive the learning updates through the int contract.
    int LastCompletedLearningPeriodSuccessfulSamples, // Receive the last completed learning period successful samples through the int contract.
    double MinimumCurrentBandwidth, // Receive the minimum current bandwidth through the double contract.
    double MaximumCurrentBandwidth, // Receive the maximum current bandwidth through the double contract.
    double? MemoryBestFitness, // Receive the memory best fitness through the double? contract.
    double? MemoryWorstFitness); // Receive the memory worst fitness through the double? contract.
