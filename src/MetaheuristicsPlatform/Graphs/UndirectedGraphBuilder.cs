namespace MetaheuristicsPlatform.Graphs; // Keep the following types in the MetaheuristicsPlatform.Graphs namespace.

/// <summary>
/// Mutable builder for an immutable undirected neighborhood graph.
/// Intended for topology construction, not hot per-dimension PSO updates.
/// </summary>
public sealed class UndirectedGraphBuilder // Keep the state and operations for UndirectedGraphBuilder together.
{ // Keep the implementation and owned state for UndirectedGraphBuilder within this type.
    private readonly HashSet<ulong> _edges = []; // Keep the edges as state owned by this type.

    /// <summary>Initializes a graph builder.</summary>
    public UndirectedGraphBuilder(int nodeCount) // Initializes a graph builder.
    { // Establish the initial state of UndirectedGraphBuilder.
        if (nodeCount <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(nodeCount)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        NodeCount = nodeCount; // Set the node count for later work on this path.
    } // Complete UndirectedGraphBuilder construction after its initialization steps.

    /// <summary>Gets the number of vertices.</summary>
    public int NodeCount { get; } // Gets the number of vertices.

    /// <summary>Adds an undirected edge. Duplicate edges are ignored.</summary>
    public void AddEdge(int first, int second) // Adds an undirected edge. Duplicate edges are ignored.
    { // Limit intermediate state for AddEdge to the current operation.
        ValidateNode(first); // Check the preconditions enforced by ValidateNode before continuing.
        ValidateNode(second); // Check the preconditions enforced by ValidateNode before continuing.
        _edges.Add(Encode(first, second)); // Retain the supplied entry in the destination collection.
    } // Return control to the caller after AddEdge completes.

    /// <summary>Adds a self-loop to each node.</summary>
    public void AddSelfLoops() // Adds a self-loop to each node.
    { // Limit intermediate state for AddSelfLoops to the current operation.
        for (int i = 0; i < NodeCount; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            AddEdge(i, i); // Perform the add edge operation before continuing with this path.
        } // Finish the current indexed update before advancing i.
    } // Return control to the caller after AddSelfLoops completes.

    /// <summary>Adds all pairwise edges in a clique.</summary>
    public void AddClique(ReadOnlySpan<int> nodes, bool includeSelf = false) // Adds all pairwise edges in a clique.
    { // Limit intermediate state for AddClique to the current operation.
        for (int i = 0; i < nodes.Length; i++) // Visit each element of nodes in index order.
        { // Process the current item selected by the i index.
            ValidateNode(nodes[i]); // Check the preconditions enforced by ValidateNode before continuing.

            if (includeSelf) // Use the include self flag to select this path.
            { // Keep the work that depends on this condition within the guarded path.
                AddEdge(nodes[i], nodes[i]); // Perform the add edge operation before continuing with this path.
            } // Rejoin the enclosing operation after handling this condition.

            for (int j = i + 1; j < nodes.Length; j++) // Process the indexed range using j to select the current entry.
            { // Process the current item selected by the j index.
                AddEdge(nodes[i], nodes[j]); // Perform the add edge operation before continuing with this path.
            } // Finish the current indexed update before advancing j.
        } // Finish the current indexed update before advancing i.
    } // Return control to the caller after AddClique completes.

    /// <summary>Builds the immutable CSR graph.</summary>
    public NeighborhoodGraph Build() // Builds the immutable CSR graph.
    { // Prepare the local state needed to produce the result of Build.
        List<int>[] adjacency = new List<int>[NodeCount]; // Keep the adjacency local to the operation that uses it below.
        for (int i = 0; i < adjacency.Length; i++) // Visit each element of adjacency in index order.
        { // Process the current item selected by the i index.
            adjacency[i] = []; // Store this step's value in the selected entry of adjacency.
        } // Finish the current indexed update before advancing i.

        int selfLoopCount = 0; // Track the self loop count separately from the candidate data.

        foreach (ulong encoded in _edges) // Process each encoded from the supplied sequence.
        { // Handle the current encoded from the input sequence.
            Decode(encoded, out int first, out int second); // Perform the decode operation before continuing with this path.

            adjacency[first].Add(second); // Retain the supplied entry in the destination collection.

            if (first == second) // Apply the case that requires these values to match.
            { // Keep the work that requires this condition separate from its alternative.
                selfLoopCount++; // Advance the self loop count before processing the next candidate.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                adjacency[second].Add(first); // Retain the supplied entry in the destination collection.
            } // Finish the alternative path before continuing.
        } // Finish the current encoded before advancing the sequence.

        int[] offsets = new int[NodeCount + 1]; // Keep the offsets local to the operation that uses it below.
        int totalArcs = 0; // Keep the total arcs local to the operation that uses it below.

        for (int i = 0; i < NodeCount; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            adjacency[i].Sort(); // Order the supplied entries before the next selection or lookup.
            offsets[i] = totalArcs; // Store this step's value in the selected entry of offsets.
            totalArcs += adjacency[i].Count; // Accumulate this contribution in the total arcs.
        } // Finish the current indexed update before advancing i.

        offsets[NodeCount] = totalArcs; // Store this step's value in the selected entry of offsets.

        int[] neighbors = new int[totalArcs]; // Keep the neighbors local to the operation that uses it below.
        int write = 0; // Keep the write local to the operation that uses it below.

        for (int i = 0; i < NodeCount; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            adjacency[i].CopyTo(neighbors, write); // Transfer the values in source order into the selected destination.
            write += adjacency[i].Count; // Accumulate this contribution in the write.
        } // Finish the current indexed update before advancing i.

        return new NeighborhoodGraph( // Package this path's result using NeighborhoodGraph.
            NodeCount, // Use the current node count for NeighborhoodGraph.
            offsets, // Supply offsets as input 2 to NeighborhoodGraph.
            neighbors, // Supply neighbors as input 3 to NeighborhoodGraph.
            _edges.Count, // Read the count value for NeighborhoodGraph.
            selfLoopCount); // Use the current self loop count for NeighborhoodGraph.
    } // End Build after resolving its result or failure path.

    internal static ulong Encode(int first, int second) // Expose the result of encode through the ulong contract.
    { // Prepare the local state needed to produce the result of Encode.
        uint a = (uint)Math.Min(first, second); // Keep the a local to the operation that uses it below.
        uint b = (uint)Math.Max(first, second); // Keep the b local to the operation that uses it below.
        return ((ulong)a << 32) | b; // Return the result of this expression to the caller.
    } // End Encode after resolving its result or failure path.

    internal static void Decode(ulong encoded, out int first, out int second) // Perform decode using the supplied inputs.
    { // Limit intermediate state for Decode to the current operation.
        first = (int)(encoded >> 32); // Set the first for later work on this path.
        second = (int)(encoded & uint.MaxValue); // Set the second for later work on this path.
    } // Return control to the caller after Decode completes.

    private void ValidateNode(int node) // Check the supplied state or options before letting downstream operations use them.
    { // Check the preconditions handled by ValidateNode.
        if ((uint)node >= (uint)NodeCount) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(node)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up UndirectedGraphBuilder.