namespace MetaheuristicsPlatform.Algorithms.Memetic;

/// <summary>Observable state of the GA-backed memetic execution.</summary>
public readonly record struct MemeticAlgorithmState(
    int Generation,
    int PopulationCount, // Use the caller's population count to scope this operation.
    long OffspringEvaluated,
    long ParentSelections,
    long CrossoverEvents,
    long MutationEvents,
    int EliteCount, // Use the caller's elite count to scope this operation.
    long LocalSearchInvocations,
    long SuccessfulLocalSearches,
    long AcceptedLocalSearchMoves,
    double CumulativeLocalSearchGain,
    int ConsecutiveNonImprovingGenerations,
    double LastLocalSearchProbability,
    MemeticLearningMode LearningMode)
{ // Keep the implementation and owned state for MemeticAlgorithmState within this type.
    /// <summary>The proportion of local-search attempts that improved their candidates.</summary>
    public double LocalSearchSuccessRate =>
        LocalSearchInvocations == 0
            ? 0.0
            : (double)SuccessfulLocalSearches /
              LocalSearchInvocations;
} // End the scope of the members that make up MemeticAlgorithmState.
