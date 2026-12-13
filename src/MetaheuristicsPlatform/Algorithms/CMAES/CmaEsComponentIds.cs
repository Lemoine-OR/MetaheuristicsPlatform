namespace MetaheuristicsPlatform.Algorithms.CMAES; // Keep component keys next to the algorithm family that uses them.

/// <summary>Stable scientific component identifiers for CMA-ES.</summary>
public static class CmaEsComponentIds // Expose the stable keys as part of the public catalog contract.
{ // A key is shared between component discovery and recorded configuration.
    /// <summary>Stable key <c>cma.sampling.multivariate-normal</c> used to identify this component in the catalog.</summary>
    public const string MultivariateNormalSampling = // Declare the symbolic name used by C# callers.
        "cma.sampling.multivariate-normal"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>cma.recombination.logarithmic-positive</c> used to identify this component in the catalog.</summary>
    public const string LogarithmicRecombination = // Declare the symbolic name used by C# callers.
        "cma.recombination.logarithmic-positive"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>cma.path.cumulation</c> used to identify this component in the catalog.</summary>
    public const string EvolutionPathCumulation = // Declare the symbolic name used by C# callers.
        "cma.path.cumulation"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>cma.step-size.csa</c> used to identify this component in the catalog.</summary>
    public const string CumulativeStepSizeAdaptation = // Declare the symbolic name used by C# callers.
        "cma.step-size.csa"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>cma.covariance.rank-one</c> used to identify this component in the catalog.</summary>
    public const string RankOneCovarianceUpdate = // Declare the symbolic name used by C# callers.
        "cma.covariance.rank-one"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>cma.covariance.rank-mu</c> used to identify this component in the catalog.</summary>
    public const string RankMuCovarianceUpdate = // Declare the symbolic name used by C# callers.
        "cma.covariance.rank-mu"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>cma.covariance.active</c> used to identify this component in the catalog.</summary>
    public const string ActiveCovarianceAdaptation = // Declare the symbolic name used by C# callers.
        "cma.covariance.active"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>cma.variant.separable</c> used to identify this component in the catalog.</summary>
    public const string SeparableCmaEs = // Declare the symbolic name used by C# callers.
        "cma.variant.separable"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>cma.restart.ipop</c> used to identify this component in the catalog.</summary>
    public const string IpopRestart = // Declare the symbolic name used by C# callers.
        "cma.restart.ipop"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>cma.restart.bipop</c> used to identify this component in the catalog.</summary>
    public const string BipopRestart = // Declare the symbolic name used by C# callers.
        "cma.restart.bipop"; // Preserve the exact value used for catalog lookup.
} // The constants are independent of any optimizer instance.
