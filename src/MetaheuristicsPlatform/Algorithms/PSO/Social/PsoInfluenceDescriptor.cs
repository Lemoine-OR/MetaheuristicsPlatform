using MetaheuristicsPlatform.Classification; // Imports the shared scientific citation model.

namespace MetaheuristicsPlatform.Algorithms.PSO.Social; // Groups descriptors with the influence rules they describe.

/// <summary>Scientific metadata for a PSO attraction/influence policy.</summary>
public sealed record PsoInfluenceDescriptor // Represents descriptive metadata for one influence rule.
{ // Collects the guide selection flags and provenance.
    /// <summary>Identifier exposed by the component for lookup and reporting.</summary>
    public required string Id { get; init; } // Supplies the stable key used for lookups.
    /// <summary>Display name exposed by the component.</summary>
    public required string Name { get; init; } // Gives readers the display label.
    /// <summary>Whether the influence policy uses the particle&apos;s personal best.</summary>
    public bool UsesOwnPersonalBest { get; init; } // Indicates whether the particle contributes its own historical best.
    /// <summary>Whether the influence policy uses a single neighborhood guide.</summary>
    public bool UsesSingleNeighborhoodGuide { get; init; } // Indicates whether the rule chooses one neighborhood guide.
    /// <summary>Whether the influence policy uses all applicable informers.</summary>
    public bool UsesAllInformers { get; init; } // Indicates whether the rule combines all eligible informers.
    /// <summary>The catalog flag recording whether the influence structure matches the published structure.</summary>
    public bool IsPublishedExactStructure { get; init; } // Records the catalog's assessment of correspondence to the published structure.
    /// <summary>Optional notes on the implementation and its relationship to the published method.</summary>
    public string? Notes { get; init; } // Allows the catalog to explain implementation choices or deviations.
    /// <summary>Scientific references associated with the component.</summary>
    public IReadOnlyList<ScientificReference> References { get; init; } = // Keeps the supporting citations together with this entry.
        Array.Empty<ScientificReference>(); // Uses the shared empty array when no references are supplied.
} // Ends the descriptor without constructing optimizer state.
