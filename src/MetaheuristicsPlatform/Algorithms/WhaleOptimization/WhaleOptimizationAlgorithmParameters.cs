using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.
namespace MetaheuristicsPlatform.Algorithms.WhaleOptimization; // Keep the following types in the MetaheuristicsPlatform.Algorithms.WhaleOptimization namespace.
/// <summary>Defines the settings passed to the Whale Optimization Algorithm implementation.</summary>
public sealed class WhaleOptimizationAlgorithmParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through WhaleOptimizationAlgorithmParameters.
{ // Keep the implementation and owned state for WhaleOptimizationAlgorithmParameters within this type.
    /// <summary>Gets the configured population size for the search.</summary>
    public int PopulationSize { get; init; } = 30; // Pass the configured population budget to the algorithm.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 200; // Expose the iteration budget used by the search loop.
    /// <summary>Gets the configured spiral constant for the search.</summary>
    /// <remarks>The property initializer supplies <c>1.0</c>.</remarks>
    public double SpiralConstant { get; init; } = 1.0; // Gets the configured spiral constant for the search.
    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (PopulationSize < 2) throw new ArgumentOutOfRangeException(nameof(PopulationSize)); // Reject the invalid input or state before the remaining operation can use it.
        if (MaximumIterations <= 0) throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(SpiralConstant) || SpiralConstant <= 0.0) throw new ArgumentOutOfRangeException(nameof(SpiralConstant)); // Reject the invalid input or state before the remaining operation can use it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up WhaleOptimizationAlgorithmParameters.
