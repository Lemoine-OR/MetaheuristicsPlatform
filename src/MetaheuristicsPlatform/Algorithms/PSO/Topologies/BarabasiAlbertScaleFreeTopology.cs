using MetaheuristicsPlatform.Graphs; // Bring the MetaheuristicsPlatform.Graphs contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Topologies namespace.

/// <summary>
/// Static Barabasi-Albert-style preferential-attachment graph.
/// </summary>
/// <remarks>
/// This is a generic static scale-free topology. It is intentionally distinct from
/// Zhang and Yi's SFIPSO, which couples a modified scale-free topology with fitness,
/// spatial information and fully-informed social influence.
/// </remarks>
public sealed class BarabasiAlbertScaleFreeTopology : IPsoTopology // Provide the IPsoTopology contract through BarabasiAlbertScaleFreeTopology.
{ // Keep the implementation and owned state for BarabasiAlbertScaleFreeTopology within this type.
    /// <summary>Creates the communication topology with the supplied structure.</summary>
    /// <param name="initialCliqueSize">Number of nodes in the initial clique.</param>
    /// <param name="edgesPerNewNode">Number of incident edges requested for each newly added node.</param>
    /// <param name="includeSelf">Whether particles can appear in their own neighborhoods.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public BarabasiAlbertScaleFreeTopology( // Creates the communication topology with the supplied structure.
        int initialCliqueSize = 3, // Number of nodes in the initial clique.
        int edgesPerNewNode = 2, // Number of incident edges requested for each newly added node.
        bool includeSelf = true) // Whether particles can appear in their own neighborhoods.
    { // Establish the initial state of BarabasiAlbertScaleFreeTopology.
        if (initialCliqueSize < 2) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(initialCliqueSize)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (edgesPerNewNode <= 0 || // Reject the invalid input or state before the remaining operation can use it.
            edgesPerNewNode > initialCliqueSize) // Allow this final alternative to satisfy the branch condition.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(edgesPerNewNode)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        InitialCliqueSize = initialCliqueSize; // Set the initial clique size for later work on this path.
        EdgesPerNewNode = edgesPerNewNode; // Set the edges per new node for later work on this path.
        IncludeSelf = includeSelf; // Set the include self for later work on this path.
    } // Complete BarabasiAlbertScaleFreeTopology construction after its initialization steps.

    /// <summary>The number of particles in the initial fully connected group.</summary>
    public int InitialCliqueSize { get; } // The number of particles in the initial fully connected group.
    /// <summary>The number of preferential attachment edges added for each new node.</summary>
    public int EdgesPerNewNode { get; } // The number of preferential attachment edges added for each new node.
    /// <summary>Whether particles can appear in their own neighborhoods.</summary>
    public bool IncludeSelf { get; } // Whether particles can appear in their own neighborhoods.

    /// <summary>Gets scientific and structural topology metadata.</summary>
    public PsoTopologyDescriptor Descriptor { get; } = new() // Expose the descriptor through this member.
    { // Supply the configuration values before the constructed object is used.
        Id = "scale-free-barabasi-albert", // Set the id for later work on this path.
        Name = "Scale Free (Barabasi-Albert style)", // Set the constructed object's name before using it.
        Dynamics = PsoTopologyDynamics.RandomStatic, // Set the constructed object's dynamics before using it.
        IsPublishedExactVariant = false, // Set the constructed object's is published exact variant before using it.
        Notes = "Generic static preferential-attachment graph; not the exact self-organizing SFIPSO algorithm.", // Set the constructed object's notes before using it.
        References = new[] { PsoTopologyReferences.ZhangYi2011 } // Set the constructed object's references before using it.
    }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Constructs or rebuilds the topology for the supplied swarm state.</summary>
    public NeighborhoodGraph CreateGraph( // Constructs or rebuilds the topology for the supplied swarm state.
        PsoTopologyContext context, // Use the context carrying run state and services supplied by the caller.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Prepare the inputs and configuration assembled by CreateGraph.
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        int n = context.SwarmSize; // Keep the n local to the operation that uses it below.

        if (InitialCliqueSize > n) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Initial clique size cannot exceed swarm size."); // Supply this fixed value at argument 1 of ArgumentException.
        } // Continue into the operation only when the guard permits it.

        var builder = new UndirectedGraphBuilder(n); // Keep the builder local to the operation that uses it below.
        int[] degrees = new int[n]; // Keep the degrees local to the operation that uses it below.

        for (int i = 0; i < InitialCliqueSize; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            for (int j = i + 1; j < InitialCliqueSize; j++) // Process the indexed range using j to select the current entry.
            { // Process the current item selected by the j index.
                builder.AddEdge(i, j); // Perform the add edge operation before continuing with this path.
                degrees[i]++; // Advance the count or index after processing the current entry.
                degrees[j]++; // Advance the count or index after processing the current entry.
            } // Finish the current indexed update before advancing j.
        } // Finish the current indexed update before advancing i.

        for (int node = InitialCliqueSize; node < n; node++) // Process the indexed range using node to select the current entry.
        { // Process the current item selected by the node index.
            int targetCount = Math.Min(EdgesPerNewNode, node); // Track the target count separately from the candidate data.
            HashSet<int> selected = []; // Keep the selected local to the operation that uses it below.

            while (selected.Count < targetCount) // Recheck the continuation condition before performing another pass.
            { // Perform one pass while the loop condition still permits progress.
                int target = SelectPreferentialTarget( // Compute the target candidate index once for the operations that follow.
                    degrees, // Carry the computed degrees into SelectPreferentialTarget.
                    node, // Carry the computed node into SelectPreferentialTarget.
                    selected, // Carry the computed selected into SelectPreferentialTarget.
                    random); // Continue sampling from the stream supplied by the caller.

                selected.Add(target); // Retain the supplied entry in the destination collection.
            } // Return to the condition before attempting another pass.

            foreach (int target in selected) // Process each target from the supplied sequence.
            { // Handle the current target from the input sequence.
                builder.AddEdge(node, target); // Perform the add edge operation before continuing with this path.
                degrees[node]++; // Advance the count or index after processing the current entry.
                degrees[target]++; // Advance the count or index after processing the current entry.
            } // Finish the current target before advancing the sequence.
        } // Finish the current indexed update before advancing node.

        PsoTopologyUtilities.AddOptionalSelfLoops(builder, IncludeSelf); // Perform the add optional self loops operation before continuing with this path.
        return builder.Build(); // Return the result produced by Build directly to the caller.
    } // Finish construction before returning the requested component or value.

    private static int SelectPreferentialTarget( // Expose the result of select preferential target through the int contract.
        int[] degrees, // Receive the degrees through the int[] contract.
        int exclusiveUpperBound, // Receive the exclusive upper bound through the int contract.
        HashSet<int> excluded, // Receive the excluded through the HashSet<int> contract.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        long totalWeight = 0; // Keep the total weight local to the operation that uses it below.

        for (int i = 0; i < exclusiveUpperBound; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            if (!excluded.Contains(i)) // Handle the case rejected by the predicate.
            { // Keep the work that depends on this condition within the guarded path.
                totalWeight += Math.Max(1, degrees[i]); // Accumulate this contribution in the total weight.
            } // Rejoin the enclosing operation after handling this condition.
        } // Finish the current indexed update before advancing i.

        double draw = random.NextDouble() * totalWeight; // Keep the draw local to the operation that uses it below.
        long cumulative = 0; // Keep the cumulative local to the operation that uses it below.

        for (int i = 0; i < exclusiveUpperBound; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            if (excluded.Contains(i)) // Use the predicate's outcome to decide whether to enter the guarded work.
            { // Apply the operation only to entries that satisfy the membership check.
                continue; // Leave this item out when it fails the membership criterion above.
            } // Keep the membership-dependent work within this branch.

            cumulative += Math.Max(1, degrees[i]); // Accumulate this contribution in the cumulative.
            if (draw < cumulative) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Resolve this case immediately instead of running the rest of the operation.
                return i; // Return the i established by this path.
            } // Continue into the remaining work only when this early-return condition does not hold.
        } // Finish the current indexed update before advancing i.

        for (int i = exclusiveUpperBound - 1; i >= 0; i--) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            if (!excluded.Contains(i)) // Handle the case rejected by the predicate.
            { // Resolve this case immediately instead of running the rest of the operation.
                return i; // Return the i established by this path.
            } // Continue into the remaining work only when this early-return condition does not hold.
        } // Finish the current indexed update before advancing i.

        throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
            "No preferential-attachment target is available."); // Supply this fixed value at argument 1 of InvalidOperationException.
    } // Return the selected item or outcome before the caller applies the next update.
} // End the scope of the members that make up BarabasiAlbertScaleFreeTopology.