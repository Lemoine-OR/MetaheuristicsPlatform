namespace MetaheuristicsPlatform.ReferenceGrade;

/// <summary>Identifies the responsibility of an algorithm component in a composition.</summary>
public enum ReferenceCompositionRole // Identifies the responsibility of an algorithm component in a composition.
{ // Group the supported values of ReferenceCompositionRole.
    /// <summary>Assigns the main search role to a composition node.</summary>
    PrimarySearch = 0, // Assigns the main search role to a composition node.
    /// <summary>Assigns the construction role to a composition node.</summary>
    Construction = 1, // Assigns the construction role to a composition node.
    /// <summary>Assigns the improvement role to a composition node.</summary>
    Improvement = 2, // Assigns the improvement role to a composition node.
    /// <summary>Assigns the acceptance role to a composition node.</summary>
    Acceptance = 3, // Assigns the acceptance role to a composition node.
    /// <summary>Assigns the selection role to a composition node.</summary>
    Selection = 4, // Assigns the selection role to a composition node.
    /// <summary>Assigns the repair role to a composition node.</summary>
    Repair = 5, // Assigns the repair role to a composition node.
    /// <summary>Assigns the exact repair role to a composition node.</summary>
    ExactRepair = 6 // Assigns the exact repair role to a composition node.
} // Close the set of named values used by this enumeration.

/// <summary>Represents one algorithm role in a composition graph.</summary>
/// <param name="NodeId">Identifier of the node within the composition graph.</param>
/// <param name="StableAlgorithmId">Catalog identifier of the algorithm associated with the node.</param>
/// <param name="Role">Role assigned to the node in the composition.</param>
public sealed record ReferenceCompositionNode(
    string NodeId, // Identifier of the node within the composition graph.
    string StableAlgorithmId, // Catalog identifier of the algorithm associated with the node.
    ReferenceCompositionRole Role); // Role assigned to the node in the composition.

/// <summary>Represents a directed connection between composition nodes.</summary>
/// <param name="FromNodeId">Identifier of the edge&apos;s source node.</param>
/// <param name="ToNodeId">Identifier of the edge&apos;s destination node.</param>
public sealed record ReferenceCompositionEdge(
    string FromNodeId, // Identifier of the edge's source node.
    string ToNodeId); // Identifier of the edge's destination node.

/// <summary>Describes a directed composition of registered algorithms and component roles.</summary>
public sealed class CrossFamilyCompositionContract // Describes a directed composition of registered algorithms and component roles.
{ // Keep the implementation and owned state for CrossFamilyCompositionContract within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="nodes">Nodes of the composition graph.</param>
    /// <param name="edges">Directed connections between the composition nodes.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public CrossFamilyCompositionContract( // Initializes the component with the supplied settings.
        IEnumerable<ReferenceCompositionNode> nodes, // Nodes of the composition graph.
        IEnumerable<ReferenceCompositionEdge> edges) // Directed connections between the composition nodes.
    { // Establish the initial state of CrossFamilyCompositionContract.
        ArgumentNullException.ThrowIfNull(nodes);
        ArgumentNullException.ThrowIfNull(edges);

        Nodes = nodes.ToArray();
        Edges = edges.ToArray();
        ValidateAcyclic();
    } // Complete CrossFamilyCompositionContract construction after its initialization steps.

    /// <summary>Nodes recorded in the composition.</summary>
    public IReadOnlyList<ReferenceCompositionNode> Nodes { get; } // Nodes recorded in the composition.
    /// <summary>The declared dependencies among algorithm families.</summary>
    public IReadOnlyList<ReferenceCompositionEdge> Edges { get; } // The declared dependencies among algorithm families.

    /// <summary>Checks composition dependencies for cycles.</summary>
    public void ValidateAcyclic() // Checks composition dependencies for cycles.
    { // Check the preconditions handled by ValidateAcyclic.
        if (Nodes.Count == 0)
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "A reference composition requires at least one node.");

        if (Nodes.Any(x =>
                string.IsNullOrWhiteSpace(x.NodeId) ||
                string.IsNullOrWhiteSpace(x.StableAlgorithmId)))
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Composition node identities must not be empty.");

        if (Nodes.Select(x => x.NodeId).Distinct(StringComparer.Ordinal).Count() != Nodes.Count)
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Composition node IDs must be unique.");

        HashSet<string> ids = Nodes.Select(x => x.NodeId).ToHashSet(StringComparer.Ordinal);
        if (Edges.Any(x => !ids.Contains(x.FromNodeId) || !ids.Contains(x.ToNodeId)))
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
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
    { // Limit intermediate state for Visit to the current operation.
        if (visited.Contains(id))
            return;
        if (!visiting.Add(id))
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Cross-family composition must be acyclic.");

        foreach (string next in graph[id])
            Visit(next, graph, visiting, visited);

        visiting.Remove(id);
        visited.Add(id);
    } // Return control to the caller after Visit completes.
} // End the scope of the members that make up CrossFamilyCompositionContract.
