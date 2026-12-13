using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.TeachingLearningBasedOptimization; // Keep the following types in the MetaheuristicsPlatform.Algorithms.TeachingLearningBasedOptimization namespace.

/// <summary>Defines the settings passed to the Teaching Learning Based Optimization implementation.</summary>
public sealed class TeachingLearningBasedOptimizationParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through TeachingLearningBasedOptimizationParameters.
{ // Keep the implementation and owned state for TeachingLearningBasedOptimizationParameters within this type.
    /// <summary>Gets the configured population size for the search.</summary>
    public int PopulationSize { get; init; } = 30; // Pass the configured population budget to the algorithm.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 200; // Expose the iteration budget used by the search loop.
    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (PopulationSize < 2) throw new ArgumentOutOfRangeException(nameof(PopulationSize)); // Reject the invalid input or state before the remaining operation can use it.
        if (MaximumIterations <= 0) throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Reject the invalid input or state before the remaining operation can use it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up TeachingLearningBasedOptimizationParameters.
