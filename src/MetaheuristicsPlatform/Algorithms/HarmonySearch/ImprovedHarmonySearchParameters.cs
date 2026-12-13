using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>
/// Parameters of the Improved Harmony Search algorithm of
/// Mahdavi, Fesanghary and Damangir (2007).
/// </summary>
public sealed class ImprovedHarmonySearchParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through ImprovedHarmonySearchParameters.
{ // Keep the implementation and owned state for ImprovedHarmonySearchParameters within this type.
    /// <summary>Gets the number of harmonies stored in Harmony Memory (HMS).</summary>
    public int HarmonyMemorySize { get; init; } = 5; // Gets the number of harmonies stored in Harmony Memory (HMS).

    /// <summary>Gets the maximum number of completed improvisations (NI).</summary>
    public int MaximumImprovisations { get; init; } = 1000; // Gets the maximum number of completed improvisations (NI).

    /// <summary>Gets the fixed Harmony Memory Considering Rate (HMCR).</summary>
    public double HarmonyMemoryConsiderationRate { get; init; } = 0.9; // Gets the fixed Harmony Memory Considering Rate (HMCR).

    /// <summary>Gets PAR_min.</summary>
    public double MinimumPitchAdjustmentRate { get; init; } = 0.01; // Gets PAR_min.

    /// <summary>Gets PAR_max.</summary>
    public double MaximumPitchAdjustmentRate { get; init; } = 0.99; // Gets PAR_max.

    /// <summary>Gets bw_min in absolute coordinate units.</summary>
    public double MinimumPitchAdjustmentBandwidth { get; init; } = 0.0001; // Gets bw_min in absolute coordinate units.

    /// <summary>Gets bw_max in absolute coordinate units.</summary>
    public double MaximumPitchAdjustmentBandwidth { get; init; } = 1.0; // Gets bw_max in absolute coordinate units.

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

        ValidateProbability( // Check the preconditions enforced by ValidateProbability before continuing.
            HarmonyMemoryConsiderationRate, // Use the current harmony memory consideration rate for ValidateProbability.
            nameof(HarmonyMemoryConsiderationRate)); // Use the value computed by nameof as an input to ValidateProbability.

        ValidateProbability( // Check the preconditions enforced by ValidateProbability before continuing.
            MinimumPitchAdjustmentRate, // Use the current minimum pitch adjustment rate for ValidateProbability.
            nameof(MinimumPitchAdjustmentRate)); // Use the value computed by nameof as an input to ValidateProbability.

        ValidateProbability( // Check the preconditions enforced by ValidateProbability before continuing.
            MaximumPitchAdjustmentRate, // Use the current maximum pitch adjustment rate for ValidateProbability.
            nameof(MaximumPitchAdjustmentRate)); // Use the value computed by nameof as an input to ValidateProbability.

