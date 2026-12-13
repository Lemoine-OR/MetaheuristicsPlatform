using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>
/// Parameters of Novel Global Harmony Search (NGHS) following
/// Zou, Gao, Wu and Li (2010).
/// </summary>
public sealed class NovelGlobalHarmonySearchParameters :
    IMetaheuristicParameters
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
    public double MutationProbability { get; init; } = 0.005;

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

        if (!double.IsFinite(MutationProbability) ||
            MutationProbability < 0.0 ||
            MutationProbability > 1.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MutationProbability),
                MutationProbability,
                "Mutation probability must be finite and in [0,1].");
        } // Keep the validation failure inside the guard condition.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up NovelGlobalHarmonySearchParameters.
