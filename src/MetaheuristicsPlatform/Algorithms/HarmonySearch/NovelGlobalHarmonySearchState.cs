namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>
/// Observable state of Novel Global Harmony Search.
/// </summary>
public readonly record struct NovelGlobalHarmonySearchState( // Keep the supplied values together in the NovelGlobalHarmonySearchState record.
    int Iteration, // Receive the iteration through the int contract.
    HarmonySearchPhase Phase, // Receive the phase through the HarmonySearchPhase contract.
    int HarmonyMemorySize, // Use the caller's harmony memory size to scope this operation.
    int TotalImprovisations, // Receive the total improvisations through the int contract.
    double MutationProbability, // Receive the mutation probability through the double contract.
    int MutatedCoordinateCount, // Use the caller's mutated coordinate count to scope this operation.
    bool UnconditionallyReplacedWorstHarmony, // Receive the unconditionally replaced worst harmony through the bool contract.
    bool CandidateWasStrictlyBetterThanReplacedWorst, // Receive the candidate was strictly better than replaced worst through the bool contract.
    double? CandidateFitness, // Receive the candidate fitness through the double? contract.
    double? ReplacedWorstFitness, // Receive the replaced worst fitness through the double? contract.
    double? MemoryBestFitness, // Receive the memory best fitness through the double? contract.
    double? MemoryWorstFitness); // Receive the memory worst fitness through the double? contract.
