namespace MetaheuristicsPlatform.Algorithms.TS; // Keep tabu search policies and trajectory implementations in the same family.

/// <summary>
/// Canonical runtime catalog for executable Tabu Search memory and control components.
/// </summary>
public static class TabuSearchComponentCatalog
{ // Keep the implementation and owned state for TabuSearchComponentCatalog within this type.
    private static readonly TabuSearchComponentDescriptor[] Entries =
    [ // Provide the following sequence in the order expected by its consumer.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = TabuSearchComponentIds.ShortTermExpirationMemory,
            Name = "Expiration-based short-term tabu memory",
            Category = "memory",
            ImplementationType = "ExpirationTabuMemory<TAttribute>",
            Reference = "Glover (1989, 1990)",
            ScientificScope =
                "Expected O(1) tabu lookup plus ordered expiration for variable tenure."
        },
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = TabuSearchComponentIds.AttributeFrequencyMemory,
            Name = "Attribute frequency memory",
            Category = "memory",
            ImplementationType = "AttributeFrequencyMemory<TAttribute>",
            Reference = "Glover (1989); Glover & Laguna (1997)",
            ScientificScope =
                "Long-term visit counts used by frequency-guided diversification."
        },
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = TabuSearchComponentIds.ConfigurationRepetitionHashMemory,
            Name = "Configuration repetition hash memory",
            Category = "memory",
            ImplementationType = "ConfigurationRepetitionMemory",
            Reference = "Battiti & Tecchiolli (1994)",
            ScientificScope =
                "Expected O(1) detection of repeated configuration signatures and cycle lengths."
        },
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = TabuSearchComponentIds.FixedTenure,
            Name = "Fixed tabu tenure",
            Category = "tenure",
            ImplementationType = "FixedTabuTenurePolicy",
            Reference = "Glover (1989)",
            ScientificScope =
                "Classical fixed short-term prohibition period."
        },
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = TabuSearchComponentIds.UniformRandomTenure,
            Name = "Uniformly varying tabu tenure",
            Category = "tenure",
            ImplementationType = "UniformRandomTabuTenurePolicy",
            Reference = "Glover (1990)",
            ScientificScope =
                "Randomly varying tenure supported by the short-term TS foundation."
        },
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = TabuSearchComponentIds.ReactiveTenure,
            Name = "Reactive tabu tenure",
            Category = "tenure",
            ImplementationType = "ReactiveTabuTenurePolicy",
            Reference = "Battiti & Tecchiolli (1994)",
            ScientificScope =
                "Feedback increases tenure on repetitions and decreases it when repetition evidence disappears."
        },
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = TabuSearchComponentIds.BestSoFarAspiration,
            Name = "Best-so-far aspiration",
            Category = "aspiration",
            ImplementationType = "BestSoFarAspirationCriterion",
            Reference = "Glover (1989)",
            ScientificScope =
                "Releases a tabu move when its candidate objective strictly improves the global best."
        },
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = TabuSearchComponentIds.EliteRestartIntensification,
            Name = "Elite restart intensification",
            Category = "intensification",
            ImplementationType = "ReactiveTabuSearchOptimizer (elite restart path)",
            Reference = "Glover (1989); Glover & Laguna (1997)",
            ScientificScope =
                "Optional restart from the best-owned solution after configured stagnation."
        },
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = TabuSearchComponentIds.FrequencyPenaltyDiversification,
            Name = "Frequency-penalty diversification",
            Category = "diversification",
            ImplementationType = "ReactiveTabuSearchOptimizer (frequency-guided ranking)",
            Reference = "Glover (1989); Glover & Laguna (1997)",
            ScientificScope =
                "Optional linear selection penalty based on long-term candidate-attribute frequency."
        },
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = TabuSearchComponentIds.ReactiveRandomWalkDiversification,
            Name = "Reactive random-walk escape",
            Category = "diversification",
            ImplementationType = "ReactiveTabuSearchOptimizer (escape path)",
            Reference = "Battiti & Tecchiolli (1994)",
            ScientificScope =
                "Uniformly sampled applicable moves; escape length follows moving-average cycle length."
        } // Finish setting the selected fields before passing the constructed object onward.
    ];

    private static readonly IReadOnlyDictionary<string, TabuSearchComponentDescriptor>
        ById =
        Entries.ToDictionary(
            static entry => entry.Id,
            StringComparer.Ordinal);

    /// <summary>The registered component descriptors for tabu search.</summary>
    public static IReadOnlyList<TabuSearchComponentDescriptor> All =>
        Entries;

    /// <summary>Attempts to retrieve a descriptor by its registered identifier.</summary>
    /// <param name="id">Stable identifier to look up.</param>
    /// <param name="descriptor">Descriptor returned on a successful lookup.</param>
    /// <returns>True when the identifier is present.</returns>
    public static bool TryGet( // Attempts to retrieve a descriptor by its registered identifier.
        string id, // Stable identifier to look up.
        out TabuSearchComponentDescriptor? descriptor) // Descriptor returned on a successful lookup.
    { // Attempt the operation while keeping an explicit outcome for the caller.
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        return ById.TryGetValue(
            id,
            out descriptor); // Pass the implementation descriptor to TryGetValue.
    } // Return the outcome after resolving the method's success and failure paths.

    /// <summary>Looks up a required registration by its identifier.</summary>
    /// <param name="id">Stable identifier to look up.</param>
    /// <returns>The entry registered under the supplied identifier.</returns>
    public static TabuSearchComponentDescriptor GetRequired( // Looks up a required registration by its identifier.
        string id) // Stable identifier to look up.
    { // Resolve the requested value from the available inputs and state.
        if (!TryGet(
                id,
                out TabuSearchComponentDescriptor? descriptor))
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new KeyNotFoundException(
                $"Unknown Tabu Search component id '{id}'.");
        } // Continue into the operation only when the guard permits it.

        return descriptor!;
    } // End the lookup after resolving the requested value or its failure path.
} // End the scope of the members that make up TabuSearchComponentCatalog.
