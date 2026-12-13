using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Neighborhood; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Neighborhood namespace.

/// <summary>Parameters for standalone Variable Neighborhood Descent.</summary>
public sealed class VariableNeighborhoodDescentParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through VariableNeighborhoodDescentParameters.
{ // Keep the implementation and owned state for VariableNeighborhoodDescentParameters within this type.
    /// <summary>
    /// Safety cap on the number of times VND may restart from the first neighborhood
    /// after a strict improvement.
    /// </summary>
    public int MaximumNeighborhoodRestarts { get; init; } = 10_000; // Expose the maximum neighborhood restarts through this member.

    /// <inheritdoc />
    public void Validate() // Check the supplied state or options before letting downstream operations use them.
    { // Check the preconditions handled by Validate.
        if (MaximumNeighborhoodRestarts <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MaximumNeighborhoodRestarts)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up VariableNeighborhoodDescentParameters.

/// <summary>Parameters for canonical basic Variable Neighborhood Search.</summary>
public sealed class VariableNeighborhoodSearchParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through VariableNeighborhoodSearchParameters.
{ // Keep the implementation and owned state for VariableNeighborhoodSearchParameters within this type.
    /// <summary>
    /// Maximum number of complete VNS cycles. Each cycle scans the ordered shaking
    /// neighborhoods and restarts at the first neighborhood after every strict improvement.
    /// </summary>
    public int MaximumCycles { get; init; } = 100; // Expose the maximum cycles through this member.

    /// <inheritdoc />
    public void Validate() // Check the supplied state or options before letting downstream operations use them.
    { // Check the preconditions handled by Validate.
        if (MaximumCycles <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MaximumCycles)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up VariableNeighborhoodSearchParameters.
