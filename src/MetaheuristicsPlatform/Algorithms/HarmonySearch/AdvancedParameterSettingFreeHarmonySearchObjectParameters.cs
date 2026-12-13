using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>
/// Parameters of the object-dependent Advanced Parameter-Setting-Free
/// Harmony Search scheme of Jeong, Park, Geem and Sim (2020).
/// </summary>
public sealed class AdvancedParameterSettingFreeHarmonySearchObjectParameters :
    IMetaheuristicParameters
{ // Keep the implementation and owned state for AdvancedParameterSettingFreeHarmonySearchObjectParameters within this type.
    /// <summary>Gets the configured number of solutions retained in harmony memory.</summary>
    public int HarmonyMemorySize { get; init; } = 50; // Expose the capacity used when harmony memory is initialized.

    /// <summary>
    /// Safety ceiling supplied by the platform. The scientific Object-PSF
    /// termination quantity is TargetObjective.
    /// </summary>
    public int MaximumImprovisations { get; init; } = 20_000;

    /// <summary>
    /// Object value Loss_obj. Equation (7) is published for global minimization.
    /// </summary>
    public double TargetObjective { get; init; } = 0.0;

    /// <summary>
    /// Fixed rehearsal HMCR during the first HMS improvisations.
    /// The paper leaves this "specific value" underspecified; 0.5 is the
    /// platform default consistent with the paper's PSF rehearsal examples.
    /// </summary>
    public double RehearsalHarmonyMemoryConsiderationRate { get; init; } = 0.5;

    /// <summary>Fixed rehearsal PAR during the first HMS improvisations.</summary>
    public double RehearsalPitchAdjustmentRate { get; init; } = 0.5; // Fixed rehearsal PAR during the first HMS improvisations.

    /// <summary>
    /// Initial bandwidth before Equation (9) can be evaluated.
    /// 0.001 corresponds to the paper's typical 0.1% full-range HS bandwidth.
    /// </summary>
    public double InitialPitchAdjustmentBandwidthFractionOfRange { get; init; } = 0.001;

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (HarmonyMemorySize <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(HarmonyMemorySize));
        } // Continue into the operation only when the guard permits it.

        if (MaximumImprovisations <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MaximumImprovisations));
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(TargetObjective))
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(TargetObjective));
        } // Keep the validation failure inside the guard condition.

        ValidateProbability(
            RehearsalHarmonyMemoryConsiderationRate, // Use the current rehearsal harmony memory consideration rate for ValidateProbability.
            nameof(RehearsalHarmonyMemoryConsiderationRate));

        ValidateProbability(
            RehearsalPitchAdjustmentRate, // Use the current rehearsal pitch adjustment rate for ValidateProbability.
            nameof(RehearsalPitchAdjustmentRate));

        if (!double.IsFinite(InitialPitchAdjustmentBandwidthFractionOfRange) ||
            InitialPitchAdjustmentBandwidthFractionOfRange < 0.0 ||
            InitialPitchAdjustmentBandwidthFractionOfRange > 1.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(InitialPitchAdjustmentBandwidthFractionOfRange));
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
        if (!double.IsFinite(lossMean) ||
            !double.IsFinite(lossStart))
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException();
        } // Keep the validation failure inside the guard condition.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(dimension));
        } // Continue into the operation only when the guard permits it.

        double denominator =
            lossStart -
            TargetObjective;

        if (!(denominator > 0.0) ||
            !double.IsFinite(denominator))
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Object PSF-HS requires Loss_start > Loss_obj while search continues.");
        } // Keep the validation failure inside the guard condition.

        if (dimension == 1)
        {
            return 0.5;
        }

        double argument =
            10.0 -
            (10.0 *
             ((lossMean - TargetObjective) /
              denominator)) -
            (5.0 / Math.Log(dimension));

        return
            0.5 +
            (0.5 * Sigmoid(argument));
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>Resolves the pitch adjustment rate from the memory consideration rate and dimension.</summary>
    /// <param name="harmonyMemoryConsiderationRate">The current probability of using harmony memory.</param>
    /// <param name="dimension">The number of coordinates in each candidate.</param>
    /// <returns>The rate used for pitch adjustment.</returns>
    public static double GetPitchAdjustmentRate( // Resolves the pitch adjustment rate from the memory consideration rate and dimension.
        double harmonyMemoryConsiderationRate, // The current probability of using harmony memory.
        int dimension) // The number of coordinates in each candidate.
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

    /// <summary>
    /// Equation (9) expressed as a fraction of U-L. This permits the exact
    /// scalar equation to be lifted coordinate-wise to heterogeneous boxes.
    /// </summary>
    public double GetAdaptiveBandwidthFraction(
        double previousBlockMean,
        double currentBlockMean,
        double lossStart)
    { // Resolve the requested value from the available inputs and state.
        if (!double.IsFinite(previousBlockMean) ||
            !double.IsFinite(currentBlockMean) ||
            !double.IsFinite(lossStart))
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException();
        } // Keep the validation failure inside the guard condition.

        double denominator =
            lossStart -
            TargetObjective;

        if (!(denominator > 0.0) ||
            !double.IsFinite(denominator))
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Equation (9) requires Loss_start > Loss_obj.");
        } // Keep the validation failure inside the guard condition.

        double candidate =
            (previousBlockMean -
             currentBlockMean) /
            denominator;

        if (candidate >= 0.0001)
        {
            return candidate; // Return the candidate solution to the caller.
        }

        return
            (1.0 -
             ((lossStart -
               currentBlockMean) /
              denominator)) *
            0.1;
    } // End the lookup after resolving the requested value or its failure path.

    private static void ValidateProbability(
        double value,
        string parameterName)
    { // Check the preconditions handled by ValidateProbability.
        if (!double.IsFinite(value) ||
            value < 0.0 ||
            value > 1.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                parameterName);
        } // Keep the validation failure inside the guard condition.
    } // Return normally once the applicable validation checks have passed.

    private static double Sigmoid(
        double value) =>
        1.0 /
        (1.0 +
         Math.Exp(-value));
} // End the scope of the members that make up AdvancedParameterSettingFreeHarmonySearchObjectParameters.
