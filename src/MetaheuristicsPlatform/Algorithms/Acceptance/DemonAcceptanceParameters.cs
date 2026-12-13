using MetaheuristicsPlatform.Parameters;

namespace MetaheuristicsPlatform.Algorithms.Acceptance;

/// <summary>Defines the settings passed to the Demon Acceptance implementation.</summary>
public sealed class DemonAcceptanceParameters : IMetaheuristicParameters
{
    /// <summary>
    /// Initial non-negative Demon credit/energy. The default is a library convenience;
    /// the meaningful scale is problem dependent.
    /// </summary>
    public double InitialCredit { get; init; } = 1.0;

    /// <summary>Limit on consecutive samples that produce no move.</summary>
    public int MaximumConsecutiveSamplingFailures { get; init; } = 64;

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    {
        if (!double.IsFinite(InitialCredit) || InitialCredit < 0.0)
            throw new ArgumentOutOfRangeException(nameof(InitialCredit));

        if (MaximumConsecutiveSamplingFailures <= 0)
            throw new ArgumentOutOfRangeException(nameof(MaximumConsecutiveSamplingFailures));
    }
}
