using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.DINS; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Matheuristics.DINS namespace.

/// <summary>Defines the settings passed to the Dins Matheuristic implementation.</summary>
public sealed class DinsMatheuristicParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through DinsMatheuristicParameters.
{ // Keep the implementation and owned state for DinsMatheuristicParameters within this type.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 4; // Expose the iteration budget used by the search loop.
    /// <summary>Gets the configured agreement tolerance for the search.</summary>
    /// <remarks>The property initializer supplies <c>1e-6</c>.</remarks>
    public double AgreementTolerance { get; init; } = 1e-6; // Gets the configured agreement tolerance for the search.
    /// <summary>Configured node limit for the delegated subproblem solve.</summary>
    public int NodeLimit { get; init; } = 1000; // Configured node limit for the delegated subproblem solve.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (MaximumIterations <= 0) // Reject configurations that permit no search iteration.
            throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Identify the invalid iteration limit in the validation error.
        if (!double.IsFinite(AgreementTolerance) || AgreementTolerance < 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(AgreementTolerance)); // Stop this path and report the exception instead of returning a partial result.
        if (NodeLimit <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(NodeLimit)); // Stop this path and report the exception instead of returning a partial result.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up DinsMatheuristicParameters.
