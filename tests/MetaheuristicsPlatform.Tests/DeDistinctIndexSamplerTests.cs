using MetaheuristicsPlatform.Algorithms.DE; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class DeDistinctIndexSamplerTests
{ // Keep scenario setup and checks for DeDistinctIndexSamplerTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Sample5_ReturnsFiveDistinctIndicesExcludingTarget()
    { // Set up the input and exercise the contract under test.
        IRandomSource random = // Resolve the random source used by the operations that follow.
            Xoshiro256StarStarRandomSourceFactory
                .Instance
                .Create(12345UL);

        for (int repeat = 0;
             repeat < 100;
             repeat++)
        { // Process the current item selected by the repeat index.
            DeDistinctIndexSampler.Sample5(
                random, // Continue sampling from the stream supplied by the caller.
                20,
                excluded: 7,
                out int r1,
                out int r2,
                out int r3,
                out int r4,
                out int r5);

            int[] values =
                new[]
                { // List the values in the order expected by the receiving operation.
                    r1,
                    r2,
                    r3,
                    r4,
                    r5
                };

            Assert.DoesNotContain(
                7,
                values);

            Assert.Equal( // Compare the observed result with the value required by this scenario.
                5, // Supply the expected value from the fixture's contract.
                values.Distinct().Count()); // Read the observed result to compare against the expectation.
        } // Finish the current indexed update before advancing repeat.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for DeDistinctIndexSamplerTests.