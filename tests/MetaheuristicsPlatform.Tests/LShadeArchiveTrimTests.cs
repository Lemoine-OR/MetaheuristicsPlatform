using MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class LShadeArchiveTrimTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for LShadeArchiveTrimTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void TrimToCountShrinksWithoutChangingStorageCapacity() // Verify the scenario for trim to count shrinks without changing storage capacity.
    { // Set up the input and exercise the contract under test.
        var archive = // Keep the archive local to the operation that uses it below.
            new DeExternalArchive( // Construct the value used for the donor or solution archive before invoking its consumers.
                capacity: 10, // Set the capacity input explicitly for DeExternalArchive.
                dimension: 2); // Set the dimension input explicitly for DeExternalArchive.

        IRandomSource random = // Resolve the random source used by the operations that follow.
            Xoshiro256StarStarRandomSourceFactory // Compute the caller's random stream using the operation and inputs below.
                .Instance // Read or invoke the instance member on the value produced above.
                .Create(123UL); // Read or invoke the create member on the value produced above.

        for (int i = 0; // Process the indexed range using i to select the current entry.
             i < 10; // Keep this pass within the range ending at 10.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            double[] vector = // Keep the vector local to the operation that uses it below.
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    (double)i, // Set entry 0 in the ordered data supplied by this initializer.
                    (double)(-i) // Set entry 1 in the ordered data supplied by this initializer.
                }; // Complete the ordered fixture data before the next operation.

            archive.Add( // Retain the supplied entry in the destination collection.
                vector, // Supply vector as input 1 to Add.
                random); // Pass the caller's random stream to Add.
        } // Finish the current indexed update before advancing i.

        archive.TrimToCount( // Perform the trim to count operation before continuing with this path.
            maxCount: 4, // Set the max count input explicitly for TrimToCount.
            random); // Pass the caller's random stream to TrimToCount.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            4, // Supply the expected value from the fixture's contract.
            archive.Count); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            10, // Supply the expected value from the fixture's contract.
            archive.Capacity); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for LShadeArchiveTrimTests.