using MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Graphs; // Bring the MetaheuristicsPlatform.Graphs contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class PsoStaticTopologyTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for PsoStaticTopologyTests together.
    private static readonly IRandomSource Random = // Retain the fixture's random for use across its operations.
        new Xoshiro256StarStarRandomSource(123UL); // Construct the value used for random before invoking its consumers.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FullyConnected_IncludesEveryParticleWhenSelfEnabled() // Verify the scenario for fully connected includes every particle when self enabled.
    { // Set up the input and exercise the contract under test.
        var topology = new FullyConnectedTopology(); // Keep the topology local to the operation that uses it below.
        NeighborhoodGraph graph = topology.CreateGraph( // Keep the graph local to the operation that uses it below.
            Context(6), // Use the value computed by Context as an input to CreateGraph.
            Random); // Carry the computed random into CreateGraph.

        for (int i = 0; i < 6; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            Assert.Equal(6, graph.GetNeighborCount(i)); // Compare the observed result with the fixture's expectation.
        } // Finish the current indexed update before advancing i.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void RingRadiusOne_HasLeftSelfRight() // Verify the scenario for ring radius one has left self right.
    { // Set up the input and exercise the contract under test.
        var topology = new RingTopology(radius: 1, includeSelf: true); // Keep the topology local to the operation that uses it below.
        NeighborhoodGraph graph = topology.CreateGraph( // Keep the graph local to the operation that uses it below.
            Context(8), // Use the value computed by Context as an input to CreateGraph.
            Random); // Carry the computed random into CreateGraph.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            new[] { 0, 1, 7 }, // Supply the expected value from the fixture's contract.
            graph.GetNeighbors(0).ToArray()); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void HubAndSpoke_HasExpectedNeighborhoodSizes() // Verify the scenario for hub and spoke has expected neighborhood sizes.
    { // Set up the input and exercise the contract under test.
        var topology = new HubAndSpokeTopology( // Keep the topology local to the operation that uses it below.
            hubIndex: 2, // Set the hub index input explicitly for HubAndSpokeTopology.
            includeSelf: true); // Set the include self input explicitly for HubAndSpokeTopology.

        NeighborhoodGraph graph = topology.CreateGraph( // Keep the graph local to the operation that uses it below.
            Context(6), // Use the value computed by Context as an input to CreateGraph.
            Random); // Carry the computed random into CreateGraph.

        Assert.Equal(6, graph.GetNeighborCount(2)); // Compare the observed result with the fixture's expectation.
        Assert.Equal(2, graph.GetNeighborCount(0)); // Compare the observed result with the fixture's expectation.
        Assert.True(graph.ContainsEdge(0, 2)); // Require the predicate for this scenario to hold.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void VonNeumannFourByFive_HasFourStructuralNeighbors() // Verify the scenario for von neumann four by five has four structural neighbors.
    { // Set up the input and exercise the contract under test.
        var topology = new ToroidalVonNeumannTopology( // Keep the topology local to the operation that uses it below.
            rows: 4, // Set the rows input explicitly for ToroidalVonNeumannTopology.
            columns: 5, // Set the columns input explicitly for ToroidalVonNeumannTopology.
            includeSelf: true); // Set the include self input explicitly for ToroidalVonNeumannTopology.

        NeighborhoodGraph graph = topology.CreateGraph( // Keep the graph local to the operation that uses it below.
            Context(20), // Use the value computed by Context as an input to CreateGraph.
            Random); // Carry the computed random into CreateGraph.

        for (int i = 0; i < 20; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            Assert.Equal(5, graph.GetNeighborCount(i)); // Compare the observed result with the fixture's expectation.
        } // Finish the current indexed update before advancing i.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void RandomConnected_IsAlwaysConnected() // Verify the scenario for random connected is always connected.
    { // Set up the input and exercise the contract under test.
        var topology = new RandomConnectedTopology( // Keep the topology local to the operation that uses it below.
            extraEdgeProbability: 0.0, // Set the extra edge probability input explicitly for RandomConnectedTopology.
            includeSelf: false); // Set the include self input explicitly for RandomConnectedTopology.

        NeighborhoodGraph graph = topology.CreateGraph( // Keep the graph local to the operation that uses it below.
            Context(30), // Use the value computed by Context as an input to CreateGraph.
            new Xoshiro256StarStarRandomSource(42UL)); // Construct the value consumed as input 2 to CreateGraph.

        GraphMetrics metrics = GraphMetricsCalculator.Compute(graph); // Keep the metrics local to the operation that uses it below.

        Assert.Equal(1, metrics.ConnectedComponents); // Compare the observed result with the fixture's expectation.
        Assert.Equal(29, graph.EdgeCount); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ScaleFree_IsConnected() // Verify the scenario for scale free is connected.
    { // Set up the input and exercise the contract under test.
        var topology = new BarabasiAlbertScaleFreeTopology( // Keep the topology local to the operation that uses it below.
            initialCliqueSize: 3, // Set the initial clique size input explicitly for BarabasiAlbertScaleFreeTopology.
            edgesPerNewNode: 2, // Set the edges per new node input explicitly for BarabasiAlbertScaleFreeTopology.
            includeSelf: false); // Set the include self input explicitly for BarabasiAlbertScaleFreeTopology.

        NeighborhoodGraph graph = topology.CreateGraph( // Keep the graph local to the operation that uses it below.
            Context(50), // Use the value computed by Context as an input to CreateGraph.
            new Xoshiro256StarStarRandomSource(42UL)); // Construct the value consumed as input 2 to CreateGraph.

        GraphMetrics metrics = GraphMetricsCalculator.Compute(graph); // Keep the metrics local to the operation that uses it below.

        Assert.Equal(1, metrics.ConnectedComponents); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SmallWorld_PreservesNodeCountAndSelfNeighborhood() // Verify the scenario for small world preserves node count and self neighborhood.
    { // Set up the input and exercise the contract under test.
        var topology = new WattsStrogatzSmallWorldTopology( // Keep the topology local to the operation that uses it below.
            neighborhoodSize: 4, // Set the neighborhood size input explicitly for WattsStrogatzSmallWorldTopology.
            rewiringProbability: 0.25, // Set the rewiring probability input explicitly for WattsStrogatzSmallWorldTopology.
            includeSelf: true); // Set the include self input explicitly for WattsStrogatzSmallWorldTopology.

        NeighborhoodGraph graph = topology.CreateGraph( // Keep the graph local to the operation that uses it below.
            Context(30), // Use the value computed by Context as an input to CreateGraph.
            new Xoshiro256StarStarRandomSource(42UL)); // Construct the value consumed as input 2 to CreateGraph.

        Assert.Equal(30, graph.NodeCount); // Compare the observed result with the fixture's expectation.

        for (int i = 0; i < 30; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            Assert.True(graph.ContainsEdge(i, i)); // Require the predicate for this scenario to hold.
        } // Finish the current indexed update before advancing i.
    } // End the scenario after all assertions have been evaluated.

    private static PsoTopologyContext Context(int swarmSize) => // Expose the result of context through the PsoTopologyContext contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            swarmSize, // Initialize the constructed value using the number of particles in the swarm.
            iteration: 0, // Supply the iteration value explicitly at this interface boundary.
            OptimizationSense.Minimize); // Read the minimize value for the enclosing constructor.
} // End the fixture scope for PsoStaticTopologyTests.