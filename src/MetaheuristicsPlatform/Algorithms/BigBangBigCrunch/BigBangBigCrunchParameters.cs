using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.BigBangBigCrunch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.BigBangBigCrunch namespace.

/// <summary>Defines the settings passed to the Big Bang Big Crunch implementation.</summary>
public sealed class BigBangBigCrunchParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through BigBangBigCrunchParameters.
{ // Keep the implementation and owned state for BigBangBigCrunchParameters within this type.
    /// <summary>Gets the configured population size for the search.</summary>
    public int PopulationSize { get; init; } = 30; // Pass the configured population budget to the algorithm.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 200; // Expose the iteration budget used by the search loop.
    /// <summary>Gets the configured alpha for the search.</summary>
    /// <remarks>The property initializer supplies <c>1.0</c>.</remarks>
    public double Alpha { get; init; } = 1.0; // Gets the configured alpha for the search.
    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (PopulationSize < 2) throw new ArgumentOutOfRangeException(nameof(PopulationSize)); // Reject the invalid input or state before the remaining operation can use it.
        if (MaximumIterations <= 0) throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(Alpha) || Alpha <= 0.0) throw new ArgumentOutOfRangeException(nameof(Alpha)); // Reject the invalid input or state before the remaining operation can use it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up BigBangBigCrunchParameters.
