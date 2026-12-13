using MetaheuristicsPlatform.Algorithms.PSO.Execution; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class PsoParticleRandomStreamsTests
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

        for (int particle = 0;
             particle < 10;
             particle++)
        {
            for (int draw = 0;
                 draw < 20;
                 draw++)
            {
                Assert.Equal(
                    first.Get(particle).NextUInt64(),
                    second.Get(particle).NextUInt64());
            }
        }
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