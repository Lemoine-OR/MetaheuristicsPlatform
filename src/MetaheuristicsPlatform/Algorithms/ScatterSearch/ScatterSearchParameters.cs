using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.ScatterSearch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.ScatterSearch namespace.

/// <summary>Parameters for the canonical Scatter Search foundation.</summary>
public sealed class ScatterSearchParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through ScatterSearchParameters.
{ // Keep the implementation and owned state for ScatterSearchParameters within this type.
    /// <summary>
    /// Number of diversified complete solutions generated before the initial RefSet is built.
    /// </summary>
    public int DiversificationPopulationSize { get; init; } = 100; // Expose the diversification population size through this member.

    /// <summary>Target number of reference solutions.</summary>
    public int ReferenceSetSize { get; init; } = 10; // Target number of reference solutions.

    /// <summary>
    /// Number of initial RefSet positions reserved for the best solutions by objective value.
    /// The remaining positions are selected by max-min diversity.
    /// </summary>
    public int QualityReferenceSetSize { get; init; } = 5; // Expose the quality reference set size through this member.

    /// <summary>
    /// Maximum number of subset-generation/combination/update rounds.
    /// A stable RefSet terminates the run earlier unless an enabled rebuilding
    /// method successfully refreshes the diversity tier.
    /// </summary>
    public int MaximumIterations { get; init; } = 100; // Expose the maximum iterations through this member.

    /// <summary>
    /// Controls whether a newly admitted reference solution waits for the
    /// current subset schedule to finish or triggers an immediate refresh.
    /// RoundSnapshot preserves the v0.39.0 behavior.
    /// </summary>
    public ScatterSearchReferenceSetRefreshMode ReferenceSetRefreshMode { get; init; } = // Expose the reference set refresh mode through this member.
        ScatterSearchReferenceSetRefreshMode.RoundSnapshot; // Expose the reference set refresh mode through the property's declared accessors.

    /// <summary>
    /// Maximum number of partial RefSet rebuilds after stable rounds.
    /// Zero disables rebuilding and preserves the v0.39.0 lifecycle.
    /// </summary>
    public int MaximumReferenceSetRebuilds { get; init; } = 0; // Expose the maximum reference set rebuilds through this member.

    /// <summary>
    /// Number of fresh diversified complete solutions generated for one
    /// optional RefSet rebuilding attempt.
    /// </summary>
    public int RebuildDiversificationPopulationSize { get; init; } = 100; // Expose the rebuild diversification population size through this member.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (DiversificationPopulationSize <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(DiversificationPopulationSize)); // Stop this path and report the exception instead of returning a partial result.

        if (ReferenceSetSize < 2) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(ReferenceSetSize)); // Stop this path and report the exception instead of returning a partial result.

        if (DiversificationPopulationSize < ReferenceSetSize) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(DiversificationPopulationSize), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                "The diversified population must be at least as large as the reference set."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.

        if (QualityReferenceSetSize <= 0 || // Reject the invalid input or state before the remaining operation can use it.
            QualityReferenceSetSize >= ReferenceSetSize) // Allow this final alternative to satisfy the branch condition.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(QualityReferenceSetSize), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                "The initial RefSet must reserve at least one position for quality and one for diversity."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (MaximumIterations <= 0) // Reject configurations that permit no search iteration.
            throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Identify the invalid iteration limit in the validation error.

        if (!Enum.IsDefined(ReferenceSetRefreshMode)) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(ReferenceSetRefreshMode)); // Stop this path and report the exception instead of returning a partial result.

        if (MaximumReferenceSetRebuilds < 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(MaximumReferenceSetRebuilds)); // Stop this path and report the exception instead of returning a partial result.

        if (RebuildDiversificationPopulationSize <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(RebuildDiversificationPopulationSize)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up ScatterSearchParameters.
