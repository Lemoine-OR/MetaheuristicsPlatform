using MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class LShadeArchiveTrimTests
{ // Keep scenario setup and checks for LShadeArchiveTrimTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void TrimToCountShrinksWithoutChangingStorageCapacity()
    { // Set up the input and exercise the contract under test.
        var archive =
            new DeExternalArchive(
                capacity: 10,
                dimension: 2);

        IRandomSource random =
            Xoshiro256StarStarRandomSourceFactory
                .Instance
                .Create(123UL);

        for (int i = 0;
             i < 10;
             i++)
        {
            double[] vector =
                new[]
                {
                    (double)i,
                    (double)(-i)
                };

            archive.Add(
                vector,
                random);
        }

        archive.TrimToCount(
            maxCount: 4,
            random);

        Assert.Equal(
            4,
            archive.Count);

        Assert.Equal(
            10,
            archive.Capacity);
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for LShadeArchiveTrimTests.