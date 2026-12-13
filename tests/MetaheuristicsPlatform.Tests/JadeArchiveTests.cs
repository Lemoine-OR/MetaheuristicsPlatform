using MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class JadeArchiveTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for JadeArchiveTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void IndexedArchiveReadReturnsOwnedSnapshot()
    { // Set up the input and exercise the contract under test.
        var archive =
            new DeExternalArchive(
                capacity: 4,
                dimension: 3);

        IRandomSource random = // Resolve the random source used by the operations that follow.
            Xoshiro256StarStarRandomSourceFactory // Compute the caller's random stream using the operation and inputs below.
                .Instance
                .Create(123UL);

        double[] source =
            new[] { 1.0, 2.0, 3.0 };

        archive.Add(
            source,
            random); // Pass the caller's random stream to Add.

        source[0] = 999.0;

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            new[] { 1.0, 2.0, 3.0 }, // Supply the expected value from the fixture's contract.
            archive.GetVectorReadOnly(0).ToArray()); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FullArchiveNeverExceedsConfiguredCapacity()
    { // Set up the input and exercise the contract under test.
        var archive =
            new DeExternalArchive(
                capacity: 3,
                dimension: 2);

        IRandomSource random = // Resolve the random source used by the operations that follow.
            Xoshiro256StarStarRandomSourceFactory // Compute the caller's random stream using the operation and inputs below.
                .Instance
                .Create(456UL);

        for (int i = 0;
             i < 100;
             i++)
        { // Process the current item selected by the i index.
            double[] value =
                new[] { (double)i, -i };

            archive.Add(
                value,
                random); // Pass the caller's random stream to Add.

            Assert.True( // Require the predicate below to hold for the resulting state.
                archive.Count <= 3);
        } // Finish the current indexed update before advancing i.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for JadeArchiveTests.