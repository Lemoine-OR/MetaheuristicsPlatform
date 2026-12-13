namespace MetaheuristicsPlatform.Algorithms.CrossEntropy;

/// <summary>Lifecycle phase of the continuous Cross-Entropy Method.</summary>
public enum CrossEntropyPhase // Lifecycle phase of the continuous Cross-Entropy Method.
{ // Group the supported values of CrossEntropyPhase.
    /// <summary>Draws the next batch from the current distribution.</summary>
    Sampling = 0, // Draws the next batch from the current distribution.
    /// <summary>Updates the sampling distribution using the selected candidates.</summary>
    DistributionUpdate = 1, // Updates the sampling distribution using the selected candidates.
    /// <summary>Publishes the state after the current iteration has completed.</summary>
    CompletedIteration = 2 // Publishes the state after the current iteration has completed.
} // Close the set of named values used by this enumeration.

/// <summary>Observable state of the continuous Cross-Entropy Method.</summary>
public readonly record struct ContinuousCrossEntropyState(
    int Iteration,
    CrossEntropyPhase Phase,
    int SampleCount, // Use the caller's sample count to scope this operation.
    int EliteCount, // Use the caller's elite count to scope this operation.
    double MeanSmoothing,
    double DynamicStandardDeviationSmoothing,
    double MinimumCoordinateStandardDeviation,
    double MaximumCoordinateStandardDeviation,
    double? IterationBestFitness);
