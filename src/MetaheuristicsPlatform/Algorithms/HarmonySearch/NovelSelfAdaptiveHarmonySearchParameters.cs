using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>Defines the settings passed to the Novel Self Adaptive Harmony Search implementation.</summary>
public sealed class NovelSelfAdaptiveHarmonySearchParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through NovelSelfAdaptiveHarmonySearchParameters.
{ // Keep the implementation and owned state for NovelSelfAdaptiveHarmonySearchParameters within this type.
    /// <summary>Gets the configured number of solutions retained in harmony memory.</summary>
    public int HarmonyMemorySize { get; init; } = 10; // Expose the capacity used when harmony memory is initialized.
    /// <summary>Configured limit on newly improvised harmonies.</summary>
    public int MaximumImprovisations { get; init; } = 50000; // Configured limit on newly improvised harmonies.
    /// <summary>Gets the configured fitness standard deviation threshold for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.0001</c>.</remarks>
    public double FitnessStandardDeviationThreshold { get; init; } = 0.0001; // Gets the configured fitness standard deviation threshold for the search.

    // HMCR is dimension-derived in NSHS; this property is a state-report fallback.
    /// <summary>Gets the configured probability of drawing a coordinate from harmony memory.</summary>
    public double HarmonyMemoryConsiderationRate { get; init; } = 0.5; // Use this rate to choose between memory and exploration.
    /// <summary>Pitch-adjustment rate exposed for reporting.</summary>
    public double ReportedPitchAdjustmentRate => 0.0; // Pitch-adjustment rate exposed for reporting.
    /// <summary>Pitch-adjustment bandwidth exposed for reporting.</summary>
    public double ReportedPitchAdjustmentBandwidth => FitnessStandardDeviationThreshold; // Pitch-adjustment bandwidth exposed for reporting.

    /// <summary>Resolves the dimension-dependent memory consideration rate.</summary>
    /// <param name="dimension">The number of coordinates in each candidate.</param>
    /// <returns>The rate used to consider harmony memory.</returns>
    public static double GetHarmonyMemoryConsiderationRate(int dimension) // Resolves the dimension-dependent memory consideration rate.
    { // Resolve the requested value from the available inputs and state.
        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(dimension)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.
        return 1.0 - (1.0 / (dimension + 1.0)); // Return the computed value without retaining local intermediate state.
    } // End the lookup after resolving the requested value or its failure path.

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
        if (!double.IsFinite(FitnessStandardDeviationThreshold) || // Reject the invalid input or state before the remaining operation can use it.
            FitnessStandardDeviationThreshold <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(FitnessStandardDeviationThreshold)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up NovelSelfAdaptiveHarmonySearchParameters.
