namespace MetaheuristicsPlatform.ReferenceGrade; // Keep the following types in the MetaheuristicsPlatform.ReferenceGrade namespace.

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
public sealed record ReferenceCompositionNode( // Keep the supplied values together in the ReferenceCompositionNode record.
    string NodeId, // Identifier of the node within the composition graph.
    string StableAlgorithmId, // Catalog identifier of the algorithm associated with the node.
    ReferenceCompositionRole Role); // Role assigned to the node in the composition.

/// <summary>Represents a directed connection between composition nodes.</summary>
/// <param name="FromNodeId">Identifier of the edge&apos;s source node.</param>
/// <param name="ToNodeId">Identifier of the edge&apos;s destination node.</param>
public sealed record ReferenceCompositionEdge( // Keep the supplied values together in the ReferenceCompositionEdge record.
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
        ArgumentNullException.ThrowIfNull(nodes); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(edges); // Apply the ThrowIfNull guard before using the current inputs.

        Nodes = nodes.ToArray(); // Replace the nodes with the value returned by ToArray.
        Edges = edges.ToArray(); // Replace the edges with the value returned by ToArray.
        ValidateAcyclic(); // Check the preconditions enforced by ValidateAcyclic before continuing.
    } // Complete CrossFamilyCompositionContract construction after its initialization steps.

    /// <summary>Nodes recorded in the composition.</summary>
    public IReadOnlyList<ReferenceCompositionNode> Nodes { get; } // Nodes recorded in the composition.
    /// <summary>The declared dependencies among algorithm families.</summary>
    public IReadOnlyList<ReferenceCompositionEdge> Edges { get; } // The declared dependencies among algorithm families.

    /// <summary>Checks composition dependencies for cycles.</summary>
    public void ValidateAcyclic() // Checks composition dependencies for cycles.
    { // Check the preconditions handled by ValidateAcyclic.
        if (Nodes.Count == 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "A reference composition requires at least one node."); // Supply this fixed value at argument 1 of ArgumentException.

        if (Nodes.Any(x => // Reject the invalid input or state before the remaining operation can use it.
                string.IsNullOrWhiteSpace(x.NodeId) || // Allow this condition as an alternative to the preceding predicate.
                string.IsNullOrWhiteSpace(x.StableAlgorithmId))) // Allow this alternative condition to satisfy the check.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Composition node identities must not be empty."); // Supply this fixed value at argument 1 of ArgumentException.

        if (Nodes.Select(x => x.NodeId).Distinct(StringComparer.Ordinal).Count() != Nodes.Count) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Composition node IDs must be unique."); // Supply this fixed value at argument 1 of ArgumentException.

        HashSet<string> ids = Nodes.Select(x => x.NodeId).ToHashSet(StringComparer.Ordinal); // Keep the ids local to the operation that uses it below.
        if (Edges.Any(x => !ids.Contains(x.FromNodeId) || !ids.Contains(x.ToNodeId))) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Composition edges must reference declared nodes."); // Supply this fixed value at argument 1 of ArgumentException.

        Dictionary<string, List<string>> graph = // Keep the graph local to the operation that uses it below.
            ids.ToDictionary(x => x, _ => new List<string>(), StringComparer.Ordinal); // Use the result of ToDictionary as the graph for subsequent work.
        foreach (ReferenceCompositionEdge edge in Edges) // Process each edge from the supplied sequence.
            graph[edge.FromNodeId].Add(edge.ToNodeId); // Retain the supplied entry in the destination collection.

        HashSet<string> visiting = new(StringComparer.Ordinal); // Keep the visiting local to the operation that uses it below.
        HashSet<string> visited = new(StringComparer.Ordinal); // Keep the visited local to the operation that uses it below.

        foreach (string id in ids) // Process each id from the supplied sequence.
            Visit(id, graph, visiting, visited); // Perform the visit operation before continuing with this path.
    } // Return normally once the applicable validation checks have passed.

    private static void Visit( // Perform visit using the supplied inputs.
        string id, // Perform visit using the supplied inputs.
        IReadOnlyDictionary<string, List<string>> graph, // Receive the graph through the IReadOnlyDictionary<string, List<string>> contract.
        HashSet<string> visiting, // Receive the visiting through the HashSet<string> contract.
        HashSet<string> visited) // Receive the visited through the HashSet<string> contract.
    { // Limit intermediate state for Visit to the current operation.
        if (visited.Contains(id)) // Use the predicate's outcome to decide whether to enter the guarded work.
            return; // Leave the operation without executing the remaining statements.
        if (!visiting.Add(id)) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Cross-family composition must be acyclic."); // Supply this fixed value at argument 1 of ArgumentException.

        foreach (string next in graph[id]) // Process each next from the supplied sequence.
            Visit(next, graph, visiting, visited); // Perform the visit operation before continuing with this path.

        visiting.Remove(id); // Exclude the selected entry from the collection before later consumers inspect it.
        visited.Add(id); // Retain the supplied entry in the destination collection.
    } // Return control to the caller after Visit completes.
} // End the scope of the members that make up CrossFamilyCompositionContract.
