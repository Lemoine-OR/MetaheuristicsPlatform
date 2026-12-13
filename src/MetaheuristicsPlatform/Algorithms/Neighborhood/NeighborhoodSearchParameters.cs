using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Neighborhood;

/// <summary>Parameters shared by first- and best-improvement local search.</summary>
public sealed class LocalSearchParameters : IMetaheuristicParameters
{ // Keep the implementation and owned state for LocalSearchParameters within this type.
    /// <summary>Maximum number of improving moves accepted by the standalone descent.</summary>
    public int MaximumAcceptedMoves { get; init; } = int.MaxValue; // Maximum number of improving moves accepted by the standalone descent.

    /// <inheritdoc />
    public void Validate()
    { // Check the preconditions handled by Validate.
        if (MaximumAcceptedMoves <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(MaximumAcceptedMoves));
        }
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up LocalSearchParameters.

/// <summary>Parameters for sequential multi-start local search.</summary>
public sealed class MultiStartLocalSearchParameters : IMetaheuristicParameters
{ // Keep the implementation and owned state for MultiStartLocalSearchParameters within this type.
    /// <summary>
    /// Maximum number of independently generated starts. This is an algorithmic safety cap;
    /// problem-dependent stopping criteria remain available through the common platform lifecycle.
    /// </summary>
    public int MaximumStarts { get; init; } = 32;

    /// <inheritdoc />
    public void Validate()
    { // Check the preconditions handled by Validate.
        if (MaximumStarts <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(MaximumStarts));
        }
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up MultiStartLocalSearchParameters.

/// <summary>Parameters for the Lourenço-Martin-Stützle iterated-local-search framework.</summary>
public sealed class IteratedLocalSearchParameters : IMetaheuristicParameters
{ // Keep the implementation and owned state for IteratedLocalSearchParameters within this type.
    /// <summary>
    /// Maximum number of perturbation/local-search cycles after the initial descent.
    /// </summary>
    public int MaximumIterations { get; init; } = 100;

    /// <summary>Built-in incumbent acceptance rule.</summary>
    public NeighborhoodAcceptanceKind Acceptance { get; init; } =
        NeighborhoodAcceptanceKind.ImprovingOnly;

    /// <inheritdoc />
    public void Validate()
    { // Check the preconditions handled by Validate.
        if (MaximumIterations <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(MaximumIterations));
        }

        if (!Enum.IsDefined(Acceptance))
        {
            throw new ArgumentOutOfRangeException(nameof(Acceptance));
        }
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up IteratedLocalSearchParameters.
