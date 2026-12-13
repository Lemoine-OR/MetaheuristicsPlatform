namespace MetaheuristicsPlatform.Graphs; // Keep the following types in the MetaheuristicsPlatform.Graphs namespace.

/// <summary>
/// Immutable compact sparse row (CSR) neighborhood graph.
/// Neighbor lists are sorted and contain no duplicate indices.
/// </summary>
public sealed class NeighborhoodGraph // Keep the state and operations for NeighborhoodGraph together.
{ // Keep the implementation and owned state for NeighborhoodGraph within this type.
    private readonly int[] _offsets; // Keep the offsets as state owned by this type.
    private readonly int[] _neighbors; // Keep the neighbors as state owned by this type.

    internal NeighborhoodGraph( // Initialize a NeighborhoodGraph with the state supplied by its caller.
        int nodeCount, // Use the caller's node count to scope this operation.
        int[] offsets, // Receive the offsets through the int[] contract.
        int[] neighbors, // Receive the neighbors through the int[] contract.
        int edgeCount, // Use the caller's edge count to scope this operation.
        int selfLoopCount) // Use the caller's self loop count to scope this operation.
    { // Establish the initial state of NeighborhoodGraph.
        NodeCount = nodeCount; // Set the node count for later work on this path.
        _offsets = offsets; // Set the offsets for later work on this path.
        _neighbors = neighbors; // Set the neighbors for later work on this path.
        EdgeCount = edgeCount; // Set the edge count for later work on this path.
        SelfLoopCount = selfLoopCount; // Set the self loop count for later work on this path.
    } // Complete NeighborhoodGraph construction after its initialization steps.

    /// <summary>Gets the number of vertices.</summary>
    public int NodeCount { get; } // Gets the number of vertices.

    /// <summary>
    /// Gets the number of undirected edges, including self-loops as one edge each.
    /// </summary>
    public int EdgeCount { get; } // Expose the edge count through this member.

    /// <summary>Gets the number of self-loop edges.</summary>
    public int SelfLoopCount { get; } // Gets the number of self-loop edges.

    /// <summary>Gets the number of stored adjacency entries.</summary>
    public int ArcCount => _neighbors.Length; // Gets the number of stored adjacency entries.

    /// <summary>Gets the sorted neighborhood of one vertex.</summary>
    public ReadOnlySpan<int> GetNeighbors(int node) // Gets the sorted neighborhood of one vertex.
    { // Resolve the requested value from the available inputs and state.
        ValidateNode(node); // Check the preconditions enforced by ValidateNode before continuing.
        int start = _offsets[node]; // Keep the start local to the operation that uses it below.
        int length = _offsets[node + 1] - start; // Keep the length local to the operation that uses it below.
        return _neighbors.AsSpan(start, length); // Return the result produced by AsSpan directly to the caller.
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>Gets the stored neighbor count, including self when present.</summary>
    public int GetNeighborCount(int node) // Gets the stored neighbor count, including self when present.
    { // Resolve the requested value from the available inputs and state.
        ValidateNode(node); // Check the preconditions enforced by ValidateNode before continuing.
        return _offsets[node + 1] - _offsets[node]; // Return the computed value without retaining local intermediate state.
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>Returns whether an undirected edge exists.</summary>
    public bool ContainsEdge(int from, int to) // Returns whether an undirected edge exists.
    { // Prepare the local state needed to produce the result of ContainsEdge.
        ValidateNode(from); // Check the preconditions enforced by ValidateNode before continuing.
        ValidateNode(to); // Check the preconditions enforced by ValidateNode before continuing.

        ReadOnlySpan<int> neighbors = GetNeighbors(from); // Keep the neighbors local to the operation that uses it below.
        int low = 0; // Keep the low local to the operation that uses it below.
        int high = neighbors.Length - 1; // Keep the high local to the operation that uses it below.

        while (low <= high) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            int mid = low + ((high - low) >> 1); // Keep the mid local to the operation that uses it below.
            int value = neighbors[mid]; // Keep the value local to the operation that uses it below.

            if (value == to) // Apply the case that requires these values to match.
            { // Resolve this case immediately instead of running the rest of the operation.
                return true; // Report the affirmative outcome for this path.
            } // Continue into the remaining work only when this early-return condition does not hold.

            if (value < to) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Keep the work that requires this condition separate from its alternative.
                low = mid + 1; // Set the low for later work on this path.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                high = mid - 1; // Set the high for later work on this path.
            } // Finish the alternative path before continuing.
        } // Return to the condition before attempting another pass.

        return false; // Report the negative outcome for this path.
    } // End ContainsEdge after resolving its result or failure path.

    private void ValidateNode(int node) // Check the supplied state or options before letting downstream operations use them.
    { // Check the preconditions handled by ValidateNode.
        if ((uint)node >= (uint)NodeCount) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(node)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up NeighborhoodGraph.