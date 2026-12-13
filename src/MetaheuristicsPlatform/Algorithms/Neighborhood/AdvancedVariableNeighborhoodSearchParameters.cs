using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Neighborhood;

/// <summary>Parameters for Reduced Variable Neighborhood Search (RVNS).</summary>
public sealed class ReducedVariableNeighborhoodSearchParameters :
    IMetaheuristicParameters
{ // Keep the implementation and owned state for ReducedVariableNeighborhoodSearchParameters within this type.
    /// <summary>Maximum number of complete shaking-neighborhood cycles.</summary>
    public int MaximumCycles { get; init; } = 100; // Maximum number of complete shaking-neighborhood cycles.

    /// <inheritdoc />
    public void Validate()
    { // Check the preconditions handled by Validate.
        if (MaximumCycles <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(MaximumCycles));
        }
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up ReducedVariableNeighborhoodSearchParameters.

/// <summary>Parameters for General Variable Neighborhood Search (GVNS).</summary>
public sealed class GeneralVariableNeighborhoodSearchParameters :
    IMetaheuristicParameters
{ // Keep the implementation and owned state for GeneralVariableNeighborhoodSearchParameters within this type.
    /// <summary>Maximum number of complete shaking-neighborhood cycles.</summary>
    public int MaximumCycles { get; init; } = 100; // Maximum number of complete shaking-neighborhood cycles.

    /// <summary>Safety cap used by the VND improvement phase after each shaking move.</summary>
    public int MaximumNeighborhoodRestarts { get; init; } = 10_000; // Safety cap used by the VND improvement phase after each shaking move.

    /// <inheritdoc />
    public void Validate()
    { // Check the preconditions handled by Validate.
        if (MaximumCycles <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(MaximumCycles));
        }

        if (MaximumNeighborhoodRestarts <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(MaximumNeighborhoodRestarts));
        }
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up GeneralVariableNeighborhoodSearchParameters.

/// <summary>Parameters for Skewed Variable Neighborhood Search (SVNS).</summary>
public sealed class SkewedVariableNeighborhoodSearchParameters :
    IMetaheuristicParameters
{ // Keep the implementation and owned state for SkewedVariableNeighborhoodSearchParameters within this type.
    /// <summary>Maximum number of complete shaking-neighborhood cycles.</summary>
    public int MaximumCycles { get; init; } = 100; // Maximum number of complete shaking-neighborhood cycles.

    /// <summary>
    /// Non-negative skewing factor multiplying the domain distance.
    /// Alpha = 0 reduces recentering to strict original-objective improvement.
    /// </summary>
    public double Alpha { get; init; } = 0.1;

    /// <inheritdoc />
    public void Validate()
    { // Check the preconditions handled by Validate.
        if (MaximumCycles <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(MaximumCycles));
        }

        if (!double.IsFinite(Alpha) || Alpha < 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(Alpha));
        }
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up SkewedVariableNeighborhoodSearchParameters.
