namespace MetaheuristicsPlatform.Neighborhoods;

/// <summary>
/// Enumerated neighborhood that returns a value-type cursor instead of IEnumerable.
/// </summary>
public interface IEnumeratedNeighborhood<
    TSolution,
    TMove,
    TEnumerator>
    where TEnumerator :
        struct,
        INeighborhoodEnumerator<TMove>
{ // Keep the implementation and owned state for IEnumeratedNeighborhood within this type.
    /// <summary>Creates a cursor over the moves available for this solution.</summary>
    /// <param name="solution">Solution whose neighborhood the cursor enumerates.</param>
    /// <returns>A value-type cursor positioned before its first move.</returns>
    TEnumerator GetEnumerator( // Creates a cursor over the moves available for this solution.
        in TSolution solution); // Solution whose neighborhood the cursor enumerates.
} // End the scope of the members that make up IEnumeratedNeighborhood.