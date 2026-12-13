using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class RandomSourceTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for RandomSourceTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void SameSeed_ProducesSameSequence()
    { // Set up the input and exercise the contract under test.
        var first = new Xoshiro256StarStarRandomSource(123456789UL);
        var second = new Xoshiro256StarStarRandomSource(123456789UL);

        for (int i = 0; i < 1000; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            Assert.Equal(first.NextUInt64(), second.NextUInt64()); // Compare the observed result with the fixture's expectation.
        } // Finish the current indexed update before advancing i.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DifferentSeeds_ProduceDifferentInitialSequence()
    { // Set up the input and exercise the contract under test.
        var first = new Xoshiro256StarStarRandomSource(1UL);
        var second = new Xoshiro256StarStarRandomSource(2UL);

        Assert.NotEqual(first.NextUInt64(), second.NextUInt64()); // Check that the result differs from the excluded value.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void NextDouble_IsAlwaysInsideHalfOpenUnitInterval()
    { // Set up the input and exercise the contract under test.
        var random = new Xoshiro256StarStarRandomSource(42UL);

        for (int i = 0; i < 10000; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            double value = random.NextDouble();
            Assert.True(value >= 0.0); // Require the predicate for this scenario to hold.
            Assert.True(value < 1.0); // Require the predicate for this scenario to hold.
        } // Finish the current indexed update before advancing i.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void NextInt32_RespectsRequestedRange()
    { // Set up the input and exercise the contract under test.
        var random = new Xoshiro256StarStarRandomSource(42UL);

        for (int i = 0; i < 10000; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            int value = random.NextInt32(-17, 23);
            Assert.InRange(value, -17, 22); // Verify that the observed value lies within the specified interval.
        } // Finish the current indexed update before advancing i.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void Fill_IsDeterministic()
    { // Set up the input and exercise the contract under test.
        var first = new Xoshiro256StarStarRandomSource(99UL);
        var second = new Xoshiro256StarStarRandomSource(99UL);

        byte[] firstBytes = new byte[37];
        byte[] secondBytes = new byte[37];

        first.Fill(firstBytes); // Initialize the selected region with a uniform value.
        second.Fill(secondBytes); // Initialize the selected region with a uniform value.

        Assert.Equal(firstBytes, secondBytes); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for RandomSourceTests.