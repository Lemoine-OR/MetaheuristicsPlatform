using MetaheuristicsPlatform.Graphs; // Bring the MetaheuristicsPlatform.Graphs contracts into scope for this file.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class NeighborhoodGraphTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for NeighborhoodGraphTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Builder_CreatesSortedSymmetricNeighborhoods() // Verify the scenario for builder creates sorted symmetric neighborhoods.
    { // Set up the input and exercise the contract under test.
        var builder = new UndirectedGraphBuilder(4); // Keep the builder local to the operation that uses it below.
        builder.AddEdge(0, 3); // Perform the add edge operation before continuing with this path.
        builder.AddEdge(0, 1); // Perform the add edge operation before continuing with this path.
        builder.AddEdge(0, 1); // Perform the add edge operation before continuing with this path.
        builder.AddEdge(2, 2); // Perform the add edge operation before continuing with this path.

        NeighborhoodGraph graph = builder.Build(); // Keep the graph local to the operation that uses it below.

        Assert.Equal(new[] { 1, 3 }, graph.GetNeighbors(0).ToArray()); // Compare the observed result with the fixture's expectation.
        Assert.Equal(new[] { 0 }, graph.GetNeighbors(1).ToArray()); // Compare the observed result with the fixture's expectation.
        Assert.Equal(new[] { 2 }, graph.GetNeighbors(2).ToArray()); // Compare the observed result with the fixture's expectation.
        Assert.Equal(new[] { 0 }, graph.GetNeighbors(3).ToArray()); // Compare the observed result with the fixture's expectation.
        Assert.Equal(3, graph.EdgeCount); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1, graph.SelfLoopCount); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for NeighborhoodGraphTests.