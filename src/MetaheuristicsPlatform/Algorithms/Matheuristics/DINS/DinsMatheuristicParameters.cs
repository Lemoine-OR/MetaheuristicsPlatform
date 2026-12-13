using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.DINS;

/// <summary>Defines the settings passed to the Dins Matheuristic implementation.</summary>
public sealed class DinsMatheuristicParameters : IMetaheuristicParameters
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
        if (!double.IsFinite(AgreementTolerance) || AgreementTolerance < 0.0)
            throw new ArgumentOutOfRangeException(nameof(AgreementTolerance));
        if (NodeLimit <= 0)
            throw new ArgumentOutOfRangeException(nameof(NodeLimit));
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up DinsMatheuristicParameters.
