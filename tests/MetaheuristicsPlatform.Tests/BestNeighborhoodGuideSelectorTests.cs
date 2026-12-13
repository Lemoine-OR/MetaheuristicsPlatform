using MetaheuristicsPlatform.Algorithms.PSO.Social; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Graphs;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class BestNeighborhoodGuideSelectorTests
{ // Keep scenario setup and checks for BestNeighborhoodGuideSelectorTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Minimization_SelectsLowestPersonalBestFitness()
    { // Set up the input and exercise the contract under test.
        PsoSocialContext context = CreateContext(
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            new[] { 5.0, 2.0, 7.0 });

        int selected =
            BestNeighborhoodGuideSelector.Select(
                0,
                context);

        Assert.Equal(1, selected);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void Maximization_SelectsHighestPersonalBestFitness()
    { // Set up the input and exercise the contract under test.
        PsoSocialContext context = CreateContext(
            OptimizationSense.Maximize, // Treat higher objective values as preferable.
            new[] { 5.0, 2.0, 7.0 });

        int selected =
            BestNeighborhoodGuideSelector.Select(
                0,
                context);

        Assert.Equal(2, selected);
    } // End the scenario after all assertions have been evaluated.

    private static PsoSocialContext CreateContext(
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        double[] fitness)
    { // Assemble the fixture supplied by CreateContext.
        double[][] positions =
        {
            new[] { 0.0 },
            new[] { 1.0 },
            new[] { 2.0 }
        };

        double[][] personalBest =
        {
            new[] { 0.0 },
            new[] { 1.0 },
            new[] { 2.0 }
        };

        var topology =
            new FullyConnectedTopology(
                includeSelf: true);

        NeighborhoodGraph graph =
            topology.CreateGraph(
                new PsoTopologyContext(
                    3,
                    0,
                    sense),
                new Xoshiro256StarStarRandomSource(1UL));

        return new PsoSocialContext(
            positions,
            personalBest,
            fitness,
            graph,
            sense);
    } // Keep fixture construction outside the assertions so the test can focus on the outcome.
} // End the fixture scope for BestNeighborhoodGuideSelectorTests.