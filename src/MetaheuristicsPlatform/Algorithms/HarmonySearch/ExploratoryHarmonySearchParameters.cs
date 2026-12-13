using MetaheuristicsPlatform.Parameters;

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch;

public sealed class ExploratoryHarmonySearchParameters : IMetaheuristicParameters
{
    /// <summary>Gets the configured number of solutions retained in harmony memory.</summary>
    public int HarmonyMemorySize { get; init; } = 10; // Expose the capacity used when harmony memory is initialized.
    /// <summary>Configured limit on newly improvised harmonies.</summary>
    public int MaximumImprovisations { get; init; } = 1000;
    /// <summary>Gets the configured probability of drawing a coordinate from harmony memory.</summary>
    public double HarmonyMemoryConsiderationRate { get; init; } = 0.99; // Use this rate to choose between memory and exploration.
    public double PitchAdjustmentRate { get; init; } = 0.33;
    public double StandardDeviationMultiplier { get; init; } = 1.17;

    public double ReportedPitchAdjustmentRate => PitchAdjustmentRate;
    public double ReportedPitchAdjustmentBandwidth => StandardDeviationMultiplier;

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    {
        if (HarmonyMemorySize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(HarmonyMemorySize));
        }
        if (MaximumImprovisations <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(MaximumImprovisations));
        }
        if (!double.IsFinite(HarmonyMemoryConsiderationRate) ||
            HarmonyMemoryConsiderationRate < 0.0 ||
            HarmonyMemoryConsiderationRate > 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(HarmonyMemoryConsiderationRate));
        }
        if (!double.IsFinite(PitchAdjustmentRate) ||
            PitchAdjustmentRate < 0.0 || PitchAdjustmentRate > 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(PitchAdjustmentRate));
        }
        if (!double.IsFinite(StandardDeviationMultiplier) ||
            StandardDeviationMultiplier < 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(StandardDeviationMultiplier));
        }

    }
}
