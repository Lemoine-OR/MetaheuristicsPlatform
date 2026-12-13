using MetaheuristicsPlatform.Graphs;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.PSO.Topologies;

/// <summary>
/// One central hub connected to every other particle.
/// Kennedy and Mendes (2002) call this structure "star".
/// </summary>
public sealed class HubAndSpokeTopology : IPsoTopology
{
    /// <summary>Creates the communication topology with the supplied structure.</summary>
    /// <param name="hubIndex">Index of the particle that acts as the hub.</param>
    /// <param name="includeSelf">Whether particles can appear in their own neighborhoods.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public HubAndSpokeTopology(int hubIndex = 0, bool includeSelf = true) // Creates the communication topology with the supplied structure.
    { // Establish the initial state of HubAndSpokeTopology.
        if (hubIndex < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(hubIndex));
        }

        HubIndex = hubIndex;
        IncludeSelf = includeSelf;
    } // Complete HubAndSpokeTopology construction after its initialization steps.

    /// <summary>The index of the particle that acts as the hub.</summary>
    public int HubIndex { get; } // The index of the particle that acts as the hub.
    /// <summary>Whether particles can appear in their own neighborhoods.</summary>
    public bool IncludeSelf { get; } // Whether particles can appear in their own neighborhoods.

    /// <summary>Gets scientific and structural topology metadata.</summary>
    public PsoTopologyDescriptor Descriptor { get; } = new()
    {
        Id = "hub-and-spoke",
        Name = "Hub-and-Spoke",
        Aliases = new[] { "star (Kennedy & Mendes 2002)" },
        Dynamics = PsoTopologyDynamics.Static,
        IsPublishedExactVariant = true,
        Notes = "Named structurally to avoid the literature ambiguity where 'star' is sometimes used for gbest.",
        References = new[] { PsoTopologyReferences.KennedyMendes2002 }
    };

    /// <summary>Constructs or rebuilds the topology for the supplied swarm state.</summary>
    public NeighborhoodGraph CreateGraph( // Constructs or rebuilds the topology for the supplied swarm state.
        PsoTopologyContext context,
        IRandomSource random)
    {
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (HubIndex >= context.SwarmSize)
        {
            throw new ArgumentOutOfRangeException(
                nameof(HubIndex),
                "Hub index must be smaller than swarm size.");
        }

        var builder = new UndirectedGraphBuilder(context.SwarmSize);

        for (int i = 0; i < context.SwarmSize; i++)
        {
            if (i != HubIndex)
            {
                builder.AddEdge(HubIndex, i);
            }
        }

        PsoTopologyUtilities.AddOptionalSelfLoops(builder, IncludeSelf);
        return builder.Build();
    }
}