using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>
/// Parameters of Global-best Harmony Search (GHS) following Omran and Mahdavi (2008).
/// </summary>
public sealed class GlobalBestHarmonySearchParameters : IMetaheuristicParameters
{ // Keep the implementation and owned state for GlobalBestHarmonySearchParameters within this type.
    /// <summary>Gets the Harmony Memory Size (HMS).</summary>
    public int HarmonyMemorySize { get; init; } = 5; // Gets the Harmony Memory Size (HMS).

    /// <summary>Gets the maximum number of completed improvisations (NI).</summary>
    public int MaximumImprovisations { get; init; } = 1000; // Gets the maximum number of completed improvisations (NI).

    /// <summary>Gets the fixed Harmony Memory Considering Rate (HMCR).</summary>
    public double HarmonyMemoryConsiderationRate { get; init; } = 0.9; // Gets the fixed Harmony Memory Considering Rate (HMCR).

    /// <summary>Gets PAR_min.</summary>
    public double MinimumPitchAdjustmentRate { get; init; } = 0.01; // Gets PAR_min.

    /// <summary>Gets PAR_max.</summary>
    public double MaximumPitchAdjustmentRate { get; init; } = 0.99; // Gets PAR_max.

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

        ValidateProbability(
            HarmonyMemoryConsiderationRate, // Use the current harmony memory consideration rate for ValidateProbability.
            nameof(HarmonyMemoryConsiderationRate));

        ValidateProbability(
            MinimumPitchAdjustmentRate, // Use the current minimum pitch adjustment rate for ValidateProbability.
            nameof(MinimumPitchAdjustmentRate));

        ValidateProbability(
            MaximumPitchAdjustmentRate, // Use the current maximum pitch adjustment rate for ValidateProbability.
            nameof(MaximumPitchAdjustmentRate));

        if (MinimumPitchAdjustmentRate >
            MaximumPitchAdjustmentRate)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "PAR_min must not exceed PAR_max.");
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.

    /// <summary>
    /// Returns the IHS/GHS dynamic schedule
    /// PAR(t) = PAR_min + (PAR_max - PAR_min) * t / NI.
    /// The platform maps configured improvisations to t = 1,...,NI.
    /// </summary>
    public double GetPitchAdjustmentRate(int generation)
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

        double fraction =
            (double)generation /
            MaximumImprovisations;

        return
            MinimumPitchAdjustmentRate +
            ((MaximumPitchAdjustmentRate -
              MinimumPitchAdjustmentRate) *
             fraction);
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
                parameterName,
                value,
                "Probability parameters must be finite and in [0,1].");
        } // Keep the validation failure inside the guard condition.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up GlobalBestHarmonySearchParameters.
