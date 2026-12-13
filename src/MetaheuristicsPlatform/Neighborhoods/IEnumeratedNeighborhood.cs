namespace MetaheuristicsPlatform.Neighborhoods; // Keep the following types in the MetaheuristicsPlatform.Neighborhoods namespace.

/// <summary>
/// Enumerated neighborhood that returns a value-type cursor instead of IEnumerable.
/// </summary>
public interface IEnumeratedNeighborhood< // Define the contract that implementations of IEnumeratedNeighborhood must supply.
    TSolution, // Keep the implementation generic over TSolution.
    TMove, // Keep the implementation generic over TMove.
    TEnumerator> // Keep the implementation generic over TEnumerator.
    where TEnumerator : // Require TEnumerator to satisfy the operations used by this generic implementation.
        struct, // Apply the type constraint required by this generic implementation.
        INeighborhoodEnumerator<TMove> // Complete the type arguments selected for INeighborhoodEnumerator.
{ // Keep the implementation and owned state for IEnumeratedNeighborhood within this type.
    /// <summary>Creates a cursor over the moves available for this solution.</summary>
    /// <param name="solution">Solution whose neighborhood the cursor enumerates.</param>
    /// <returns>A value-type cursor positioned before its first move.</returns>
    TEnumerator GetEnumerator( // Creates a cursor over the moves available for this solution.
        in TSolution solution); // Solution whose neighborhood the cursor enumerates.
} // End the scope of the members that make up IEnumeratedNeighborhood.