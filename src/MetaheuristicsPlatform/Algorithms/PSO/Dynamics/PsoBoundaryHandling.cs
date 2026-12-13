namespace MetaheuristicsPlatform.Algorithms.PSO.Dynamics; // Keep this choice next to the algorithm or contract that interprets it.

/// <summary>Boundary treatment after a PSO position update.</summary>
public enum PsoBoundaryHandling // Expose the supported choices as a typed public contract.
{ // Keep each choice distinct from its representation in the implementation.
    /// <summary>Leaves coordinates and velocities unchanged by boundary handling.</summary>
    None = 0, // Preserve the value used by callers to select this option.
    /// <summary>Projects an out-of-range coordinate onto the corresponding bound.</summary>
    Clamp = 1, // Preserve the value used by callers to select this option.
    /// <summary>Clamps the coordinate and clears the affected velocity component.</summary>
    ClampAndZeroVelocity = 2, // Preserve the value used by callers to select this option.
    /// <summary>Reflects an out-of-range coordinate at the search boundary.</summary>
    Reflect = 3 // Preserve the value used by callers to select this option.
} // The selected value is interpreted by the consuming algorithm.
