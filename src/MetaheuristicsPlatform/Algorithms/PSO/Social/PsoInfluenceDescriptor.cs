using MetaheuristicsPlatform.Classification;

namespace MetaheuristicsPlatform.Algorithms.PSO.Social;

/// <summary>Scientific metadata for a PSO attraction/influence policy.</summary>
public sealed record PsoInfluenceDescriptor
{
    /// <summary>Identifier exposed by the component for lookup and reporting.</summary>
    public required string Id { get; init; }
    /// <summary>Display name exposed by the component.</summary>
    public required string Name { get; init; }
    /// <summary>Whether the influence policy uses the particle&apos;s personal best.</summary>
    public bool UsesOwnPersonalBest { get; init; }
    /// <summary>Whether the influence policy uses a single neighborhood guide.</summary>
    public bool UsesSingleNeighborhoodGuide { get; init; }
    /// <summary>Whether the influence policy uses all applicable informers.</summary>
    public bool UsesAllInformers { get; init; }
    public bool IsPublishedExactStructure { get; init; }
    public string? Notes { get; init; }
    /// <summary>Scientific references associated with the component.</summary>
    public IReadOnlyList<ScientificReference> References { get; init; } =
        Array.Empty<ScientificReference>();
}