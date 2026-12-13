using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>
/// Parameters of the canonical Harmony Search algorithm of Geem, Kim and Loganathan.
/// </summary>
public sealed class HarmonySearchParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through HarmonySearchParameters.
{ // Keep the implementation and owned state for HarmonySearchParameters within this type.
    /// <summary>Gets the number of harmonies stored in Harmony Memory (HMS).</summary>
    public int HarmonyMemorySize { get; init; } = 20; // Gets the number of harmonies stored in Harmony Memory (HMS).

    /// <summary>Gets the maximum number of completed improvisations.</summary>
    public int MaximumImprovisations { get; init; } = 1000; // Gets the maximum number of completed improvisations.

    /// <summary>Gets the Harmony Memory Considering Rate (HMCR).</summary>
    public double HarmonyMemoryConsiderationRate { get; init; } = 0.9; // Gets the Harmony Memory Considering Rate (HMCR).

    /// <summary>Gets the Pitch Adjusting Rate (PAR).</summary>
    public double PitchAdjustmentRate { get; init; } = 0.3; // Gets the Pitch Adjusting Rate (PAR).

    /// <summary>
    /// Gets the absolute pitch-adjustment bandwidth bw in search-space coordinate units.
    /// </summary>
    public double PitchAdjustmentBandwidth { get; init; } = 0.01; // Expose the pitch adjustment bandwidth through this member.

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
            PitchAdjustmentRate, // Use the current pitch adjustment rate for ValidateProbability.
            nameof(PitchAdjustmentRate)); // Use the value computed by nameof as an input to ValidateProbability.

        if (!double.IsFinite(PitchAdjustmentBandwidth) || // Reject the invalid input or state before the remaining operation can use it.
            PitchAdjustmentBandwidth < 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(PitchAdjustmentBandwidth), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                PitchAdjustmentBandwidth, // Supply PitchAdjustmentBandwidth as input 2 to ArgumentOutOfRangeException.
                "Pitch-adjustment bandwidth must be finite and non-negative."); // Supply this fixed value at argument 3 of ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.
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
} // End the scope of the members that make up HarmonySearchParameters.
