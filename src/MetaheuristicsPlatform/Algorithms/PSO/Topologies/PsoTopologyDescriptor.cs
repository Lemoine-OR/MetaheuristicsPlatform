using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.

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
    /// <summary>Alternative identifiers used to look up this topology.</summary>
    public IReadOnlyList<string> Aliases { get; init; } = Array.Empty<string>();
    /// <summary>The topology&apos;s classification according to when its connectivity can change.</summary>
    public required PsoTopologyDynamics Dynamics { get; init; }
    /// <summary>Data needed to compute the component&apos;s update.</summary>
    public PsoTopologyRequiredData RequiredData { get; init; }
    /// <summary>The catalog flag recording whether the implementation matches the named published variant.</summary>
    public bool IsPublishedExactVariant { get; init; }
    /// <summary>Optional notes on the implementation and its relationship to the published method.</summary>
    public string? Notes { get; init; }
    /// <summary>Scientific references associated with the component.</summary>
    public IReadOnlyList<ScientificReference> References { get; init; } =
        Array.Empty<ScientificReference>();
}