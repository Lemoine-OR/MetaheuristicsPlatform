using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.

namespace MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Topologies namespace.

/// <summary>
/// Scientific and structural metadata for a PSO communication topology.
/// </summary>
public sealed record PsoTopologyDescriptor // Group the inputs or result fields represented by PsoTopologyDescriptor.
{ // Keep the implementation and owned state for PsoTopologyDescriptor within this type.
    /// <summary>Identifier exposed by the component for lookup and reporting.</summary>
    public required string Id { get; init; } // Identifier exposed by the component for lookup and reporting.
    /// <summary>Display name exposed by the component.</summary>
    public required string Name { get; init; } // Display name exposed by the component.
    /// <summary>Alternative identifiers used to look up this topology.</summary>
    public IReadOnlyList<string> Aliases { get; init; } = Array.Empty<string>(); // Alternative identifiers used to look up this topology.
    /// <summary>The topology&apos;s classification according to when its connectivity can change.</summary>
    public required PsoTopologyDynamics Dynamics { get; init; } // The topology's classification according to when its connectivity can change.
    /// <summary>Data needed to compute the component&apos;s update.</summary>
    public PsoTopologyRequiredData RequiredData { get; init; } // Data needed to compute the component's update.
    /// <summary>The catalog flag recording whether the implementation matches the named published variant.</summary>
    public bool IsPublishedExactVariant { get; init; } // The catalog flag recording whether the implementation matches the named published variant.
    /// <summary>Optional notes on the implementation and its relationship to the published method.</summary>
    public string? Notes { get; init; } // Optional notes on the implementation and its relationship to the published method.
    /// <summary>Scientific references associated with the component.</summary>
    public IReadOnlyList<ScientificReference> References { get; init; } = // Expose the references through this member.
        Array.Empty<ScientificReference>(); // Expose the references through the property's declared accessors.
} // End the scope of the members that make up PsoTopologyDescriptor.