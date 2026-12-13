using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Neighborhood; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Neighborhood namespace.

/// <summary>Parameters shared by first- and best-improvement local search.</summary>
public sealed class LocalSearchParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through LocalSearchParameters.
{ // Keep the implementation and owned state for LocalSearchParameters within this type.
    /// <summary>Maximum number of improving moves accepted by the standalone descent.</summary>
    public int MaximumAcceptedMoves { get; init; } = int.MaxValue; // Maximum number of improving moves accepted by the standalone descent.

    /// <inheritdoc />
    public void Validate() // Check the supplied state or options before letting downstream operations use them.
    { // Check the preconditions handled by Validate.
        if (MaximumAcceptedMoves <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MaximumAcceptedMoves)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up LocalSearchParameters.

/// <summary>Parameters for sequential multi-start local search.</summary>
public sealed class MultiStartLocalSearchParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through MultiStartLocalSearchParameters.
{ // Keep the implementation and owned state for MultiStartLocalSearchParameters within this type.
    /// <summary>
    /// Maximum number of independently generated starts. This is an algorithmic safety cap;
    /// problem-dependent stopping criteria remain available through the common platform lifecycle.
    /// </summary>
    public int MaximumStarts { get; init; } = 32; // Expose the maximum starts through this member.

    /// <inheritdoc />
    public void Validate() // Check the supplied state or options before letting downstream operations use them.
    { // Check the preconditions handled by Validate.
        if (MaximumStarts <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MaximumStarts)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up MultiStartLocalSearchParameters.

/// <summary>Parameters for the Lourenço-Martin-Stützle iterated-local-search framework.</summary>
public sealed class IteratedLocalSearchParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through IteratedLocalSearchParameters.
{ // Keep the implementation and owned state for IteratedLocalSearchParameters within this type.
    /// <summary>
    /// Maximum number of perturbation/local-search cycles after the initial descent.
    /// </summary>
    public int MaximumIterations { get; init; } = 100; // Expose the maximum iterations through this member.

    /// <summary>Built-in incumbent acceptance rule.</summary>
    public NeighborhoodAcceptanceKind Acceptance { get; init; } = // Expose the acceptance through this member.
        NeighborhoodAcceptanceKind.ImprovingOnly; // Expose the acceptance through the property's declared accessors.

    /// <inheritdoc />
    public void Validate() // Check the supplied state or options before letting downstream operations use them.
    { // Check the preconditions handled by Validate.
        if (MaximumIterations <= 0) // Reject configurations that permit no search iteration.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Identify the invalid iteration limit in the validation error.
        } // Continue into the operation only when the guard permits it.

        if (!Enum.IsDefined(Acceptance)) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(Acceptance)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up IteratedLocalSearchParameters.
