using MetaheuristicsPlatform.Algorithms.PSO.Social; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.State; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Graphs; // Bring the MetaheuristicsPlatform.Graphs contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class PsoFlatSocialContextTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for PsoFlatSocialContextTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void FlatContext_ReadsParticleMajorBuffersWithoutCopy() // Verify the scenario for flat context reads particle major buffers without copy.
    { // Set up the input and exercise the contract under test.
        var buffers = // Keep the buffers local to the operation that uses it below.
            new PsoSwarmBuffers(3, 2); // Construct the value used for the search workspace before invoking its consumers.

        buffers.GetPosition(1) // Access the selected particle's live coordinate storage.
            .CopyFrom(new[] { 4.0, 5.0 }); // Read or invoke the copy from member on the value produced above.

        buffers.GetPersonalBestPosition(2) // Supply the final input to GetPersonalBestPosition before using its outcome.
            .CopyFrom(new[] { 8.0, 9.0 }); // Read or invoke the copy from member on the value produced above.

        buffers.PersonalBestFitness[0] = 3.0; // Store this step's value in the selected entry of buffers.PersonalBestFitness.
        buffers.PersonalBestFitness[1] = 2.0; // Store this step's value in the selected entry of buffers.PersonalBestFitness.
        buffers.PersonalBestFitness[2] = 1.0; // Store this step's value in the selected entry of buffers.PersonalBestFitness.

        var topology = // Keep the topology local to the operation that uses it below.
            new FullyConnectedTopology(); // Construct the value used for topology before invoking its consumers.

        NeighborhoodGraph graph = // Keep the graph local to the operation that uses it below.
            topology.CreateGraph( // Compute graph from the inputs supplied in the following call.
                new PsoTopologyContext( // Construct the value consumed as input 1 to CreateGraph.
                    3, // Supply this fixed value at argument 1 of PsoTopologyContext.
                    0, // Supply this fixed value at argument 2 of PsoTopologyContext.
                    OptimizationSense.Minimize), // Read the minimize value for PsoTopologyContext.
                new Xoshiro256StarStarRandomSource(1UL)); // Construct the value consumed as input 2 to CreateGraph.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new PsoSocialContext( // Construct the value used for the context carrying run state and services before invoking its consumers.
                buffers.Positions, // Read the positions value for PsoSocialContext.
                buffers.PersonalBestPositions, // Read the personal best positions value for PsoSocialContext.
                buffers.PersonalBestFitness, // Read the personal best fitness value for PsoSocialContext.
                buffers.SwarmSize, // Read the swarm size value for PsoSocialContext.
                buffers.Dimension, // Pass the number of decision coordinates to PsoSocialContext.
                graph, // Supply graph as input 6 to PsoSocialContext.
                OptimizationSense.Minimize); // Read the minimize value for PsoSocialContext.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            new[] { 4.0, 5.0 }, // Supply the expected value from the fixture's contract.
            context.GetPosition(1).ToArray()); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            new[] { 8.0, 9.0 }, // Supply the expected value from the fixture's contract.
            context.GetPersonalBestPosition(2).ToArray()); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for PsoFlatSocialContextTests.

internal static class SpanTestExtensions // Keep the fixture inputs and operations supplied by SpanTestExtensions together.
{ // Keep scenario setup and checks for SpanTestExtensions together.
    public static void CopyFrom( // Perform copy from using the supplied inputs.
        this Span<double> destination, // Receive the destination through the Span<double> contract.
        ReadOnlySpan<double> source) => // Receive the source through the ReadOnlySpan<double> contract.
        source.CopyTo(destination); // Transfer the values in source order into the selected destination.
} // End the fixture scope for SpanTestExtensions.