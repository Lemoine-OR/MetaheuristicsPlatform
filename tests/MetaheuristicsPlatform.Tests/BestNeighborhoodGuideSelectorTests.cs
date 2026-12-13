using MetaheuristicsPlatform.Algorithms.PSO.Social; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Graphs; // Bring the MetaheuristicsPlatform.Graphs contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class BestNeighborhoodGuideSelectorTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for BestNeighborhoodGuideSelectorTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Minimization_SelectsLowestPersonalBestFitness() // Verify the scenario for minimization selects lowest personal best fitness.
    { // Set up the input and exercise the contract under test.
        PsoSocialContext context = CreateContext( // Compute the context carrying run state and services once for the operations that follow.
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            new[] { 5.0, 2.0, 7.0 }); // Supply the ordered entries as one input to the enclosing operation.

        int selected = // Keep the selected local to the operation that uses it below.
            BestNeighborhoodGuideSelector.Select( // Compute selected from the inputs supplied in the following call.
                0, // Use this fixed numeric input at argument 1 of Select.
                context); // Use the context carrying run state and services when determining the next selection.

        Assert.Equal(1, selected); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void Maximization_SelectsHighestPersonalBestFitness() // Verify the scenario for maximization selects highest personal best fitness.
    { // Set up the input and exercise the contract under test.
        PsoSocialContext context = CreateContext( // Compute the context carrying run state and services once for the operations that follow.
            OptimizationSense.Maximize, // Treat higher objective values as preferable.
            new[] { 5.0, 2.0, 7.0 }); // Supply the ordered entries as one input to the enclosing operation.

        int selected = // Keep the selected local to the operation that uses it below.
            BestNeighborhoodGuideSelector.Select( // Compute selected from the inputs supplied in the following call.
                0, // Use this fixed numeric input at argument 1 of Select.
                context); // Use the context carrying run state and services when determining the next selection.

        Assert.Equal(2, selected); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    private static PsoSocialContext CreateContext( // Construct the context consumed by the caller.
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        double[] fitness) // Use the fitness data supplied by the caller.
    { // Assemble the fixture supplied by CreateContext.
        double[][] positions = // Keep the positions local to the operation that uses it below.
        { // Initialize array storage in representation order.
            new[] { 0.0 }, // Set entry 0 in the ordered data supplied by this initializer.
            new[] { 1.0 }, // Set entry 1 in the ordered data supplied by this initializer.
            new[] { 2.0 } // Set entry 2 in the ordered data supplied by this initializer.
        }; // Complete the ordered fixture data before the next operation.

        double[][] personalBest = // Keep the personal best local to the operation that uses it below.
        { // Initialize array storage in representation order.
            new[] { 0.0 }, // Set entry 0 in the ordered data supplied by this initializer.
            new[] { 1.0 }, // Set entry 1 in the ordered data supplied by this initializer.
            new[] { 2.0 } // Set entry 2 in the ordered data supplied by this initializer.
        }; // Complete the ordered fixture data before the next operation.

        var topology = // Keep the topology local to the operation that uses it below.
            new FullyConnectedTopology( // Construct the value used for topology before invoking its consumers.
                includeSelf: true); // Set the include self input explicitly for FullyConnectedTopology.

        NeighborhoodGraph graph = // Keep the graph local to the operation that uses it below.
            topology.CreateGraph( // Compute graph from the inputs supplied in the following call.
                new PsoTopologyContext( // Construct the value consumed as input 1 to CreateGraph.
                    3, // Supply this fixed value at argument 1 of PsoTopologyContext.
                    0, // Supply this fixed value at argument 2 of PsoTopologyContext.
                    sense), // Pass the objective direction to PsoTopologyContext.
                new Xoshiro256StarStarRandomSource(1UL)); // Construct the value consumed as input 2 to CreateGraph.

        return new PsoSocialContext( // Package this path's result using PsoSocialContext.
            positions, // Pass the particle coordinates to PsoSocialContext.
            personalBest, // Pass the particle's historical best state to PsoSocialContext.
            fitness, // Pass the fitness data to PsoSocialContext.
            graph, // Supply graph as input 4 to PsoSocialContext.
            sense); // Pass the objective direction to PsoSocialContext.
    } // Keep fixture construction outside the assertions so the test can focus on the outcome.
} // End the fixture scope for BestNeighborhoodGuideSelectorTests.