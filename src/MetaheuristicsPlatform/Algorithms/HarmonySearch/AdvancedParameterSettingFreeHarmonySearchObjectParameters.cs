using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>
/// Parameters of the object-dependent Advanced Parameter-Setting-Free
/// Harmony Search scheme of Jeong, Park, Geem and Sim (2020).
/// </summary>
public sealed class AdvancedParameterSettingFreeHarmonySearchObjectParameters : // Keep the state and operations for AdvancedParameterSettingFreeHarmonySearchObjectParameters together.
    IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through this implementation.
{ // Keep the implementation and owned state for AdvancedParameterSettingFreeHarmonySearchObjectParameters within this type.
    /// <summary>Gets the configured number of solutions retained in harmony memory.</summary>
    public int HarmonyMemorySize { get; init; } = 50; // Expose the capacity used when harmony memory is initialized.

    /// <summary>
    /// Safety ceiling supplied by the platform. The scientific Object-PSF
    /// termination quantity is TargetObjective.
    /// </summary>
    public int MaximumImprovisations { get; init; } = 20_000; // Expose the maximum improvisations through this member.

    /// <summary>
    /// Object value Loss_obj. Equation (7) is published for global minimization.
    /// </summary>
    public double TargetObjective { get; init; } = 0.0; // Expose the target objective through this member.

    /// <summary>
    /// Fixed rehearsal HMCR during the first HMS improvisations.
    /// The paper leaves this "specific value" underspecified; 0.5 is the
    /// platform default consistent with the paper's PSF rehearsal examples.
    /// </summary>
    public double RehearsalHarmonyMemoryConsiderationRate { get; init; } = 0.5; // Expose the rehearsal harmony memory consideration rate through this member.

    /// <summary>Fixed rehearsal PAR during the first HMS improvisations.</summary>
    public double RehearsalPitchAdjustmentRate { get; init; } = 0.5; // Fixed rehearsal PAR during the first HMS improvisations.

    /// <summary>
    /// Initial bandwidth before Equation (9) can be evaluated.
    /// 0.001 corresponds to the paper's typical 0.1% full-range HS bandwidth.
    /// </summary>
    public double InitialPitchAdjustmentBandwidthFractionOfRange { get; init; } = 0.001; // Expose the initial pitch adjustment bandwidth fraction of range through this member.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (HarmonyMemorySize <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(HarmonyMemorySize)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (MaximumImprovisations <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MaximumImprovisations)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(TargetObjective)) // Reject the invalid input or state before the remaining operation can use it.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(TargetObjective)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        ValidateProbability( // Check the preconditions enforced by ValidateProbability before continuing.
            RehearsalHarmonyMemoryConsiderationRate, // Use the current rehearsal harmony memory consideration rate for ValidateProbability.
            nameof(RehearsalHarmonyMemoryConsiderationRate)); // Use the value computed by nameof as an input to ValidateProbability.

        ValidateProbability( // Check the preconditions enforced by ValidateProbability before continuing.
            RehearsalPitchAdjustmentRate, // Use the current rehearsal pitch adjustment rate for ValidateProbability.
            nameof(RehearsalPitchAdjustmentRate)); // Use the value computed by nameof as an input to ValidateProbability.

        if (!double.IsFinite(InitialPitchAdjustmentBandwidthFractionOfRange) || // Reject the invalid input or state before the remaining operation can use it.
            InitialPitchAdjustmentBandwidthFractionOfRange < 0.0 || // Allow this condition as an alternative to the preceding predicate.
            InitialPitchAdjustmentBandwidthFractionOfRange > 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(InitialPitchAdjustmentBandwidthFractionOfRange)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.
    } // Return normally once the applicable validation checks have passed.

    /// <summary>Resolves the object-based memory consideration rate from rehearsal loss and dimension.</summary>
    /// <param name="lossMean">The aggregate rehearsal loss supplied to the rate formula.</param>
    /// <param name="lossStart">The reference loss at the start of rehearsal.</param>
    /// <param name="dimension">The number of coordinates in each candidate.</param>
    /// <returns>The rate used to consider harmony memory.</returns>
    public double GetObjectHarmonyMemoryConsiderationRate( // Resolves the object-based memory consideration rate from rehearsal loss and dimension.
        double lossMean, // The aggregate rehearsal loss supplied to the rate formula.
        double lossStart, // The reference loss at the start of rehearsal.
        int dimension) // The number of coordinates in each candidate.
    { // Resolve the requested value from the available inputs and state.
        if (!double.IsFinite(lossMean) || // Reject the invalid input or state before the remaining operation can use it.
            !double.IsFinite(lossStart)) // Allow this alternative condition to satisfy the check.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(dimension)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        double denominator = // Keep the denominator local to the operation that uses it below.
            lossStart - // Use the loss start as the starting value of the difference.
            TargetObjective; // Subtract the target objective from the first term.

        if (!(denominator > 0.0) || // Reject the invalid input or state before the remaining operation can use it.
            !double.IsFinite(denominator)) // Allow this alternative condition to satisfy the check.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Object PSF-HS requires Loss_start > Loss_obj while search continues."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.

        if (dimension == 1) // Apply the case that requires these values to match.
        { // Resolve this case immediately instead of running the rest of the operation.
            return 0.5; // Report the fixed numeric outcome for this case.
        } // Continue into the remaining work only when this early-return condition does not hold.

        double argument = // Keep the argument local to the operation that uses it below.
            10.0 - // Use this value as the starting value of the difference.
            (10.0 * // Subtract this value from the first term.
             ((lossMean - TargetObjective) / // Use this value as a factor in the product.
              denominator)) - // Use this denominator to scale the numerator.
            (5.0 / Math.Log(dimension)); // Subtract this value from the first term.

        return // Return the computed value without retaining local intermediate state.
            0.5 + // Include this value in the accumulated sum.
            (0.5 * Sigmoid(argument)); // Include this value in the accumulated sum.
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>Resolves the pitch adjustment rate from the memory consideration rate and dimension.</summary>
    /// <param name="harmonyMemoryConsiderationRate">The current probability of using harmony memory.</param>
    /// <param name="dimension">The number of coordinates in each candidate.</param>
    /// <returns>The rate used for pitch adjustment.</returns>
    public static double GetPitchAdjustmentRate( // Resolves the pitch adjustment rate from the memory consideration rate and dimension.
        double harmonyMemoryConsiderationRate, // The current probability of using harmony memory.
        int dimension) // The number of coordinates in each candidate.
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

    /// <summary>
    /// Equation (9) expressed as a fraction of U-L. This permits the exact
    /// scalar equation to be lifted coordinate-wise to heterogeneous boxes.
    /// </summary>
    public double GetAdaptiveBandwidthFraction( // Expose the result of get adaptive bandwidth fraction through the double contract.
        double previousBlockMean, // Receive the previous block mean through the double contract.
        double currentBlockMean, // Receive the current block mean through the double contract.
        double lossStart) // Receive the loss start through the double contract.
    { // Resolve the requested value from the available inputs and state.
        if (!double.IsFinite(previousBlockMean) || // Reject the invalid input or state before the remaining operation can use it.
            !double.IsFinite(currentBlockMean) || // Allow this alternative condition to satisfy the check.
            !double.IsFinite(lossStart)) // Allow this alternative condition to satisfy the check.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        double denominator = // Keep the denominator local to the operation that uses it below.
            lossStart - // Use the loss start as the starting value of the difference.
            TargetObjective; // Subtract the target objective from the first term.

        if (!(denominator > 0.0) || // Reject the invalid input or state before the remaining operation can use it.
            !double.IsFinite(denominator)) // Allow this alternative condition to satisfy the check.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Equation (9) requires Loss_start > Loss_obj."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.

        double candidate = // Keep the candidate local to the operation that uses it below.
            (previousBlockMean - // Use this value as the numerator.
             currentBlockMean) / // Subtract the current block mean from the first term.
            denominator; // Use this denominator to scale the numerator.

        if (candidate >= 0.0001) // Enter this case when the value reaches the upper side of the comparison boundary.
        { // Resolve this case immediately instead of running the rest of the operation.
            return candidate; // Return the candidate solution to the caller.
        } // Continue into the remaining work only when this early-return condition does not hold.

        return // Return the computed value without retaining local intermediate state.
            (1.0 - // Use this value as a factor in the product.
             ((lossStart - // Subtract this value from the first term.
               currentBlockMean) / // Subtract the current block mean from the first term.
              denominator)) * // Use this denominator to scale the numerator.
            0.1; // Use this value as a factor in the product.
    } // End the lookup after resolving the requested value or its failure path.

    private static void ValidateProbability( // Check the supplied state or options before letting downstream operations use them.
        double value, // Receive the value through the double contract.
        string parameterName) // Receive the parameter name through the string contract.
    { // Check the preconditions handled by ValidateProbability.
        if (!double.IsFinite(value) || // Reject the invalid input or state before the remaining operation can use it.
            value < 0.0 || // Allow this condition as an alternative to the preceding predicate.
            value > 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                parameterName); // Supply parameterName as input 1 to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.
    } // Return normally once the applicable validation checks have passed.

    private static double Sigmoid( // Expose the result of sigmoid through the double contract.
        double value) => // Receive the value through the double contract.
        1.0 / // Use this value as the numerator.
        (1.0 + // Use this denominator to scale the numerator.
         Math.Exp(-value)); // Include this value in the accumulated sum.
} // End the scope of the members that make up AdvancedParameterSettingFreeHarmonySearchObjectParameters.
