namespace MetaheuristicsPlatform.Algorithms.CrossEntropy;

/// <summary>Lifecycle phase of the continuous Cross-Entropy Method.</summary>
public enum CrossEntropyPhase
{
    /// <summary>Draws the next batch from the current distribution.</summary>
    Sampling = 0,
    /// <summary>Updates the sampling distribution using the selected candidates.</summary>
    DistributionUpdate = 1,
    /// <summary>Publishes the state after the current iteration has completed.</summary>
    CompletedIteration = 2
}

/// <summary>Observable state of the continuous Cross-Entropy Method.</summary>
public readonly record struct ContinuousCrossEntropyState(
    int Iteration,
    CrossEntropyPhase Phase,
    int SampleCount,
    int EliteCount,
    double MeanSmoothing,
    double DynamicStandardDeviationSmoothing,
    double MinimumCoordinateStandardDeviation,
    double MaximumCoordinateStandardDeviation,
    double? IterationBestFitness);
