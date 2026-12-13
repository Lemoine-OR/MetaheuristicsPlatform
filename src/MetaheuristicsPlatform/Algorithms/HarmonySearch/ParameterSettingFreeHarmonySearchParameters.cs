using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>
/// Parameters of Parameter-Setting-Free Harmony Search (PSF-HS)
/// following Geem and Sim (2010).
/// </summary>
public sealed class ParameterSettingFreeHarmonySearchParameters : // Keep the state and operations for ParameterSettingFreeHarmonySearchParameters together.
    IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through this implementation.
{ // Keep the implementation and owned state for ParameterSettingFreeHarmonySearchParameters within this type.
    /// <summary>Gets Harmony Memory Size (HMS).</summary>
    public int HarmonyMemorySize { get; init; } = 30; // Gets Harmony Memory Size (HMS).

    /// <summary>Gets the maximum number of completed improvisations.</summary>
    public int MaximumImprovisations { get; init; } = 3000; // Gets the maximum number of completed improvisations.

    /// <summary>
    /// Gets the number of Harmony-Memory-sized rehearsal cycles.
    /// A value of 3 reproduces the commonly reported conventional PSF rehearsal.
    /// </summary>
    public int RehearsalMemoryCycles { get; init; } = 3; // Expose the rehearsal memory cycles through this member.

    /// <summary>
    /// Gets the pitch-adjustment bandwidth as a fraction of each coordinate range.
    /// PSF-HS removes manual HMCR/PAR setting, not the problem-scale bandwidth.
    /// </summary>
    public double PitchAdjustmentBandwidthFractionOfRange { get; init; } = 0.001; // Expose the pitch adjustment bandwidth fraction of range through this member.

    /// <summary>The fixed memory consideration rate used during rehearsal.</summary>
    public const double RehearsalHarmonyMemoryConsiderationRate = 0.5; // Keep the rehearsal harmony memory consideration rate as state owned by this type.
    /// <summary>The fixed pitch adjustment rate used during rehearsal.</summary>
    public const double RehearsalPitchAdjustmentRate = 0.5; // Keep the rehearsal pitch adjustment rate as state owned by this type.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (HarmonyMemorySize <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(HarmonyMemorySize), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                HarmonyMemorySize, // Use the current harmony memory size for ArgumentOutOfRangeException.
                "Harmony memory size must be positive."); // Supply this fixed value at argument 3 of ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (MaximumImprovisations <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MaximumImprovisations), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                MaximumImprovisations, // Supply MaximumImprovisations as input 2 to ArgumentOutOfRangeException.
                "Maximum improvisations must be positive."); // Supply this fixed value at argument 3 of ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (RehearsalMemoryCycles <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(RehearsalMemoryCycles), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                RehearsalMemoryCycles, // Supply RehearsalMemoryCycles as input 2 to ArgumentOutOfRangeException.
                "Rehearsal memory cycles must be positive."); // Supply this fixed value at argument 3 of ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(PitchAdjustmentBandwidthFractionOfRange) || // Reject the invalid input or state before the remaining operation can use it.
            PitchAdjustmentBandwidthFractionOfRange < 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(PitchAdjustmentBandwidthFractionOfRange), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                PitchAdjustmentBandwidthFractionOfRange, // Supply PitchAdjustmentBandwidthFractionOfRange as input 2 to ArgumentOutOfRangeException.
                "Pitch-adjustment bandwidth fraction must be finite and nonnegative."); // Supply this fixed value at argument 3 of ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.
    } // Return normally once the applicable validation checks have passed.

    /// <summary>Resolves the number of improvisations used during rehearsal.</summary>
    /// <returns>The rehearsal length.</returns>
    public int GetRehearsalImprovisations() // Resolves the number of improvisations used during rehearsal.
    { // Resolve the requested value from the available inputs and state.
        Validate(); // Check the preconditions enforced by Validate before continuing.

        long requested = // Keep the requested local to the operation that uses it below.
            (long)HarmonyMemorySize * // Use this value as a factor in the product.
            RehearsalMemoryCycles; // Use the rehearsal memory cycles as a factor in the product.

        return (int)Math.Min( // Supply the final input to Min before using its outcome.
            requested, // Use this as the first value in the min comparison.
            MaximumImprovisations); // Compare against this second value before choosing the min.
    } // End the lookup after resolving the requested value or its failure path.
} // End the scope of the members that make up ParameterSettingFreeHarmonySearchParameters.
