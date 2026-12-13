namespace MetaheuristicsPlatform.Algorithms.Memetic; // Keep component keys next to the algorithm family that uses them.

/// <summary>Stable component identifiers for memetic local-improvement and learning policies.</summary>
public static class MemeticAlgorithmComponentIds // Expose the stable keys as part of the public catalog contract.
{ // A key is shared between component discovery and recorded configuration.
    /// <summary>Stable key <c>ma.local-search.every-offspring</c> used to identify this component in the catalog.</summary>
    public const string EveryOffspring = "ma.local-search.every-offspring"; // Preserve the lookup value for callers that store component selections.
    /// <summary>Stable key <c>ma.local-search.periodic</c> used to identify this component in the catalog.</summary>
    public const string Periodic = "ma.local-search.periodic"; // Preserve the lookup value for callers that store component selections.
    /// <summary>Stable key <c>ma.local-search.probabilistic</c> used to identify this component in the catalog.</summary>
    public const string Probabilistic = "ma.local-search.probabilistic"; // Preserve the lookup value for callers that store component selections.
    /// <summary>Stable key <c>ma.local-search.top-fraction</c> used to identify this component in the catalog.</summary>
    public const string TopFraction = "ma.local-search.top-fraction"; // Preserve the lookup value for callers that store component selections.
    /// <summary>Stable key <c>ma.local-search.adaptive-stagnation</c> used to identify this component in the catalog.</summary>
    public const string AdaptiveStagnation = "ma.local-search.adaptive-stagnation"; // Preserve the lookup value for callers that store component selections.
    /// <summary>Stable key <c>ma.learning.lamarckian</c> used to identify this component in the catalog.</summary>
    public const string LamarckianLearning = "ma.learning.lamarckian"; // Preserve the lookup value for callers that store component selections.
    /// <summary>Stable key <c>ma.learning.baldwinian</c> used to identify this component in the catalog.</summary>
    public const string BaldwinianLearning = "ma.learning.baldwinian"; // Preserve the lookup value for callers that store component selections.
} // The constants are independent of any optimizer instance.
