namespace MetaheuristicsPlatform.Algorithms.AntColony; // Keep component keys next to the algorithm family that uses them.

/// <summary>Stable component identifiers for the Ant Colony Optimization family.</summary>
public static class AntColonyComponentIds // Expose the stable keys as part of the public catalog contract.
{ // A key is shared between component discovery and recorded configuration.
    /// <summary>Stable key <c>aco.transition.ant-system-proportional</c> used to identify this component in the catalog.</summary>
    public const string AntSystemProportionalTransition = // Declare the symbolic name used by C# callers.
        "aco.transition.ant-system-proportional"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>aco.update.all-ants</c> used to identify this component in the catalog.</summary>
    public const string AllAntsGlobalUpdate = // Declare the symbolic name used by C# callers.
        "aco.update.all-ants"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>aco.deposit.constant</c> used to identify this component in the catalog.</summary>
    public const string ConstantDeposit = // Declare the symbolic name used by C# callers.
        "aco.deposit.constant"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>aco.deposit.inverse-positive-objective</c> used to identify this component in the catalog.</summary>
    public const string PositiveInverseObjectiveDeposit = // Declare the symbolic name used by C# callers.
        "aco.deposit.inverse-positive-objective"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>aco.variant.ant-colony-system</c> used to identify this component in the catalog.</summary>
    public const string AntColonySystem = // Declare the symbolic name used by C# callers.
        "aco.variant.ant-colony-system"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>aco.variant.max-min-ant-system</c> used to identify this component in the catalog.</summary>
    public const string MaxMinAntSystem = // Declare the symbolic name used by C# callers.
        "aco.variant.max-min-ant-system"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>aco.transition.acs-pseudo-random-proportional</c> used to identify this component in the catalog.</summary>
    public const string AcsPseudoRandomProportionalTransition = // Declare the symbolic name used by C# callers.
        "aco.transition.acs-pseudo-random-proportional"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>aco.update.acs-local</c> used to identify this component in the catalog.</summary>
    public const string AcsLocalPheromoneUpdate = // Declare the symbolic name used by C# callers.
        "aco.update.acs-local"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>aco.update.acs-best-so-far</c> used to identify this component in the catalog.</summary>
    public const string AcsBestSoFarGlobalUpdate = // Declare the symbolic name used by C# callers.
        "aco.update.acs-best-so-far"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>aco.update.mmas-best-only</c> used to identify this component in the catalog.</summary>
    public const string MaxMinBestOnlyUpdate = // Declare the symbolic name used by C# callers.
        "aco.update.mmas-best-only"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>aco.memory.mmas-bounds</c> used to identify this component in the catalog.</summary>
    public const string MaxMinPheromoneBounds = // Declare the symbolic name used by C# callers.
        "aco.memory.mmas-bounds"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>aco.restart.mmas-stagnation</c> used to identify this component in the catalog.</summary>
    public const string MaxMinStagnationRestart = // Declare the symbolic name used by C# callers.
        "aco.restart.mmas-stagnation"; // Preserve the exact value used for catalog lookup.
} // The constants are independent of any optimizer instance.
