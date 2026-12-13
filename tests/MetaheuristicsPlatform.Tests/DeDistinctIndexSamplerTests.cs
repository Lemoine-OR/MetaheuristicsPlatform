using MetaheuristicsPlatform.Algorithms.DE; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class DeDistinctIndexSamplerTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for DeDistinctIndexSamplerTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Sample5_ReturnsFiveDistinctIndicesExcludingTarget() // Verify the scenario for sample5 returns five distinct indices excluding target.
    { // Set up the input and exercise the contract under test.
        IRandomSource random = // Resolve the random source used by the operations that follow.
            Xoshiro256StarStarRandomSourceFactory // Compute the caller's random stream using the operation and inputs below.
                .Instance // Read or invoke the instance member on the value produced above.
                .Create(12345UL); // Read or invoke the create member on the value produced above.

        for (int repeat = 0; // Process the indexed range using repeat to select the current entry.
             repeat < 100; // Keep this pass within the range ending at 100.
             repeat++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the repeat index.
            DeDistinctIndexSampler.Sample5( // Perform the sample5 operation before continuing with this path.
                random, // Continue sampling from the stream supplied by the caller.
                20, // Use this fixed numeric input at argument 2 of Sample5.
                excluded: 7, // Set the excluded input explicitly for Sample5.
                out int r1, // Receive the r1 produced by Sample5 in this scope.
                out int r2, // Receive the r2 produced by Sample5 in this scope.
                out int r3, // Receive the r3 produced by Sample5 in this scope.
                out int r4, // Receive the r4 produced by Sample5 in this scope.
                out int r5); // Receive the r5 produced by Sample5 in this scope.

            int[] values = // Allocate storage for the coordinate values before filling its entries.
                new[] // Construct the value that holds the coordinate values.
                { // List the values in the order expected by the receiving operation.
                    r1, // Set entry 0 in the ordered data supplied by this initializer.
                    r2, // Set entry 1 in the ordered data supplied by this initializer.
                    r3, // Set entry 2 in the ordered data supplied by this initializer.
                    r4, // Set entry 3 in the ordered data supplied by this initializer.
                    r5 // Set entry 4 in the ordered data supplied by this initializer.
                }; // Complete the ordered fixture data before the next operation.

            Assert.DoesNotContain( // Check that the excluded evidence is absent from the returned sequence or text.
                7, // Use this fixed numeric input at argument 1 of DoesNotContain.
                values); // Pass the coordinate values to DoesNotContain.

            Assert.Equal( // Compare the observed result with the value required by this scenario.
                5, // Supply the expected value from the fixture's contract.
                values.Distinct().Count()); // Read the observed result to compare against the expectation.
        } // Finish the current indexed update before advancing repeat.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for DeDistinctIndexSamplerTests.