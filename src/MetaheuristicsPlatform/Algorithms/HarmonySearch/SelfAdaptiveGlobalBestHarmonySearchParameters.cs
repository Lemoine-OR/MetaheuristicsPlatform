using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>
/// Parameters of Self-Adaptive Global-best Harmony Search (SGHS)
/// following Pan, Suganthan, Tasgetiren and Liang (2010).
/// </summary>
public sealed class SelfAdaptiveGlobalBestHarmonySearchParameters :
    IMetaheuristicParameters
{ // Keep the implementation and owned state for SelfAdaptiveGlobalBestHarmonySearchParameters within this type.
    /// <summary>The lower bound for the sampled memory consideration rate.</summary>
    public const double HarmonyMemoryConsiderationRateMinimum = 0.9;
    /// <summary>The upper bound for the sampled memory consideration rate.</summary>
    public const double HarmonyMemoryConsiderationRateMaximum = 1.0;
    /// <summary>The lower bound for the sampled pitch adjustment rate.</summary>
    public const double PitchAdjustmentRateMinimum = 0.0;
    /// <summary>The upper bound for the sampled pitch adjustment rate.</summary>
    public const double PitchAdjustmentRateMaximum = 1.0;
    /// <summary>The standard deviation used to sample the memory consideration rate.</summary>
    public const double HarmonyMemoryConsiderationRateStandardDeviation = 0.01;
    /// <summary>The standard deviation used to sample the pitch adjustment rate.</summary>
    public const double PitchAdjustmentRateStandardDeviation = 0.05;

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
    public double MinimumPitchAdjustmentBandwidth { get; init; } = 0.0005;

    /// <summary>
    /// Gets the fraction used to lift the paper's BWmax=(UB-LB)/10 prescription
    /// coordinate-wise to a bounded box. The canonical default is 0.1.
    /// </summary>
    public double MaximumPitchAdjustmentBandwidthFractionOfRange { get; init; } = 0.1;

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

        if (LearningPeriod <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(LearningPeriod),
                LearningPeriod,
                "Learning period must be positive.");
        } // Continue into the operation only when the guard permits it.

        ValidateInRange(
            InitialMeanHarmonyMemoryConsiderationRate, // Use the current initial mean harmony memory consideration rate for ValidateInRange.
            HarmonyMemoryConsiderationRateMinimum,
            HarmonyMemoryConsiderationRateMaximum,
            nameof(InitialMeanHarmonyMemoryConsiderationRate));

        ValidateInRange(
            InitialMeanPitchAdjustmentRate, // Use the current initial mean pitch adjustment rate for ValidateInRange.
            PitchAdjustmentRateMinimum,
            PitchAdjustmentRateMaximum,
            nameof(InitialMeanPitchAdjustmentRate));

        if (!double.IsFinite(MinimumPitchAdjustmentBandwidth) ||
            MinimumPitchAdjustmentBandwidth <= 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MinimumPitchAdjustmentBandwidth),
                MinimumPitchAdjustmentBandwidth,
                "BWmin must be finite and strictly positive.");
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(MaximumPitchAdjustmentBandwidthFractionOfRange) ||
            MaximumPitchAdjustmentBandwidthFractionOfRange <= 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MaximumPitchAdjustmentBandwidthFractionOfRange),
                MaximumPitchAdjustmentBandwidthFractionOfRange,
                "The BWmax range fraction must be finite and strictly positive.");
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
        double coordinateSpan)
    { // Resolve the requested value from the available inputs and state.
        Validate();

        if (generation < 1 ||
            generation > MaximumImprovisations)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(generation),
                generation, // Pass the current generation index to ArgumentOutOfRangeException.
                $"Generation must be in [1,{MaximumImprovisations}].");
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(coordinateSpan) ||
            coordinateSpan <= 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(coordinateSpan),
                coordinateSpan,
                "Coordinate span must be finite and strictly positive.");
        } // Keep the validation failure inside the guard condition.

        double maximumBandwidth =
            MaximumPitchAdjustmentBandwidthFractionOfRange *
            coordinateSpan;

        if (maximumBandwidth <
            MinimumPitchAdjustmentBandwidth)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "The configured SGHS BWmin exceeds the coordinate-wise BWmax. " +
                "Lower BWmin or increase the BWmax fraction.");
        } // Continue into the operation only when the guard permits it.

        if ((2L * generation) >= MaximumImprovisations)
        {
            return MinimumPitchAdjustmentBandwidth; // Pass the resulting minimum pitch adjustment bandwidth back to the caller.
        }

        return
            maximumBandwidth -
            (((maximumBandwidth -
               MinimumPitchAdjustmentBandwidth) /
              MaximumImprovisations) *
             (2.0 * generation));
    } // End the lookup after resolving the requested value or its failure path.

    private static void ValidateInRange(
        double value,
        double minimum,
        double maximum,
        string parameterName)
    { // Check the preconditions handled by ValidateInRange.
        if (!double.IsFinite(value) ||
            value < minimum ||
            value > maximum)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                parameterName,
                value,
                $"Value must be finite and in [{minimum},{maximum}].");
        } // Keep the validation failure inside the guard condition.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up SelfAdaptiveGlobalBestHarmonySearchParameters.
