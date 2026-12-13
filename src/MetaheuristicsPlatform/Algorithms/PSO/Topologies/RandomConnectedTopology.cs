using MetaheuristicsPlatform.Graphs; // Bring the MetaheuristicsPlatform.Graphs contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Topologies namespace.

/// <summary>
/// Random connected graph: a random spanning tree guarantees connectivity,
/// then additional undirected edges are sampled independently.
/// </summary>
public sealed class RandomConnectedTopology : IPsoTopology // Provide the IPsoTopology contract through RandomConnectedTopology.
{ // Keep the implementation and owned state for RandomConnectedTopology within this type.
    /// <summary>Creates the communication topology with the supplied structure.</summary>
    /// <param name="extraEdgeProbability">Probability of adding an edge beyond the required connected structure.</param>
    /// <param name="includeSelf">Whether particles can appear in their own neighborhoods.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public RandomConnectedTopology( // Creates the communication topology with the supplied structure.
        double extraEdgeProbability = 0.15, // Probability of adding an edge beyond the required connected structure.
        bool includeSelf = true) // Whether particles can appear in their own neighborhoods.
    { // Establish the initial state of RandomConnectedTopology.
        if (extraEdgeProbability is < 0.0 or > 1.0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(extraEdgeProbability)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        ExtraEdgeProbability = extraEdgeProbability; // Set the extra edge probability for later work on this path.
        IncludeSelf = includeSelf; // Set the include self for later work on this path.
    } // Complete RandomConnectedTopology construction after its initialization steps.

    /// <summary>The probability of adding a supplementary edge to the connected graph.</summary>
    public double ExtraEdgeProbability { get; } // The probability of adding a supplementary edge to the connected graph.
    /// <summary>Whether particles can appear in their own neighborhoods.</summary>
    public bool IncludeSelf { get; } // Whether particles can appear in their own neighborhoods.

    /// <summary>Gets scientific and structural topology metadata.</summary>
    public PsoTopologyDescriptor Descriptor { get; } = new() // Expose the descriptor through this member.
    { // Supply the configuration values before the constructed object is used.
        Id = "random-connected", // Set the id for later work on this path.
        Name = "Random Connected", // Set the constructed object's name before using it.
        Dynamics = PsoTopologyDynamics.RandomStatic, // Set the constructed object's dynamics before using it.
        IsPublishedExactVariant = false, // Set the constructed object's is published exact variant before using it.
        Notes = "Generic connected random-graph implementation inspired by random population structures evaluated by Kennedy & Mendes (2002).", // Set the constructed object's notes before using it.
        References = new[] { PsoTopologyReferences.KennedyMendes2002 } // Set the constructed object's references before using it.
    }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Constructs or rebuilds the topology for the supplied swarm state.</summary>
    public NeighborhoodGraph CreateGraph( // Constructs or rebuilds the topology for the supplied swarm state.
        PsoTopologyContext context, // Use the context carrying run state and services supplied by the caller.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Prepare the inputs and configuration assembled by CreateGraph.
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        int n = context.SwarmSize; // Keep the n local to the operation that uses it below.
        var builder = new UndirectedGraphBuilder(n); // Keep the builder local to the operation that uses it below.

        int[] order = Enumerable.Range(0, n).ToArray(); // Keep the order local to the operation that uses it below.
        Shuffle(order, random); // Perform the shuffle operation before continuing with this path.

        for (int i = 1; i < n; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            int parent = order[random.NextInt32(i)]; // Keep the parent local to the operation that uses it below.
            builder.AddEdge(order[i], parent); // Perform the add edge operation before continuing with this path.
        } // Finish the current indexed update before advancing i.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            for (int j = i + 1; j < n; j++) // Process the indexed range using j to select the current entry.
            { // Process the current item selected by the j index.
                if (random.NextDouble() < ExtraEdgeProbability) // Enter this case when the value reaches the lower side of the comparison boundary.
                { // Keep the work that depends on this condition within the guarded path.
                    builder.AddEdge(i, j); // Perform the add edge operation before continuing with this path.
                } // Rejoin the enclosing operation after handling this condition.
            } // Finish the current indexed update before advancing j.
        } // Finish the current indexed update before advancing i.

        PsoTopologyUtilities.AddOptionalSelfLoops(builder, IncludeSelf); // Perform the add optional self loops operation before continuing with this path.
        return builder.Build(); // Return the result produced by Build directly to the caller.
    } // Finish construction before returning the requested component or value.

    private static void Shuffle(int[] values, IRandomSource random) // Perform shuffle using the supplied inputs.
    { // Limit intermediate state for Shuffle to the current operation.
        for (int i = values.Length - 1; i > 0; i--) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            int j = random.NextInt32(i + 1); // Keep the j local to the operation that uses it below.
            (values[i], values[j]) = (values[j], values[i]); // Store the updated value for later work in this operation.
        } // Finish the current indexed update before advancing i.
    } // Return control to the caller after Shuffle completes.
} // End the scope of the members that make up RandomConnectedTopology.