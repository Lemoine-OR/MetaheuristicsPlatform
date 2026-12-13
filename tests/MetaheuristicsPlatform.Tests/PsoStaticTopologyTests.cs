using MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Graphs;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class PsoStaticTopologyTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for PsoStaticTopologyTests together.
    private static readonly IRandomSource Random =
        new Xoshiro256StarStarRandomSource(123UL);

    [Fact] // Run this scenario once with its fixed fixture.
    public void FullyConnected_IncludesEveryParticleWhenSelfEnabled()
    { // Set up the input and exercise the contract under test.
        var topology = new FullyConnectedTopology();
        NeighborhoodGraph graph = topology.CreateGraph(
            Context(6),
            Random);

        for (int i = 0; i < 6; i++)
        { // Process the current item selected by the i index.
            Assert.Equal(6, graph.GetNeighborCount(i));
        } // Finish the current indexed update before advancing i.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void RingRadiusOne_HasLeftSelfRight()
    { // Set up the input and exercise the contract under test.
        var topology = new RingTopology(radius: 1, includeSelf: true);
        NeighborhoodGraph graph = topology.CreateGraph(
            Context(8),
            Random);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            new[] { 0, 1, 7 }, // Supply the expected value from the fixture's contract.
            graph.GetNeighbors(0).ToArray()); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void HubAndSpoke_HasExpectedNeighborhoodSizes()
    { // Set up the input and exercise the contract under test.
        var topology = new HubAndSpokeTopology(
            hubIndex: 2,
            includeSelf: true);

        NeighborhoodGraph graph = topology.CreateGraph(
            Context(6),
            Random);

        Assert.Equal(6, graph.GetNeighborCount(2));
        Assert.Equal(2, graph.GetNeighborCount(0));
        Assert.True(graph.ContainsEdge(0, 2));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void VonNeumannFourByFive_HasFourStructuralNeighbors()
    { // Set up the input and exercise the contract under test.
        var topology = new ToroidalVonNeumannTopology(
            rows: 4,
            columns: 5,
            includeSelf: true);

        NeighborhoodGraph graph = topology.CreateGraph(
            Context(20),
            Random);

        for (int i = 0; i < 20; i++)
        { // Process the current item selected by the i index.
            Assert.Equal(5, graph.GetNeighborCount(i));
        } // Finish the current indexed update before advancing i.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void RandomConnected_IsAlwaysConnected()
    { // Set up the input and exercise the contract under test.
        var topology = new RandomConnectedTopology(
            extraEdgeProbability: 0.0,
            includeSelf: false);

        NeighborhoodGraph graph = topology.CreateGraph(
            Context(30),
            new Xoshiro256StarStarRandomSource(42UL));

        GraphMetrics metrics = GraphMetricsCalculator.Compute(graph);

        Assert.Equal(1, metrics.ConnectedComponents);
        Assert.Equal(29, graph.EdgeCount);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ScaleFree_IsConnected()
    { // Set up the input and exercise the contract under test.
        var topology = new BarabasiAlbertScaleFreeTopology(
            initialCliqueSize: 3,
            edgesPerNewNode: 2,
            includeSelf: false);

        NeighborhoodGraph graph = topology.CreateGraph(
            Context(50),
            new Xoshiro256StarStarRandomSource(42UL));

        GraphMetrics metrics = GraphMetricsCalculator.Compute(graph);

        Assert.Equal(1, metrics.ConnectedComponents);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SmallWorld_PreservesNodeCountAndSelfNeighborhood()
    { // Set up the input and exercise the contract under test.
        var topology = new WattsStrogatzSmallWorldTopology(
            neighborhoodSize: 4,
            rewiringProbability: 0.25,
            includeSelf: true);

        NeighborhoodGraph graph = topology.CreateGraph(
            Context(30),
            new Xoshiro256StarStarRandomSource(42UL));

        Assert.Equal(30, graph.NodeCount);

        for (int i = 0; i < 30; i++)
        { // Process the current item selected by the i index.
            Assert.True(graph.ContainsEdge(i, i));
        } // Finish the current indexed update before advancing i.
    } // End the scenario after all assertions have been evaluated.

    private static PsoTopologyContext Context(int swarmSize) =>
        new(
            swarmSize, // Initialize the constructed value using the number of particles in the swarm.
            iteration: 0, // Supply the iteration value explicitly at this interface boundary.
            OptimizationSense.Minimize);
} // End the fixture scope for PsoStaticTopologyTests.