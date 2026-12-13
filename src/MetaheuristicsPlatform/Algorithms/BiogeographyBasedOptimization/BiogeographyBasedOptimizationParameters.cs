using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.BiogeographyBasedOptimization;

/// <summary>Defines the settings passed to the Biogeography Based Optimization implementation.</summary>
public sealed class BiogeographyBasedOptimizationParameters : IMetaheuristicParameters
{ // Keep the implementation and owned state for BiogeographyBasedOptimizationParameters within this type.
    /// <summary>Gets the configured population size for the search.</summary>
    public int PopulationSize { get; init; } = 30; // Pass the configured population budget to the algorithm.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 200; // Expose the iteration budget used by the search loop.
    /// <summary>Number of leading candidates designated as elite.</summary>
    public int EliteCount { get; init; } = 2; // Number of leading candidates designated as elite.
    /// <summary>Gets the configured maximum immigration rate for the search.</summary>
    /// <remarks>The property initializer supplies <c>1.0</c>.</remarks>
    public double MaximumImmigrationRate { get; init; } = 1.0; // Gets the configured maximum immigration rate for the search.
    /// <summary>Gets the configured maximum emigration rate for the search.</summary>
    /// <remarks>The property initializer supplies <c>1.0</c>.</remarks>
    public double MaximumEmigrationRate { get; init; } = 1.0; // Gets the configured maximum emigration rate for the search.
    /// <summary>Gets the configured maximum mutation rate for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.01</c>.</remarks>
    public double MaximumMutationRate { get; init; } = 0.01; // Gets the configured maximum mutation rate for the search.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (PopulationSize < 3)
            throw new ArgumentOutOfRangeException(nameof(PopulationSize));
        if (MaximumIterations <= 0) // Reject configurations that permit no search iteration.
            throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Identify the invalid iteration limit in the validation error.
        if (EliteCount < 0 || EliteCount >= PopulationSize)
            throw new ArgumentOutOfRangeException(nameof(EliteCount));
        if (!double.IsFinite(MaximumImmigrationRate) || MaximumImmigrationRate <= 0.0)
            throw new ArgumentOutOfRangeException(nameof(MaximumImmigrationRate));
        if (!double.IsFinite(MaximumEmigrationRate) || MaximumEmigrationRate <= 0.0)
            throw new ArgumentOutOfRangeException(nameof(MaximumEmigrationRate));
        if (!double.IsFinite(MaximumMutationRate) ||
            MaximumMutationRate < 0.0 ||
            MaximumMutationRate > 1.0)
            throw new ArgumentOutOfRangeException(nameof(MaximumMutationRate));
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up BiogeographyBasedOptimizationParameters.