        if (MinimumPitchAdjustmentRate > // Reject the invalid input or state before the remaining operation can use it.
            MaximumPitchAdjustmentRate) // Use the maximum pitch adjustment rate on the right side of the range comparison.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "PAR_min must not exceed PAR_max."); // Supply this fixed value at argument 1 of ArgumentException.
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(MinimumPitchAdjustmentBandwidth) || // Reject the invalid input or state before the remaining operation can use it.
            MinimumPitchAdjustmentBandwidth <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MinimumPitchAdjustmentBandwidth), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                MinimumPitchAdjustmentBandwidth, // Supply MinimumPitchAdjustmentBandwidth as input 2 to ArgumentOutOfRangeException.
                "bw_min must be finite and strictly positive."); // Supply this fixed value at argument 3 of ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(MaximumPitchAdjustmentBandwidth) || // Reject the invalid input or state before the remaining operation can use it.
            MaximumPitchAdjustmentBandwidth <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MaximumPitchAdjustmentBandwidth), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                MaximumPitchAdjustmentBandwidth, // Supply MaximumPitchAdjustmentBandwidth as input 2 to ArgumentOutOfRangeException.
                "bw_max must be finite and strictly positive."); // Supply this fixed value at argument 3 of ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (MinimumPitchAdjustmentBandwidth > // Reject the invalid input or state before the remaining operation can use it.
            MaximumPitchAdjustmentBandwidth) // Use the maximum pitch adjustment bandwidth on the right side of the range comparison.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "bw_min must not exceed bw_max."); // Supply this fixed value at argument 1 of ArgumentException.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.

    /// <summary>
    /// Returns PAR(t) = PAR_min + (PAR_max - PAR_min) * t / NI.
    /// The platform maps completed improvisations to t = 1,...,NI.
    /// </summary>
    public double GetPitchAdjustmentRate(int generation) // Expose the result of get pitch adjustment rate through the double contract.
    { // Resolve the requested value from the available inputs and state.
        Validate(); // Check the preconditions enforced by Validate before continuing.
        ValidateGeneration(generation); // Check the preconditions enforced by ValidateGeneration before continuing.

        double fraction = // Keep the fraction local to the operation that uses it below.
            (double)generation / // Use this value as the numerator.
            MaximumImprovisations; // Use this denominator to scale the numerator.

        return // Return the computed value without retaining local intermediate state.
            MinimumPitchAdjustmentRate + // Include the minimum pitch adjustment rate in the accumulated sum.
            ((MaximumPitchAdjustmentRate - // Include this value in the accumulated sum.
              MinimumPitchAdjustmentRate) * // Subtract the minimum pitch adjustment rate from the first term.
             fraction); // Use the fraction as a factor in the product.
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>
    /// Returns bw(t) = bw_max * exp((t/NI) * ln(bw_min/bw_max)).
    /// </summary>
    public double GetPitchAdjustmentBandwidth(int generation) // Returns bw(t) = bw_max * exp((t/NI) * ln(bw_min/bw_max)).
    { // Resolve the requested value from the available inputs and state.
        Validate(); // Check the preconditions enforced by Validate before continuing.
        ValidateGeneration(generation); // Check the preconditions enforced by ValidateGeneration before continuing.

        double fraction = // Keep the fraction local to the operation that uses it below.
            (double)generation / // Use this value as the numerator.
            MaximumImprovisations; // Use this denominator to scale the numerator.

        return // Return the computed value without retaining local intermediate state.
            MaximumPitchAdjustmentBandwidth * // Use the maximum pitch adjustment bandwidth as a factor in the product.
            Math.Exp( // Use this value as a factor in the product.
                fraction * // Use the fraction as a factor in the product.
                Math.Log( // Use this value as a factor in the product.
                    MinimumPitchAdjustmentBandwidth / // Use the minimum pitch adjustment bandwidth as the numerator.
                    MaximumPitchAdjustmentBandwidth)); // Use this denominator to scale the numerator.
    } // End the lookup after resolving the requested value or its failure path.

    private void ValidateGeneration(int generation) // Check the supplied state or options before letting downstream operations use them.
    { // Check the preconditions handled by ValidateGeneration.
        if (generation < 1 || // Reject the invalid input or state before the remaining operation can use it.
            generation > MaximumImprovisations) // Allow this final alternative to satisfy the branch condition.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(generation), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                generation, // Pass the current generation index to ArgumentOutOfRangeException.
                $"Generation must be in [1,{MaximumImprovisations}]."); // Report the diagnostic that identifies why this path cannot proceed.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.

    private static void ValidateProbability( // Check the supplied state or options before letting downstream operations use them.
        double value, // Receive the value through the double contract.
        string parameterName) // Receive the parameter name through the string contract.
    { // Check the preconditions handled by ValidateProbability.
        if (!double.IsFinite(value) || // Reject the invalid input or state before the remaining operation can use it.
            value < 0.0 || // Allow this condition as an alternative to the preceding predicate.
            value > 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                parameterName, // Supply parameterName as input 1 to ArgumentOutOfRangeException.
                value, // Supply value as input 2 to ArgumentOutOfRangeException.
                "Probability parameters must be finite and in [0,1]."); // Supply this fixed value at argument 3 of ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up ImprovedHarmonySearchParameters.
