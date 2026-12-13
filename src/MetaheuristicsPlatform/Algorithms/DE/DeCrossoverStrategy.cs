namespace MetaheuristicsPlatform.Algorithms.DE; // Keep this choice next to the algorithm or contract that interprets it.

/// <summary>Selects the crossover pattern used to build a differential-evolution trial.</summary>
public enum DeCrossoverStrategy // Expose the supported choices as a typed public contract.
{ // Keep each choice distinct from its representation in the implementation.
    /// <summary>Selects trial coordinates using binomial crossover.</summary>
    Binomial = 0, // Preserve the value used by callers to select this option.
    /// <summary>Copies a contiguous run of trial coordinates using exponential crossover.</summary>
    Exponential = 1 // Preserve the value used by callers to select this option.
} // The selected value is interpreted by the consuming algorithm.
