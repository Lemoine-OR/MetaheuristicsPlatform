using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.BiogeographyBasedOptimization; // Keep the following types in the MetaheuristicsPlatform.Algorithms.BiogeographyBasedOptimization namespace.

/// <summary>Defines the settings passed to the Biogeography Based Optimization implementation.</summary>
public sealed class BiogeographyBasedOptimizationParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through BiogeographyBasedOptimizationParameters.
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
        if (PopulationSize < 3) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(PopulationSize)); // Stop this path and report the exception instead of returning a partial result.
        if (MaximumIterations <= 0) // Reject configurations that permit no search iteration.
            throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Identify the invalid iteration limit in the validation error.
        if (EliteCount < 0 || EliteCount >= PopulationSize) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(EliteCount)); // Stop this path and report the exception instead of returning a partial result.
        if (!double.IsFinite(MaximumImmigrationRate) || MaximumImmigrationRate <= 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(MaximumImmigrationRate)); // Stop this path and report the exception instead of returning a partial result.
        if (!double.IsFinite(MaximumEmigrationRate) || MaximumEmigrationRate <= 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(MaximumEmigrationRate)); // Stop this path and report the exception instead of returning a partial result.
        if (!double.IsFinite(MaximumMutationRate) || // Reject the invalid input or state before the remaining operation can use it.
            MaximumMutationRate < 0.0 || // Allow this condition as an alternative to the preceding predicate.
            MaximumMutationRate > 1.0) // Allow this final alternative to satisfy the branch condition.
            throw new ArgumentOutOfRangeException(nameof(MaximumMutationRate)); // Stop this path and report the exception instead of returning a partial result.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up BiogeographyBasedOptimizationParameters.
