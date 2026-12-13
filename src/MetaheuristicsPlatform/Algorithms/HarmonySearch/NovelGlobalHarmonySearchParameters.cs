using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>
/// Parameters of Novel Global Harmony Search (NGHS) following
/// Zou, Gao, Wu and Li (2010).
/// </summary>
public sealed class NovelGlobalHarmonySearchParameters : // Keep the state and operations for NovelGlobalHarmonySearchParameters together.
    IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through this implementation.
{ // Keep the implementation and owned state for NovelGlobalHarmonySearchParameters within this type.
    /// <summary>Gets Harmony Memory Size (HMS).</summary>
    public int HarmonyMemorySize { get; init; } = 5; // Gets Harmony Memory Size (HMS).

    /// <summary>Gets the maximum number of completed improvisations (NI).</summary>
    public int MaximumImprovisations { get; init; } = 1000; // Gets the maximum number of completed improvisations (NI).

    /// <summary>
    /// Gets the coordinate-wise genetic mutation probability p_m.
    /// The default 0.005 is the canonical continuous-optimization setting
    /// repeatedly reported for NGHS.
    /// </summary>
    public double MutationProbability { get; init; } = 0.005; // Expose the mutation probability through this member.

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

        if (!double.IsFinite(MutationProbability) || // Reject the invalid input or state before the remaining operation can use it.
            MutationProbability < 0.0 || // Allow this condition as an alternative to the preceding predicate.
            MutationProbability > 1.0) // Reject mutation probabilities above the upper endpoint of the unit interval.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MutationProbability), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                MutationProbability, // Supply MutationProbability as input 2 to ArgumentOutOfRangeException.
                "Mutation probability must be finite and in [0,1]."); // Supply this fixed value at argument 3 of ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up NovelGlobalHarmonySearchParameters.
