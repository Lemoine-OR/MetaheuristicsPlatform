namespace MetaheuristicsPlatform.Algorithms.TS; // Keep component keys next to the algorithm family that uses them.

/// <summary>
/// Stable public identifiers for Tabu Search memory and control components.
/// </summary>
public static class TabuSearchComponentIds // Expose the stable keys as part of the public catalog contract.
{ // A key is shared between component discovery and recorded configuration.
    /// <summary>Stable key <c>ts.memory.short-term.expiration</c> used to identify this component in the catalog.</summary>
    public const string ShortTermExpirationMemory = // Declare the symbolic name used by C# callers.
        "ts.memory.short-term.expiration"; // Preserve the exact value used for catalog lookup.
    /// <summary>Stable key <c>ts.memory.frequency.attribute</c> used to identify this component in the catalog.</summary>
    public const string AttributeFrequencyMemory = // Declare the symbolic name used by C# callers.
        "ts.memory.frequency.attribute"; // Preserve the exact value used for catalog lookup.
    /// <summary>Stable key <c>ts.memory.repetition.hash</c> used to identify this component in the catalog.</summary>
    public const string ConfigurationRepetitionHashMemory = // Declare the symbolic name used by C# callers.
        "ts.memory.repetition.hash"; // Preserve the exact value used for catalog lookup.
    /// <summary>Stable key <c>ts.tenure.fixed</c> used to identify this component in the catalog.</summary>
    public const string FixedTenure = // Declare the symbolic name used by C# callers.
        "ts.tenure.fixed"; // Preserve the exact value used for catalog lookup.
    /// <summary>Stable key <c>ts.tenure.uniform-random</c> used to identify this component in the catalog.</summary>
    public const string UniformRandomTenure = // Declare the symbolic name used by C# callers.
        "ts.tenure.uniform-random"; // Preserve the exact value used for catalog lookup.
    /// <summary>Stable key <c>ts.tenure.reactive-battiti-tecchiolli-1994</c> used to identify this component in the catalog.</summary>
    public const string ReactiveTenure = // Declare the symbolic name used by C# callers.
        "ts.tenure.reactive-battiti-tecchiolli-1994"; // Preserve the exact value used for catalog lookup.
    /// <summary>Stable key <c>ts.aspiration.best-so-far</c> used to identify this component in the catalog.</summary>
    public const string BestSoFarAspiration = // Declare the symbolic name used by C# callers.
        "ts.aspiration.best-so-far"; // Preserve the exact value used for catalog lookup.
    /// <summary>Stable key <c>ts.control.intensification.elite-restart</c> used to identify this component in the catalog.</summary>
    public const string EliteRestartIntensification = // Declare the symbolic name used by C# callers.
        "ts.control.intensification.elite-restart"; // Preserve the exact value used for catalog lookup.
    /// <summary>Stable key <c>ts.control.diversification.frequency-penalty</c> used to identify this component in the catalog.</summary>
    public const string FrequencyPenaltyDiversification = // Declare the symbolic name used by C# callers.
        "ts.control.diversification.frequency-penalty"; // Preserve the exact value used for catalog lookup.
    /// <summary>Stable key <c>ts.control.diversification.reactive-random-walk</c> used to identify this component in the catalog.</summary>
    public const string ReactiveRandomWalkDiversification = // Declare the symbolic name used by C# callers.
        "ts.control.diversification.reactive-random-walk"; // Preserve the exact value used for catalog lookup.
} // The constants are independent of any optimizer instance.
