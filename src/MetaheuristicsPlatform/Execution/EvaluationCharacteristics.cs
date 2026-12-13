namespace MetaheuristicsPlatform.Execution; // Keep the following types in the MetaheuristicsPlatform.Execution namespace.

/// <summary>
/// Execution-relevant properties of a problem's candidate evaluation.
/// </summary>
public readonly record struct EvaluationCharacteristics( // Keep the supplied values together in the EvaluationCharacteristics record.
    bool SupportsParallelEvaluation, // Receive the supports parallel evaluation through the bool contract.
    EvaluationCostHint CostHint = EvaluationCostHint.Unknown, // Receive the cost hint through the EvaluationCostHint contract.
    EvaluationVariabilityHint VariabilityHint = EvaluationVariabilityHint.Unknown); // Receive the variability hint through the EvaluationVariabilityHint contract.