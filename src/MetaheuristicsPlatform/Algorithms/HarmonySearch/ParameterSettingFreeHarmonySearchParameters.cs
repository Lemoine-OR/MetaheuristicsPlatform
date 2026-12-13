using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch;

/// <summary>
/// Parameters of Parameter-Setting-Free Harmony Search (PSF-HS)
/// following Geem and Sim (2010).
/// </summary>
public sealed class ParameterSettingFreeHarmonySearchParameters :
    IMetaheuristicParameters
{ // Keep the implementation and owned state for ParameterSettingFreeHarmonySearchParameters within this type.
    /// <summary>Gets Harmony Memory Size (HMS).</summary>
    public int HarmonyMemorySize { get; init; } = 30; // Gets Harmony Memory Size (HMS).

    /// <summary>Gets the maximum number of completed improvisations.</summary>
    public int MaximumImprovisations { get; init; } = 3000; // Gets the maximum number of completed improvisations.

    /// <summary>
    /// Gets the number of Harmony-Memory-sized rehearsal cycles.
    /// A value of 3 reproduces the commonly reported conventional PSF rehearsal.
    /// </summary>
    public int RehearsalMemoryCycles { get; init; } = 3;

    /// <summary>
    /// Gets the pitch-adjustment bandwidth as a fraction of each coordinate range.
    /// PSF-HS removes manual HMCR/PAR setting, not the problem-scale bandwidth.
    /// </summary>
    public double PitchAdjustmentBandwidthFractionOfRange { get; init; } = 0.001;

    /// <summary>The fixed memory consideration rate used during rehearsal.</summary>
    public const double RehearsalHarmonyMemoryConsiderationRate = 0.5;
    /// <summary>The fixed pitch adjustment rate used during rehearsal.</summary>
    public const double RehearsalPitchAdjustmentRate = 0.5;

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (HarmonyMemorySize <= 0)
        {
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(HarmonyMemorySize),
                HarmonyMemorySize,
                "Harmony memory size must be positive.");
        }

        if (MaximumImprovisations <= 0)
        {
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MaximumImprovisations),
                MaximumImprovisations,
                "Maximum improvisations must be positive.");
        }

        if (RehearsalMemoryCycles <= 0)
        {
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(RehearsalMemoryCycles),
                RehearsalMemoryCycles,
                "Rehearsal memory cycles must be positive.");
        }

        if (!double.IsFinite(PitchAdjustmentBandwidthFractionOfRange) ||
            PitchAdjustmentBandwidthFractionOfRange < 0.0)
        {
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(PitchAdjustmentBandwidthFractionOfRange),
                PitchAdjustmentBandwidthFractionOfRange,
                "Pitch-adjustment bandwidth fraction must be finite and nonnegative.");
        }
    } // Return normally once the applicable validation checks have passed.

    /// <summary>Resolves the number of improvisations used during rehearsal.</summary>
    /// <returns>The rehearsal length.</returns>
    public int GetRehearsalImprovisations() // Resolves the number of improvisations used during rehearsal.
    {
        Validate();

        long requested =
            (long)HarmonyMemorySize *
            RehearsalMemoryCycles;

        return (int)Math.Min(
            requested,
            MaximumImprovisations);
    }
} // End the scope of the members that make up ParameterSettingFreeHarmonySearchParameters.
