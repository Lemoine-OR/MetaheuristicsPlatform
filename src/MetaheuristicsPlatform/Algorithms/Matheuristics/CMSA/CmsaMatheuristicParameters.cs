using MetaheuristicsPlatform.Parameters;

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.CMSA;

public sealed class CmsaMatheuristicParameters : IMetaheuristicParameters
{
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 12; // Expose the iteration budget used by the search loop.
    public int ConstructionsPerIteration { get; init; } = 4;
    public int MaximumAge { get; init; } = 4;
    /// <summary>Configured node limit for the delegated subproblem solve.</summary>
    public int NodeLimit { get; init; } = 1000;

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    {
        if (MaximumIterations <= 0)
            throw new ArgumentOutOfRangeException(nameof(MaximumIterations));
        if (ConstructionsPerIteration <= 0)
            throw new ArgumentOutOfRangeException(nameof(ConstructionsPerIteration));
        if (MaximumAge <= 0)
            throw new ArgumentOutOfRangeException(nameof(MaximumAge));
        if (NodeLimit <= 0)
            throw new ArgumentOutOfRangeException(nameof(NodeLimit));
    }
}
