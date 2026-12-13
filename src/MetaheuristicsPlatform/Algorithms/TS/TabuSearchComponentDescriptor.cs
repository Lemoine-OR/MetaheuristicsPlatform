namespace MetaheuristicsPlatform.Algorithms.TS; // Groups the metadata with its tabu-search components.

/// <summary>
/// Runtime metadata for one executable Tabu Search component.
/// </summary>
public sealed class TabuSearchComponentDescriptor // Represents one catalog entry without creating its runtime component.
{ // Collects identification, implementation and source information.
    /// <summary>Identifier exposed by the component for lookup and reporting.</summary>
    public required string Id { get; init; } // Uses a stable key for component lookup.
    /// <summary>Display name exposed by the component.</summary>
    public required string Name { get; init; } // Gives readers the component's display label.
    /// <summary>The catalog category of the tabu search component.</summary>
    public required string Category { get; init; } // Groups related components by role.
    /// <summary>The name identifying the component implementation type.</summary>
    public required string ImplementationType { get; init; } // Records the implementing type by name.
    /// <summary>The reference recorded in the catalog for this component.</summary>
    public required string Reference { get; init; } // Identifies the source associated with the entry.
    /// <summary>Description of the part of the scientific method represented by the component.</summary>
    public required string ScientificScope { get; init; } // Records which part of the cited method is represented.
} // Ends the catalog-only metadata contract.
