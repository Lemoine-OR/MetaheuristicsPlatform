using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>
/// Parameters of Self-Adaptive Global-best Harmony Search (SGHS)
/// following Pan, Suganthan, Tasgetiren and Liang (2010).
/// </summary>
public sealed class SelfAdaptiveGlobalBestHarmonySearchParameters : // Keep the state and operations for SelfAdaptiveGlobalBestHarmonySearchParameters together.
    IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through this implementation.
{ // Keep the implementation and owned state for SelfAdaptiveGlobalBestHarmonySearchParameters within this type.
    /// <summary>The lower bound for the sampled memory consideration rate.</summary>
    public const double HarmonyMemoryConsiderationRateMinimum = 0.9; // Keep the harmony memory consideration rate minimum as state owned by this type.
    /// <summary>The upper bound for the sampled memory consideration rate.</summary>
    public const double HarmonyMemoryConsiderationRateMaximum = 1.0; // Keep the harmony memory consideration rate maximum as state owned by this type.
    /// <summary>The lower bound for the sampled pitch adjustment rate.</summary>
    public const double PitchAdjustmentRateMinimum = 0.0; // Keep the pitch adjustment rate minimum as state owned by this type.
    /// <summary>The upper bound for the sampled pitch adjustment rate.</summary>
    public const double PitchAdjustmentRateMaximum = 1.0; // Keep the pitch adjustment rate maximum as state owned by this type.
    /// <summary>The standard deviation used to sample the memory consideration rate.</summary>
    public const double HarmonyMemoryConsiderationRateStandardDeviation = 0.01; // Keep the harmony memory consideration rate standard deviation as state owned by this type.
    /// <summary>The standard deviation used to sample the pitch adjustment rate.</summary>
    public const double PitchAdjustmentRateStandardDeviation = 0.05; // Keep the pitch adjustment rate standard deviation as state owned by this type.

    /// <summary>Gets Harmony Memory Size (HMS).</summary>
    public int HarmonyMemorySize { get; init; } = 5; // Gets Harmony Memory Size (HMS).

    /// <summary>Gets the maximum number of completed improvisations (NI).</summary>
    public int MaximumImprovisations { get; init; } = 1000; // Gets the maximum number of completed improvisations (NI).

    /// <summary>Gets the initial mean HMCRm.</summary>
    public double InitialMeanHarmonyMemoryConsiderationRate { get; init; } = 0.98; // Gets the initial mean HMCRm.

    /// <summary>Gets the initial mean PARm.</summary>
    public double InitialMeanPitchAdjustmentRate { get; init; } = 0.9; // Gets the initial mean PARm.

    /// <summary>Gets the learning period LP.</summary>
    public int LearningPeriod { get; init; } = 100; // Gets the learning period LP.

    /// <summary>
    /// Gets BWmin in absolute coordinate units.
    /// Pan et al.'s experimental setting is 0.0005.
    /// </summary>
    public double MinimumPitchAdjustmentBandwidth { get; init; } = 0.0005; // Expose the minimum pitch adjustment bandwidth through this member.

    /// <summary>
    /// Gets the fraction used to lift the paper's BWmax=(UB-LB)/10 prescription
    /// coordinate-wise to a bounded box. The canonical default is 0.1.
    /// </summary>
    public double MaximumPitchAdjustmentBandwidthFractionOfRange { get; init; } = 0.1; // Expose the maximum pitch adjustment bandwidth fraction of range through this member.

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

        if (LearningPeriod <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(LearningPeriod), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                LearningPeriod, // Supply LearningPeriod as input 2 to ArgumentOutOfRangeException.
                "Learning period must be positive."); // Supply this fixed value at argument 3 of ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        ValidateInRange( // Check the preconditions enforced by ValidateInRange before continuing.
            InitialMeanHarmonyMemoryConsiderationRate, // Use the current initial mean harmony memory consideration rate for ValidateInRange.
            HarmonyMemoryConsiderationRateMinimum, // Supply HarmonyMemoryConsiderationRateMinimum as input 2 to ValidateInRange.
            HarmonyMemoryConsiderationRateMaximum, // Supply HarmonyMemoryConsiderationRateMaximum as input 3 to ValidateInRange.
            nameof(InitialMeanHarmonyMemoryConsiderationRate)); // Use the value computed by nameof as an input to ValidateInRange.

        ValidateInRange( // Check the preconditions enforced by ValidateInRange before continuing.
            InitialMeanPitchAdjustmentRate, // Use the current initial mean pitch adjustment rate for ValidateInRange.
            PitchAdjustmentRateMinimum, // Supply PitchAdjustmentRateMinimum as input 2 to ValidateInRange.
            PitchAdjustmentRateMaximum, // Supply PitchAdjustmentRateMaximum as input 3 to ValidateInRange.
            nameof(InitialMeanPitchAdjustmentRate)); // Use the value computed by nameof as an input to ValidateInRange.

        if (!double.IsFinite(MinimumPitchAdjustmentBandwidth) || // Reject the invalid input or state before the remaining operation can use it.
            MinimumPitchAdjustmentBandwidth <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MinimumPitchAdjustmentBandwidth), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                MinimumPitchAdjustmentBandwidth, // Supply MinimumPitchAdjustmentBandwidth as input 2 to ArgumentOutOfRangeException.
                "BWmin must be finite and strictly positive."); // Supply this fixed value at argument 3 of ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(MaximumPitchAdjustmentBandwidthFractionOfRange) || // Reject the invalid input or state before the remaining operation can use it.
            MaximumPitchAdjustmentBandwidthFractionOfRange <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MaximumPitchAdjustmentBandwidthFractionOfRange), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                MaximumPitchAdjustmentBandwidthFractionOfRange, // Supply MaximumPitchAdjustmentBandwidthFractionOfRange as input 2 to ArgumentOutOfRangeException.
                "The BWmax range fraction must be finite and strictly positive."); // Supply this fixed value at argument 3 of ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.
    } // Return normally once the applicable validation checks have passed.

    /// <summary>
    /// Returns the SGHS bandwidth for one coordinate.
    /// </summary>
    /// <remarks>
    /// The paper uses BWmax=(UB-LB)/10 in its continuous experiments. The platform
    /// generalizes this prescription coordinate-wise for heterogeneous boxes.
    /// </remarks>
    public double GetPitchAdjustmentBandwidth( // Returns the SGHS bandwidth for one coordinate.
        int generation, // Use the current generation index supplied by the caller.
        double coordinateSpan) // Receive the coordinate span through the double contract.
    { // Resolve the requested value from the available inputs and state.
        Validate(); // Check the preconditions enforced by Validate before continuing.

        if (generation < 1 || // Reject the invalid input or state before the remaining operation can use it.
            generation > MaximumImprovisations) // Allow this final alternative to satisfy the branch condition.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(generation), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                generation, // Pass the current generation index to ArgumentOutOfRangeException.
                $"Generation must be in [1,{MaximumImprovisations}]."); // Report the diagnostic that identifies why this path cannot proceed.
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(coordinateSpan) || // Reject the invalid input or state before the remaining operation can use it.
            coordinateSpan <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(coordinateSpan), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                coordinateSpan, // Supply coordinateSpan as input 2 to ArgumentOutOfRangeException.
                "Coordinate span must be finite and strictly positive."); // Supply this fixed value at argument 3 of ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        double maximumBandwidth = // Keep the maximum bandwidth local to the operation that uses it below.
            MaximumPitchAdjustmentBandwidthFractionOfRange * // Use the maximum pitch adjustment bandwidth fraction of range as a factor in the product.
            coordinateSpan; // Use the coordinate span as a factor in the product.

        if (maximumBandwidth < // Reject the invalid input or state before the remaining operation can use it.
            MinimumPitchAdjustmentBandwidth) // Use the minimum pitch adjustment bandwidth on the right side of the range comparison.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "The configured SGHS BWmin exceeds the coordinate-wise BWmax. " + // Include this value in the accumulated sum.
                "Lower BWmin or increase the BWmax fraction."); // Include this value in the accumulated sum.
        } // Continue into the operation only when the guard permits it.

        if ((2L * generation) >= MaximumImprovisations) // Enter this case when the value reaches the upper side of the comparison boundary.
        { // Resolve this case immediately instead of running the rest of the operation.
            return MinimumPitchAdjustmentBandwidth; // Pass the resulting minimum pitch adjustment bandwidth back to the caller.
        } // Continue into the remaining work only when this early-return condition does not hold.

        return // Return the computed value without retaining local intermediate state.
            maximumBandwidth - // Use the maximum bandwidth as the starting value of the difference.
            (((maximumBandwidth - // Subtract this value from the first term.
               MinimumPitchAdjustmentBandwidth) / // Subtract the minimum pitch adjustment bandwidth from the first term.
              MaximumImprovisations) * // Use this denominator to scale the numerator.
             (2.0 * generation)); // Use this value as a factor in the product.
    } // End the lookup after resolving the requested value or its failure path.

    private static void ValidateInRange( // Check the supplied state or options before letting downstream operations use them.
        double value, // Receive the value through the double contract.
        double minimum, // Receive the minimum through the double contract.
        double maximum, // Receive the maximum through the double contract.
        string parameterName) // Receive the parameter name through the string contract.
    { // Check the preconditions handled by ValidateInRange.
        if (!double.IsFinite(value) || // Reject the invalid input or state before the remaining operation can use it.
            value < minimum || // Allow this condition as an alternative to the preceding predicate.
            value > maximum) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                parameterName, // Supply parameterName as input 1 to ArgumentOutOfRangeException.
                value, // Supply value as input 2 to ArgumentOutOfRangeException.
                $"Value must be finite and in [{minimum},{maximum}]."); // Report the diagnostic that identifies why this path cannot proceed.
        } // Keep the validation failure inside the guard condition.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up SelfAdaptiveGlobalBestHarmonySearchParameters.
