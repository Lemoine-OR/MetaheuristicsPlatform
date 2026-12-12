using MetaheuristicsPlatform.Parameters;

namespace MetaheuristicsPlatform.Algorithms.GravitationalSearch;

public sealed class GravitationalSearchParameters : IMetaheuristicParameters
{
    /// <summary>Gets the configured population size for the search.</summary>
    public int PopulationSize { get; init; } = 30; // Pass the configured population budget to the algorithm.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 200; // Expose the iteration budget used by the search loop.
    public double InitialGravitationalConstant { get; init; } = 100.0;
    public double GravityDecay { get; init; } = 20.0;
    public double DistanceEpsilon { get; init; } = 1e-12;
    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    {
        if (PopulationSize < 2) throw new ArgumentOutOfRangeException(nameof(PopulationSize));
        if (MaximumIterations <= 0) throw new ArgumentOutOfRangeException(nameof(MaximumIterations));
        if (!double.IsFinite(InitialGravitationalConstant) || InitialGravitationalConstant <= 0.0) throw new ArgumentOutOfRangeException(nameof(InitialGravitationalConstant));
        if (!double.IsFinite(GravityDecay) || GravityDecay <= 0.0) throw new ArgumentOutOfRangeException(nameof(GravityDecay));
        if (!double.IsFinite(DistanceEpsilon) || DistanceEpsilon <= 0.0) throw new ArgumentOutOfRangeException(nameof(DistanceEpsilon));
    }
}
