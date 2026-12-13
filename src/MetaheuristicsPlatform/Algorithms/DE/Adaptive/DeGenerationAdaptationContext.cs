namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>
/// Immutable generation-level context supplied to adaptation policies.
/// </summary>
public readonly record struct DeGenerationAdaptationContext( // Keep the supplied values together in the DeGenerationAdaptationContext record.
    int Generation, // Receive the generation through the int contract.
    int ActivePopulationSize, // Use the caller's active population size to scope this operation.
    long FunctionEvaluations, // Receive the function evaluations through the long contract.
    long? MaximumFunctionEvaluations); // Receive the maximum function evaluations through the long? contract.