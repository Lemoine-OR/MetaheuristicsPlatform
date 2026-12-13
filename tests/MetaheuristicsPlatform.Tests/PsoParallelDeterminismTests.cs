using MetaheuristicsPlatform.Algorithms.PSO.Execution; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class PsoParallelDeterminismTests
{ // Keep scenario setup and checks for PsoParallelDeterminismTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void ParticleOwnedRandomStreams_MakeSchedulingIrrelevant()
    { // Set up the input and exercise the contract under test.
        const int swarmSize = 256;
        const int dimension = 32;

        double[] sequential =
            Run(
                PsoExecutionMode.Sequential,
                swarmSize,
                dimension);

        double[] parallel =
            Run(
                PsoExecutionMode.Parallel,
                swarmSize,
                dimension);

        Assert.Equal(sequential, parallel);
    } // End the scenario after all assertions have been evaluated.

    private static double[] Run(
        PsoExecutionMode mode,
        int swarmSize,
        int dimension)
    {
        var streams =
            new PsoParticleRandomStreams(
                swarmSize,
                20260814UL,
                Xoshiro256StarStarRandomSourceFactory.Instance);

        double[] result =
            new double[swarmSize];

        PsoRangeExecutor.ForParticles(
            swarmSize,
            dimension,
            new PsoExecutionOptions
            { // Supply the configuration values before the constructed object is used.
                Mode = mode,
                MaxDegreeOfParallelism = 4
            },
            (start, end) =>
            {
                for (int particle = start;
                     particle < end;
                     particle++)
                { // Process the current item selected by the particle index.
                    IRandomSource random = // Resolve the random source used by the operations that follow.
                        streams.Get(particle);

                    double sum = 0.0;

                    for (int d = 0;
                         d < dimension;
                         d++)
                    { // Process the current item selected by the d index.
                        sum += random.NextDouble();
                    } // Finish the current indexed update before advancing d.

                    result[particle] = sum;
                } // Finish the current indexed update before advancing particle.
            },
            TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        return result;
    }
} // End the fixture scope for PsoParallelDeterminismTests.