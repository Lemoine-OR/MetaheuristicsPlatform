using MetaheuristicsPlatform.Parameters;

namespace MetaheuristicsPlatform.Algorithms.CrowSearch;

public sealed class CrowSearchParameters : IMetaheuristicParameters
{
    /// <summary>Gets the configured population size for the search.</summary>
    public int PopulationSize { get; init; } = 20; // Pass the configured population budget to the algorithm.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 200; // Expose the iteration budget used by the search loop.
    public double FlightLength { get; init; } = 2.0;
    public double AwarenessProbability { get; init; } = 0.1;
    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    {
        if (PopulationSize < 2) throw new ArgumentOutOfRangeException(nameof(PopulationSize));
        if (MaximumIterations <= 0) throw new ArgumentOutOfRangeException(nameof(MaximumIterations));
        if (!double.IsFinite(FlightLength) || FlightLength <= 0.0) throw new ArgumentOutOfRangeException(nameof(FlightLength));
        if (!double.IsFinite(AwarenessProbability) || AwarenessProbability < 0.0 || AwarenessProbability > 1.0) throw new ArgumentOutOfRangeException(nameof(AwarenessProbability));
    }
}
