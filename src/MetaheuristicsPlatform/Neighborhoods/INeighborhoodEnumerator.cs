namespace MetaheuristicsPlatform.Neighborhoods; // Keep the cursor contract with the neighborhood abstractions.

/// <summary>
/// Allocation-free cursor contract for enumerated neighborhoods.
/// </summary>
public interface INeighborhoodEnumerator<TMove> // Allow a value-type enumerator to advance through problem-specific moves.
{ // Expose just the operation required by direct neighborhood loops.
    /// <summary>Advances to the next move in this enumeration.</summary>
    /// <param name="move">The next move when the cursor advances successfully.</param>
    /// <returns>True when another move was available.</returns>
    bool MoveNext( // Ask whether the cursor can supply one more proposal.
        out TMove move); // Receive the move through an output slot only when advance succeeds.
} // The caller controls how far to enumerate.
