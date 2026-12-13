using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.

namespace MetaheuristicsPlatform.Algorithms.PSO.Dynamics; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Dynamics namespace.

/// <summary>Cached array form of immutable continuous bounds for parallel kernels.</summary>
internal sealed class PsoBoundsCache // Cached array form of immutable continuous bounds for parallel kernels.
{ // Keep the implementation and owned state for PsoBoundsCache within this type.
    internal PsoBoundsCache( // Initialize a PsoBoundsCache with the state supplied by its caller.
        IBoundedContinuousSearchSpace searchSpace) // Use the bounds and dimension from the supplied continuous representation.
    { // Establish the initial state of PsoBoundsCache.
        Lower = searchSpace.LowerBounds.ToArray(); // Replace the lower with the value returned by ToArray.
        Upper = searchSpace.UpperBounds.ToArray(); // Replace the upper with the value returned by ToArray.
    } // Complete PsoBoundsCache construction after its initialization steps.

    internal double[] Lower { get; } // Expose the lower through this member.
    internal double[] Upper { get; } // Expose the upper through this member.
} // End the scope of the members that make up PsoBoundsCache.