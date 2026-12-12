namespace MetaheuristicsPlatform.Callbacks; // Keep this catalog contract with its consumers.

/// <summary>
/// Selects callback events to emit. Evaluation events are disabled by default because they may be very frequent.
/// </summary>
[Flags] // Allow combinations of the independently defined bits.
public enum OptimizationCallbackEvents // Allow callers to select which lifecycle notifications they receive.
{ // Keep the serialized values explicit for callers.
    /// <summary>Selects no lifecycle notifications.</summary>
    None = 0, // Zero leaves the event mask empty.
    /// <summary>Selects the run-start notification.</summary>
    Started = 1 << 0, // Opt in to the initial run snapshot.
    /// <summary>Selects notifications after candidate evaluations.</summary>
    EvaluationCompleted = 1 << 1, // Enable the high-frequency callback only when the caller needs per-evaluation data.
    /// <summary>Selects notifications when the best objective strictly improves.</summary>
    BestImproved = 1 << 2, // Track best-so-far changes independently of evaluation callbacks.
    /// <summary>Selects notifications after completed iterations.</summary>
    IterationCompleted = 1 << 3, // Observe progress at iteration boundaries.
    /// <summary>Selects the run-completion notification.</summary>
    Completed = 1 << 4, // Observe the terminal run result.
    /// <summary>Selects all five lifecycle notifications, including evaluations.</summary>
    All = Started | EvaluationCompleted | BestImproved | IterationCompleted | Completed // Compose the mask from the defined bits so it covers the full lifecycle.
} // The values above describe the supported choices.
