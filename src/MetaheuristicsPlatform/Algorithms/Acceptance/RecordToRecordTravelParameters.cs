using MetaheuristicsPlatform.Parameters;

namespace MetaheuristicsPlatform.Algorithms.Acceptance;

public sealed class RecordToRecordTravelParameters : IMetaheuristicParameters
{
    public double Deviation { get; init; } = 1.0;
    /// <summary>Limit on consecutive samples that produce no move.</summary>
    public int MaximumConsecutiveSamplingFailures { get; init; } = 64;

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    {
        if (!double.IsFinite(Deviation) || Deviation < 0.0)
            throw new ArgumentOutOfRangeException(nameof(Deviation));

        if (MaximumConsecutiveSamplingFailures <= 0)
            throw new ArgumentOutOfRangeException(nameof(MaximumConsecutiveSamplingFailures));
    }
}
