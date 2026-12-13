using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.ArtificialBeeColony;

/// <summary>Parameters of the canonical continuous Artificial Bee Colony algorithm.</summary>
public sealed class ArtificialBeeColonyParameters : IMetaheuristicParameters
{ // Keep the implementation and owned state for ArtificialBeeColonyParameters within this type.
    /// <summary>
    /// Number of food sources. The employed-bee count and the onlooker-bee count
    /// both equal this value.
    /// </summary>
    public int FoodSourceCount { get; init; } = 20;

    /// <summary>
    /// Number of complete ABC cycles before the local algorithm limit stops the run.
    /// The supplied platform stopping criterion remains globally authoritative.
    /// </summary>
    public int MaximumCycles { get; init; } = 1000;

    /// <summary>
    /// Number of consecutive unsuccessful trials after which a food source is
    /// abandoned. Zero selects FoodSourceCount * dimension.
    /// </summary>
    public int AbandonmentLimit { get; init; }

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (FoodSourceCount < 2)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(FoodSourceCount),
                "Artificial Bee Colony requires at least two food sources.");
        } // Continue into the operation only when the guard permits it.

        if (MaximumCycles <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MaximumCycles));
        } // Continue into the operation only when the guard permits it.

        if (AbandonmentLimit < 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(AbandonmentLimit));
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up ArtificialBeeColonyParameters.
