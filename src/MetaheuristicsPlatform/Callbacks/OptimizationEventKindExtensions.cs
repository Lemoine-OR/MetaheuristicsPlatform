namespace MetaheuristicsPlatform.Callbacks;

/// <summary>Maps lifecycle event kinds to callback-selection flags.</summary>
public static class OptimizationEventKindExtensions // Maps lifecycle event kinds to callback-selection flags.
{ // Keep the implementation and owned state for OptimizationEventKindExtensions within this type.
    /// <summary>Gets the corresponding callback flag.</summary>
    public static OptimizationCallbackEvents ToCallbackFlag(this OptimizationEventKind kind) => // Gets the corresponding callback flag.
        kind switch
        { // Choose an outcome according to the incoming mode or category.
            OptimizationEventKind.Started => OptimizationCallbackEvents.Started,
            OptimizationEventKind.EvaluationCompleted => OptimizationCallbackEvents.EvaluationCompleted,
            OptimizationEventKind.BestImproved => OptimizationCallbackEvents.BestImproved,
            OptimizationEventKind.IterationCompleted => OptimizationCallbackEvents.IterationCompleted,
            OptimizationEventKind.Completed => OptimizationCallbackEvents.Completed,
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unsupported optimization event kind.") // Use this fallback for modes that have no more specific branch.
        };
} // End the scope of the members that make up OptimizationEventKindExtensions.