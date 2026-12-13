using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.CrowSearch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.CrowSearch namespace.

/// <summary>Defines the settings passed to the Crow Search implementation.</summary>
public sealed class CrowSearchParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through CrowSearchParameters.
{ // Keep the implementation and owned state for CrowSearchParameters within this type.
    /// <summary>Gets the configured population size for the search.</summary>
    public int PopulationSize { get; init; } = 20; // Pass the configured population budget to the algorithm.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 200; // Expose the iteration budget used by the search loop.
    /// <summary>Gets the configured flight length for the search.</summary>
    /// <remarks>The property initializer supplies <c>2.0</c>.</remarks>
    public double FlightLength { get; init; } = 2.0; // Gets the configured flight length for the search.
    /// <summary>Gets the configured awareness probability for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.1</c>.</remarks>
    public double AwarenessProbability { get; init; } = 0.1; // Gets the configured awareness probability for the search.
    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (PopulationSize < 2) throw new ArgumentOutOfRangeException(nameof(PopulationSize)); // Reject the invalid input or state before the remaining operation can use it.
        if (MaximumIterations <= 0) throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(FlightLength) || FlightLength <= 0.0) throw new ArgumentOutOfRangeException(nameof(FlightLength)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(AwarenessProbability) || AwarenessProbability < 0.0 || AwarenessProbability > 1.0) throw new ArgumentOutOfRangeException(nameof(AwarenessProbability)); // Reject the invalid input or state before the remaining operation can use it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up CrowSearchParameters.
