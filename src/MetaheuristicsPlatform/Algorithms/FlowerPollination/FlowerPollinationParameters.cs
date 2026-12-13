using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.FlowerPollination; // Keep the following types in the MetaheuristicsPlatform.Algorithms.FlowerPollination namespace.

/// <summary>Defines the settings passed to the Flower Pollination implementation.</summary>
public sealed class FlowerPollinationParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through FlowerPollinationParameters.
{ // Keep the implementation and owned state for FlowerPollinationParameters within this type.
    /// <summary>Gets the configured population size for the search.</summary>
    public int PopulationSize { get; init; } = 25; // Pass the configured population budget to the algorithm.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 200; // Expose the iteration budget used by the search loop.
    /// <summary>Gets the configured global pollination probability for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.8</c>.</remarks>
    public double GlobalPollinationProbability { get; init; } = 0.8; // Gets the configured global pollination probability for the search.
    /// <summary>Gets the configured levy scale for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.01</c>.</remarks>
    public double LevyScale { get; init; } = 0.01; // Gets the configured levy scale for the search.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (PopulationSize < 3) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(PopulationSize)); // Stop this path and report the exception instead of returning a partial result.
        if (MaximumIterations <= 0) // Reject configurations that permit no search iteration.
            throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Identify the invalid iteration limit in the validation error.
        if (!double.IsFinite(GlobalPollinationProbability) || // Reject the invalid input or state before the remaining operation can use it.
            GlobalPollinationProbability <= 0.0 || // Allow this condition as an alternative to the preceding predicate.
            GlobalPollinationProbability >= 1.0) // Allow this final alternative to satisfy the branch condition.
            throw new ArgumentOutOfRangeException(nameof(GlobalPollinationProbability)); // Stop this path and report the exception instead of returning a partial result.
        if (!double.IsFinite(LevyScale) || LevyScale <= 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(LevyScale)); // Stop this path and report the exception instead of returning a partial result.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up FlowerPollinationParameters.
