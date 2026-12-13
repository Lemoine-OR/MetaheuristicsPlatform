using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.TS; // Keep tabu search policies and trajectory implementations in the same family.

/// <summary>Selects how tabu tenure is determined when using a built-in policy.</summary>
public enum TabuTenurePolicyKind // Selects how tabu tenure is determined when using a built-in policy.
{ // Group the supported values of TabuTenurePolicyKind.
    /// <summary>Uses a constant tenure for tabu registrations.</summary>
    Fixed = 0, // Uses a constant tenure for tabu registrations.
    /// <summary>Samples the tenure from a uniform range.</summary>
    UniformRandom = 1 // Samples the tenure from a uniform range.
} // Close the set of named values used by this enumeration.

/// <summary>Selects the default rule for overriding tabu restrictions.</summary>
public enum TabuAspirationCriterionKind // Selects the default rule for overriding tabu restrictions.
{ // Group the supported values of TabuAspirationCriterionKind.
    /// <summary>Allows a tabu proposal to override its restriction when it improves the best recorded objective.</summary>
    BestSoFar = 0, // Allows a tabu proposal to override its restriction when it improves the best recorded objective.
    /// <summary>Applies tabu restrictions without an aspiration override.</summary>
    None = 1 // Applies tabu restrictions without an aspiration override.
} // Close the set of named values used by this enumeration.

/// <summary>
/// Parameters for the generic short-term-memory Tabu Search engine.
/// </summary>
public sealed class TabuSearchParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through TabuSearchParameters.
{ // Keep the implementation and owned state for TabuSearchParameters within this type.
    /// <summary>Gets the configured tenure policy kind for the search.</summary>
    /// <remarks>The property initializer supplies <c>TabuTenurePolicyKind.Fixed</c>.</remarks>
    public TabuTenurePolicyKind TenurePolicyKind { get; init; } = // Expose the tenure policy kind through this member.
        TabuTenurePolicyKind.Fixed; // Expose the tenure policy kind through the property's declared accessors.

    /// <summary>Gets the configured fixed tabu tenure for the search.</summary>
    /// <remarks>The property initializer supplies <c>7</c>.</remarks>
    public int FixedTabuTenure { get; init; } = 7; // Gets the configured fixed tabu tenure for the search.

    /// <summary>Gets the configured random tenure minimum for the search.</summary>
    /// <remarks>The property initializer supplies <c>5</c>.</remarks>
    public int RandomTenureMinimum { get; init; } = 5; // Gets the configured random tenure minimum for the search.

    /// <summary>Gets the configured random tenure maximum for the search.</summary>
    /// <remarks>The property initializer supplies <c>10</c>.</remarks>
    public int RandomTenureMaximum { get; init; } = 10; // Gets the configured random tenure maximum for the search.

    /// <summary>An optional override for the standard tabu tenure policy.</summary>
    public ITabuTenurePolicy? CustomTenurePolicy { get; init; } // An optional override for the standard tabu tenure policy.

    /// <summary>Selects the default aspiration policy when a custom one is absent.</summary>
    public TabuAspirationCriterionKind AspirationCriterionKind { get; init; } = // Expose the aspiration criterion kind through this member.
        TabuAspirationCriterionKind.BestSoFar; // Expose the aspiration criterion kind through the property's declared accessors.

    /// <summary>Optional aspiration policy supplied by the caller.</summary>
    public ITabuAspirationCriterion? CustomAspirationCriterion { get; init; } // Optional aspiration policy supplied by the caller.

    /// <summary>Initial storage capacity requested for the search memory.</summary>
    public int MemoryInitialCapacity { get; init; } = 128; // Initial storage capacity requested for the search memory.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (FixedTabuTenure <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(FixedTabuTenure)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (RandomTenureMinimum <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(RandomTenureMinimum)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (RandomTenureMaximum < RandomTenureMinimum || // Reject the invalid input or state before the remaining operation can use it.
            RandomTenureMaximum == int.MaxValue) // Allow this final alternative to satisfy the branch condition.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(RandomTenureMaximum)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (MemoryInitialCapacity < 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MemoryInitialCapacity)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (!Enum.IsDefined(TenurePolicyKind)) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(TenurePolicyKind)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (!Enum.IsDefined(AspirationCriterionKind)) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(AspirationCriterionKind)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.

    /// <summary>Resolves the policy used to determine how long a tabu registration lasts.</summary>
    /// <returns>The tenure policy for the search.</returns>
    public ITabuTenurePolicy CreateTenurePolicy() => // Resolves the policy used to determine how long a tabu registration lasts.
        CustomTenurePolicy ?? // Produce the result of CreateTenurePolicy from this expression.
        (TenurePolicyKind switch // Supply the fallback when the preferred value is unavailable.
        { // Choose an outcome according to the incoming mode or category.
            TabuTenurePolicyKind.Fixed => // Resolve the result for this explicit selection case.
                new FixedTabuTenurePolicy(FixedTabuTenure), // Select the case or result associated with the current selector value.
            TabuTenurePolicyKind.UniformRandom => // Resolve the result for this explicit selection case.
                new UniformRandomTabuTenurePolicy( // Construct the UniformRandomTabuTenurePolicy value consumed at this point.
                    RandomTenureMinimum, // Supply RandomTenureMinimum as input 1 to UniformRandomTabuTenurePolicy.
                    RandomTenureMaximum), // Supply RandomTenureMaximum as input 2 to UniformRandomTabuTenurePolicy.
            _ => throw new ArgumentOutOfRangeException(nameof(TenurePolicyKind)) // Use this fallback for modes that have no more specific branch.
        }); // Expose the result of create tenure policy through the ITabuTenurePolicy contract.

    /// <summary>Resolves the condition under which a tabu move can be admitted.</summary>
    /// <returns>The aspiration criterion for the search.</returns>
    public ITabuAspirationCriterion CreateAspirationCriterion() => // Resolves the condition under which a tabu move can be admitted.
        CustomAspirationCriterion ?? // Produce the result of CreateAspirationCriterion from this expression.
        (AspirationCriterionKind switch // Supply the fallback when the preferred value is unavailable.
        { // Choose an outcome according to the incoming mode or category.
            TabuAspirationCriterionKind.BestSoFar => // Resolve the result for this explicit selection case.
                new BestSoFarAspirationCriterion(), // Select the case or result associated with the current selector value.
            TabuAspirationCriterionKind.None => // Resolve the result for this explicit selection case.
                new NoTabuAspirationCriterion(), // Select the case or result associated with the current selector value.
            _ => throw new ArgumentOutOfRangeException(nameof(AspirationCriterionKind)) // Use this fallback for modes that have no more specific branch.
        }); // Expose the result of create aspiration criterion through the ITabuAspirationCriterion contract.
} // End the scope of the members that make up TabuSearchParameters.
