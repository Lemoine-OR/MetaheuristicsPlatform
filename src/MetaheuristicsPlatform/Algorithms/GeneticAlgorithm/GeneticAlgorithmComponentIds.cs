namespace MetaheuristicsPlatform.Algorithms.GeneticAlgorithm; // Keep component keys next to the algorithm family that uses them.

/// <summary>
/// Stable scientific component identifiers for advanced Genetic Algorithm operators.
/// These are component IDs, not additional public algorithm IDs.
/// </summary>
public static class GeneticAlgorithmComponentIds // Expose the stable keys as part of the public catalog contract.
{ // A key is shared between component discovery and recorded configuration.
    /// <summary>Stable key <c>ga.selection.tournament</c> used to identify this component in the catalog.</summary>
    public const string TournamentSelection = // Declare the symbolic name used by C# callers.
        "ga.selection.tournament"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>ga.selection.truncation</c> used to identify this component in the catalog.</summary>
    public const string TruncationSelection = // Declare the symbolic name used by C# callers.
        "ga.selection.truncation"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>ga.selection.linear-ranking</c> used to identify this component in the catalog.</summary>
    public const string LinearRankingSelection = // Declare the symbolic name used by C# callers.
        "ga.selection.linear-ranking"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>ga.selection.exponential-ranking</c> used to identify this component in the catalog.</summary>
    public const string ExponentialRankingSelection = // Declare the symbolic name used by C# callers.
        "ga.selection.exponential-ranking"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>ga.selection.fitness-proportionate-explicit-weights</c> used to identify this component in the catalog.</summary>
    public const string ExplicitFitnessProportionateSelection = // Declare the symbolic name used by C# callers.
        "ga.selection.fitness-proportionate-explicit-weights"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>ga.crossover.one-point</c> used to identify this component in the catalog.</summary>
    public const string OnePointCrossover = // Declare the symbolic name used by C# callers.
        "ga.crossover.one-point"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>ga.crossover.two-point</c> used to identify this component in the catalog.</summary>
    public const string TwoPointCrossover = // Declare the symbolic name used by C# callers.
        "ga.crossover.two-point"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>ga.crossover.uniform</c> used to identify this component in the catalog.</summary>
    public const string UniformCrossover = // Declare the symbolic name used by C# callers.
        "ga.crossover.uniform"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>ga.crossover.pmx</c> used to identify this component in the catalog.</summary>
    public const string PartiallyMappedCrossover = // Declare the symbolic name used by C# callers.
        "ga.crossover.pmx"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>ga.crossover.ox1</c> used to identify this component in the catalog.</summary>
    public const string OrderCrossover = // Declare the symbolic name used by C# callers.
        "ga.crossover.ox1"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>ga.crossover.sbx-bounded</c> used to identify this component in the catalog.</summary>
    public const string BoundedSimulatedBinaryCrossover = // Declare the symbolic name used by C# callers.
        "ga.crossover.sbx-bounded"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>ga.mutation.bit-flip</c> used to identify this component in the catalog.</summary>
    public const string BitFlipMutation = // Declare the symbolic name used by C# callers.
        "ga.mutation.bit-flip"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>ga.mutation.integer-random-reset</c> used to identify this component in the catalog.</summary>
    public const string IntegerRandomResetMutation = // Declare the symbolic name used by C# callers.
        "ga.mutation.integer-random-reset"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>ga.mutation.swap</c> used to identify this component in the catalog.</summary>
    public const string SwapMutation = // Declare the symbolic name used by C# callers.
        "ga.mutation.swap"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>ga.mutation.inversion</c> used to identify this component in the catalog.</summary>
    public const string InversionMutation = // Declare the symbolic name used by C# callers.
        "ga.mutation.inversion"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>ga.mutation.gaussian-bounded</c> used to identify this component in the catalog.</summary>
    public const string BoundedGaussianMutation = // Declare the symbolic name used by C# callers.
        "ga.mutation.gaussian-bounded"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>ga.mutation.polynomial-bounded</c> used to identify this component in the catalog.</summary>
    public const string BoundedPolynomialMutation = // Declare the symbolic name used by C# callers.
        "ga.mutation.polynomial-bounded"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>ga.replacement.generational-elitist</c> used to identify this component in the catalog.</summary>
    public const string GenerationalElitistReplacement = // Declare the symbolic name used by C# callers.
        "ga.replacement.generational-elitist"; // Preserve the exact value used for catalog lookup.

    /// <summary>Stable key <c>ga.replacement.steady-state</c> used to identify this component in the catalog.</summary>
    public const string SteadyStateReplacement = // Declare the symbolic name used by C# callers.
        "ga.replacement.steady-state"; // Preserve the exact value used for catalog lookup.
} // The constants are independent of any optimizer instance.
