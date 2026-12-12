using MetaheuristicsPlatform.Parameters;

namespace MetaheuristicsPlatform.Algorithms.FlowerPollination;

public sealed class FlowerPollinationParameters : IMetaheuristicParameters
{
    /// <summary>Gets the configured population size for the search.</summary>
    public int PopulationSize { get; init; } = 25; // Pass the configured population budget to the algorithm.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 200; // Expose the iteration budget used by the search loop.
    public double GlobalPollinationProbability { get; init; } = 0.8;
    public double LevyScale { get; init; } = 0.01;

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    {
        if (PopulationSize < 3)
            throw new ArgumentOutOfRangeException(nameof(PopulationSize));
        if (MaximumIterations <= 0)
            throw new ArgumentOutOfRangeException(nameof(MaximumIterations));
        if (!double.IsFinite(GlobalPollinationProbability) ||
            GlobalPollinationProbability <= 0.0 ||
            GlobalPollinationProbability >= 1.0)
            throw new ArgumentOutOfRangeException(nameof(GlobalPollinationProbability));
        if (!double.IsFinite(LevyScale) || LevyScale <= 0.0)
            throw new ArgumentOutOfRangeException(nameof(LevyScale));
    }
}
