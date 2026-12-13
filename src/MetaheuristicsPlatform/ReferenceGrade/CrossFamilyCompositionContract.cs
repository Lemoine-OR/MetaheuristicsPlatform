namespace MetaheuristicsPlatform.ReferenceGrade;

/// <summary>Identifies the responsibility of an algorithm component in a composition.</summary>
public enum ReferenceCompositionRole
{
    /// <summary>Assigns the main search role to a composition node.</summary>
    PrimarySearch = 0,
    /// <summary>Assigns the construction role to a composition node.</summary>
    Construction = 1,
    /// <summary>Assigns the improvement role to a composition node.</summary>
    Improvement = 2,
    /// <summary>Assigns the acceptance role to a composition node.</summary>
    Acceptance = 3,
    /// <summary>Assigns the selection role to a composition node.</summary>
    Selection = 4,
    /// <summary>Assigns the repair role to a composition node.</summary>
    Repair = 5,
    /// <summary>Assigns the exact repair role to a composition node.</summary>
    ExactRepair = 6
}

/// <summary>Represents one algorithm role in a composition graph.</summary>
/// <param name="NodeId">Identifier of the node within the composition graph.</param>
/// <param name="StableAlgorithmId">Catalog identifier of the algorithm associated with the node.</param>
/// <param name="Role">Role assigned to the node in the composition.</param>
public sealed record ReferenceCompositionNode(
    string NodeId,
    string StableAlgorithmId,
    ReferenceCompositionRole Role);

/// <summary>Represents a directed connection between composition nodes.</summary>
/// <param name="FromNodeId">Identifier of the edge&apos;s source node.</param>
/// <param name="ToNodeId">Identifier of the edge&apos;s destination node.</param>
public sealed record ReferenceCompositionEdge(
    string FromNodeId,
    string ToNodeId);

/// <summary>Describes a directed composition of registered algorithms and component roles.</summary>
public sealed class CrossFamilyCompositionContract
{
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="nodes">Nodes of the composition graph.</param>
    /// <param name="edges">Directed connections between the composition nodes.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public CrossFamilyCompositionContract(
        IEnumerable<ReferenceCompositionNode> nodes,
        IEnumerable<ReferenceCompositionEdge> edges)
    { // Establish the initial state of CrossFamilyCompositionContract.
        ArgumentNullException.ThrowIfNull(nodes);
        ArgumentNullException.ThrowIfNull(edges);

        Nodes = nodes.ToArray();
        Edges = edges.ToArray();
        ValidateAcyclic();
    } // Complete CrossFamilyCompositionContract construction after its initialization steps.

    /// <summary>Nodes recorded in the composition.</summary>
    public IReadOnlyList<ReferenceCompositionNode> Nodes { get; }
    /// <summary>The declared dependencies among algorithm families.</summary>
    public IReadOnlyList<ReferenceCompositionEdge> Edges { get; }

    /// <summary>Checks composition dependencies for cycles.</summary>
    public void ValidateAcyclic()
    { // Check the preconditions handled by ValidateAcyclic.
        if (Nodes.Count == 0)
            throw new ArgumentException(
                "A reference composition requires at least one node.");

        if (Nodes.Any(x =>
                string.IsNullOrWhiteSpace(x.NodeId) ||
                string.IsNullOrWhiteSpace(x.StableAlgorithmId)))
            throw new ArgumentException(
                "Composition node identities must not be empty.");

        if (Nodes.Select(x => x.NodeId).Distinct(StringComparer.Ordinal).Count() != Nodes.Count)
            throw new ArgumentException(
                "Composition node IDs must be unique.");

        HashSet<string> ids = Nodes.Select(x => x.NodeId).ToHashSet(StringComparer.Ordinal);
        if (Edges.Any(x => !ids.Contains(x.FromNodeId) || !ids.Contains(x.ToNodeId)))
            throw new ArgumentException(
                "Composition edges must reference declared nodes.");

        Dictionary<string, List<string>> graph =
            ids.ToDictionary(x => x, _ => new List<string>(), StringComparer.Ordinal);
        foreach (ReferenceCompositionEdge edge in Edges)
            graph[edge.FromNodeId].Add(edge.ToNodeId);

        HashSet<string> visiting = new(StringComparer.Ordinal);
        HashSet<string> visited = new(StringComparer.Ordinal);

        foreach (string id in ids)
            Visit(id, graph, visiting, visited);
    } // Return normally once the applicable validation checks have passed.

    private static void Visit(
        string id,
        IReadOnlyDictionary<string, List<string>> graph,
        HashSet<string> visiting,
        HashSet<string> visited)
    {
        if (visited.Contains(id))
            return;
        if (!visiting.Add(id))
            throw new ArgumentException(
                "Cross-family composition must be acyclic.");

        foreach (string next in graph[id])
            Visit(next, graph, visiting, visited);

        visiting.Remove(id);
        visited.Add(id);
    }
}
