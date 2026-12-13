using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>Defines the settings passed to the Adaptive Harmony Search Differential Evolution implementation.</summary>
public sealed class AdaptiveHarmonySearchDifferentialEvolutionParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through AdaptiveHarmonySearchDifferentialEvolutionParameters.
{ // Keep the implementation and owned state for AdaptiveHarmonySearchDifferentialEvolutionParameters within this type.
    /// <summary>Gets the configured number of solutions retained in harmony memory.</summary>
    public int HarmonyMemorySize { get; init; } = 90; // Expose the capacity used when harmony memory is initialized.
    /// <summary>Configured limit on newly improvised harmonies.</summary>
    public int MaximumImprovisations { get; init; } = 100000; // Configured limit on newly improvised harmonies.
    /// <summary>Gets the configured probability of drawing a coordinate from harmony memory.</summary>
    public double HarmonyMemoryConsiderationRate { get; init; } = 0.99; // Use this rate to choose between memory and exploration.

    /// <summary>Gets the configured minimum harmony memory size for the search.</summary>
    /// <remarks>The property initializer supplies <c>5</c>.</remarks>
    public int MinimumHarmonyMemorySize { get; init; } = 5; // Gets the configured minimum harmony memory size for the search.
    /// <summary>Gets the configured maximum harmony memory size per dimension for the search.</summary>
    /// <remarks>The property initializer supplies <c>18</c>.</remarks>
    public int MaximumHarmonyMemorySizePerDimension { get; init; } = 18; // Gets the configured maximum harmony memory size per dimension for the search.
    /// <summary>Gets the configured maximum function evaluations per dimension for the search.</summary>
    /// <remarks>The property initializer supplies <c>10000</c>.</remarks>
    public int MaximumFunctionEvaluationsPerDimension { get; init; } = 10000; // Gets the configured maximum function evaluations per dimension for the search.
    /// <summary>Gets the configured learning period for the search.</summary>
    /// <remarks>The property initializer supplies <c>100</c>.</remarks>
    public int LearningPeriod { get; init; } = 100; // Gets the configured learning period for the search.
    /// <summary>Gets the configured pitch adjustment bandwidth for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.01</c>.</remarks>
    public double PitchAdjustmentBandwidth { get; init; } = 0.01; // Gets the configured pitch adjustment bandwidth for the search.
    /// <summary>Gets the configured initial pitch adjustment rate mean for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.5</c>.</remarks>
    public double InitialPitchAdjustmentRateMean { get; init; } = 0.5; // Gets the configured initial pitch adjustment rate mean for the search.
    /// <summary>Gets the configured initial scale factor mean for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.5</c>.</remarks>
    public double InitialScaleFactorMean { get; init; } = 0.5; // Gets the configured initial scale factor mean for the search.

    /// <summary>Pitch-adjustment rate exposed for reporting.</summary>
    public double ReportedPitchAdjustmentRate => InitialPitchAdjustmentRateMean; // Pitch-adjustment rate exposed for reporting.
    /// <summary>Pitch-adjustment bandwidth exposed for reporting.</summary>
    public double ReportedPitchAdjustmentBandwidth => PitchAdjustmentBandwidth; // Pitch-adjustment bandwidth exposed for reporting.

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
        if (MinimumHarmonyMemorySize < 5) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MinimumHarmonyMemorySize)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.
        if (MaximumHarmonyMemorySizePerDimension <= 0 || // Reject the invalid input or state before the remaining operation can use it.
            MaximumFunctionEvaluationsPerDimension <= 0 || // Allow this condition as an alternative to the preceding predicate.
            LearningPeriod <= 0) // Allow this final alternative to satisfy the branch condition.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MaximumHarmonyMemorySizePerDimension)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.
        if (!double.IsFinite(PitchAdjustmentBandwidth) || // Reject the invalid input or state before the remaining operation can use it.
            PitchAdjustmentBandwidth < 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(PitchAdjustmentBandwidth)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up AdaptiveHarmonySearchDifferentialEvolutionParameters.
