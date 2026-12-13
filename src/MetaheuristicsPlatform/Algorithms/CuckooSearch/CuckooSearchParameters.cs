using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.CuckooSearch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.CuckooSearch namespace.

/// <summary>Defines the settings passed to the Cuckoo Search implementation.</summary>
public sealed class CuckooSearchParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through CuckooSearchParameters.
{ // Keep the implementation and owned state for CuckooSearchParameters within this type.
    /// <summary>Number of nests maintained by the search.</summary>
    public int NestCount { get; init; } = 25; // Number of nests maintained by the search.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 200; // Expose the iteration budget used by the search loop.
    /// <summary>Gets the configured discovery probability for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.25</c>.</remarks>
    public double DiscoveryProbability { get; init; } = 0.25; // Gets the configured discovery probability for the search.
    /// <summary>Gets the configured levy scale for the search.</summary>
    /// <remarks>The property initializer supplies <c>1.0</c>.</remarks>
    public double LevyScale { get; init; } = 1.0; // Gets the configured levy scale for the search.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (NestCount < 3) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(NestCount)); // Stop this path and report the exception instead of returning a partial result.
        if (MaximumIterations <= 0) // Reject configurations that permit no search iteration.
            throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Identify the invalid iteration limit in the validation error.
        if (!double.IsFinite(DiscoveryProbability) || // Reject the invalid input or state before the remaining operation can use it.
            DiscoveryProbability <= 0.0 || // Allow this condition as an alternative to the preceding predicate.
            DiscoveryProbability >= 1.0) // Allow this final alternative to satisfy the branch condition.
            throw new ArgumentOutOfRangeException(nameof(DiscoveryProbability)); // Stop this path and report the exception instead of returning a partial result.
        if (!double.IsFinite(LevyScale) || LevyScale <= 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(LevyScale)); // Stop this path and report the exception instead of returning a partial result.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up CuckooSearchParameters.
