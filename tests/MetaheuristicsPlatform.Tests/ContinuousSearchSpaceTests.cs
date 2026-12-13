using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ContinuousSearchSpaceTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for ContinuousSearchSpaceTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Sample_IsReproducibleAndInsideBounds()
    { // Set up the input and exercise the contract under test.
        var space = new BoundedContinuousSearchSpace(
            new[] { -1.0, 10.0, 100.0 },
            new[] { 1.0, 20.0, 200.0 });

        var firstRandom = new Xoshiro256StarStarRandomSource(123UL);
        var secondRandom = new Xoshiro256StarStarRandomSource(123UL);

        double[] first = new double[3];
        double[] second = new double[3];

        space.Sample(firstRandom, first);
        space.Sample(secondRandom, second);

        Assert.Equal(first, second); // Compare the observed result with the fixture's expectation.
        Assert.True(space.Contains(first)); // Require the predicate for this scenario to hold.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void Clamp_ClampsEveryCoordinate()
    { // Set up the input and exercise the contract under test.
        var space = BoundedContinuousSearchSpace.Uniform(3, -5.0, 5.0);
        double[] point = { -10.0, 2.0, 8.0 };

        space.Clamp(point);

        Assert.Equal(new[] { -5.0, 2.0, 5.0 }, point); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void Contains_ReturnsFalseForWrongDimension()
    { // Set up the input and exercise the contract under test.
        var space = BoundedContinuousSearchSpace.Uniform(3, -5.0, 5.0);

        Assert.False(space.Contains(new double[] { 0.0, 1.0 })); // Require the predicate for this rejection case to be false.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void Constructor_RejectsInvalidBounds()
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentException>(() => // Check how the operation rejects this invalid input or state.
            new BoundedContinuousSearchSpace(
                new[] { 0.0 },
                new[] { 0.0 }));
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for ContinuousSearchSpaceTests.