using MetaheuristicsPlatform.Graphs; // Bring the MetaheuristicsPlatform.Graphs contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Topologies namespace.

/// <summary>
/// Circular local-best topology with a configurable radius.
/// Radius 1 gives the classical two adjacent neighbors.
/// </summary>
public sealed class RingTopology : IPsoTopology // Provide the IPsoTopology contract through RingTopology.
{ // Keep the implementation and owned state for RingTopology within this type.
    /// <summary>Creates the communication topology with the supplied structure.</summary>
    /// <param name="radius">Number of offsets considered in each direction around the ring.</param>
    /// <param name="includeSelf">Whether particles can appear in their own neighborhoods.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public RingTopology(int radius = 1, bool includeSelf = true) // Creates the communication topology with the supplied structure.
    { // Establish the initial state of RingTopology.
        if (radius <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(radius)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        Radius = radius; // Set the radius for later work on this path.
        IncludeSelf = includeSelf; // Set the include self for later work on this path.
    } // Complete RingTopology construction after its initialization steps.

    /// <summary>The number of neighbors reached in each direction along the ring.</summary>
    public int Radius { get; } // The number of neighbors reached in each direction along the ring.
    /// <summary>Whether particles can appear in their own neighborhoods.</summary>
    public bool IncludeSelf { get; } // Whether particles can appear in their own neighborhoods.

    /// <summary>Gets scientific and structural topology metadata.</summary>
    public PsoTopologyDescriptor Descriptor { get; } = new() // Expose the descriptor through this member.
    { // Supply the configuration values before the constructed object is used.
        Id = "ring", // Set the id for later work on this path.
        Name = "Ring", // Set the constructed object's name before using it.
        Aliases = new[] { "lbest ring", "circle" }, // Set the constructed object's aliases before using it.
        Dynamics = PsoTopologyDynamics.Static, // Set the constructed object's dynamics before using it.
        IsPublishedExactVariant = true, // Set the constructed object's is published exact variant before using it.
        References = new[] // Set the constructed object's references before using it.
        { // List the values in the order expected by the receiving operation.
            PsoTopologyReferences.KennedyMendes2002, // Set entry 0 in the ordered data supplied by this initializer.
            PsoTopologyReferences.MendesKennedyNeves2004 // Set entry 1 in the ordered data supplied by this initializer.
        } // Keep the array entries together as one ordered input.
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

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            for (int d = 1; d <= Radius; d++) // Process the indexed range using d to select the current entry.
            { // Process the current item selected by the d index.
                builder.AddEdge(i, Mod(i - d, n)); // Perform the add edge operation before continuing with this path.
                builder.AddEdge(i, Mod(i + d, n)); // Perform the add edge operation before continuing with this path.
            } // Finish the current indexed update before advancing d.
        } // Finish the current indexed update before advancing i.

        PsoTopologyUtilities.AddOptionalSelfLoops(builder, IncludeSelf); // Perform the add optional self loops operation before continuing with this path.
        return builder.Build(); // Return the result produced by Build directly to the caller.
    } // Finish construction before returning the requested component or value.

    private static int Mod(int value, int modulus) // Expose the result of mod through the int contract.
    { // Prepare the local state needed to produce the result of Mod.
        int result = value % modulus; // Keep the result local to the operation that uses it below.
        return result < 0 ? result + modulus : result; // Choose the caller-visible result according to the condition below.
    } // End Mod after resolving its result or failure path.
} // End the scope of the members that make up RingTopology.