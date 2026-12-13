using MetaheuristicsPlatform.Graphs;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.PSO.Topologies;

/// <summary>
/// Uses a caller-provided immutable communication graph.
/// </summary>
public sealed class CustomGraphTopology : IPsoTopology
{ // Keep the implementation and owned state for CustomGraphTopology within this type.
    private readonly NeighborhoodGraph _graph;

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
        _graph = graph ?? throw new ArgumentNullException(nameof(graph));

        Descriptor = new PsoTopologyDescriptor
        {
            Id = id,
            Name = name,
            Dynamics = PsoTopologyDynamics.Static,
            IsPublishedExactVariant = false,
            Notes = "User-supplied graph."
        };
    } // Complete CustomGraphTopology construction after its initialization steps.

    /// <summary>Gets scientific and structural topology metadata.</summary>
    public PsoTopologyDescriptor Descriptor { get; } // Gets scientific and structural topology metadata.

    /// <summary>Constructs or rebuilds the topology for the supplied swarm state.</summary>
    public NeighborhoodGraph CreateGraph( // Constructs or rebuilds the topology for the supplied swarm state.
        PsoTopologyContext context,
        IRandomSource random)
    { // Prepare the inputs and configuration assembled by CreateGraph.
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (_graph.NodeCount != context.SwarmSize)
        {
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Custom graph node count must equal swarm size.");
        }

        return _graph;
    } // Finish construction before returning the requested component or value.
} // End the scope of the members that make up CustomGraphTopology.