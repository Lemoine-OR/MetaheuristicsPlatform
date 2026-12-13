using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.GravitationalSearch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.GravitationalSearch namespace.

/// <summary>Defines the settings passed to the Gravitational Search implementation.</summary>
public sealed class GravitationalSearchParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through GravitationalSearchParameters.
{ // Keep the implementation and owned state for GravitationalSearchParameters within this type.
    /// <summary>Gets the configured population size for the search.</summary>
    public int PopulationSize { get; init; } = 30; // Pass the configured population budget to the algorithm.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 200; // Expose the iteration budget used by the search loop.
    /// <summary>Gets the configured initial gravitational constant for the search.</summary>
    /// <remarks>The property initializer supplies <c>100.0</c>.</remarks>
    public double InitialGravitationalConstant { get; init; } = 100.0; // Gets the configured initial gravitational constant for the search.
    /// <summary>Gets the configured gravity decay for the search.</summary>
    /// <remarks>The property initializer supplies <c>20.0</c>.</remarks>
    public double GravityDecay { get; init; } = 20.0; // Gets the configured gravity decay for the search.
    /// <summary>Gets the configured distance epsilon for the search.</summary>
    /// <remarks>The property initializer supplies <c>1e-12</c>.</remarks>
    public double DistanceEpsilon { get; init; } = 1e-12; // Gets the configured distance epsilon for the search.
    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (PopulationSize < 2) throw new ArgumentOutOfRangeException(nameof(PopulationSize)); // Reject the invalid input or state before the remaining operation can use it.
        if (MaximumIterations <= 0) throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(InitialGravitationalConstant) || InitialGravitationalConstant <= 0.0) throw new ArgumentOutOfRangeException(nameof(InitialGravitationalConstant)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(GravityDecay) || GravityDecay <= 0.0) throw new ArgumentOutOfRangeException(nameof(GravityDecay)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(DistanceEpsilon) || DistanceEpsilon <= 0.0) throw new ArgumentOutOfRangeException(nameof(DistanceEpsilon)); // Reject the invalid input or state before the remaining operation can use it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up GravitationalSearchParameters.
