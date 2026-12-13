using MetaheuristicsPlatform.Parameters;

namespace MetaheuristicsPlatform.Algorithms.Acceptance;

/// <summary>Defines the settings passed to the Late Acceptance implementation.</summary>
public sealed class LateAcceptanceParameters : IMetaheuristicParameters
{
    /// <summary>
    /// Number of objective values retained in the circular late-acceptance history.
    /// The default is a library convenience, not a universal value prescribed by the paper.
    /// </summary>
    public int HistoryLength { get; init; } = 100;

    /// <summary>Limit on consecutive samples that produce no move.</summary>
    public int MaximumConsecutiveSamplingFailures { get; init; } = 64;

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    {
        if (HistoryLength <= 0)
            throw new ArgumentOutOfRangeException(nameof(HistoryLength));

        if (MaximumConsecutiveSamplingFailures <= 0)
            throw new ArgumentOutOfRangeException(nameof(MaximumConsecutiveSamplingFailures));
    }
}
