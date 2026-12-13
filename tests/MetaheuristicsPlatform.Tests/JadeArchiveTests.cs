using MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class JadeArchiveTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for JadeArchiveTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void IndexedArchiveReadReturnsOwnedSnapshot() // Verify the scenario for indexed archive read returns owned snapshot.
    { // Set up the input and exercise the contract under test.
        var archive = // Keep the archive local to the operation that uses it below.
            new DeExternalArchive( // Construct the value used for the donor or solution archive before invoking its consumers.
                capacity: 4, // Set the capacity input explicitly for DeExternalArchive.
                dimension: 3); // Set the dimension input explicitly for DeExternalArchive.

        IRandomSource random = // Resolve the random source used by the operations that follow.
            Xoshiro256StarStarRandomSourceFactory // Compute the caller's random stream using the operation and inputs below.
                .Instance // Read or invoke the instance member on the value produced above.
                .Create(123UL); // Read or invoke the create member on the value produced above.

        double[] source = // Keep the source local to the operation that uses it below.
            new[] { 1.0, 2.0, 3.0 }; // Reserve the ordered storage for source before its entries are used.

        archive.Add( // Retain the supplied entry in the destination collection.
            source, // Supply source as input 1 to Add.
            random); // Pass the caller's random stream to Add.

        source[0] = 999.0; // Store this step's value in the selected entry of source.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            new[] { 1.0, 2.0, 3.0 }, // Supply the expected value from the fixture's contract.
            archive.GetVectorReadOnly(0).ToArray()); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FullArchiveNeverExceedsConfiguredCapacity() // Verify the scenario for full archive never exceeds configured capacity.
    { // Set up the input and exercise the contract under test.
        var archive = // Keep the archive local to the operation that uses it below.
            new DeExternalArchive( // Construct the value used for the donor or solution archive before invoking its consumers.
                capacity: 3, // Set the capacity input explicitly for DeExternalArchive.
                dimension: 2); // Set the dimension input explicitly for DeExternalArchive.

        IRandomSource random = // Resolve the random source used by the operations that follow.
            Xoshiro256StarStarRandomSourceFactory // Compute the caller's random stream using the operation and inputs below.
                .Instance // Read or invoke the instance member on the value produced above.
                .Create(456UL); // Read or invoke the create member on the value produced above.

        for (int i = 0; // Process the indexed range using i to select the current entry.
             i < 100; // Keep this pass within the range ending at 100.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            double[] value = // Keep the value local to the operation that uses it below.
                new[] { (double)i, -i }; // Reserve the ordered storage for value before its entries are used.

            archive.Add( // Retain the supplied entry in the destination collection.
                value, // Supply value as input 1 to Add.
                random); // Pass the caller's random stream to Add.

            Assert.True( // Require the predicate below to hold for the resulting state.
                archive.Count <= 3); // Apply True at this point before continuing.
        } // Finish the current indexed update before advancing i.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for JadeArchiveTests.