using MetaheuristicsPlatform.Algorithms.PSO.Social; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Graphs;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class PsoSocialContextTests
{ // Keep scenario setup and checks for PsoSocialContextTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Context_RejectsInconsistentDimensions()
    { // Set up the input and exercise the contract under test.
        double[][] positions =
        {
            new[] { 0.0, 0.0 },
            new[] { 1.0 }
        };

        double[][] personalBest =
        {
            new[] { 0.0, 0.0 },
            new[] { 1.0, 1.0 }
        };

        var topology =
            new FullyConnectedTopology();

        NeighborhoodGraph graph =
            topology.CreateGraph(
                new PsoTopologyContext(
                    2,
                    0,
                    OptimizationSense.Minimize),
                new Xoshiro256StarStarRandomSource(1UL));

        Assert.Throws<ArgumentException>(() =>
            new PsoSocialContext(
                positions,
                personalBest,
                new[] { 1.0, 2.0 },
                graph,
                OptimizationSense.Minimize));
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for PsoSocialContextTests.