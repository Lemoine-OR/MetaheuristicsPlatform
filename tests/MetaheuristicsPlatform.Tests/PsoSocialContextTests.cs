using MetaheuristicsPlatform.Algorithms.PSO.Social; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Graphs; // Bring the MetaheuristicsPlatform.Graphs contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class PsoSocialContextTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for PsoSocialContextTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Context_RejectsInconsistentDimensions() // Verify the scenario for context rejects inconsistent dimensions.
    { // Set up the input and exercise the contract under test.
        double[][] positions = // Keep the positions local to the operation that uses it below.
        { // Initialize array storage in representation order.
            new[] { 0.0, 0.0 }, // Set entry 0 in the ordered data supplied by this initializer.
            new[] { 1.0 } // Set entry 1 in the ordered data supplied by this initializer.
        }; // Complete the ordered fixture data before the next operation.

        double[][] personalBest = // Keep the personal best local to the operation that uses it below.
        { // Initialize array storage in representation order.
            new[] { 0.0, 0.0 }, // Set entry 0 in the ordered data supplied by this initializer.
            new[] { 1.0, 1.0 } // Set entry 1 in the ordered data supplied by this initializer.
        }; // Complete the ordered fixture data before the next operation.

        var topology = // Keep the topology local to the operation that uses it below.
            new FullyConnectedTopology(); // Construct the value used for topology before invoking its consumers.

        NeighborhoodGraph graph = // Keep the graph local to the operation that uses it below.
            topology.CreateGraph( // Compute graph from the inputs supplied in the following call.
                new PsoTopologyContext( // Construct the value consumed as input 1 to CreateGraph.
                    2, // Supply this fixed value at argument 1 of PsoTopologyContext.
                    0, // Supply this fixed value at argument 2 of PsoTopologyContext.
                    OptimizationSense.Minimize), // Read the minimize value for PsoTopologyContext.
                new Xoshiro256StarStarRandomSource(1UL)); // Construct the value consumed as input 2 to CreateGraph.

        Assert.Throws<ArgumentException>(() => // Check how the operation rejects this invalid input or state.
            new PsoSocialContext( // Construct the PsoSocialContext value consumed at this point.
                positions, // Pass the particle coordinates to PsoSocialContext.
                personalBest, // Pass the particle's historical best state to PsoSocialContext.
                new[] { 1.0, 2.0 }, // Supply the ordered entries as one input to the enclosing operation.
                graph, // Supply graph as input 4 to PsoSocialContext.
                OptimizationSense.Minimize)); // Read the minimize value for PsoSocialContext.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for PsoSocialContextTests.