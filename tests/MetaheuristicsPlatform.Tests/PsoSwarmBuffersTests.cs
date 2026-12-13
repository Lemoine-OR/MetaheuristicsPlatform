using MetaheuristicsPlatform.Algorithms.PSO.State; // Bring the algorithm family under evaluation into scope.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class PsoSwarmBuffersTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for PsoSwarmBuffersTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void ParticleViews_AreIndependentAndContiguous() // Verify the scenario for particle views are independent and contiguous.
    { // Set up the input and exercise the contract under test.
        var buffers = // Keep the buffers local to the operation that uses it below.
            new PsoSwarmBuffers( // Construct the value used for the search workspace before invoking its consumers.
                swarmSize: 3, // Set the swarm size input explicitly for PsoSwarmBuffers.
                dimension: 4); // Set the dimension input explicitly for PsoSwarmBuffers.

        Span<double> first = // Keep the first local to the operation that uses it below.
            buffers.GetPosition(0); // Use the result of GetPosition as the first for subsequent work.

        Span<double> second = // Keep the second local to the operation that uses it below.
            buffers.GetPosition(1); // Use the result of GetPosition as the second for subsequent work.

        first.Fill(1.0); // Initialize the selected region with a uniform value.
        second.Fill(2.0); // Initialize the selected region with a uniform value.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            new[] // Supply the expected value from the fixture's contract.
            { // List the values in the order expected by the receiving operation.
                1.0, 1.0, 1.0, 1.0, // Set the deterministic fixture value at position 0.
                2.0, 2.0, 2.0, 2.0 // Set the deterministic fixture value at position 4.
            }, // Complete the ordered fixture data before the next operation.
            buffers.Positions[..8]); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PersonalBestView_DoesNotAllocateSeparateParticleArray() // Verify the scenario for personal best view does not allocate separate particle array.
    { // Set up the input and exercise the contract under test.
        var buffers = // Keep the buffers local to the operation that uses it below.
            new PsoSwarmBuffers(2, 3); // Construct the value used for the search workspace before invoking its consumers.

        Span<double> best = // Compute the best solution retained so far once for the operations that follow.
            buffers.GetPersonalBestPosition(1); // Compute the best solution retained so far using the operation and inputs below.

        best[0] = 7.0; // Write the indexed entry from the best solution retained so far into its indexed slot.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            7.0, // Supply the expected value from the fixture's contract.
            buffers.PersonalBestPositions[3]); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for PsoSwarmBuffersTests.