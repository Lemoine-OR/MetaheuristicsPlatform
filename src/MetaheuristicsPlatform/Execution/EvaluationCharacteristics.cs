namespace MetaheuristicsPlatform.Execution;

/// <summary>
/// Execution-relevant properties of a problem's candidate evaluation.
/// </summary>
public readonly record struct EvaluationCharacteristics(
    bool SupportsParallelEvaluation, // Receive the supports parallel evaluation through the bool contract.
    EvaluationCostHint CostHint = EvaluationCostHint.Unknown, // Receive the cost hint through the EvaluationCostHint contract.
    EvaluationVariabilityHint VariabilityHint = EvaluationVariabilityHint.Unknown); // Receive the variability hint through the EvaluationVariabilityHint contract.