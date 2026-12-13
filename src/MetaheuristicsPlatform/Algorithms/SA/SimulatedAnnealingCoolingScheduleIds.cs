namespace MetaheuristicsPlatform.Algorithms.SA; // Keep component keys next to the algorithm family that uses them.

/// <summary>
/// Stable public IDs for the built-in simulated-annealing cooling catalog.
/// </summary>
public static class SimulatedAnnealingCoolingScheduleIds // Expose the stable keys as part of the public catalog contract.
{ // A key is shared between component discovery and recorded configuration.
    /// <summary>Stable key <c>sa.cooling.geometric</c> used to identify this component in the catalog.</summary>
    public const string Geometric = // Declare the symbolic name used by C# callers.
        "sa.cooling.geometric"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>sa.cooling.lundy-mees-1986</c> used to identify this component in the catalog.</summary>
    public const string LundyMees1986 = // Declare the symbolic name used by C# callers.
        "sa.cooling.lundy-mees-1986"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>sa.cooling.linear</c> used to identify this component in the catalog.</summary>
    public const string Linear = // Declare the symbolic name used by C# callers.
        "sa.cooling.linear"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>sa.cooling.hajek-1988</c> used to identify this component in the catalog.</summary>
    public const string Hajek1988 = // Declare the symbolic name used by C# callers.
        "sa.cooling.hajek-1988"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>sa.cooling.szu-hartley-1987</c> used to identify this component in the catalog.</summary>
    public const string SzuHartley1987 = // Declare the symbolic name used by C# callers.
        "sa.cooling.szu-hartley-1987"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>sa.cooling.ingber-vfsr-1989</c> used to identify this component in the catalog.</summary>
    public const string Ingber1989 = // Declare the symbolic name used by C# callers.
        "sa.cooling.ingber-vfsr-1989"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>sa.cooling.tsallis-stariolo-1996</c> used to identify this component in the catalog.</summary>
    public const string TsallisStariolo1996 = // Declare the symbolic name used by C# callers.
        "sa.cooling.tsallis-stariolo-1996"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>sa.cooling.aarts-van-laarhoven-1985</c> used to identify this component in the catalog.</summary>
    public const string AartsVanLaarhoven1985 = // Declare the symbolic name used by C# callers.
        "sa.cooling.aarts-van-laarhoven-1985"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>sa.cooling.huang-romeo-sangiovanni-1986</c> used to identify this component in the catalog.</summary>
    public const string HuangEtAl1986 = // Declare the symbolic name used by C# callers.
        "sa.cooling.huang-romeo-sangiovanni-1986"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>sa.cooling.triki-collette-siarry-2005</c> used to identify this component in the catalog.</summary>
    public const string TrikiEtAl2005 = // Declare the symbolic name used by C# callers.
        "sa.cooling.triki-collette-siarry-2005"; // Preserve the exact value used for catalog lookup.
} // The constants are independent of any optimizer instance.
