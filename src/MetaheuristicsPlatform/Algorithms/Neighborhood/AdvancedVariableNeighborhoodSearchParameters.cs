using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Neighborhood; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Neighborhood namespace.

/// <summary>Parameters for Reduced Variable Neighborhood Search (RVNS).</summary>
public sealed class ReducedVariableNeighborhoodSearchParameters : // Keep the state and operations for ReducedVariableNeighborhoodSearchParameters together.
    IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through this implementation.
{ // Keep the implementation and owned state for ReducedVariableNeighborhoodSearchParameters within this type.
    /// <summary>Maximum number of complete shaking-neighborhood cycles.</summary>
    public int MaximumCycles { get; init; } = 100; // Maximum number of complete shaking-neighborhood cycles.

    /// <inheritdoc />
    public void Validate() // Check the supplied state or options before letting downstream operations use them.
    { // Check the preconditions handled by Validate.
        if (MaximumCycles <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MaximumCycles)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up ReducedVariableNeighborhoodSearchParameters.

/// <summary>Parameters for General Variable Neighborhood Search (GVNS).</summary>
public sealed class GeneralVariableNeighborhoodSearchParameters : // Keep the state and operations for GeneralVariableNeighborhoodSearchParameters together.
    IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through this implementation.
{ // Keep the implementation and owned state for GeneralVariableNeighborhoodSearchParameters within this type.
    /// <summary>Maximum number of complete shaking-neighborhood cycles.</summary>
    public int MaximumCycles { get; init; } = 100; // Maximum number of complete shaking-neighborhood cycles.

    /// <summary>Safety cap used by the VND improvement phase after each shaking move.</summary>
    public int MaximumNeighborhoodRestarts { get; init; } = 10_000; // Safety cap used by the VND improvement phase after each shaking move.

    /// <inheritdoc />
    public void Validate() // Check the supplied state or options before letting downstream operations use them.
    { // Check the preconditions handled by Validate.
        if (MaximumCycles <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MaximumCycles)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (MaximumNeighborhoodRestarts <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MaximumNeighborhoodRestarts)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up GeneralVariableNeighborhoodSearchParameters.

/// <summary>Parameters for Skewed Variable Neighborhood Search (SVNS).</summary>
public sealed class SkewedVariableNeighborhoodSearchParameters : // Keep the state and operations for SkewedVariableNeighborhoodSearchParameters together.
    IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through this implementation.
{ // Keep the implementation and owned state for SkewedVariableNeighborhoodSearchParameters within this type.
    /// <summary>Maximum number of complete shaking-neighborhood cycles.</summary>
    public int MaximumCycles { get; init; } = 100; // Maximum number of complete shaking-neighborhood cycles.

    /// <summary>
    /// Non-negative skewing factor multiplying the domain distance.
    /// Alpha = 0 reduces recentering to strict original-objective improvement.
    /// </summary>
    public double Alpha { get; init; } = 0.1; // Expose the alpha through this member.

    /// <inheritdoc />
    public void Validate() // Check the supplied state or options before letting downstream operations use them.
    { // Check the preconditions handled by Validate.
        if (MaximumCycles <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MaximumCycles)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(Alpha) || Alpha < 0.0) // Reject the invalid input or state before the remaining operation can use it.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(Alpha)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up SkewedVariableNeighborhoodSearchParameters.
