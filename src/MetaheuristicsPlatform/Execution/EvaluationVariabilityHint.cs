namespace MetaheuristicsPlatform.Execution; // Keep this catalog contract with its consumers.

/// <summary>
/// Expected variation of evaluation time between candidates.
/// </summary>
public enum EvaluationVariabilityHint // Describe the expected spread of candidate evaluation times.
{ // Keep the serialized values explicit for callers.
    /// <summary>The caller supplies no estimate of evaluation-time variability.</summary>
    Unknown = 0, // Leave the amount of timing variation unspecified.
    /// <summary>Candidate evaluations are expected to have similar durations.</summary>
    Uniform = 1, // Homogeneous work can usually amortize scheduling through coarse ranges.
    /// <summary>Candidate evaluations are expected to differ moderately in duration.</summary>
    Moderate = 2, // Record some heterogeneity without forcing fine-grained partitioning.
    /// <summary>Candidate evaluations may differ substantially in duration.</summary>
    High = 3 // The executor uses one-candidate ranges for parallel work with this hint.
} // The values above describe the supported choices.
