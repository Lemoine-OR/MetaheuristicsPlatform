namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>
/// Selection result for one target.
/// Improvement must be non-negative and expressed in objective-quality units
/// independent of minimization/maximization direction.
/// </summary>
public readonly record struct DeSelectionFeedback(
    int TargetIndex, // Use the caller's target index to scope this operation.
    bool Accepted,
    double ParentFitness,
    double TrialFitness,
    double Improvement);