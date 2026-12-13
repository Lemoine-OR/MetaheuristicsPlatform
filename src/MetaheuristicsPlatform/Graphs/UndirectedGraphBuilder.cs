namespace MetaheuristicsPlatform.Graphs;

/// <summary>
/// Mutable builder for an immutable undirected neighborhood graph.
/// Intended for topology construction, not hot per-dimension PSO updates.
/// </summary>
public sealed class UndirectedGraphBuilder
{ // Keep the implementation and owned state for UndirectedGraphBuilder within this type.
    private readonly HashSet<ulong> _edges = [];

    /// <summary>Initializes a graph builder.</summary>
    public UndirectedGraphBuilder(int nodeCount) // Initializes a graph builder.
    { // Establish the initial state of UndirectedGraphBuilder.
        if (nodeCount <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(nodeCount));
        } // Continue into the operation only when the guard permits it.

        NodeCount = nodeCount;
    } // Complete UndirectedGraphBuilder construction after its initialization steps.

    /// <summary>Gets the number of vertices.</summary>
    public int NodeCount { get; } // Gets the number of vertices.

    /// <summary>Adds an undirected edge. Duplicate edges are ignored.</summary>
    public void AddEdge(int first, int second) // Adds an undirected edge. Duplicate edges are ignored.
    {
        ValidateNode(first);
        ValidateNode(second);
        _edges.Add(Encode(first, second));
    }

    /// <summary>Adds a self-loop to each node.</summary>
    public void AddSelfLoops() // Adds a self-loop to each node.
    {
        for (int i = 0; i < NodeCount; i++)
        { // Process the current item selected by the i index.
            AddEdge(i, i);
        } // Finish the current indexed update before advancing i.
    }

    /// <summary>Adds all pairwise edges in a clique.</summary>
    public void AddClique(ReadOnlySpan<int> nodes, bool includeSelf = false) // Adds all pairwise edges in a clique.
    {
        for (int i = 0; i < nodes.Length; i++) // Visit each element of nodes in index order.
        { // Process the current item selected by the i index.
            ValidateNode(nodes[i]);

            if (includeSelf)
            {
                AddEdge(nodes[i], nodes[i]);
            }

            for (int j = i + 1; j < nodes.Length; j++)
            { // Process the current item selected by the j index.
                AddEdge(nodes[i], nodes[j]);
            } // Finish the current indexed update before advancing j.
        } // Finish the current indexed update before advancing i.
    }

    /// <summary>Builds the immutable CSR graph.</summary>
    public NeighborhoodGraph Build() // Builds the immutable CSR graph.
    {
        List<int>[] adjacency = new List<int>[NodeCount];
        for (int i = 0; i < adjacency.Length; i++) // Visit each element of adjacency in index order.
        { // Process the current item selected by the i index.
            adjacency[i] = [];
        } // Finish the current indexed update before advancing i.

        int selfLoopCount = 0;

        foreach (ulong encoded in _edges)
        { // Handle the current encoded from the input sequence.
            Decode(encoded, out int first, out int second);

            adjacency[first].Add(second);

            if (first == second)
            {
                selfLoopCount++;
            }
            else
            { // Handle the complementary case after the preceding condition failed.
                adjacency[second].Add(first);
            }
        } // Finish the current encoded before advancing the sequence.

        int[] offsets = new int[NodeCount + 1];
        int totalArcs = 0;

        for (int i = 0; i < NodeCount; i++)
        { // Process the current item selected by the i index.
            adjacency[i].Sort();
            offsets[i] = totalArcs;
            totalArcs += adjacency[i].Count;
        } // Finish the current indexed update before advancing i.

        offsets[NodeCount] = totalArcs;

        int[] neighbors = new int[totalArcs];
        int write = 0;

        for (int i = 0; i < NodeCount; i++)
        { // Process the current item selected by the i index.
            adjacency[i].CopyTo(neighbors, write);
            write += adjacency[i].Count;
        } // Finish the current indexed update before advancing i.

        return new NeighborhoodGraph(
            NodeCount,
            offsets,
            neighbors,
            _edges.Count,
            selfLoopCount);
    }

    internal static ulong Encode(int first, int second)
    {
        uint a = (uint)Math.Min(first, second);
        uint b = (uint)Math.Max(first, second);
        return ((ulong)a << 32) | b;
    }

    internal static void Decode(ulong encoded, out int first, out int second)
    {
        first = (int)(encoded >> 32);
        second = (int)(encoded & uint.MaxValue);
    }

    private void ValidateNode(int node)
    { // Check the preconditions handled by ValidateNode.
        if ((uint)node >= (uint)NodeCount)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(node));
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up UndirectedGraphBuilder.