namespace MetaheuristicsPlatform.Algorithms.PSO.Execution; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Execution namespace.

/// <summary>
/// Processes a contiguous half-open particle range [startInclusive, endExclusive).
/// </summary>
public delegate void PsoParticleRangeAction(
    int startInclusive, // Receive the start inclusive through the int contract.
    int endExclusive); // Receive the end exclusive through the int contract.