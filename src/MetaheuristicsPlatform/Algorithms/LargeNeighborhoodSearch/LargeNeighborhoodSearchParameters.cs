using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.LargeNeighborhoodSearch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.LargeNeighborhoodSearch namespace.

/// <summary>Parameters of the generic Large Neighborhood Search foundation.</summary>
public sealed class LargeNeighborhoodSearchParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through LargeNeighborhoodSearchParameters.
{ // Keep the implementation and owned state for LargeNeighborhoodSearchParameters within this type.
    /// <summary>
    /// Domain-defined destruction size passed unchanged to the destroy operator.
    /// </summary>
    public int DestructionSize { get; init; } = 10; // Expose the destruction size through this member.

    /// <summary>Maximum number of complete destroy-repair-accept cycles.</summary>
    public int MaximumIterations { get; init; } = 500; // Maximum number of complete destroy-repair-accept cycles.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (DestructionSize <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(DestructionSize)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (MaximumIterations <= 0) // Reject configurations that permit no search iteration.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Identify the invalid iteration limit in the validation error.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up LargeNeighborhoodSearchParameters.
