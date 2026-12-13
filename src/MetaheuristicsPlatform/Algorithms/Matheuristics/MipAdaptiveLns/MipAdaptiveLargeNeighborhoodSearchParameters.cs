using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.MipAdaptiveLns;

/// <summary>Defines the settings passed to the Mip Adaptive Large Neighborhood Search implementation.</summary>
public sealed class MipAdaptiveLargeNeighborhoodSearchParameters : IMetaheuristicParameters
{ // Keep the implementation and owned state for MipAdaptiveLargeNeighborhoodSearchParameters within this type.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 16; // Expose the iteration budget used by the search loop.
    /// <summary>Gets the configured destroy fraction for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.5</c>.</remarks>
    public double DestroyFraction { get; init; } = 0.5; // Gets the configured destroy fraction for the search.
    /// <summary>Configured node limit for the delegated subproblem solve.</summary>
    public int NodeLimit { get; init; } = 1000; // Configured node limit for the delegated subproblem solve.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (MaximumIterations <= 0) // Reject configurations that permit no search iteration.
            throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Identify the invalid iteration limit in the validation error.
        if (!double.IsFinite(DestroyFraction) || DestroyFraction <= 0.0 || DestroyFraction > 1.0)
            throw new ArgumentOutOfRangeException(nameof(DestroyFraction));
        if (NodeLimit <= 0)
            throw new ArgumentOutOfRangeException(nameof(NodeLimit));
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up MipAdaptiveLargeNeighborhoodSearchParameters.
