using MetaheuristicsPlatform.Parameters;

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.KernelSearch;

/// <summary>Defines the settings passed to the Kernel Search Matheuristic implementation.</summary>
public sealed class KernelSearchMatheuristicParameters : IMetaheuristicParameters
{
    /// <summary>Gets the configured kernel size for the search.</summary>
    /// <remarks>The property initializer supplies <c>2</c>.</remarks>
    public int KernelSize { get; init; } = 2;
    /// <summary>Gets the configured bucket size for the search.</summary>
    /// <remarks>The property initializer supplies <c>2</c>.</remarks>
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
