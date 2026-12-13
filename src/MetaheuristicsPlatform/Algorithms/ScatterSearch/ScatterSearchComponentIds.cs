namespace MetaheuristicsPlatform.Algorithms.ScatterSearch; // Keep component keys next to the algorithm family that uses them.

/// <summary>
/// Stable scientific component identifiers for Advanced Scatter Search.
/// These are component IDs, not additional public algorithm IDs.
/// </summary>
public static class ScatterSearchComponentIds // Expose the stable keys as part of the public catalog contract.
{ // A key is shared between component discovery and recorded configuration.
    /// <summary>Stable key <c>ss.refset.update.dynamic-refresh</c> used to identify this component in the catalog.</summary>
    public const string DynamicRefSetRefresh = // Declare the symbolic name used by C# callers.
        "ss.refset.update.dynamic-refresh"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>ss.refset.update.two-tier</c> used to identify this component in the catalog.</summary>
    public const string TwoTierRefSetUpdate = // Declare the symbolic name used by C# callers.
        "ss.refset.update.two-tier"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>ss.refset.rebuild.max-min</c> used to identify this component in the catalog.</summary>
    public const string MaxMinRefSetRebuild = // Declare the symbolic name used by C# callers.
        "ss.refset.rebuild.max-min"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>ss.diversity.minimum-distance</c> used to identify this component in the catalog.</summary>
    public const string MinimumDiversity = // Declare the symbolic name used by C# callers.
        "ss.diversity.minimum-distance"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>ss.subsets.glover-types-1-4</c> used to identify this component in the catalog.</summary>
    public const string GloverSubsetTypesOneToFour = // Declare the symbolic name used by C# callers.
        "ss.subsets.glover-types-1-4"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>ss.refset.update.three-tier-good-generators</c> used to identify this component in the catalog.</summary>
    public const string ThreeTierGoodGenerators = // Declare the symbolic name used by C# callers.
        "ss.refset.update.three-tier-good-generators"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>ss.diversity.hashing</c> used to identify this component in the catalog.</summary>
    public const string HashingDuplicateControl = // Declare the symbolic name used by C# callers.
        "ss.diversity.hashing"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>ss.combination.variable-cardinality</c> used to identify this component in the catalog.</summary>
    public const string VariableCardinalityCombination = // Declare the symbolic name used by C# callers.
        "ss.combination.variable-cardinality"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>ss.combination.binary</c> used to identify this component in the catalog.</summary>
    public const string BinaryCombination = // Declare the symbolic name used by C# callers.
        "ss.combination.binary"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>ss.memory.explicit-evaluated-solutions</c> used to identify this component in the catalog.</summary>
    public const string ExplicitEvaluatedSolutionMemory = // Declare the symbolic name used by C# callers.
        "ss.memory.explicit-evaluated-solutions"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>ss.path-relinking.deep-integration</c> used to identify this component in the catalog.</summary>
    public const string DeepPathRelinkingIntegration = // Declare the symbolic name used by C# callers.
        "ss.path-relinking.deep-integration"; // Preserve the exact value used for catalog lookup.
} // The constants are independent of any optimizer instance.
