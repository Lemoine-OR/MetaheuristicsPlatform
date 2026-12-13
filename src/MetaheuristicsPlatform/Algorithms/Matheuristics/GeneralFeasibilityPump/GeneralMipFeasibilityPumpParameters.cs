using MetaheuristicsPlatform.Parameters;

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.GeneralFeasibilityPump;

public sealed class GeneralMipFeasibilityPumpParameters : IMetaheuristicParameters
{
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 24; // Expose the iteration budget used by the search loop.
    public double PerturbationFraction { get; init; } = 0.2;
    /// <summary>Configured node limit for the delegated subproblem solve.</summary>
    public int NodeLimit { get; init; } = 1000;

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    {
        if (MaximumIterations <= 0)
            throw new ArgumentOutOfRangeException(nameof(MaximumIterations));
        if (!double.IsFinite(PerturbationFraction) || PerturbationFraction <= 0.0 || PerturbationFraction > 1.0)
            throw new ArgumentOutOfRangeException(nameof(PerturbationFraction));
        if (NodeLimit <= 0)
            throw new ArgumentOutOfRangeException(nameof(NodeLimit));
    }
}
