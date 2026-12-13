namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>
/// Selection result for one target.
/// Improvement must be non-negative and expressed in objective-quality units
/// independent of minimization/maximization direction.
/// </summary>
public readonly record struct DeSelectionFeedback( // Keep the supplied values together in the DeSelectionFeedback record.
    int TargetIndex, // Use the caller's target index to scope this operation.
    bool Accepted, // Receive the accepted through the bool contract.
    double ParentFitness, // Receive the parent fitness through the double contract.
    double TrialFitness, // Receive the trial fitness through the double contract.
    double Improvement); // Receive the improvement through the double contract.