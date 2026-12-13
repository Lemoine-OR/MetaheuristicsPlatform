using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.HyperHeuristics.ExtremeValueMabHyperHeuristic; // Keep the following types in the MetaheuristicsPlatform.Algorithms.HyperHeuristics.ExtremeValueMabHyperHeuristic namespace.

/// <summary>Defines the settings passed to the Extreme Value Mab Hyper Heuristic implementation.</summary>
public sealed class ExtremeValueMabHyperHeuristicParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through ExtremeValueMabHyperHeuristicParameters.
{ // Keep the implementation and owned state for ExtremeValueMabHyperHeuristicParameters within this type.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 400; // Expose the iteration budget used by the search loop.
    /// <summary>Configured weight governing the magnitude of an adaptive update.</summary>
    public double LearningRate { get; init; } = 0.2; // Configured weight governing the magnitude of an adaptive update.
    /// <summary>Weight assigned to exploration in the search update.</summary>
    public double Exploration { get; init; } = 1.0; // Weight assigned to exploration in the search update.
    /// <summary>Gets the configured reward window for the search.</summary>
    /// <remarks>The property initializer supplies <c>20</c>.</remarks>
    public int RewardWindow { get; init; } = 20; // Gets the configured reward window for the search.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (MaximumIterations <= 0) // Reject configurations that permit no search iteration.
            throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Identify the invalid iteration limit in the validation error.

        if (!double.IsFinite(LearningRate) || // Reject the invalid input or state before the remaining operation can use it.
            LearningRate <= 0.0 || // Enforce a positive learning rate no greater than one.
            LearningRate > 1.0) // Enforce a positive learning rate no greater than one.
            throw new ArgumentOutOfRangeException(nameof(LearningRate)); // Stop this path and report the exception instead of returning a partial result.

        if (!double.IsFinite(Exploration) || // Reject the invalid input or state before the remaining operation can use it.
            Exploration < 0.0) // Reject a negative exploration coefficient.
            throw new ArgumentOutOfRangeException(nameof(Exploration)); // Stop this path and report the exception instead of returning a partial result.

        if (RewardWindow <= 0) throw new ArgumentOutOfRangeException(nameof(RewardWindow)); // Reject the invalid input or state before the remaining operation can use it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up ExtremeValueMabHyperHeuristicParameters.
