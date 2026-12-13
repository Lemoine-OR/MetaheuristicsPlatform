namespace MetaheuristicsPlatform.Callbacks; // Keep the following types in the MetaheuristicsPlatform.Callbacks namespace.

/// <summary>Maps lifecycle event kinds to callback-selection flags.</summary>
public static class OptimizationEventKindExtensions // Maps lifecycle event kinds to callback-selection flags.
{ // Keep the implementation and owned state for OptimizationEventKindExtensions within this type.
    /// <summary>Gets the corresponding callback flag.</summary>
    public static OptimizationCallbackEvents ToCallbackFlag(this OptimizationEventKind kind) => // Gets the corresponding callback flag.
        kind switch // Produce the result of ToCallbackFlag from this expression.
        { // Choose an outcome according to the incoming mode or category.
            OptimizationEventKind.Started => OptimizationCallbackEvents.Started, // Supply the result associated with this explicit selector value.
            OptimizationEventKind.EvaluationCompleted => OptimizationCallbackEvents.EvaluationCompleted, // Supply the result associated with this explicit selector value.
            OptimizationEventKind.BestImproved => OptimizationCallbackEvents.BestImproved, // Supply the result associated with this explicit selector value.
            OptimizationEventKind.IterationCompleted => OptimizationCallbackEvents.IterationCompleted, // Supply the result associated with this explicit selector value.
            OptimizationEventKind.Completed => OptimizationCallbackEvents.Completed, // Supply the result associated with this explicit selector value.
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unsupported optimization event kind.") // Use this fallback for modes that have no more specific branch.
        }; // Expose the result of to callback flag through the OptimizationCallbackEvents contract.
} // End the scope of the members that make up OptimizationEventKindExtensions.