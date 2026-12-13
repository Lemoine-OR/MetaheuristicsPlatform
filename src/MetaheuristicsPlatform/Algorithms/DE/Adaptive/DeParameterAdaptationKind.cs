namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep this choice next to the algorithm or contract that interprets it.

/// <summary>Identifies the way differential-evolution controls are set or adapted.</summary>
public enum DeParameterAdaptationKind // Expose the supported choices as a typed public contract.
{ // Keep each choice distinct from its representation in the implementation.
    /// <summary>Retains the configured control values during the run.</summary>
    Fixed = 0, // Preserve the value used by callers to select this option.
    /// <summary>Stores and adapts control settings on individual candidates.</summary>
    SelfAdaptive = 1, // Preserve the value used by callers to select this option.
    /// <summary>Updates the controls from the current successful trials.</summary>
    CurrentSuccessMean = 2, // Preserve the value used by callers to select this option.
    /// <summary>Samples control values using a memory of earlier successful trials.</summary>
    SuccessHistory = 3 // Preserve the value used by callers to select this option.
} // The selected value is interpreted by the consuming algorithm.
