using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.HyperHeuristics.FrrmabHyperHeuristic; // Keep the following types in the MetaheuristicsPlatform.Algorithms.HyperHeuristics.FrrmabHyperHeuristic namespace.

/// <summary>Defines the settings passed to the Frrmab Hyper Heuristic implementation.</summary>
public sealed class FrrmabHyperHeuristicParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through FrrmabHyperHeuristicParameters.
{ // Keep the implementation and owned state for FrrmabHyperHeuristicParameters within this type.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 400; // Expose the iteration budget used by the search loop.
    /// <summary>Configured weight governing the magnitude of an adaptive update.</summary>
    public double LearningRate { get; init; } = 0.2; // Configured weight governing the magnitude of an adaptive update.
    /// <summary>Weight assigned to exploration in the search update.</summary>
    public double Exploration { get; init; } = 1.0; // Weight assigned to exploration in the search update.
    /// <summary>Gets the configured sliding window for the search.</summary>
    /// <remarks>The property initializer supplies <c>50</c>.</remarks>
    public int SlidingWindow { get; init; } = 50; // Gets the configured sliding window for the search.
    /// <summary>Gets the configured decay for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.8</c>.</remarks>
    public double Decay { get; init; } = 0.8; // Gets the configured decay for the search.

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

        if (SlidingWindow <= 0) throw new ArgumentOutOfRangeException(nameof(SlidingWindow)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(Decay) || Decay <= 0.0 || Decay > 1.0) throw new ArgumentOutOfRangeException(nameof(Decay)); // Reject the invalid input or state before the remaining operation can use it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up FrrmabHyperHeuristicParameters.
