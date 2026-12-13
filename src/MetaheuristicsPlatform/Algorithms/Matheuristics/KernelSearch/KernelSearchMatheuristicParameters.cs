using MetaheuristicsPlatform.Parameters;

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.KernelSearch;

public sealed class KernelSearchMatheuristicParameters : IMetaheuristicParameters
{
    public int KernelSize { get; init; } = 2;
    public int BucketSize { get; init; } = 2;
    /// <summary>Configured node limit for the delegated subproblem solve.</summary>
    public int NodeLimit { get; init; } = 1000;

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    {
        if (KernelSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(KernelSize));
        if (BucketSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(BucketSize));
        if (NodeLimit <= 0)
            throw new ArgumentOutOfRangeException(nameof(NodeLimit));
    }
}
