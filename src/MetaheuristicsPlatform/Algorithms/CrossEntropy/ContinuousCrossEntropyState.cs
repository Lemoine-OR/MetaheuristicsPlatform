namespace MetaheuristicsPlatform.Algorithms.CrossEntropy; // Keep the following types in the MetaheuristicsPlatform.Algorithms.CrossEntropy namespace.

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
public readonly record struct ContinuousCrossEntropyState( // Keep the supplied values together in the ContinuousCrossEntropyState record.
    int Iteration, // Receive the iteration through the int contract.
    CrossEntropyPhase Phase, // Receive the phase through the CrossEntropyPhase contract.
    int SampleCount, // Use the caller's sample count to scope this operation.
    int EliteCount, // Use the caller's elite count to scope this operation.
    double MeanSmoothing, // Receive the mean smoothing through the double contract.
    double DynamicStandardDeviationSmoothing, // Receive the dynamic standard deviation smoothing through the double contract.
    double MinimumCoordinateStandardDeviation, // Receive the minimum coordinate standard deviation through the double contract.
    double MaximumCoordinateStandardDeviation, // Receive the maximum coordinate standard deviation through the double contract.
    double? IterationBestFitness); // Receive the iteration best fitness through the double? contract.
