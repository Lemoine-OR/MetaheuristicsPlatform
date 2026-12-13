namespace MetaheuristicsPlatform.Algorithms.DE.Execution; // Keep this choice next to the algorithm or contract that interprets it.

/// <summary>Selects execution policy for independent differential-evolution target work.</summary>
public enum DeExecutionMode // Expose the supported choices as a typed public contract.
{ // Keep each choice distinct from its representation in the implementation.
    /// <summary>Chooses execution mode using the workload policy.</summary>
    Auto = 0, // Preserve the value used by callers to select this option.
    /// <summary>Executes candidate work sequentially.</summary>
    Sequential = 1, // Preserve the value used by callers to select this option.
    /// <summary>Requests parallel execution subject to the component&apos;s execution conditions.</summary>
    Parallel = 2 // Preserve the value used by callers to select this option.
} // The selected value is interpreted by the consuming algorithm.
