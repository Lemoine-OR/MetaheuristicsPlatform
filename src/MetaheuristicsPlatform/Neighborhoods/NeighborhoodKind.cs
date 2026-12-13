namespace MetaheuristicsPlatform.Neighborhoods; // Keep this choice next to the algorithm or contract that interprets it.

/// <summary>Classifies how moves are proposed from the neighborhood of a solution.</summary>
public enum NeighborhoodKind // Expose the supported choices as a typed public contract.
{ // Keep each choice distinct from its representation in the implementation.
    /// <summary>Produces moves by stochastic sampling.</summary>
    Stochastic = 0, // Preserve the value used by callers to select this option.
    /// <summary>Exposes the applicable moves for enumeration.</summary>
    Enumerated = 1, // Preserve the value used by callers to select this option.
    /// <summary>Combines more than one neighborhood access mode.</summary>
    Hybrid = 2 // Preserve the value used by callers to select this option.
} // The selected value is interpreted by the consuming algorithm.
