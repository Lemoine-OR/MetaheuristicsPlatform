using MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class JadeArchiveTests
{ // Keep scenario setup and checks for JadeArchiveTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void IndexedArchiveReadReturnsOwnedSnapshot()
    { // Set up the input and exercise the contract under test.
        var archive =
            new DeExternalArchive(
                capacity: 4,
                dimension: 3);

        IRandomSource random =
            Xoshiro256StarStarRandomSourceFactory
                .Instance
                .Create(123UL);

        double[] source =
            new[] { 1.0, 2.0, 3.0 };

        archive.Add(
            source,
            random);

        source[0] = 999.0;

        Assert.Equal(
            new[] { 1.0, 2.0, 3.0 },
            archive.GetVectorReadOnly(0).ToArray());
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FullArchiveNeverExceedsConfiguredCapacity()
    { // Set up the input and exercise the contract under test.
        var archive =
            new DeExternalArchive(
                capacity: 3,
                dimension: 2);

        IRandomSource random =
            Xoshiro256StarStarRandomSourceFactory
                .Instance
                .Create(456UL);

        for (int i = 0;
             i < 100;
             i++)
        {
            double[] value =
                new[] { (double)i, -i };

            archive.Add(
                value,
                random);

            Assert.True(
                archive.Count <= 3);
        }
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for JadeArchiveTests.