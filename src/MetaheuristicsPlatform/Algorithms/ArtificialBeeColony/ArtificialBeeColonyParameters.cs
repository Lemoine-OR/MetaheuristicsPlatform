using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.ArtificialBeeColony; // Keep the following types in the MetaheuristicsPlatform.Algorithms.ArtificialBeeColony namespace.

/// <summary>Parameters of the canonical continuous Artificial Bee Colony algorithm.</summary>
public sealed class ArtificialBeeColonyParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through ArtificialBeeColonyParameters.
{ // Keep the implementation and owned state for ArtificialBeeColonyParameters within this type.
    /// <summary>
    /// Number of food sources. The employed-bee count and the onlooker-bee count
    /// both equal this value.
    /// </summary>
    public int FoodSourceCount { get; init; } = 20; // Expose the food source count through this member.

    /// <summary>
    /// Number of complete ABC cycles before the local algorithm limit stops the run.
    /// The supplied platform stopping criterion remains globally authoritative.
    /// </summary>
    public int MaximumCycles { get; init; } = 1000; // Expose the maximum cycles through this member.

    /// <summary>
    /// Number of consecutive unsuccessful trials after which a food source is
    /// abandoned. Zero selects FoodSourceCount * dimension.
    /// </summary>
    public int AbandonmentLimit { get; init; } // Expose the abandonment limit through this member.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (FoodSourceCount < 2) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(FoodSourceCount), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                "Artificial Bee Colony requires at least two food sources."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (MaximumCycles <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MaximumCycles)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (AbandonmentLimit < 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(AbandonmentLimit)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up ArtificialBeeColonyParameters.
