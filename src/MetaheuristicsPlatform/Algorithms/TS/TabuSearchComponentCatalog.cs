namespace MetaheuristicsPlatform.Algorithms.TS; // Keep tabu search policies and trajectory implementations in the same family.

/// <summary>
/// Canonical runtime catalog for executable Tabu Search memory and control components.
/// </summary>
public static class TabuSearchComponentCatalog // Keep the state and operations for TabuSearchComponentCatalog together.
{ // Keep the implementation and owned state for TabuSearchComponentCatalog within this type.
    private static readonly TabuSearchComponentDescriptor[] Entries = // Keep the entries as state owned by this type.
    [ // Provide the following sequence in the order expected by its consumer.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = TabuSearchComponentIds.ShortTermExpirationMemory, // Set the id for later work on this path.
            Name = "Expiration-based short-term tabu memory", // Set the constructed object's name before using it.
            Category = "memory", // Set the constructed object's category before using it.
            ImplementationType = "ExpirationTabuMemory<TAttribute>", // Set the constructed object's implementation type before using it.
            Reference = "Glover (1989, 1990)", // Set the constructed object's reference before using it.
            ScientificScope = // Set the constructed object's scientific scope before using it.
                "Expected O(1) tabu lookup plus ordered expiration for variable tenure." // Use this value for the scientific scope update.
        }, // Finish this initialized value before supplying the next item or argument.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = TabuSearchComponentIds.AttributeFrequencyMemory, // Set the id for later work on this path.
            Name = "Attribute frequency memory", // Set the constructed object's name before using it.
            Category = "memory", // Set the constructed object's category before using it.
            ImplementationType = "AttributeFrequencyMemory<TAttribute>", // Set the constructed object's implementation type before using it.
            Reference = "Glover (1989); Glover & Laguna (1997)", // Set the constructed object's reference before using it.
            ScientificScope = // Set the constructed object's scientific scope before using it.
                "Long-term visit counts used by frequency-guided diversification." // Use this value for the scientific scope update.
        }, // Finish this initialized value before supplying the next item or argument.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = TabuSearchComponentIds.ConfigurationRepetitionHashMemory, // Set the id for later work on this path.
            Name = "Configuration repetition hash memory", // Set the constructed object's name before using it.
            Category = "memory", // Set the constructed object's category before using it.
            ImplementationType = "ConfigurationRepetitionMemory", // Set the constructed object's implementation type before using it.
            Reference = "Battiti & Tecchiolli (1994)", // Set the constructed object's reference before using it.
            ScientificScope = // Set the constructed object's scientific scope before using it.
                "Expected O(1) detection of repeated configuration signatures and cycle lengths." // Use this value for the scientific scope update.
        }, // Finish this initialized value before supplying the next item or argument.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = TabuSearchComponentIds.FixedTenure, // Set the id for later work on this path.
            Name = "Fixed tabu tenure", // Set the constructed object's name before using it.
            Category = "tenure", // Set the constructed object's category before using it.
            ImplementationType = "FixedTabuTenurePolicy", // Set the constructed object's implementation type before using it.
            Reference = "Glover (1989)", // Set the constructed object's reference before using it.
            ScientificScope = // Set the constructed object's scientific scope before using it.
                "Classical fixed short-term prohibition period." // Use this value for the scientific scope update.
        }, // Finish this initialized value before supplying the next item or argument.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = TabuSearchComponentIds.UniformRandomTenure, // Set the id for later work on this path.
            Name = "Uniformly varying tabu tenure", // Set the constructed object's name before using it.
            Category = "tenure", // Set the constructed object's category before using it.
            ImplementationType = "UniformRandomTabuTenurePolicy", // Set the constructed object's implementation type before using it.
            Reference = "Glover (1990)", // Set the constructed object's reference before using it.
            ScientificScope = // Set the constructed object's scientific scope before using it.
                "Randomly varying tenure supported by the short-term TS foundation." // Use this value for the scientific scope update.
        }, // Finish this initialized value before supplying the next item or argument.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = TabuSearchComponentIds.ReactiveTenure, // Set the id for later work on this path.
            Name = "Reactive tabu tenure", // Set the constructed object's name before using it.
            Category = "tenure", // Set the constructed object's category before using it.
            ImplementationType = "ReactiveTabuTenurePolicy", // Set the constructed object's implementation type before using it.
            Reference = "Battiti & Tecchiolli (1994)", // Set the constructed object's reference before using it.
            ScientificScope = // Set the constructed object's scientific scope before using it.
                "Feedback increases tenure on repetitions and decreases it when repetition evidence disappears." // Use this value for the scientific scope update.
        }, // Finish this initialized value before supplying the next item or argument.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = TabuSearchComponentIds.BestSoFarAspiration, // Set the id for later work on this path.
            Name = "Best-so-far aspiration", // Set the constructed object's name before using it.
            Category = "aspiration", // Set the constructed object's category before using it.
            ImplementationType = "BestSoFarAspirationCriterion", // Set the constructed object's implementation type before using it.
            Reference = "Glover (1989)", // Set the constructed object's reference before using it.
            ScientificScope = // Set the constructed object's scientific scope before using it.
                "Releases a tabu move when its candidate objective strictly improves the global best." // Use this value for the scientific scope update.
        }, // Finish this initialized value before supplying the next item or argument.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = TabuSearchComponentIds.EliteRestartIntensification, // Set the id for later work on this path.
            Name = "Elite restart intensification", // Set the constructed object's name before using it.
            Category = "intensification", // Set the constructed object's category before using it.
            ImplementationType = "ReactiveTabuSearchOptimizer (elite restart path)", // Set the constructed object's implementation type before using it.
            Reference = "Glover (1989); Glover & Laguna (1997)", // Set the constructed object's reference before using it.
            ScientificScope = // Set the constructed object's scientific scope before using it.
                "Optional restart from the best-owned solution after configured stagnation." // Use this value for the scientific scope update.
        }, // Finish this initialized value before supplying the next item or argument.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = TabuSearchComponentIds.FrequencyPenaltyDiversification, // Set the id for later work on this path.
            Name = "Frequency-penalty diversification", // Set the constructed object's name before using it.
            Category = "diversification", // Set the constructed object's category before using it.
            ImplementationType = "ReactiveTabuSearchOptimizer (frequency-guided ranking)", // Set the constructed object's implementation type before using it.
            Reference = "Glover (1989); Glover & Laguna (1997)", // Set the constructed object's reference before using it.
            ScientificScope = // Set the constructed object's scientific scope before using it.
                "Optional linear selection penalty based on long-term candidate-attribute frequency." // Use this value for the scientific scope update.
        }, // Finish this initialized value before supplying the next item or argument.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = TabuSearchComponentIds.ReactiveRandomWalkDiversification, // Set the id for later work on this path.
            Name = "Reactive random-walk escape", // Set the constructed object's name before using it.
            Category = "diversification", // Set the constructed object's category before using it.
            ImplementationType = "ReactiveTabuSearchOptimizer (escape path)", // Set the constructed object's implementation type before using it.
            Reference = "Battiti & Tecchiolli (1994)", // Set the constructed object's reference before using it.
            ScientificScope = // Set the constructed object's scientific scope before using it.
                "Uniformly sampled applicable moves; escape length follows moving-average cycle length." // Use this value for the scientific scope update.
        } // Finish setting the selected fields before passing the constructed object onward.
    ]; // Complete the sequence of values supplied as this input.

    private static readonly IReadOnlyDictionary<string, TabuSearchComponentDescriptor> // Keep the by id as state owned by this type.
        ById = // Supply the initializer used before this value is subsequently accessed.
        Entries.ToDictionary( // Compute by id from the inputs supplied in the following call.
            static entry => entry.Id, // Provide the callback that supplies this argument's behavior when invoked.
            StringComparer.Ordinal); // Use StringComparer's ordinal as an input to ToDictionary.

    /// <summary>The registered component descriptors for tabu search.</summary>
    public static IReadOnlyList<TabuSearchComponentDescriptor> All => // Expose the all through this member.
        Entries; // Resolve the value returned as the all.

    /// <summary>Attempts to retrieve a descriptor by its registered identifier.</summary>
    /// <param name="id">Stable identifier to look up.</param>
    /// <param name="descriptor">Descriptor returned on a successful lookup.</param>
    /// <returns>True when the identifier is present.</returns>
    public static bool TryGet( // Attempts to retrieve a descriptor by its registered identifier.
        string id, // Stable identifier to look up.
        out TabuSearchComponentDescriptor? descriptor) // Descriptor returned on a successful lookup.
    { // Attempt the operation while keeping an explicit outcome for the caller.
        ArgumentException.ThrowIfNullOrWhiteSpace(id); // Apply the ThrowIfNullOrWhiteSpace guard before using the current inputs.

        return ById.TryGetValue( // Return the result of the operation configured by the following arguments.
            id, // Supply id as input 1 to TryGetValue.
            out descriptor); // Pass the implementation descriptor to TryGetValue.
    } // Return the outcome after resolving the method's success and failure paths.

    /// <summary>Looks up a required registration by its identifier.</summary>
    /// <param name="id">Stable identifier to look up.</param>
    /// <returns>The entry registered under the supplied identifier.</returns>
    public static TabuSearchComponentDescriptor GetRequired( // Looks up a required registration by its identifier.
        string id) // Stable identifier to look up.
    { // Resolve the requested value from the available inputs and state.
        if (!TryGet( // Reject the invalid input or state before the remaining operation can use it.
                id, // Supply id as input 1 to TryGet.
                out TabuSearchComponentDescriptor? descriptor)) // Receive the descriptor produced by TryGet in this scope.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new KeyNotFoundException( // Stop this path and report the exception instead of returning a partial result.
                $"Unknown Tabu Search component id '{id}'."); // Report the diagnostic that identifies why this path cannot proceed.
        } // Continue into the operation only when the guard permits it.

        return descriptor!; // Return the result of this expression to the caller.
    } // End the lookup after resolving the requested value or its failure path.
} // End the scope of the members that make up TabuSearchComponentCatalog.
