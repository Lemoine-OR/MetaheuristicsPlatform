using MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Graphs; // Bring the MetaheuristicsPlatform.Graphs contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class DClusterTopologyTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for DClusterTopologyTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Minimization_ReproducesRegularFourByFiveConstruction() // Verify the scenario for minimization reproduces regular four by five construction.
    { // Set up the input and exercise the contract under test.
        // p = 4 => N = 4 * 5 = 20.
        // Fitness equals particle index; minimization therefore ranks
        // 19,18,...,0 from worst to best.
        double[] fitness = Enumerable.Range(0, 20) // Compute the fitness data once for the operations that follow.
            .Select(static value => (double)value) // Project each input entry to the form consumed by the next stage.
            .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        var topology = new DClusterTopology( // Keep the topology local to the operation that uses it below.
            clusterSize: 4, // Set the cluster size input explicitly for DClusterTopology.
            includeSelf: false); // Set the include self input explicitly for DClusterTopology.

        var context = new PsoTopologyContext( // Keep the context local to the operation that uses it below.
            20, // Supply this fixed value at argument 1 of PsoTopologyContext.
            iteration: 7, // Supply the iteration value explicitly at this interface boundary.
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            currentFitness: fitness); // Pass the fitness data to PsoTopologyContext.

        NeighborhoodGraph graph = topology.CreateGraph( // Keep the graph local to the operation that uses it below.
            context, // Use the context carrying run state and services when building the requested state or component.
            new Xoshiro256StarStarRandomSource(1UL)); // Construct the value consumed as input 2 to CreateGraph.

        // Central worst cluster: 19,18,17,16 is a clique.
        Assert.True(graph.ContainsEdge(19, 18)); // Require the predicate for this scenario to hold.
        Assert.True(graph.ContainsEdge(19, 16)); // Require the predicate for this scenario to hold.
        Assert.True(graph.ContainsEdge(17, 16)); // Require the predicate for this scenario to hold.

        // Outer-cluster gateway edges:
        // central[0]->worst of outer 1 = 19->15
        // central[1]->worst of outer 2 = 18->11
        // central[2]->worst of outer 3 = 17->7
        // central[3]->worst of outer 4 = 16->3
        Assert.True(graph.ContainsEdge(19, 15)); // Require the predicate for this scenario to hold.
        Assert.True(graph.ContainsEdge(18, 11)); // Require the predicate for this scenario to hold.
        Assert.True(graph.ContainsEdge(17, 7)); // Require the predicate for this scenario to hold.
        Assert.True(graph.ContainsEdge(16, 3)); // Require the predicate for this scenario to hold.

        Assert.False(graph.ContainsEdge(19, 11)); // Require the predicate for this rejection case to be false.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void Maximization_RanksLowFitnessAsWorst() // Verify the scenario for maximization ranks low fitness as worst.
    { // Set up the input and exercise the contract under test.
        double[] fitness = Enumerable.Range(0, 20) // Compute the fitness data once for the operations that follow.
            .Select(static value => (double)value) // Project each input entry to the form consumed by the next stage.
            .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        var topology = new DClusterTopology( // Keep the topology local to the operation that uses it below.
            clusterSize: 4, // Set the cluster size input explicitly for DClusterTopology.
            includeSelf: false); // Set the include self input explicitly for DClusterTopology.

        var context = new PsoTopologyContext( // Keep the context local to the operation that uses it below.
            20, // Supply this fixed value at argument 1 of PsoTopologyContext.
            iteration: 1, // Supply the iteration value explicitly at this interface boundary.
            OptimizationSense.Maximize, // Treat higher objective values as preferable.
            currentFitness: fitness); // Pass the fitness data to PsoTopologyContext.

        NeighborhoodGraph graph = topology.CreateGraph( // Keep the graph local to the operation that uses it below.
            context, // Use the context carrying run state and services when building the requested state or component.
            new Xoshiro256StarStarRandomSource(1UL)); // Construct the value consumed as input 2 to CreateGraph.

        // Worst central cluster for maximization is 0,1,2,3.
        Assert.True(graph.ContainsEdge(0, 1)); // Require the predicate for this scenario to hold.
        Assert.True(graph.ContainsEdge(0, 4)); // Require the predicate for this scenario to hold.
        Assert.True(graph.ContainsEdge(1, 8)); // Require the predicate for this scenario to hold.
        Assert.True(graph.ContainsEdge(2, 12)); // Require the predicate for this scenario to hold.
        Assert.True(graph.ContainsEdge(3, 16)); // Require the predicate for this scenario to hold.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ExactVariant_RejectsNonRegularSwarmSize() // Verify the scenario for exact variant rejects non regular swarm size.
    { // Set up the input and exercise the contract under test.
        double[] fitness = new double[21]; // Allocate storage for the fitness data before filling its entries.

        var topology = new DClusterTopology(clusterSize: 4); // Keep the topology local to the operation that uses it below.

        var context = new PsoTopologyContext( // Keep the context local to the operation that uses it below.
            21, // Supply this fixed value at argument 1 of PsoTopologyContext.
            iteration: 0, // Supply the iteration value explicitly at this interface boundary.
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            currentFitness: fitness); // Pass the fitness data to PsoTopologyContext.

        Assert.Throws<ArgumentException>(() => // Check how the operation rejects this invalid input or state.
            topology.CreateGraph( // Supply the final input to CreateGraph before using its outcome.
                context, // Use the context carrying run state and services when building the requested state or component.
                new Xoshiro256StarStarRandomSource(1UL))); // Construct the value consumed as input 2 to CreateGraph.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void Descriptor_ContainsExactPublicationDoi() // Verify the scenario for descriptor contains exact publication doi.
    { // Set up the input and exercise the contract under test.
        var topology = new DClusterTopology(clusterSize: 4); // Keep the topology local to the operation that uses it below.

        Assert.True(topology.Descriptor.IsPublishedExactVariant); // Require the predicate for this scenario to hold.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            topology.Descriptor.References, // Supply the value or collection used by this containment assertion.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == "10.1007/s11047-014-9465-2"); // Apply Contains at this point before continuing.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for DClusterTopologyTests.