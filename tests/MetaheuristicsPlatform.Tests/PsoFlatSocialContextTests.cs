using MetaheuristicsPlatform.Algorithms.PSO.Social; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.State; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Graphs;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class PsoFlatSocialContextTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for PsoFlatSocialContextTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void FlatContext_ReadsParticleMajorBuffersWithoutCopy()
    { // Set up the input and exercise the contract under test.
        var buffers =
            new PsoSwarmBuffers(3, 2);

        buffers.GetPosition(1)
            .CopyFrom(new[] { 4.0, 5.0 });

        buffers.GetPersonalBestPosition(2)
            .CopyFrom(new[] { 8.0, 9.0 });

        buffers.PersonalBestFitness[0] = 3.0;
        buffers.PersonalBestFitness[1] = 2.0;
        buffers.PersonalBestFitness[2] = 1.0;

        var topology =
            new FullyConnectedTopology();

        NeighborhoodGraph graph =
            topology.CreateGraph(
                new PsoTopologyContext(
                    3,
                    0,
                    OptimizationSense.Minimize),
                new Xoshiro256StarStarRandomSource(1UL));

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new PsoSocialContext(
                buffers.Positions,
                buffers.PersonalBestPositions,
                buffers.PersonalBestFitness,
                buffers.SwarmSize,
                buffers.Dimension, // Pass the number of decision coordinates to PsoSocialContext.
                graph,
                OptimizationSense.Minimize);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            new[] { 4.0, 5.0 }, // Supply the expected value from the fixture's contract.
            context.GetPosition(1).ToArray()); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            new[] { 8.0, 9.0 }, // Supply the expected value from the fixture's contract.
            context.GetPersonalBestPosition(2).ToArray()); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for PsoFlatSocialContextTests.

internal static class SpanTestExtensions
{ // Keep scenario setup and checks for SpanTestExtensions together.
    public static void CopyFrom(
        this Span<double> destination,
        ReadOnlySpan<double> source) =>
        source.CopyTo(destination);
} // End the fixture scope for SpanTestExtensions.