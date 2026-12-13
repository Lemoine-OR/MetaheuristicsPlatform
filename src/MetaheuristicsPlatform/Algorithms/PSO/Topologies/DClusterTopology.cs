using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Graphs; // Bring the MetaheuristicsPlatform.Graphs contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Topologies namespace.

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
public sealed class DClusterTopology : IPsoTopology // Provide the IPsoTopology contract through DClusterTopology.
{ // Keep the implementation and owned state for DClusterTopology within this type.
    /// <summary>Creates the communication topology with the supplied structure.</summary>
    /// <param name="clusterSize">Configured cluster size for the topology.</param>
    /// <param name="includeSelf">Whether particles can appear in their own neighborhoods.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public DClusterTopology( // Creates the communication topology with the supplied structure.
        int clusterSize, // Configured cluster size for the topology.
        bool includeSelf = true) // Whether particles can appear in their own neighborhoods.
    { // Establish the initial state of DClusterTopology.
        if (clusterSize <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(clusterSize)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        ClusterSize = clusterSize; // Set the cluster size for later work on this path.
        IncludeSelf = includeSelf; // Set the include self for later work on this path.
    } // Complete DClusterTopology construction after its initialization steps.

    /// <summary>The configured size of a D-cluster.</summary>
    public int ClusterSize { get; } // The configured size of a D-cluster.
    /// <summary>Whether particles can appear in their own neighborhoods.</summary>
    public bool IncludeSelf { get; } // Whether particles can appear in their own neighborhoods.

    /// <summary>Gets scientific and structural topology metadata.</summary>
    public PsoTopologyDescriptor Descriptor { get; } = new() // Expose the descriptor through this member.
    { // Supply the configuration values before the constructed object is used.
        Id = "dcluster-exact", // Set the id for later work on this path.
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

        if (!context.HasCurrentFitness) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "DCluster requires current fitness values."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        int expectedSwarmSize = // Keep the expected swarm size local to the operation that uses it below.
            checked(ClusterSize * (ClusterSize + 1)); // Provide the initial value for the expected swarm size.

        if (context.SwarmSize != expectedSwarmSize) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                $"Exact DCluster with cluster size {ClusterSize} requires swarm size " + // Include this value in the accumulated sum.
                $"{expectedSwarmSize} = p(p+1), but received {context.SwarmSize}."); // Include this value in the accumulated sum.
        } // Continue into the operation only when the guard permits it.

        int[] ranked = Enumerable.Range( // Keep the ranked local to the operation that uses it below.
            0, // Use this fixed numeric input at argument 1 of Range.
            context.SwarmSize).ToArray(); // Use context's swarm size as an input to Range.

        Array.Sort( // Order the supplied entries before the next selection or lookup.
            ranked, // Supply ranked as input 1 to Sort.
            (first, second) => CompareWorstFirst( // Provide the callback that supplies this argument's behavior when invoked.
                context, // Use the context carrying run state and services as an input to the comparison.
                first, // Supply first as input 2 to CompareWorstFirst.
                second)); // Supply second as input 3 to CompareWorstFirst.

        var builder = // Keep the builder local to the operation that uses it below.
            new UndirectedGraphBuilder(context.SwarmSize); // Construct the value used for builder before invoking its consumers.

        int numberOfClusters = ClusterSize + 1; // Keep the number of clusters local to the operation that uses it below.

        for (int cluster = 0; // Process the indexed range using cluster to select the current entry.
             cluster < numberOfClusters; // Keep this pass within the range ending at numberOfClusters.
             cluster++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the cluster index.
            ReadOnlySpan<int> members = // Keep the members local to the operation that uses it below.
                ranked.AsSpan( // Compute members from the inputs supplied in the following call.
                    cluster * ClusterSize, // Use the scaled result as input 1 to AsSpan.
                    ClusterSize); // Use the current cluster size for AsSpan.

            builder.AddClique(members); // Perform the add clique operation before continuing with this path.
        } // Finish the current indexed update before advancing cluster.

        // The first ranked cluster is the central (worst) cluster.
        // Each central particle is linked to the worst member (first ranked
        // member) of one distinct outer cluster.
        for (int outer = 1; // Process the indexed range using outer to select the current entry.
             outer < numberOfClusters; // Keep this pass within the range ending at numberOfClusters.
             outer++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the outer index.
            int centralParticle = ranked[outer - 1]; // Keep the central particle local to the operation that uses it below.
            int outerWorstParticle = // Keep the outer worst particle local to the operation that uses it below.
                ranked[outer * ClusterSize]; // Provide the initial value for the outer worst particle.

            builder.AddEdge( // Perform the add edge operation before continuing with this path.
                centralParticle, // Supply centralParticle as input 1 to AddEdge.
                outerWorstParticle); // Supply outerWorstParticle as input 2 to AddEdge.
        } // Finish the current indexed update before advancing outer.

        PsoTopologyUtilities.AddOptionalSelfLoops( // Perform the add optional self loops operation before continuing with this path.
            builder, // Supply builder as input 1 to AddOptionalSelfLoops.
            IncludeSelf); // Supply IncludeSelf as input 2 to AddOptionalSelfLoops.

        return builder.Build(); // Return the result produced by Build directly to the caller.
    } // Finish construction before returning the requested component or value.

    private static int CompareWorstFirst( // Expose the result of compare worst first through the int contract.
        PsoTopologyContext context, // Use the context carrying run state and services supplied by the caller.
        int first, // Receive the first through the int contract.
        int second) // Receive the second through the int contract.
    { // Prepare the local state needed to produce the result of CompareWorstFirst.
        double firstFitness = // Keep the first fitness local to the operation that uses it below.
            context.GetCurrentFitness(first); // Use the result of GetCurrentFitness as the first fitness for subsequent work.

        double secondFitness = // Keep the second fitness local to the operation that uses it below.
            context.GetCurrentFitness(second); // Use the result of GetCurrentFitness as the second fitness for subsequent work.

        bool firstNaN = double.IsNaN(firstFitness); // Keep the first na n local to the operation that uses it below.
        bool secondNaN = double.IsNaN(secondFitness); // Keep the second na n local to the operation that uses it below.

        if (firstNaN || secondNaN) // Take this branch when any of the stated alternatives holds.
        { // Keep the work that depends on this condition within the guarded path.
            if (firstNaN && secondNaN) // Require all the stated predicates before taking this branch.
            { // Resolve this case immediately instead of running the rest of the operation.
                return first.CompareTo(second); // Return the result produced by CompareTo directly to the caller.
            } // Continue into the remaining work only when this early-return condition does not hold.

            return firstNaN ? -1 : 1; // Choose the caller-visible result according to the condition below.
        } // Rejoin the enclosing operation after handling this condition.

        int comparison = // Keep the comparison local to the operation that uses it below.
            firstFitness.CompareTo(secondFitness); // Use the result of CompareTo as the comparison for subsequent work.

        // Worst first:
        // - minimization: largest objective first => reverse ascending compare
        // - maximization: smallest objective first => ordinary ascending compare
        if (context.Sense == OptimizationSense.Minimize) // Apply the case that requires these values to match.
        { // Keep the work that depends on this condition within the guarded path.
            comparison = -comparison; // Set the comparison for later work on this path.
        } // Rejoin the enclosing operation after handling this condition.

        return comparison != 0 // Choose the caller-visible result according to the condition below.
            ? comparison // Use this value when the preceding condition holds.
            : first.CompareTo(second); // Use this alternative when the preceding condition fails.
    } // End CompareWorstFirst after resolving its result or failure path.
} // End the scope of the members that make up DClusterTopology.