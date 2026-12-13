using MetaheuristicsPlatform.Parameters;

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch;

public sealed class ImprovedHarmonySearchDifferentialMutationParameters : IMetaheuristicParameters
{
    /// <summary>Gets the configured number of solutions retained in harmony memory.</summary>
    public int HarmonyMemorySize { get; init; } = 10; // Expose the capacity used when harmony memory is initialized.
    /// <summary>Configured limit on newly improvised harmonies.</summary>
    public int MaximumImprovisations { get; init; } = 10000;
    /// <summary>Gets the configured probability of drawing a coordinate from harmony memory.</summary>
    public double HarmonyMemoryConsiderationRate { get; init; } = 0.8; // Use this rate to choose between memory and exploration.

    public double ReportedPitchAdjustmentRate => 1.0;
    public double ReportedPitchAdjustmentBandwidth => 0.0;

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
        if (HarmonyMemorySize < 3)
        {
            throw new ArgumentOutOfRangeException(
                nameof(HarmonyMemorySize),
                "IHSDE requires at least three harmonies.");
        }

    }
}
