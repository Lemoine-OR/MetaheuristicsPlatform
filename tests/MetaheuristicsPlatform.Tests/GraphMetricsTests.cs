using MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Graphs; // Bring the MetaheuristicsPlatform.Graphs contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class GraphMetricsTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for GraphMetricsTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void FullyConnectedGraph_HasExpectedMetrics()
    { // Set up the input and exercise the contract under test.
        var topology = new FullyConnectedTopology(includeSelf: true);
        var context = new PsoTopologyContext(
            5, // Supply this fixed value at argument 1 of PsoTopologyContext.
            0, // Supply this fixed value at argument 2 of PsoTopologyContext.
            OptimizationSense.Minimize); // Read the minimize value for PsoTopologyContext.

        NeighborhoodGraph graph = topology.CreateGraph(
            context, // Use the context carrying run state and services when building the requested state or component.
            new Xoshiro256StarStarRandomSource(1UL)); // Construct the value consumed as input 2 to CreateGraph.

        GraphMetrics metrics = GraphMetricsCalculator.Compute(graph);

        Assert.Equal(1, metrics.ConnectedComponents); // Compare the observed result with the fixture's expectation.
        Assert.Equal(4, metrics.MinimumDegree); // Compare the observed result with the fixture's expectation.
        Assert.Equal(4, metrics.MaximumDegree); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1.0, metrics.Density, 12); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1, metrics.Diameter); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1.0, metrics.AveragePathLength, 12); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1.0, metrics.AverageClusteringCoefficient, 12); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for GraphMetricsTests.