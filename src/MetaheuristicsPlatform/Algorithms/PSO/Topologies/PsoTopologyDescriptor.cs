using MetaheuristicsPlatform.Classification;

namespace MetaheuristicsPlatform.Algorithms.PSO.Topologies;

/// <summary>
/// Scientific and structural metadata for a PSO communication topology.
/// </summary>
public sealed record PsoTopologyDescriptor
{
    /// <summary>Identifier exposed by the component for lookup and reporting.</summary>
    public required string Id { get; init; }
    /// <summary>Display name exposed by the component.</summary>
    public required string Name { get; init; }
    public IReadOnlyList<string> Aliases { get; init; } = Array.Empty<string>();
    public required PsoTopologyDynamics Dynamics { get; init; }
    /// <summary>Data needed to compute the component&apos;s update.</summary>
    public PsoTopologyRequiredData RequiredData { get; init; }
    public bool IsPublishedExactVariant { get; init; }
    public string? Notes { get; init; }
    /// <summary>Scientific references associated with the component.</summary>
    public IReadOnlyList<ScientificReference> References { get; init; } =
        Array.Empty<ScientificReference>();
}