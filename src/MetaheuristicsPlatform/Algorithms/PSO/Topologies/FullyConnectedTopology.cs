using MetaheuristicsPlatform.Graphs; // Bring the MetaheuristicsPlatform.Graphs contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Topologies namespace.

/// <summary>
/// Complete communication graph. This is the graph underlying classical global-best (gbest) PSO.
/// </summary>
public sealed class FullyConnectedTopology : IPsoTopology // Provide the IPsoTopology contract through FullyConnectedTopology.
{ // Keep the implementation and owned state for FullyConnectedTopology within this type.
    /// <summary>Creates the communication topology with the supplied structure.</summary>
    /// <param name="includeSelf">Whether particles can appear in their own neighborhoods.</param>
    public FullyConnectedTopology(bool includeSelf = true) // Creates the communication topology with the supplied structure.
    { // Establish the initial state of FullyConnectedTopology.
        IncludeSelf = includeSelf; // Set the include self for later work on this path.
    } // Complete FullyConnectedTopology construction after its initialization steps.

    /// <summary>Whether particles can appear in their own neighborhoods.</summary>
    public bool IncludeSelf { get; } // Whether particles can appear in their own neighborhoods.

    /// <summary>Gets scientific and structural topology metadata.</summary>
    public PsoTopologyDescriptor Descriptor { get; } = new() // Expose the descriptor through this member.
    { // Supply the configuration values before the constructed object is used.
        Id = "fully-connected", // Set the id for later work on this path.
        Name = "Fully Connected", // Set the constructed object's name before using it.
        Aliases = new[] { "gbest communication graph", "all" }, // Set the constructed object's aliases before using it.
        Dynamics = PsoTopologyDynamics.Static, // Set the constructed object's dynamics before using it.
        IsPublishedExactVariant = true, // Set the constructed object's is published exact variant before using it.
        References = new[] // Set the constructed object's references before using it.
        { // List the values in the order expected by the receiving operation.
            PsoTopologyReferences.KennedyEberhart1995, // Set entry 0 in the ordered data supplied by this initializer.
            PsoTopologyReferences.KennedyMendes2002, // Set entry 1 in the ordered data supplied by this initializer.
            PsoTopologyReferences.MendesKennedyNeves2004 // Set entry 2 in the ordered data supplied by this initializer.
        } // Keep the array entries together as one ordered input.
    }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Constructs or rebuilds the topology for the supplied swarm state.</summary>
    public NeighborhoodGraph CreateGraph( // Constructs or rebuilds the topology for the supplied swarm state.
        PsoTopologyContext context, // Use the context carrying run state and services supplied by the caller.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Prepare the inputs and configuration assembled by CreateGraph.
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        var builder = new UndirectedGraphBuilder(context.SwarmSize); // Keep the builder local to the operation that uses it below.

        for (int i = 0; i < context.SwarmSize; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            for (int j = i + 1; j < context.SwarmSize; j++) // Process the indexed range using j to select the current entry.
            { // Process the current item selected by the j index.
                builder.AddEdge(i, j); // Perform the add edge operation before continuing with this path.
            } // Finish the current indexed update before advancing j.
        } // Finish the current indexed update before advancing i.

        PsoTopologyUtilities.AddOptionalSelfLoops(builder, IncludeSelf); // Perform the add optional self loops operation before continuing with this path.
        return builder.Build(); // Return the result produced by Build directly to the caller.
    } // Finish construction before returning the requested component or value.
} // End the scope of the members that make up FullyConnectedTopology.