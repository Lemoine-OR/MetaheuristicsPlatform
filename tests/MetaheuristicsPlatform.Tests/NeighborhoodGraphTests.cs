using MetaheuristicsPlatform.Graphs;

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class NeighborhoodGraphTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for NeighborhoodGraphTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Builder_CreatesSortedSymmetricNeighborhoods()
    { // Set up the input and exercise the contract under test.
        var builder = new UndirectedGraphBuilder(4);
        builder.AddEdge(0, 3);
        builder.AddEdge(0, 1);
        builder.AddEdge(0, 1);
        builder.AddEdge(2, 2);

        NeighborhoodGraph graph = builder.Build();

        Assert.Equal(new[] { 1, 3 }, graph.GetNeighbors(0).ToArray());
        Assert.Equal(new[] { 0 }, graph.GetNeighbors(1).ToArray());
        Assert.Equal(new[] { 2 }, graph.GetNeighbors(2).ToArray());
        Assert.Equal(new[] { 0 }, graph.GetNeighbors(3).ToArray());
        Assert.Equal(3, graph.EdgeCount);
        Assert.Equal(1, graph.SelfLoopCount);
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for NeighborhoodGraphTests.