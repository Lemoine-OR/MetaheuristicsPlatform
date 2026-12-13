namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>
/// Immutable generation-level context supplied to adaptation policies.
/// </summary>
public readonly record struct DeGenerationAdaptationContext(
    int Generation,
    int ActivePopulationSize, // Use the caller's active population size to scope this operation.
    long FunctionEvaluations,
    long? MaximumFunctionEvaluations);