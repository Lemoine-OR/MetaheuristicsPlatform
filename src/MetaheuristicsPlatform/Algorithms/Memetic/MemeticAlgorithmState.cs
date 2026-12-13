namespace MetaheuristicsPlatform.Algorithms.Memetic; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Memetic namespace.

/// <summary>Observable state of the GA-backed memetic execution.</summary>
public readonly record struct MemeticAlgorithmState( // Keep the supplied values together in the MemeticAlgorithmState record.
    int Generation, // Receive the generation through the int contract.
    int PopulationCount, // Use the caller's population count to scope this operation.
    long OffspringEvaluated, // Receive the offspring evaluated through the long contract.
    long ParentSelections, // Receive the parent selections through the long contract.
    long CrossoverEvents, // Receive the crossover events through the long contract.
    long MutationEvents, // Receive the mutation events through the long contract.
    int EliteCount, // Use the caller's elite count to scope this operation.
    long LocalSearchInvocations, // Receive the local search invocations through the long contract.
    long SuccessfulLocalSearches, // Receive the successful local searches through the long contract.
    long AcceptedLocalSearchMoves, // Receive the accepted local search moves through the long contract.
    double CumulativeLocalSearchGain, // Receive the cumulative local search gain through the double contract.
    int ConsecutiveNonImprovingGenerations, // Receive the consecutive non improving generations through the int contract.
    double LastLocalSearchProbability, // Receive the last local search probability through the double contract.
    MemeticLearningMode LearningMode) // Receive the learning mode through the MemeticLearningMode contract.
{ // Keep the implementation and owned state for MemeticAlgorithmState within this type.
    /// <summary>The proportion of local-search attempts that improved their candidates.</summary>
    public double LocalSearchSuccessRate => // Expose the local search success rate through this member.
        LocalSearchInvocations == 0 // Resolve the value returned as the local search success rate.
            ? 0.0 // Use this value when the preceding condition holds.
            : (double)SuccessfulLocalSearches / // Use this alternative when the preceding condition fails.
              LocalSearchInvocations; // Use this denominator to scale the numerator.
} // End the scope of the members that make up MemeticAlgorithmState.
