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

        IRandomSource random = // Resolve the random source used by the operations that follow.
            Xoshiro256StarStarRandomSourceFactory
                .Instance
                .Create(123UL);

        for (int i = 0;
             i < 10;
             i++)
        { // Process the current item selected by the i index.
            double[] vector =
                new[]
                { // List the values in the order expected by the receiving operation.
                    (double)i,
                    (double)(-i)
                };

            archive.Add(
                vector,
                random);
        } // Finish the current indexed update before advancing i.

        archive.TrimToCount(
            maxCount: 4,
            random);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            4, // Supply the expected value from the fixture's contract.
            archive.Count); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            10, // Supply the expected value from the fixture's contract.
            archive.Capacity); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for LShadeArchiveTrimTests.