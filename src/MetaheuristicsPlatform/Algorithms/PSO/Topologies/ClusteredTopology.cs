using MetaheuristicsPlatform.Graphs; // Bring the MetaheuristicsPlatform.Graphs contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Topologies namespace.

/// <summary>
/// Generic clustered topology: particles are split into contiguous cliques,
/// and cluster gateways are connected in a ring.
/// </summary>
/// <remarks>
/// This is a reusable generalized clustered graph. It is not presented as the exact
/// FourClusters adjacency matrix from Mendes et al. (2004).
/// </remarks>
public sealed class ClusteredTopology : IPsoTopology // Provide the IPsoTopology contract through ClusteredTopology.
{ // Keep the implementation and owned state for ClusteredTopology within this type.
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
        if (clusterCount <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(clusterCount)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (gatewaysPerAdjacentPair <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(gatewaysPerAdjacentPair)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        ClusterCount = clusterCount; // Set the cluster count for later work on this path.
        GatewaysPerAdjacentPair = gatewaysPerAdjacentPair; // Set the gateways per adjacent pair for later work on this path.
        IncludeSelf = includeSelf; // Set the include self for later work on this path.
    } // Complete ClusteredTopology construction after its initialization steps.

    /// <summary>The number of groups into which particles are partitioned.</summary>
    public int ClusterCount { get; } // The number of groups into which particles are partitioned.
    /// <summary>The number of gateway connections configured between neighboring clusters.</summary>
    public int GatewaysPerAdjacentPair { get; } // The number of gateway connections configured between neighboring clusters.
    /// <summary>Whether particles can appear in their own neighborhoods.</summary>
    public bool IncludeSelf { get; } // Whether particles can appear in their own neighborhoods.

    /// <summary>Gets scientific and structural topology metadata.</summary>
    public PsoTopologyDescriptor Descriptor { get; } = new() // Expose the descriptor through this member.
    { // Supply the configuration values before the constructed object is used.
        Id = "clustered-general", // Set the id for later work on this path.
        Name = "General Clustered", // Set the constructed object's name before using it.
        Aliases = new[] { "FourClusters-inspired generalized structure" }, // Set the constructed object's aliases before using it.
        Dynamics = PsoTopologyDynamics.Static, // Set the constructed object's dynamics before using it.
        IsPublishedExactVariant = false, // Set the constructed object's is published exact variant before using it.
        Notes = "Generalized clique-and-gateway topology; exact DCluster is implemented separately.", // Set the constructed object's notes before using it.
        References = new[] { PsoTopologyReferences.MendesKennedyNeves2004 } // Set the constructed object's references before using it.
    }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Constructs or rebuilds the topology for the supplied swarm state.</summary>
    public NeighborhoodGraph CreateGraph( // Constructs or rebuilds the topology for the supplied swarm state.
        PsoTopologyContext context, // Use the context carrying run state and services supplied by the caller.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Prepare the inputs and configuration assembled by CreateGraph.
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (ClusterCount > context.SwarmSize) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Cluster count cannot exceed swarm size."); // Supply this fixed value at argument 1 of ArgumentException.
        } // Continue into the operation only when the guard permits it.

        var builder = new UndirectedGraphBuilder(context.SwarmSize); // Keep the builder local to the operation that uses it below.
        List<int[]> clusters = BuildClusters(context.SwarmSize); // Keep the clusters local to the operation that uses it below.

        foreach (int[] cluster in clusters) // Process each cluster from the supplied sequence.
        { // Handle the current cluster from the input sequence.
            builder.AddClique(cluster); // Perform the add clique operation before continuing with this path.
        } // Finish the current cluster before advancing the sequence.

        if (clusters.Count > 1) // Enter this case when the value reaches the upper side of the comparison boundary.
        { // Apply the case selected by the size of the inputs or current state.
            for (int cluster = 0; cluster < clusters.Count; cluster++) // Process the indexed range using cluster to select the current entry.
            { // Process the current item selected by the cluster index.
                int next = (cluster + 1) % clusters.Count; // Keep the next local to the operation that uses it below.
                int gatewayCount = Math.Min( // Track the gateway count separately from the candidate data.
                    GatewaysPerAdjacentPair, // Use this as the first value in the min comparison.
                    Math.Min(clusters[cluster].Length, clusters[next].Length)); // Compare against this second value before choosing the min.

                for (int gateway = 0; gateway < gatewayCount; gateway++) // Process the indexed range using gateway to select the current entry.
                { // Process the current item selected by the gateway index.
                    builder.AddEdge( // Perform the add edge operation before continuing with this path.
                        clusters[cluster][gateway], // Pass the selected entry from clusters[cluster] to AddEdge.
                        clusters[next][gateway]); // Pass the selected entry from clusters[next] to AddEdge.
                } // Finish the current indexed update before advancing gateway.
            } // Finish the current indexed update before advancing cluster.
        } // Finish processing the size-dependent case.

        PsoTopologyUtilities.AddOptionalSelfLoops(builder, IncludeSelf); // Perform the add optional self loops operation before continuing with this path.
        return builder.Build(); // Return the result produced by Build directly to the caller.
    } // Finish construction before returning the requested component or value.

    private List<int[]> BuildClusters(int swarmSize) // Expose the result of build clusters through the List<int[]> contract.
    { // Prepare the local state needed to produce the result of BuildClusters.
        List<int[]> clusters = []; // Keep the clusters local to the operation that uses it below.
        int baseSize = swarmSize / ClusterCount; // Keep the base size local to the operation that uses it below.
        int remainder = swarmSize % ClusterCount; // Keep the remainder local to the operation that uses it below.
        int nextParticle = 0; // Keep the next particle local to the operation that uses it below.

        for (int cluster = 0; cluster < ClusterCount; cluster++) // Process the indexed range using cluster to select the current entry.
        { // Process the current item selected by the cluster index.
            int size = baseSize + (cluster < remainder ? 1 : 0); // Keep the size local to the operation that uses it below.
            int[] members = new int[size]; // Keep the members local to the operation that uses it below.

            for (int i = 0; i < size; i++) // Process the indexed range using i to select the current entry.
            { // Process the current item selected by the i index.
                members[i] = nextParticle++; // Store this step's value in the selected entry of members.
            } // Finish the current indexed update before advancing i.

            clusters.Add(members); // Retain the supplied entry in the destination collection.
        } // Finish the current indexed update before advancing cluster.

        return clusters; // Pass the resulting clusters back to the caller.
    } // End BuildClusters after resolving its result or failure path.
} // End the scope of the members that make up ClusteredTopology.