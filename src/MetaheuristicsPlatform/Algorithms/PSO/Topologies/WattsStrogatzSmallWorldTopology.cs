using MetaheuristicsPlatform.Graphs; // Bring the MetaheuristicsPlatform.Graphs contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Topologies namespace.

/// <summary>
/// Static Watts-Strogatz-style small-world communication graph.
/// </summary>
/// <remarks>
/// Gong and Zhang (2013) go further and adapt small-world topology parameters during
/// optimization. That exact adaptive method will be implemented separately once the
/// PSO runtime exposes stagnation and convergence state.
/// </remarks>
public sealed class WattsStrogatzSmallWorldTopology : IPsoTopology // Provide the IPsoTopology contract through WattsStrogatzSmallWorldTopology.
{ // Keep the implementation and owned state for WattsStrogatzSmallWorldTopology within this type.
    /// <summary>Creates the communication topology with the supplied structure.</summary>
    /// <param name="neighborhoodSize">Configured number of neighbors associated with the base topology.</param>
    /// <param name="rewiringProbability">Probability of rewiring an eligible edge.</param>
    /// <param name="includeSelf">Whether particles can appear in their own neighborhoods.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public WattsStrogatzSmallWorldTopology( // Creates the communication topology with the supplied structure.
        int neighborhoodSize = 4, // Configured number of neighbors associated with the base topology.
        double rewiringProbability = 0.1, // Probability of rewiring an eligible edge.
        bool includeSelf = true) // Whether particles can appear in their own neighborhoods.
    { // Establish the initial state of WattsStrogatzSmallWorldTopology.
        if (neighborhoodSize <= 0 || (neighborhoodSize & 1) != 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(neighborhoodSize), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                "Neighborhood size must be a positive even integer."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (rewiringProbability is < 0.0 or > 1.0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(rewiringProbability)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        NeighborhoodSize = neighborhoodSize; // Set the neighborhood size for later work on this path.
        RewiringProbability = rewiringProbability; // Set the rewiring probability for later work on this path.
        IncludeSelf = includeSelf; // Set the include self for later work on this path.
    } // Complete WattsStrogatzSmallWorldTopology construction after its initialization steps.

    /// <summary>Configured number of entries considered in the neighborhood.</summary>
    public int NeighborhoodSize { get; } // Configured number of entries considered in the neighborhood.
    /// <summary>Probability of rewiring an eligible topology edge.</summary>
    public double RewiringProbability { get; } // Probability of rewiring an eligible topology edge.
    /// <summary>Whether particles can appear in their own neighborhoods.</summary>
    public bool IncludeSelf { get; } // Whether particles can appear in their own neighborhoods.

    /// <summary>Gets scientific and structural topology metadata.</summary>
    public PsoTopologyDescriptor Descriptor { get; } = new() // Expose the descriptor through this member.
    { // Supply the configuration values before the constructed object is used.
        Id = "small-world-watts-strogatz", // Set the id for later work on this path.
        Name = "Small World (Watts-Strogatz style)", // Set the constructed object's name before using it.
        Dynamics = PsoTopologyDynamics.RandomStatic, // Set the constructed object's dynamics before using it.
        IsPublishedExactVariant = false, // Set the constructed object's is published exact variant before using it.
        Notes = "Static reusable small-world graph. The adaptive SWPSO of Gong & Zhang (2013) is a distinct planned exact variant.", // Set the constructed object's notes before using it.
        References = new[] { PsoTopologyReferences.GongZhang2013 } // Set the constructed object's references before using it.
    }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Constructs or rebuilds the topology for the supplied swarm state.</summary>
    public NeighborhoodGraph CreateGraph( // Constructs or rebuilds the topology for the supplied swarm state.
        PsoTopologyContext context, // Use the context carrying run state and services supplied by the caller.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Prepare the inputs and configuration assembled by CreateGraph.
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        int n = context.SwarmSize; // Keep the n local to the operation that uses it below.

        if (NeighborhoodSize >= n) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Neighborhood size must be smaller than swarm size."); // Supply this fixed value at argument 1 of ArgumentException.
        } // Continue into the operation only when the guard permits it.

        HashSet<ulong> edges = []; // Keep the edges local to the operation that uses it below.
        int half = NeighborhoodSize / 2; // Keep the half local to the operation that uses it below.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            for (int d = 1; d <= half; d++) // Process the indexed range using d to select the current entry.
            { // Process the current item selected by the d index.
                int target = (i + d) % n; // Keep the target local to the operation that uses it below.
                edges.Add(UndirectedGraphBuilder.Encode(i, target)); // Retain the supplied entry in the destination collection.
            } // Finish the current indexed update before advancing d.
        } // Finish the current indexed update before advancing i.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            for (int d = 1; d <= half; d++) // Process the indexed range using d to select the current entry.
            { // Process the current item selected by the d index.
                int originalTarget = (i + d) % n; // Keep the original target local to the operation that uses it below.
                ulong original = UndirectedGraphBuilder.Encode(i, originalTarget); // Keep the original local to the operation that uses it below.

                if (!edges.Contains(original) || // Take this branch when any of the stated alternatives holds.
                    random.NextDouble() >= RewiringProbability) // Draw the stochastic input from the current random source.
                { // Exclude the current entry from the rest of this iteration.
                    continue; // Leave this item out when it fails the membership criterion above.
                } // Process only entries that survive this filter.

                List<int> candidates = []; // Keep the candidates local to the operation that uses it below.
                for (int candidate = 0; candidate < n; candidate++) // Process the indexed range using candidate to select the current entry.
                { // Process the current item selected by the candidate index.
                    if (candidate == i) // Apply the case that requires these values to match.
                    { // Exclude the current entry from the rest of this iteration.
                        continue; // Leave this entry out of the remaining work for the current pass.
                    } // Process only entries that survive this filter.

                    ulong key = UndirectedGraphBuilder.Encode(i, candidate); // Keep the key local to the operation that uses it below.
                    if (!edges.Contains(key)) // Handle the case rejected by the predicate.
                    { // Keep the work that depends on this condition within the guarded path.
                        candidates.Add(candidate); // Retain the supplied entry in the destination collection.
                    } // Rejoin the enclosing operation after handling this condition.
                } // Finish the current indexed update before advancing candidate.

                if (candidates.Count == 0) // Apply the case that requires these values to match.
                { // Apply the case selected by the size of the inputs or current state.
                    continue; // Leave this entry out of the remaining work for the current pass.
                } // Finish processing the size-dependent case.

                int replacement = // Keep the replacement local to the operation that uses it below.
                    candidates[random.NextInt32(candidates.Count)]; // Provide the initial value for the replacement.

                edges.Remove(original); // Exclude the selected entry from the collection before later consumers inspect it.
                edges.Add(UndirectedGraphBuilder.Encode(i, replacement)); // Retain the supplied entry in the destination collection.
            } // Finish the current indexed update before advancing d.
        } // Finish the current indexed update before advancing i.

        var builder = new UndirectedGraphBuilder(n); // Keep the builder local to the operation that uses it below.
        foreach (ulong encoded in edges) // Process each encoded from the supplied sequence.
        { // Handle the current encoded from the input sequence.
            UndirectedGraphBuilder.Decode( // Perform the decode operation before continuing with this path.
                encoded, // Supply encoded as input 1 to Decode.
                out int first, // Receive the first produced by Decode in this scope.
                out int second); // Receive the second produced by Decode in this scope.

            builder.AddEdge(first, second); // Perform the add edge operation before continuing with this path.
        } // Finish the current encoded before advancing the sequence.

        PsoTopologyUtilities.AddOptionalSelfLoops(builder, IncludeSelf); // Perform the add optional self loops operation before continuing with this path.
        return builder.Build(); // Return the result produced by Build directly to the caller.
    } // Finish construction before returning the requested component or value.
} // End the scope of the members that make up WattsStrogatzSmallWorldTopology.