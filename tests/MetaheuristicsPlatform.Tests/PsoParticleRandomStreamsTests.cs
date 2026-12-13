using MetaheuristicsPlatform.Algorithms.PSO.Execution; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class PsoParticleRandomStreamsTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for PsoParticleRandomStreamsTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void SameRootSeed_ProducesSameParticleStreams() // Verify the scenario for same root seed produces same particle streams.
    { // Set up the input and exercise the contract under test.
        var first = // Keep the first local to the operation that uses it below.
            new PsoParticleRandomStreams( // Construct the value used for first before invoking its consumers.
                10, // Supply this fixed value at argument 1 of PsoParticleRandomStreams.
                123456UL, // Supply this fixed value at argument 2 of PsoParticleRandomStreams.
                Xoshiro256StarStarRandomSourceFactory.Instance); // Read the instance value for PsoParticleRandomStreams.

        var second = // Keep the second local to the operation that uses it below.
            new PsoParticleRandomStreams( // Construct the value used for second before invoking its consumers.
                10, // Supply this fixed value at argument 1 of PsoParticleRandomStreams.
                123456UL, // Supply this fixed value at argument 2 of PsoParticleRandomStreams.
                Xoshiro256StarStarRandomSourceFactory.Instance); // Read the instance value for PsoParticleRandomStreams.

        for (int particle = 0; // Process the particle at the current swarm index.
             particle < 10; // Keep this pass within the range ending at 10.
             particle++) // Advance the index of the particle being processed after accounting for the current item.
        { // Process the current item selected by the particle index.
            for (int draw = 0; // Process the indexed range using draw to select the current entry.
                 draw < 20; // Keep this pass within the range ending at 20.
                 draw++) // Advance the traversal index only after processing the current entry.
            { // Process the current item selected by the draw index.
                Assert.Equal( // Compare the observed result with the value required by this scenario.
                    first.Get(particle).NextUInt64(), // Supply the expected value from the fixture's contract.
                    second.Get(particle).NextUInt64()); // Read the observed result to compare against the expectation.
            } // Finish the current indexed update before advancing draw.
        } // Finish the current indexed update before advancing particle.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DifferentParticles_HaveDifferentStreams() // Verify the scenario for different particles have different streams.
    { // Set up the input and exercise the contract under test.
        var streams = // Keep the streams local to the operation that uses it below.
            new PsoParticleRandomStreams( // Construct the value used for streams before invoking its consumers.
                2, // Supply this fixed value at argument 1 of PsoParticleRandomStreams.
                42UL, // Supply this fixed value at argument 2 of PsoParticleRandomStreams.
                Xoshiro256StarStarRandomSourceFactory.Instance); // Read the instance value for PsoParticleRandomStreams.

        Assert.NotEqual( // Check that the result differs from the excluded value.
            streams.Get(0).NextUInt64(), // Use the value computed by NextUInt64 as an input to NotEqual.
            streams.Get(1).NextUInt64()); // Use the value computed by NextUInt64 as an input to NotEqual.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for PsoParticleRandomStreamsTests.