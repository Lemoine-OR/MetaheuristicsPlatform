namespace MetaheuristicsPlatform.Algorithms.Neighborhood; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Neighborhood namespace.

/// <summary>
/// Allocation-free cursor over the active Guided Local Search features of one solution.
/// Active features must be unique within one enumeration.
/// </summary>
public interface IGuidedLocalSearchFeatureEnumerator<TFeature> // Define the contract that implementations of IGuidedLocalSearchFeatureEnumerator must supply.
{ // Keep the implementation and owned state for IGuidedLocalSearchFeatureEnumerator within this type.
    /// <summary>Moves to the next active feature.</summary>
    bool MoveNext(out TFeature feature); // Moves to the next active feature.
} // End the scope of the members that make up IGuidedLocalSearchFeatureEnumerator.

/// <summary>
/// Domain-owned feature model used by Guided Local Search.
/// A feature is active when returned by <see cref="GetEnumerator"/> for the current solution.
/// </summary>
public interface IGuidedLocalSearchFeatureModel< // Define the contract that implementations of IGuidedLocalSearchFeatureModel must supply.
    TSolution, // Keep the implementation generic over TSolution.
    TFeature, // Keep the implementation generic over TFeature.
    TFeatureEnumerator> // Keep the implementation generic over TFeatureEnumerator.
    where TFeature : notnull // Require TFeature to satisfy the operations used by this generic implementation.
    where TFeatureEnumerator : struct, IGuidedLocalSearchFeatureEnumerator<TFeature> // Require TFeatureEnumerator to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for IGuidedLocalSearchFeatureModel within this type.
    /// <summary>Returns an allocation-free cursor over the unique active features.</summary>
    TFeatureEnumerator GetEnumerator(in TSolution solution); // Returns an allocation-free cursor over the unique active features.

    /// <summary>
    /// Returns the non-negative feature cost used by the canonical GLS utility
    /// c_i / (1 + p_i). The value must be finite.
    /// </summary>
    double GetFeatureCost(in TSolution solution, in TFeature feature); // Expose the result of get feature cost through the double contract.
} // End the scope of the members that make up IGuidedLocalSearchFeatureModel.

/// <summary>
/// Optional exact fast path for the unscaled GLS penalty sum after applying a move.
/// </summary>
public interface IGuidedLocalSearchPenaltyDeltaEvaluator< // Define the contract that implementations of IGuidedLocalSearchPenaltyDeltaEvaluator must supply.
    TSolution, // Keep the implementation generic over TSolution.
    TMove, // Keep the implementation generic over TMove.
    TFeature> // Keep the implementation generic over TFeature.
    where TFeature : notnull // Require TFeature to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for IGuidedLocalSearchPenaltyDeltaEvaluator within this type.
    /// <summary>
    /// Attempts to compute the candidate value of
    /// sum_i p_i I_i(x) without applying the move or rescanning all active features.
    /// </summary>
    bool TryEvaluateCandidatePenaltySum( // Attempt evaluate candidate penalty sum and expose the outcome to the caller.
        in TSolution solution, // Inspect the current solution without replacing the caller's value.
        long currentPenaltySum, // Receive the current penalty sum through the long contract.
        in TMove move, // Receive the move through the TMove contract.
        IReadOnlyDictionary<TFeature, int> penalties, // Use the penalties tracked by the search supplied by the caller.
        out long candidatePenaltySum); // Return the candidate penalty sum through this output parameter.
} // End the scope of the members that make up IGuidedLocalSearchPenaltyDeltaEvaluator.

/// <summary>Observable state exposed to common stopping criteria during Guided Local Search.</summary>
public readonly record struct GuidedLocalSearchState( // Keep the supplied values together in the GuidedLocalSearchState record.
    int PenaltyUpdates, // Receive the penalty updates through the int contract.
    long AcceptedMoves, // Receive the accepted moves through the long contract.
    int DistinctPenalizedFeatures, // Receive the distinct penalized features through the int contract.
    long TotalPenaltyIncrements, // Receive the total penalty increments through the long contract.
    double CurrentObjective, // Receive the current objective through the double contract.
    double CurrentAugmentedObjective); // Receive the current augmented objective through the double contract.
