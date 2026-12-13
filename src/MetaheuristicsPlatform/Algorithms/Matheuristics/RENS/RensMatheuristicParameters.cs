using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.RENS; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Matheuristics.RENS namespace.

/// <summary>Defines the settings passed to the Rens Matheuristic implementation.</summary>
public sealed class RensMatheuristicParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through RensMatheuristicParameters.
{ // Keep the implementation and owned state for RensMatheuristicParameters within this type.
    /// <summary>Gets the configured integrality tolerance for the search.</summary>
    /// <remarks>The property initializer supplies <c>1e-6</c>.</remarks>
    public double IntegralityTolerance { get; init; } = 1e-6; // Gets the configured integrality tolerance for the search.
    /// <summary>Configured node limit for the delegated subproblem solve.</summary>
    public int NodeLimit { get; init; } = 1000; // Configured node limit for the delegated subproblem solve.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (!double.IsFinite(IntegralityTolerance) || IntegralityTolerance < 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(IntegralityTolerance)); // Stop this path and report the exception instead of returning a partial result.
        if (NodeLimit <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(NodeLimit)); // Stop this path and report the exception instead of returning a partial result.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up RensMatheuristicParameters.
