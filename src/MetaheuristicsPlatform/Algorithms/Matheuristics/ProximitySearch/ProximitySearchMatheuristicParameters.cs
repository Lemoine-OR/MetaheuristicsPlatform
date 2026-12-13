using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.ProximitySearch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Matheuristics.ProximitySearch namespace.

/// <summary>Defines the settings passed to the Proximity Search Matheuristic implementation.</summary>
public sealed class ProximitySearchMatheuristicParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through ProximitySearchMatheuristicParameters.
{ // Keep the implementation and owned state for ProximitySearchMatheuristicParameters within this type.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 8; // Expose the iteration budget used by the search loop.
    /// <summary>Gets the configured minimum improvement for the search.</summary>
    /// <remarks>The property initializer supplies <c>1e-6</c>.</remarks>
    public double MinimumImprovement { get; init; } = 1e-6; // Gets the configured minimum improvement for the search.
    /// <summary>Configured node limit for the delegated subproblem solve.</summary>
    public int NodeLimit { get; init; } = 1000; // Configured node limit for the delegated subproblem solve.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (MaximumIterations <= 0) // Reject configurations that permit no search iteration.
            throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Identify the invalid iteration limit in the validation error.
        if (!double.IsFinite(MinimumImprovement) || MinimumImprovement <= 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(MinimumImprovement)); // Stop this path and report the exception instead of returning a partial result.
        if (NodeLimit <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(NodeLimit)); // Stop this path and report the exception instead of returning a partial result.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up ProximitySearchMatheuristicParameters.
