namespace MetaheuristicsPlatform.Algorithms.DE; // Keep this choice next to the algorithm or contract that interprets it.

/// <summary>Selects the boundary policy for differential-evolution candidates.</summary>
public enum DeBoundaryHandling // Expose the supported choices as a typed public contract.
{ // Keep each choice distinct from its representation in the implementation.
    /// <summary>Projects an out-of-range coordinate onto the corresponding bound.</summary>
    Clamp = 0, // Preserve the value used by callers to select this option.
    /// <summary>Reflects an out-of-range coordinate at the search boundary.</summary>
    Reflect = 1 // Preserve the value used by callers to select this option.
} // The selected value is interpreted by the consuming algorithm.
