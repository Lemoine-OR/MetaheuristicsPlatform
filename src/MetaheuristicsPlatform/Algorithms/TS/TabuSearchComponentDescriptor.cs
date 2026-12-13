namespace MetaheuristicsPlatform.Algorithms.TS;

/// <summary>
/// Runtime metadata for one executable Tabu Search component.
/// </summary>
public sealed class TabuSearchComponentDescriptor
{
    /// <summary>Identifier exposed by the component for lookup and reporting.</summary>
    public required string Id { get; init; }
    /// <summary>Display name exposed by the component.</summary>
    public required string Name { get; init; }
    public required string Category { get; init; }
    public required string ImplementationType { get; init; }
    public required string Reference { get; init; }
    /// <summary>Description of the part of the scientific method represented by the component.</summary>
    public required string ScientificScope { get; init; }
}
