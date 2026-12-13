using MetaheuristicsPlatform.Graphs;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.PSO.Topologies;

/// <summary>
/// Complete communication graph. This is the graph underlying classical global-best (gbest) PSO.
/// </summary>
public sealed class FullyConnectedTopology : IPsoTopology
{
    /// <summary>Creates the communication topology with the supplied structure.</summary>
    /// <param name="includeSelf">Whether particles can appear in their own neighborhoods.</param>
    public FullyConnectedTopology(bool includeSelf = true) // Creates the communication topology with the supplied structure.
    { // Establish the initial state of FullyConnectedTopology.
        IncludeSelf = includeSelf;
    } // Complete FullyConnectedTopology construction after its initialization steps.

    /// <summary>Whether particles can appear in their own neighborhoods.</summary>
    public bool IncludeSelf { get; } // Whether particles can appear in their own neighborhoods.

    /// <summary>Gets scientific and structural topology metadata.</summary>
    public PsoTopologyDescriptor Descriptor { get; } = new()
    {
        Id = "fully-connected",
        Name = "Fully Connected",
        Aliases = new[] { "gbest communication graph", "all" },
        Dynamics = PsoTopologyDynamics.Static,
        IsPublishedExactVariant = true,
        References = new[]
        {
            PsoTopologyReferences.KennedyEberhart1995,
            PsoTopologyReferences.KennedyMendes2002,
            PsoTopologyReferences.MendesKennedyNeves2004
        }
    };

    /// <summary>Constructs or rebuilds the topology for the supplied swarm state.</summary>
    public NeighborhoodGraph CreateGraph( // Constructs or rebuilds the topology for the supplied swarm state.
        PsoTopologyContext context,
        IRandomSource random)
    {
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        var builder = new UndirectedGraphBuilder(context.SwarmSize);

        for (int i = 0; i < context.SwarmSize; i++)
        {
            for (int j = i + 1; j < context.SwarmSize; j++)
            {
                builder.AddEdge(i, j);
            }
        }

        PsoTopologyUtilities.AddOptionalSelfLoops(builder, IncludeSelf);
        return builder.Build();
    }
}