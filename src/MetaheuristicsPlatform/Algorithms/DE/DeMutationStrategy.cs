namespace MetaheuristicsPlatform.Algorithms.DE; // Keep this choice next to the algorithm or contract that interprets it.

/// <summary>
/// Classical Differential Evolution mutation strategies.
/// </summary>
public enum DeMutationStrategy // Expose the supported choices as a typed public contract.
{ // Keep each choice distinct from its representation in the implementation.
    /// <summary>Uses a randomly selected base vector and one difference vector.</summary>
    Rand1 = 0, // Preserve the value used by callers to select this option.
    /// <summary>Uses the best vector as the base and adds one difference vector.</summary>
    Best1 = 1, // Preserve the value used by callers to select this option.
    /// <summary>Uses the current vector, attraction toward the best vector, and one difference.</summary>
    CurrentToBest1 = 2, // Preserve the value used by callers to select this option.
    /// <summary>Uses a randomly selected base vector and two difference vectors.</summary>
    Rand2 = 3 // Preserve the value used by callers to select this option.
} // The selected value is interpreted by the consuming algorithm.
