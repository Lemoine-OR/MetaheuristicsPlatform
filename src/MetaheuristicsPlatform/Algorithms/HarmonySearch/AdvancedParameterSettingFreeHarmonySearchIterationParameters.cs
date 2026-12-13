using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>
/// Parameters of the iteration-dependent Advanced Parameter-Setting-Free
/// Harmony Search scheme of Jeong, Park, Geem and Sim (2020).
/// </summary>
public sealed class AdvancedParameterSettingFreeHarmonySearchIterationParameters : // Keep the state and operations for AdvancedParameterSettingFreeHarmonySearchIterationParameters together.
    IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through this implementation.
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
    public double PitchAdjustmentBandwidthFractionOfRange { get; init; } = 0.001; // Expose the pitch adjustment bandwidth fraction of range through this member.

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

        if (!double.IsFinite(PitchAdjustmentBandwidthFractionOfRange) || // Reject the invalid input or state before the remaining operation can use it.
            PitchAdjustmentBandwidthFractionOfRange < 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(PitchAdjustmentBandwidthFractionOfRange), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                PitchAdjustmentBandwidthFractionOfRange, // Supply PitchAdjustmentBandwidthFractionOfRange as input 2 to ArgumentOutOfRangeException.
                "Bandwidth fraction must be finite and nonnegative."); // Supply this fixed value at argument 3 of ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.
    } // Return normally once the applicable validation checks have passed.

    /// <summary>
    /// Gets the published iteration-dependent HMCR for one-based improvisation t.
    /// </summary>
    public double GetHarmonyMemoryConsiderationRate( // Gets the published iteration-dependent HMCR for one-based improvisation t.
        int improvisation, // Receive the improvisation through the int contract.
        int dimension) // Use the coordinate count of the representation processed by this operation.
    { // Resolve the requested value from the available inputs and state.
        ValidateScheduleArguments( // Check the preconditions enforced by ValidateScheduleArguments before continuing.
            improvisation, // Supply improvisation as input 1 to ValidateScheduleArguments.
            dimension); // Pass the number of decision coordinates to ValidateScheduleArguments.

        if (dimension == 1) // Apply the case that requires these values to match.
        { // Resolve this case immediately instead of running the rest of the operation.
            // Equation (5) contains log(1)=0. The right-hand limit D -> 1+
            // sends -5/log(D) to -infinity, hence sigmoid(.) -> 0 and HMCR -> 0.5.
            return 0.5; // Report the fixed numeric outcome for this case.
        } // Continue into the remaining work only when this early-return condition does not hold.

        double argument = // Keep the argument local to the operation that uses it below.
            (10.0 * improvisation / // Use this value as the starting value of the difference.
             MaximumImprovisations) - // Use this denominator to scale the numerator.
            (5.0 / Math.Log(dimension)); // Subtract this value from the first term.

        return // Return the computed value without retaining local intermediate state.
            0.5 + // Include this value in the accumulated sum.
            (0.5 * Sigmoid(argument)); // Include this value in the accumulated sum.
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>Gets the published PAR from current HMCR and dimension.</summary>
    public static double GetPitchAdjustmentRate( // Gets the published PAR from current HMCR and dimension.
        double harmonyMemoryConsiderationRate, // Receive the harmony memory consideration rate through the double contract.
        int dimension) // Use the coordinate count of the representation processed by this operation.
    { // Resolve the requested value from the available inputs and state.
        if (!double.IsFinite(harmonyMemoryConsiderationRate) || // Reject the invalid input or state before the remaining operation can use it.
            harmonyMemoryConsiderationRate < 0.0 || // Allow this condition as an alternative to the preceding predicate.
            harmonyMemoryConsiderationRate > 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(harmonyMemoryConsiderationRate)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(dimension)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        return // Return the computed value without retaining local intermediate state.
            harmonyMemoryConsiderationRate * // Use the harmony memory consideration rate as a factor in the product.
            Sigmoid( // Use this value as a factor in the product.
                (4.0 / dimension) - // Use this value as the starting value of the difference.
                2.0); // Subtract this value from the first term.
    } // End the lookup after resolving the requested value or its failure path.

    private void ValidateScheduleArguments( // Check the supplied state or options before letting downstream operations use them.
        int improvisation, // Receive the improvisation through the int contract.
        int dimension) // Use the coordinate count of the representation processed by this operation.
    { // Check the preconditions handled by ValidateScheduleArguments.
        if (improvisation <= 0 || // Reject the invalid input or state before the remaining operation can use it.
            improvisation > MaximumImprovisations) // Allow this final alternative to satisfy the branch condition.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(improvisation)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(dimension)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.

    private static double Sigmoid( // Expose the result of sigmoid through the double contract.
        double value) => // Receive the value through the double contract.
        1.0 / // Use this value as the numerator.
        (1.0 + // Use this denominator to scale the numerator.
         Math.Exp(-value)); // Include this value in the accumulated sum.
} // End the scope of the members that make up AdvancedParameterSettingFreeHarmonySearchIterationParameters.
