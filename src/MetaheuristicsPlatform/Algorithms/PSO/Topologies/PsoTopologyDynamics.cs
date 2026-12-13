namespace MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Keep this choice next to the algorithm or contract that interprets it.

/// <summary>Describes how a PSO communication topology evolves.</summary>
public enum PsoTopologyDynamics // Expose the supported choices as a typed public contract.
{ // Keep each choice distinct from its representation in the implementation.
    /// <summary>Keeps the topology fixed during the run.</summary>
    Static = 0, // Preserve the value used by callers to select this option.
    /// <summary>Samples a topology initially and keeps it fixed during the run.</summary>
    RandomStatic = 1, // Preserve the value used by callers to select this option.
    /// <summary>Allows random topology changes during the run.</summary>
    DynamicRandom = 2, // Preserve the value used by callers to select this option.
    /// <summary>Updates the topology using fitness information.</summary>
    FitnessDynamic = 3, // Preserve the value used by callers to select this option.
    /// <summary>Updates the topology using particle positions.</summary>
    SpatialDynamic = 4, // Preserve the value used by callers to select this option.
    /// <summary>Adapts the topology using information obtained during the run.</summary>
    AdaptiveDynamic = 5, // Preserve the value used by callers to select this option.
    /// <summary>Lets the topology organize itself from search state.</summary>
    SelfOrganizing = 6 // Preserve the value used by callers to select this option.
} // The selected value is interpreted by the consuming algorithm.
