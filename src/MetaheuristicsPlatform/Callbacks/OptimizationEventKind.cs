namespace MetaheuristicsPlatform.Callbacks; // Keep this catalog contract with its consumers.

/// <summary>
/// Identifies a standardized optimization lifecycle event.
/// </summary>
public enum OptimizationEventKind // Identify the payload of one emitted lifecycle notification.
{ // Keep the serialized values explicit for callers.
    /// <summary>The optimization run has started.</summary>
    Started = 0, // Identify the initial lifecycle notification.
    /// <summary>A candidate evaluation has completed.</summary>
    EvaluationCompleted = 1, // Identify a notification tied to one objective evaluation.
    /// <summary>The best objective has strictly improved.</summary>
    BestImproved = 2, // Identify a notification carrying a new incumbent.
    /// <summary>An iteration has completed.</summary>
    IterationCompleted = 3, // Identify the end of one search iteration.
    /// <summary>The optimization run has completed.</summary>
    Completed = 4 // Identify the terminal lifecycle notification.
} // The values above describe the supported choices.
