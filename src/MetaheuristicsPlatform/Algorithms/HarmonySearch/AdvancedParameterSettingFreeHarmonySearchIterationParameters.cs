using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>
/// Parameters of the iteration-dependent Advanced Parameter-Setting-Free
/// Harmony Search scheme of Jeong, Park, Geem and Sim (2020).
/// </summary>
public sealed class AdvancedParameterSettingFreeHarmonySearchIterationParameters :
    IMetaheuristicParameters
{ // Keep the implementation and owned state for AdvancedParameterSettingFreeHarmonySearchIterationParameters within this type.
    /// <summary>Gets Harmony Memory Size (HMS).</summary>
    public int HarmonyMemorySize { get; init; } = 50; // Gets Harmony Memory Size (HMS).

    /// <summary>Gets maximum improvisations NI used by the published HMCR schedule.</summary>
    public int MaximumImprovisations { get; init; } = 20_000; // Gets maximum improvisations NI used by the published HMCR schedule.

    /// <summary>
    /// Gets fixed pitch-adjustment bandwidth as a fraction of each coordinate range.
    /// The 2020 paper explicitly states that object-dependent adaptive bandwidth is
    /// unavailable for the iteration-dependent HMCR scheme.
    /// </summary>
    public double PitchAdjustmentBandwidthFractionOfRange { get; init; } = 0.001;

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (HarmonyMemorySize <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(HarmonyMemorySize),
                HarmonyMemorySize, // Use the current harmony memory size for ArgumentOutOfRangeException.
                "Harmony memory size must be positive.");
        } // Continue into the operation only when the guard permits it.

        if (MaximumImprovisations <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MaximumImprovisations),
                MaximumImprovisations,
                "Maximum improvisations must be positive.");
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(PitchAdjustmentBandwidthFractionOfRange) ||
            PitchAdjustmentBandwidthFractionOfRange < 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(PitchAdjustmentBandwidthFractionOfRange),
                PitchAdjustmentBandwidthFractionOfRange,
                "Bandwidth fraction must be finite and nonnegative.");
        } // Keep the validation failure inside the guard condition.
    } // Return normally once the applicable validation checks have passed.

    /// <summary>
    /// Gets the published iteration-dependent HMCR for one-based improvisation t.
    /// </summary>
    public double GetHarmonyMemoryConsiderationRate( // Gets the published iteration-dependent HMCR for one-based improvisation t.
        int improvisation,
        int dimension) // Use the coordinate count of the representation processed by this operation.
    { // Resolve the requested value from the available inputs and state.
        ValidateScheduleArguments(
            improvisation,
            dimension); // Pass the number of decision coordinates to ValidateScheduleArguments.

        if (dimension == 1)
        {
            // Equation (5) contains log(1)=0. The right-hand limit D -> 1+
            // sends -5/log(D) to -infinity, hence sigmoid(.) -> 0 and HMCR -> 0.5.
            return 0.5;
        }

        double argument =
            (10.0 * improvisation /
             MaximumImprovisations) -
            (5.0 / Math.Log(dimension));

        return
            0.5 +
            (0.5 * Sigmoid(argument));
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>Gets the published PAR from current HMCR and dimension.</summary>
    public static double GetPitchAdjustmentRate( // Gets the published PAR from current HMCR and dimension.
        double harmonyMemoryConsiderationRate,
        int dimension) // Use the coordinate count of the representation processed by this operation.
    { // Resolve the requested value from the available inputs and state.
        if (!double.IsFinite(harmonyMemoryConsiderationRate) ||
            harmonyMemoryConsiderationRate < 0.0 ||
            harmonyMemoryConsiderationRate > 1.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(harmonyMemoryConsiderationRate));
        } // Keep the validation failure inside the guard condition.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(dimension));
        } // Continue into the operation only when the guard permits it.

        return
            harmonyMemoryConsiderationRate *
            Sigmoid(
                (4.0 / dimension) -
                2.0);
    } // End the lookup after resolving the requested value or its failure path.

    private void ValidateScheduleArguments(
        int improvisation,
        int dimension) // Use the coordinate count of the representation processed by this operation.
    { // Check the preconditions handled by ValidateScheduleArguments.
        if (improvisation <= 0 ||
            improvisation > MaximumImprovisations)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(improvisation));
        } // Continue into the operation only when the guard permits it.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(dimension));
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.

    private static double Sigmoid(
        double value) =>
        1.0 /
        (1.0 +
         Math.Exp(-value));
} // End the scope of the members that make up AdvancedParameterSettingFreeHarmonySearchIterationParameters.
