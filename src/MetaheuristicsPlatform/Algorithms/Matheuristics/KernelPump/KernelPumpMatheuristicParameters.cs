using MetaheuristicsPlatform.Parameters;

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.KernelPump;

public sealed class KernelPumpMatheuristicParameters : IMetaheuristicParameters
{
    public int BucketCount { get; init; } = 3;
    public int MaximumPumpIterations { get; init; } = 8;
    /// <summary>Configured node limit for the delegated subproblem solve.</summary>
    public int NodeLimit { get; init; } = 1000;

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    {
        if (BucketCount <= 0)
            throw new ArgumentOutOfRangeException(nameof(BucketCount));
        if (MaximumPumpIterations <= 0)
            throw new ArgumentOutOfRangeException(nameof(MaximumPumpIterations));
        if (NodeLimit <= 0)
            throw new ArgumentOutOfRangeException(nameof(NodeLimit));
    }
}
