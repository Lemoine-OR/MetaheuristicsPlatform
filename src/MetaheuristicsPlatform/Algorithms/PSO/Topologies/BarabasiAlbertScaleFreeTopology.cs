using MetaheuristicsPlatform.Graphs;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.PSO.Topologies;

/// <summary>
/// Static Barabasi-Albert-style preferential-attachment graph.
/// </summary>
/// <remarks>
/// This is a generic static scale-free topology. It is intentionally distinct from
/// Zhang and Yi's SFIPSO, which couples a modified scale-free topology with fitness,
/// spatial information and fully-informed social influence.
/// </remarks>
public sealed class BarabasiAlbertScaleFreeTopology : IPsoTopology
{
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
        if (initialCliqueSize < 2)
        {
            throw new ArgumentOutOfRangeException(nameof(initialCliqueSize));
        }

        if (edgesPerNewNode <= 0 ||
            edgesPerNewNode > initialCliqueSize)
        {
            throw new ArgumentOutOfRangeException(nameof(edgesPerNewNode));
        }

        InitialCliqueSize = initialCliqueSize;
        EdgesPerNewNode = edgesPerNewNode;
        IncludeSelf = includeSelf;
    } // Complete BarabasiAlbertScaleFreeTopology construction after its initialization steps.

    /// <summary>The number of particles in the initial fully connected group.</summary>
    public int InitialCliqueSize { get; } // The number of particles in the initial fully connected group.
    /// <summary>The number of preferential attachment edges added for each new node.</summary>
    public int EdgesPerNewNode { get; } // The number of preferential attachment edges added for each new node.
    /// <summary>Whether particles can appear in their own neighborhoods.</summary>
    public bool IncludeSelf { get; } // Whether particles can appear in their own neighborhoods.

    /// <summary>Gets scientific and structural topology metadata.</summary>
    public PsoTopologyDescriptor Descriptor { get; } = new()
    {
        Id = "scale-free-barabasi-albert",
        Name = "Scale Free (Barabasi-Albert style)",
        Dynamics = PsoTopologyDynamics.RandomStatic,
        IsPublishedExactVariant = false,
        Notes = "Generic static preferential-attachment graph; not the exact self-organizing SFIPSO algorithm.",
        References = new[] { PsoTopologyReferences.ZhangYi2011 }
    };

    /// <summary>Constructs or rebuilds the topology for the supplied swarm state.</summary>
    public NeighborhoodGraph CreateGraph( // Constructs or rebuilds the topology for the supplied swarm state.
        PsoTopologyContext context,
        IRandomSource random)
    {
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        int n = context.SwarmSize;

        if (InitialCliqueSize > n)
        {
            throw new ArgumentException(
                "Initial clique size cannot exceed swarm size.");
        }

        var builder = new UndirectedGraphBuilder(n);
        int[] degrees = new int[n];

        for (int i = 0; i < InitialCliqueSize; i++)
        {
            for (int j = i + 1; j < InitialCliqueSize; j++)
            {
                builder.AddEdge(i, j);
                degrees[i]++;
                degrees[j]++;
            }
        }

        for (int node = InitialCliqueSize; node < n; node++)
        {
            int targetCount = Math.Min(EdgesPerNewNode, node);
            HashSet<int> selected = [];

            while (selected.Count < targetCount)
            {
                int target = SelectPreferentialTarget(
                    degrees,
                    node,
                    selected,
                    random);

                selected.Add(target);
            }

            foreach (int target in selected)
            { // Handle the current target from the input sequence.
                builder.AddEdge(node, target);
                degrees[node]++;
                degrees[target]++;
            } // Finish the current target before advancing the sequence.
        }

        PsoTopologyUtilities.AddOptionalSelfLoops(builder, IncludeSelf);
        return builder.Build();
    }

    private static int SelectPreferentialTarget(
        int[] degrees,
        int exclusiveUpperBound,
        HashSet<int> excluded,
        IRandomSource random)
    {
        long totalWeight = 0;

        for (int i = 0; i < exclusiveUpperBound; i++)
        {
            if (!excluded.Contains(i))
            {
                totalWeight += Math.Max(1, degrees[i]);
            }
        }

        double draw = random.NextDouble() * totalWeight;
        long cumulative = 0;

        for (int i = 0; i < exclusiveUpperBound; i++)
        {
            if (excluded.Contains(i))
            {
                continue;
            }

            cumulative += Math.Max(1, degrees[i]);
            if (draw < cumulative)
            {
                return i;
            }
        }

        for (int i = exclusiveUpperBound - 1; i >= 0; i--)
        {
            if (!excluded.Contains(i))
            {
                return i;
            }
        }

        throw new InvalidOperationException(
            "No preferential-attachment target is available.");
    }
}