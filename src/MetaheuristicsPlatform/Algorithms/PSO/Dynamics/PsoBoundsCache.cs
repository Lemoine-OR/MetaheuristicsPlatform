using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.

namespace MetaheuristicsPlatform.Algorithms.PSO.Dynamics;

/// <summary>Cached array form of immutable continuous bounds for parallel kernels.</summary>
internal sealed class PsoBoundsCache
{
    internal PsoBoundsCache(
        IBoundedContinuousSearchSpace searchSpace)
    { // Establish the initial state of PsoBoundsCache.
        Lower = searchSpace.LowerBounds.ToArray();
        Upper = searchSpace.UpperBounds.ToArray();
    } // Complete PsoBoundsCache construction after its initialization steps.

    internal double[] Lower { get; }
    internal double[] Upper { get; }
}