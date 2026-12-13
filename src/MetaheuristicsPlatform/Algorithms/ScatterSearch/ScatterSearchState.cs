namespace MetaheuristicsPlatform.Algorithms.ScatterSearch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.ScatterSearch namespace.

/// <summary>Algorithm-specific state exposed through the common OptimizationContext.</summary>
public sealed record ScatterSearchState( // Keep the supplied values together in the ScatterSearchState record.
    int IterationsCompleted, // Receive the iterations completed through the int contract.
    int DiversificationSolutionsEvaluated, // Receive the diversification solutions evaluated through the int contract.
    int ReferenceSetSize, // Use the caller's reference set size to scope this operation.
    int NewReferenceSolutions, // Receive the new reference solutions through the int contract.
    long SubsetsGenerated, // Receive the subsets generated through the long contract.
    long CombinedCandidatesEvaluated, // Receive the combined candidates evaluated through the long contract.
    long ReferenceSetUpdates, // Receive the reference set updates through the long contract.
    long ImprovementInvocations); // Receive the improvement invocations through the long contract.
