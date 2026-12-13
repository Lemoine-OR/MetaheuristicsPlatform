using MetaheuristicsPlatform.Algorithms.PSO.State; // Bring the algorithm family under evaluation into scope.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class PsoSwarmBuffersTests
{ // Keep scenario setup and checks for PsoSwarmBuffersTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void ParticleViews_AreIndependentAndContiguous()
    { // Set up the input and exercise the contract under test.
        var buffers =
            new PsoSwarmBuffers(
                swarmSize: 3,
                dimension: 4);

        Span<double> first =
            buffers.GetPosition(0);

        Span<double> second =
            buffers.GetPosition(1);

        first.Fill(1.0);
        second.Fill(2.0);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            new[] // Supply the expected value from the fixture's contract.
            { // List the values in the order expected by the receiving operation.
                1.0, 1.0, 1.0, 1.0,
                2.0, 2.0, 2.0, 2.0
            },
            buffers.Positions[..8]); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PersonalBestView_DoesNotAllocateSeparateParticleArray()
    { // Set up the input and exercise the contract under test.
        var buffers =
            new PsoSwarmBuffers(2, 3);

        Span<double> best =
            buffers.GetPersonalBestPosition(1);

        best[0] = 7.0;

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            7.0, // Supply the expected value from the fixture's contract.
            buffers.PersonalBestPositions[3]); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for PsoSwarmBuffersTests.