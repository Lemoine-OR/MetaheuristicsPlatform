namespace MetaheuristicsPlatform.Algorithms.LargeNeighborhoodSearch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.LargeNeighborhoodSearch namespace.

/// <summary>Observable state of one Large Neighborhood Search run.</summary>
public readonly record struct LargeNeighborhoodSearchState( // Keep the supplied values together in the LargeNeighborhoodSearchState record.
    int IterationsCompleted, // Receive the iterations completed through the int contract.
    double CurrentObjective, // Receive the current objective through the double contract.
    double BestObjective, // Receive the best objective through the double contract.
    double LastCandidateObjective, // Receive the last candidate objective through the double contract.
    int DestructionSize, // Use the caller's destruction size to scope this operation.
    long DestroyInvocations, // Receive the destroy invocations through the long contract.
    long RepairInvocations, // Receive the repair invocations through the long contract.
    long AcceptedCandidates, // Receive the accepted candidates through the long contract.
    long RejectedCandidates); // Receive the rejected candidates through the long contract.
