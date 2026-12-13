using MetaheuristicsPlatform.Graphs; // Bring the MetaheuristicsPlatform.Graphs contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Topologies namespace.

/// <summary>
/// Uses a caller-provided immutable communication graph.
/// </summary>
public sealed class CustomGraphTopology : IPsoTopology // Provide the IPsoTopology contract through CustomGraphTopology.
{ // Keep the implementation and owned state for CustomGraphTopology within this type.
    private readonly NeighborhoodGraph _graph; // Keep the graph as state owned by this type.

    /// <summary>Creates the communication topology with the supplied structure.</summary>
    /// <param name="graph">Prebuilt graph used by the topology.</param>
    /// <param name="id">Stable identifier under which the component can be selected.</param>
    /// <param name="name">Human-readable name used to present the component.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public CustomGraphTopology( // Creates the communication topology with the supplied structure.
        NeighborhoodGraph graph, // Prebuilt graph used by the topology.
        string id = "custom-graph", // Stable identifier under which the component can be selected.
        string name = "Custom Graph") // Human-readable name used to present the component.
    { // Establish the initial state of CustomGraphTopology.
        _graph = graph ?? throw new ArgumentNullException(nameof(graph)); // Set the graph for later work on this path.

        Descriptor = new PsoTopologyDescriptor // Set the descriptor for later work on this path.
        { // Supply the configuration values before the constructed object is used.
            Id = id, // Set the id for later work on this path.
            Name = name, // Set the constructed object's name before using it.
            Dynamics = PsoTopologyDynamics.Static, // Set the constructed object's dynamics before using it.
            IsPublishedExactVariant = false, // Set the constructed object's is published exact variant before using it.
            Notes = "User-supplied graph." // Set the constructed object's notes before using it.
        }; // Complete the initialized value before exposing it to subsequent work.
    } // Complete CustomGraphTopology construction after its initialization steps.

    /// <summary>Gets scientific and structural topology metadata.</summary>
    public PsoTopologyDescriptor Descriptor { get; } // Gets scientific and structural topology metadata.

    /// <summary>Constructs or rebuilds the topology for the supplied swarm state.</summary>
    public NeighborhoodGraph CreateGraph( // Constructs or rebuilds the topology for the supplied swarm state.
        PsoTopologyContext context, // Use the context carrying run state and services supplied by the caller.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Prepare the inputs and configuration assembled by CreateGraph.
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (_graph.NodeCount != context.SwarmSize) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Custom graph node count must equal swarm size."); // Supply this fixed value at argument 1 of ArgumentException.
        } // Continue into the operation only when the guard permits it.

        return _graph; // Pass the resulting graph back to the caller.
    } // Finish construction before returning the requested component or value.
} // End the scope of the members that make up CustomGraphTopology.