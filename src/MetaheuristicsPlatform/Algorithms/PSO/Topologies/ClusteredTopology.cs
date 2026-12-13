using MetaheuristicsPlatform.Graphs;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.PSO.Topologies;

/// <summary>
/// Generic clustered topology: particles are split into contiguous cliques,
/// and cluster gateways are connected in a ring.
/// </summary>
/// <remarks>
/// This is a reusable generalized clustered graph. It is not presented as the exact
/// FourClusters adjacency matrix from Mendes et al. (2004).
/// </remarks>
public sealed class ClusteredTopology : IPsoTopology
{
    /// <summary>Creates the communication topology with the supplied structure.</summary>
    /// <param name="clusterCount">Number of clusters used to organize the topology.</param>
    /// <param name="gatewaysPerAdjacentPair">Number of gateways requested between adjacent clusters.</param>
    /// <param name="includeSelf">Whether particles can appear in their own neighborhoods.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public ClusteredTopology( // Creates the communication topology with the supplied structure.
        int clusterCount, // Number of clusters used to organize the topology.
        int gatewaysPerAdjacentPair = 1, // Number of gateways requested between adjacent clusters.
        bool includeSelf = true) // Whether particles can appear in their own neighborhoods.
    { // Establish the initial state of ClusteredTopology.
        if (clusterCount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(clusterCount));
        }

        if (gatewaysPerAdjacentPair <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(gatewaysPerAdjacentPair));
        }

        ClusterCount = clusterCount;
        GatewaysPerAdjacentPair = gatewaysPerAdjacentPair;
        IncludeSelf = includeSelf;
    } // Complete ClusteredTopology construction after its initialization steps.

    /// <summary>The number of groups into which particles are partitioned.</summary>
    public int ClusterCount { get; } // The number of groups into which particles are partitioned.
    /// <summary>The number of gateway connections configured between neighboring clusters.</summary>
    public int GatewaysPerAdjacentPair { get; } // The number of gateway connections configured between neighboring clusters.
    /// <summary>Whether particles can appear in their own neighborhoods.</summary>
    public bool IncludeSelf { get; } // Whether particles can appear in their own neighborhoods.

    /// <summary>Gets scientific and structural topology metadata.</summary>
    public PsoTopologyDescriptor Descriptor { get; } = new()
    {
        Id = "clustered-general",
        Name = "General Clustered",
        Aliases = new[] { "FourClusters-inspired generalized structure" },
        Dynamics = PsoTopologyDynamics.Static,
        IsPublishedExactVariant = false,
        Notes = "Generalized clique-and-gateway topology; exact DCluster is implemented separately.",
        References = new[] { PsoTopologyReferences.MendesKennedyNeves2004 }
    };

    /// <summary>Constructs or rebuilds the topology for the supplied swarm state.</summary>
    public NeighborhoodGraph CreateGraph( // Constructs or rebuilds the topology for the supplied swarm state.
        PsoTopologyContext context,
        IRandomSource random)
    {
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (ClusterCount > context.SwarmSize)
        {
            throw new ArgumentException(
                "Cluster count cannot exceed swarm size.");
        }

        var builder = new UndirectedGraphBuilder(context.SwarmSize);
        List<int[]> clusters = BuildClusters(context.SwarmSize);

        foreach (int[] cluster in clusters)
        { // Handle the current cluster from the input sequence.
            builder.AddClique(cluster);
        } // Finish the current cluster before advancing the sequence.

        if (clusters.Count > 1)
        {
            for (int cluster = 0; cluster < clusters.Count; cluster++)
            {
                int next = (cluster + 1) % clusters.Count;
                int gatewayCount = Math.Min(
                    GatewaysPerAdjacentPair,
                    Math.Min(clusters[cluster].Length, clusters[next].Length));

                for (int gateway = 0; gateway < gatewayCount; gateway++)
                {
                    builder.AddEdge(
                        clusters[cluster][gateway],
                        clusters[next][gateway]);
                }
            }
        }

        PsoTopologyUtilities.AddOptionalSelfLoops(builder, IncludeSelf);
        return builder.Build();
    }

    private List<int[]> BuildClusters(int swarmSize)
    {
        List<int[]> clusters = [];
        int baseSize = swarmSize / ClusterCount;
        int remainder = swarmSize % ClusterCount;
        int nextParticle = 0;

        for (int cluster = 0; cluster < ClusterCount; cluster++)
        {
            int size = baseSize + (cluster < remainder ? 1 : 0);
            int[] members = new int[size];

            for (int i = 0; i < size; i++)
            {
                members[i] = nextParticle++;
            }

            clusters.Add(members);
        }

        return clusters;
    }
}