namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep this choice next to the algorithm or contract that interprets it.

/// <summary>
/// Boundary handling options for JADE.
/// </summary>
public enum JadeBoundaryHandling // Expose the supported choices as a typed public contract.
{ // Keep each choice distinct from its representation in the implementation.
    /// <summary>
    /// Canonical JADE correction:
    /// if v_j is below the lower bound use (lower + x_i,j)/2;
    /// if v_j is above the upper bound use (upper + x_i,j)/2.
    /// </summary>
    MidpointToTarget = 0, // Preserve the value used by callers to select this option.

    /// <summary>Projects an out-of-range coordinate onto the corresponding bound.</summary>
    Clamp = 1, // Preserve the value used by callers to select this option.

    /// <summary>Reflects an out-of-range coordinate at the search boundary.</summary>
    Reflect = 2 // Preserve the value used by callers to select this option.
} // The selected value is interpreted by the consuming algorithm.
