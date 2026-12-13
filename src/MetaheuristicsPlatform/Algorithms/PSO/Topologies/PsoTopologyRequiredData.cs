namespace MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Keep this choice next to the algorithm or contract that interprets it.

/// <summary>
/// State required to construct or rebuild a PSO topology.
/// </summary>
[Flags] // Independent capabilities can be combined as a bit mask.
public enum PsoTopologyRequiredData // Expose the supported choices as a typed public contract.
{ // Keep each choice distinct from its representation in the implementation.
    /// <summary>Requires no additional swarm-state data.</summary>
    None = 0, // Preserve the value used by callers to select this option.
    /// <summary>Requires current particle fitness information.</summary>
    CurrentFitness = 1 << 0, // Preserve the value used by callers to select this option.
    /// <summary>Requires each particle&apos;s personal-best fitness.</summary>
    PersonalBestFitness = 1 << 1, // Preserve the value used by callers to select this option.
    /// <summary>Requires particle coordinates.</summary>
    Positions = 1 << 2, // Preserve the value used by callers to select this option.
    /// <summary>Requires stagnation information from the search.</summary>
    Stagnation = 1 << 3 // Preserve the value used by callers to select this option.
} // The selected value is interpreted by the consuming algorithm.
