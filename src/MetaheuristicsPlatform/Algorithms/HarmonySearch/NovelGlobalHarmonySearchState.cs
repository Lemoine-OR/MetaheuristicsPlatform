namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>
/// Observable state of Novel Global Harmony Search.
/// </summary>
public readonly record struct NovelGlobalHarmonySearchState(
    int Iteration,
    HarmonySearchPhase Phase,
    int HarmonyMemorySize, // Use the caller's harmony memory size to scope this operation.
    int TotalImprovisations,
    double MutationProbability,
    int MutatedCoordinateCount, // Use the caller's mutated coordinate count to scope this operation.
    bool UnconditionallyReplacedWorstHarmony,
    bool CandidateWasStrictlyBetterThanReplacedWorst,
    double? CandidateFitness,
    double? ReplacedWorstFitness,
    double? MemoryBestFitness,
    double? MemoryWorstFitness);
