using MetaheuristicsPlatform.Parameters;

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.RENS;

public sealed class RensMatheuristicParameters : IMetaheuristicParameters
{
    public double IntegralityTolerance { get; init; } = 1e-6;
    /// <summary>Configured node limit for the delegated subproblem solve.</summary>
    public int NodeLimit { get; init; } = 1000;

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    {
        if (!double.IsFinite(IntegralityTolerance) || IntegralityTolerance < 0.0)
            throw new ArgumentOutOfRangeException(nameof(IntegralityTolerance));
        if (NodeLimit <= 0)
            throw new ArgumentOutOfRangeException(nameof(NodeLimit));
    }
}
