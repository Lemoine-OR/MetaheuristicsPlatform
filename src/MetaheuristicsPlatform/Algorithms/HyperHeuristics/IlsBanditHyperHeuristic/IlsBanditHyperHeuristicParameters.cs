using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.HyperHeuristics.IlsBanditHyperHeuristic; // Keep the following types in the MetaheuristicsPlatform.Algorithms.HyperHeuristics.IlsBanditHyperHeuristic namespace.

/// <summary>Defines the settings passed to the Ils Bandit Hyper Heuristic implementation.</summary>
public sealed class IlsBanditHyperHeuristicParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through IlsBanditHyperHeuristicParameters.
{ // Keep the implementation and owned state for IlsBanditHyperHeuristicParameters within this type.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 400; // Expose the iteration budget used by the search loop.
    /// <summary>Configured weight governing the magnitude of an adaptive update.</summary>
    public double LearningRate { get; init; } = 0.2; // Configured weight governing the magnitude of an adaptive update.
    /// <summary>Weight assigned to exploration in the search update.</summary>
    public double Exploration { get; init; } = 1.0; // Weight assigned to exploration in the search update.
    /// <summary>Gets the configured subset size for the search.</summary>
    /// <remarks>The property initializer supplies <c>4</c>.</remarks>
    public int SubsetSize { get; init; } = 4; // Gets the configured subset size for the search.
    /// <summary>Gets the configured perturbation period for the search.</summary>
    /// <remarks>The property initializer supplies <c>25</c>.</remarks>
    public int PerturbationPeriod { get; init; } = 25; // Gets the configured perturbation period for the search.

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

        if (SubsetSize <= 0) throw new ArgumentOutOfRangeException(nameof(SubsetSize)); // Reject the invalid input or state before the remaining operation can use it.
        if (PerturbationPeriod <= 0) throw new ArgumentOutOfRangeException(nameof(PerturbationPeriod)); // Reject the invalid input or state before the remaining operation can use it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up IlsBanditHyperHeuristicParameters.
