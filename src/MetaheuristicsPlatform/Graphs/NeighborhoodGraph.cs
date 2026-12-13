namespace MetaheuristicsPlatform.Graphs;

/// <summary>
/// Immutable compact sparse row (CSR) neighborhood graph.
/// Neighbor lists are sorted and contain no duplicate indices.
/// </summary>
public sealed class NeighborhoodGraph
{ // Keep the implementation and owned state for NeighborhoodGraph within this type.
    private readonly int[] _offsets;
    private readonly int[] _neighbors;

    internal NeighborhoodGraph(
        int nodeCount, // Use the caller's node count to scope this operation.
        int[] offsets, // Receive the offsets through the int[] contract.
        int[] neighbors, // Receive the neighbors through the int[] contract.
        int edgeCount, // Use the caller's edge count to scope this operation.
        int selfLoopCount) // Use the caller's self loop count to scope this operation.
    { // Establish the initial state of NeighborhoodGraph.
        NodeCount = nodeCount;
        _offsets = offsets;
        _neighbors = neighbors;
        EdgeCount = edgeCount;
        SelfLoopCount = selfLoopCount;
    } // Complete NeighborhoodGraph construction after its initialization steps.

    /// <summary>Gets the number of vertices.</summary>
    public int NodeCount { get; } // Gets the number of vertices.

    /// <summary>
    /// Gets the number of undirected edges, including self-loops as one edge each.
    /// </summary>
    public int EdgeCount { get; }

    /// <summary>Gets the number of self-loop edges.</summary>
    public int SelfLoopCount { get; } // Gets the number of self-loop edges.

    /// <summary>Gets the number of stored adjacency entries.</summary>
    public int ArcCount => _neighbors.Length; // Gets the number of stored adjacency entries.

    /// <summary>Gets the sorted neighborhood of one vertex.</summary>
    public ReadOnlySpan<int> GetNeighbors(int node) // Gets the sorted neighborhood of one vertex.
    { // Resolve the requested value from the available inputs and state.
        ValidateNode(node);
        int start = _offsets[node];
        int length = _offsets[node + 1] - start;
        return _neighbors.AsSpan(start, length);
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>Gets the stored neighbor count, including self when present.</summary>
    public int GetNeighborCount(int node) // Gets the stored neighbor count, including self when present.
    { // Resolve the requested value from the available inputs and state.
        ValidateNode(node);
        return _offsets[node + 1] - _offsets[node];
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>Returns whether an undirected edge exists.</summary>
    public bool ContainsEdge(int from, int to) // Returns whether an undirected edge exists.
    { // Prepare the local state needed to produce the result of ContainsEdge.
        ValidateNode(from);
        ValidateNode(to);

        ReadOnlySpan<int> neighbors = GetNeighbors(from);
        int low = 0;
        int high = neighbors.Length - 1;

        while (low <= high) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            int mid = low + ((high - low) >> 1);
            int value = neighbors[mid];

            if (value == to) // Apply the case that requires these values to match.
            { // Resolve this case immediately instead of running the rest of the operation.
                return true;
            } // Continue into the remaining work only when this early-return condition does not hold.

            if (value < to) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Keep the work that requires this condition separate from its alternative.
                low = mid + 1;
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                high = mid - 1;
            } // Finish the alternative path before continuing.
        } // Return to the condition before attempting another pass.

        return false;
    } // End ContainsEdge after resolving its result or failure path.

    private void ValidateNode(int node)
    { // Check the preconditions handled by ValidateNode.
        if ((uint)node >= (uint)NodeCount) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(node)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up NeighborhoodGraph.