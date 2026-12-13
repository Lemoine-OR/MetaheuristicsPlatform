using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Graphs;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.PSO.Topologies;

/// <summary>
/// Exact regular DCluster topology proposed by El Dor et al.
/// The topology is rebuilt from current-fitness ranking.
/// </summary>
/// <remarks>
/// Reference:
/// A. El Dor, D. Lemoine, M. Clerc, P. Siarry, L. Deroussi, M. Gourgand,
/// "Dynamic cluster in particle swarm optimization algorithm",
/// Natural Computing 14(4), 655-672, 2015.
/// DOI: 10.1007/s11047-014-9465-2.
///
/// For cluster size p, the regular published construction uses p+1 clusters and
/// therefore requires swarm size N = p(p+1).
///
/// Particles are ranked from worst current fitness to best current fitness.
/// Contiguous groups of p ranked particles form cliques.
/// The first/worst group is the central cluster.
/// Its j-th particle is connected to the worst particle of outer cluster j.
/// </remarks>
public sealed class DClusterTopology : IPsoTopology
{ // Keep the implementation and owned state for DClusterTopology within this type.
    /// <summary>Creates the communication topology with the supplied structure.</summary>
    /// <param name="clusterSize">Configured cluster size for the topology.</param>
    /// <param name="includeSelf">Whether particles can appear in their own neighborhoods.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public DClusterTopology( // Creates the communication topology with the supplied structure.
        int clusterSize, // Configured cluster size for the topology.
        bool includeSelf = true) // Whether particles can appear in their own neighborhoods.
    { // Establish the initial state of DClusterTopology.
        if (clusterSize <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(clusterSize));
        } // Continue into the operation only when the guard permits it.

        ClusterSize = clusterSize;
        IncludeSelf = includeSelf;
    } // Complete DClusterTopology construction after its initialization steps.

    /// <summary>The configured size of a D-cluster.</summary>
    public int ClusterSize { get; } // The configured size of a D-cluster.
    /// <summary>Whether particles can appear in their own neighborhoods.</summary>
    public bool IncludeSelf { get; } // Whether particles can appear in their own neighborhoods.

    /// <summary>Gets scientific and structural topology metadata.</summary>
    public PsoTopologyDescriptor Descriptor { get; } = new()
    { // Supply the configuration values before the constructed object is used.
        Id = "dcluster-exact",
        Name = "DCluster", // Set the constructed object's name before using it.
        Aliases = new[] { "Dynamic Cluster" }, // Set the constructed object's aliases before using it.
        Dynamics = PsoTopologyDynamics.FitnessDynamic, // Set the constructed object's dynamics before using it.
        RequiredData = PsoTopologyRequiredData.CurrentFitness, // Set the constructed object's required data before using it.
        IsPublishedExactVariant = true, // Set the constructed object's is published exact variant before using it.
        Notes = "Exact regular construction. Swarm size must satisfy N = p(p+1), where p is cluster size.", // Set the constructed object's notes before using it.
        References = new[] { PsoTopologyReferences.ElDorEtAl2015 } // Set the constructed object's references before using it.
    }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Constructs or rebuilds the topology for the supplied swarm state.</summary>
    public NeighborhoodGraph CreateGraph( // Constructs or rebuilds the topology for the supplied swarm state.
        PsoTopologyContext context, // Use the context carrying run state and services supplied by the caller.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Prepare the inputs and configuration assembled by CreateGraph.
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (!context.HasCurrentFitness)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "DCluster requires current fitness values.");
        } // Continue into the operation only when the guard permits it.

        int expectedSwarmSize =
            checked(ClusterSize * (ClusterSize + 1));

        if (context.SwarmSize != expectedSwarmSize)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                $"Exact DCluster with cluster size {ClusterSize} requires swarm size " +
                $"{expectedSwarmSize} = p(p+1), but received {context.SwarmSize}.");
        } // Continue into the operation only when the guard permits it.

        int[] ranked = Enumerable.Range(
            0,
            context.SwarmSize).ToArray();

        Array.Sort(
            ranked,
            (first, second) => CompareWorstFirst(
                context, // Use the context carrying run state and services as an input to the comparison.
                first,
                second));

        var builder =
            new UndirectedGraphBuilder(context.SwarmSize); // Construct the value used for builder before invoking its consumers.

        int numberOfClusters = ClusterSize + 1;

        for (int cluster = 0;
             cluster < numberOfClusters; // Keep this pass within the range ending at numberOfClusters.
             cluster++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the cluster index.
            ReadOnlySpan<int> members =
                ranked.AsSpan( // Compute members from the inputs supplied in the following call.
                    cluster * ClusterSize,
                    ClusterSize); // Use the current cluster size for AsSpan.

            builder.AddClique(members);
        } // Finish the current indexed update before advancing cluster.

        // The first ranked cluster is the central (worst) cluster.
        // Each central particle is linked to the worst member (first ranked
        // member) of one distinct outer cluster.
        for (int outer = 1;
             outer < numberOfClusters; // Keep this pass within the range ending at numberOfClusters.
             outer++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the outer index.
            int centralParticle = ranked[outer - 1];
            int outerWorstParticle =
                ranked[outer * ClusterSize];

            builder.AddEdge(
                centralParticle,
                outerWorstParticle);
        } // Finish the current indexed update before advancing outer.

        PsoTopologyUtilities.AddOptionalSelfLoops(
            builder,
            IncludeSelf);

        return builder.Build();
    } // Finish construction before returning the requested component or value.

    private static int CompareWorstFirst(
        PsoTopologyContext context, // Use the context carrying run state and services supplied by the caller.
        int first,
        int second)
    { // Prepare the local state needed to produce the result of CompareWorstFirst.
        double firstFitness =
            context.GetCurrentFitness(first);

        double secondFitness =
            context.GetCurrentFitness(second);

        bool firstNaN = double.IsNaN(firstFitness);
        bool secondNaN = double.IsNaN(secondFitness);

        if (firstNaN || secondNaN)
        {
            if (firstNaN && secondNaN)
            {
                return first.CompareTo(second);
            }

            return firstNaN ? -1 : 1; // Choose the caller-visible result according to the condition below.
        }

        int comparison =
            firstFitness.CompareTo(secondFitness);

        // Worst first:
        // - minimization: largest objective first => reverse ascending compare
        // - maximization: smallest objective first => ordinary ascending compare
        if (context.Sense == OptimizationSense.Minimize)
        {
            comparison = -comparison;
        }

        return comparison != 0 // Choose the caller-visible result according to the condition below.
            ? comparison
            : first.CompareTo(second);
    } // End CompareWorstFirst after resolving its result or failure path.
} // End the scope of the members that make up DClusterTopology.