using MetaheuristicsPlatform.Algorithms.PSO.Execution; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class PsoParticleRandomStreamsTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for PsoParticleRandomStreamsTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void SameRootSeed_ProducesSameParticleStreams()
    { // Set up the input and exercise the contract under test.
        var first =
            new PsoParticleRandomStreams(
                10,
                123456UL,
                Xoshiro256StarStarRandomSourceFactory.Instance);

        var second =
            new PsoParticleRandomStreams(
                10,
                123456UL,
                Xoshiro256StarStarRandomSourceFactory.Instance);

        for (int particle = 0; // Process the particle at the current swarm index.
             particle < 10;
             particle++) // Advance the index of the particle being processed after accounting for the current item.
        { // Process the current item selected by the particle index.
            for (int draw = 0;
                 draw < 20;
                 draw++)
            { // Process the current item selected by the draw index.
                Assert.Equal( // Compare the observed result with the value required by this scenario.
                    first.Get(particle).NextUInt64(), // Supply the expected value from the fixture's contract.
                    second.Get(particle).NextUInt64()); // Read the observed result to compare against the expectation.
            } // Finish the current indexed update before advancing draw.
        } // Finish the current indexed update before advancing particle.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DifferentParticles_HaveDifferentStreams()
    { // Set up the input and exercise the contract under test.
        var streams =
            new PsoParticleRandomStreams(
                2,
                42UL,
                Xoshiro256StarStarRandomSourceFactory.Instance);

        Assert.NotEqual(
            streams.Get(0).NextUInt64(),
            streams.Get(1).NextUInt64());
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for PsoParticleRandomStreamsTests.