namespace MetaheuristicsPlatform.Execution; // Keep this catalog contract with its consumers.

/// <summary>
/// Coarse, problem-provided indication of one candidate evaluation cost.
/// It is a scheduling hint, not a semantic property of the objective.
/// </summary>
public enum EvaluationCostHint // Express expected objective cost without measuring it inside the scheduler.
{ // Keep the serialized values explicit for callers.
    /// <summary>The caller supplies no evaluation-cost estimate.</summary>
    Unknown = 0, // The automatic policy groups an unspecified cost with inexpensive work.
    /// <summary>Evaluations are expected to do minimal work.</summary>
    Trivial = 1, // Automatic scheduling needs a sufficiently large batch to amortize overhead.
    /// <summary>Evaluations are expected to be inexpensive.</summary>
    Light = 2, // The automatic policy applies the same cheap-work threshold as for trivial evaluations.
    /// <summary>Evaluations are expected to have moderate cost.</summary>
    Medium = 3, // Automatic scheduling applies an intermediate work threshold.
    /// <summary>Evaluations are expected to be expensive enough to favor parallel work when eligible.</summary>
    Heavy = 4, // Two eligible candidates are enough for automatic parallel selection.
    /// <summary>Evaluations are expected to be very expensive and benefit from individual scheduling when eligible.</summary>
    VeryHeavy = 5 // Eligible batches take the fine-grained execution path when parallel.
} // The values above describe the supported choices.
