namespace MetaheuristicsPlatform.Classification; // Keep this catalog contract with its consumers.

/// <summary>
/// Search-space representations supported by an algorithm implementation.
/// </summary>
[Flags] // Allow combinations of the independently defined bits.
public enum SearchSpaceKind // Classify the representation required by a search implementation.
{ // Keep the serialized values explicit for callers.
    /// <summary>No supported representation is recorded.</summary>
    None = 0, // Zero declares no supported space flags.
    /// <summary>Supports candidates represented by real-valued coordinates.</summary>
    Continuous = 1 << 0, // Use this bit for real-valued domains.
    /// <summary>Supports candidates represented by binary decisions.</summary>
    Binary = 1 << 1, // Use this bit for two-valued decisions.
    /// <summary>Supports candidates represented by integer coordinates.</summary>
    Integer = 1 << 2, // Use this bit for integral coordinates.
    /// <summary>Supports candidates represented by an ordering of elements.</summary>
    Permutation = 1 << 3, // Use this bit when the representation encodes an ordering.
    /// <summary>Supports discrete structures assembled from a finite set of choices.</summary>
    Combinatorial = 1 << 4, // Use this bit for discrete structures beyond coordinate-wise domains.
    /// <summary>Supports candidates that combine different kinds of decision variables.</summary>
    Mixed = 1 << 5 // Use this bit when one candidate representation uses multiple variable kinds.
} // The values above describe the supported choices.
