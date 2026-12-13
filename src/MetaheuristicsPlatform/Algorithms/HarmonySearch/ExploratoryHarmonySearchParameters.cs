using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>Defines the settings passed to the Exploratory Harmony Search implementation.</summary>
public sealed class ExploratoryHarmonySearchParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through ExploratoryHarmonySearchParameters.
{ // Keep the implementation and owned state for ExploratoryHarmonySearchParameters within this type.
    /// <summary>Gets the configured number of solutions retained in harmony memory.</summary>
    public int HarmonyMemorySize { get; init; } = 10; // Expose the capacity used when harmony memory is initialized.
    /// <summary>Configured limit on newly improvised harmonies.</summary>
    public int MaximumImprovisations { get; init; } = 1000; // Configured limit on newly improvised harmonies.
    /// <summary>Gets the configured probability of drawing a coordinate from harmony memory.</summary>
    public double HarmonyMemoryConsiderationRate { get; init; } = 0.99; // Use this rate to choose between memory and exploration.
    /// <summary>Gets the configured pitch adjustment rate for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.33</c>.</remarks>
    public double PitchAdjustmentRate { get; init; } = 0.33; // Gets the configured pitch adjustment rate for the search.
    /// <summary>Gets the configured standard deviation multiplier for the search.</summary>
    /// <remarks>The property initializer supplies <c>1.17</c>.</remarks>
    public double StandardDeviationMultiplier { get; init; } = 1.17; // Gets the configured standard deviation multiplier for the search.

    /// <summary>Pitch-adjustment rate exposed for reporting.</summary>
    public double ReportedPitchAdjustmentRate => PitchAdjustmentRate; // Pitch-adjustment rate exposed for reporting.
    /// <summary>Pitch-adjustment bandwidth exposed for reporting.</summary>
    public double ReportedPitchAdjustmentBandwidth => StandardDeviationMultiplier; // Pitch-adjustment bandwidth exposed for reporting.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (HarmonyMemorySize <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(HarmonyMemorySize)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.
        if (MaximumImprovisations <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MaximumImprovisations)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.
        if (!double.IsFinite(HarmonyMemoryConsiderationRate) || // Reject the invalid input or state before the remaining operation can use it.
            HarmonyMemoryConsiderationRate < 0.0 || // Allow this condition as an alternative to the preceding predicate.
            HarmonyMemoryConsiderationRate > 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(HarmonyMemoryConsiderationRate)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.
        if (!double.IsFinite(PitchAdjustmentRate) || // Reject the invalid input or state before the remaining operation can use it.
            PitchAdjustmentRate < 0.0 || PitchAdjustmentRate > 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(PitchAdjustmentRate)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.
        if (!double.IsFinite(StandardDeviationMultiplier) || // Reject the invalid input or state before the remaining operation can use it.
            StandardDeviationMultiplier < 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(StandardDeviationMultiplier)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up ExploratoryHarmonySearchParameters.
