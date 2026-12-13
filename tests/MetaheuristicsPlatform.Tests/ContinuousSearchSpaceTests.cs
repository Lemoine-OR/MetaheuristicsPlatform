using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ContinuousSearchSpaceTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for ContinuousSearchSpaceTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Sample_IsReproducibleAndInsideBounds() // Verify the scenario for sample is reproducible and inside bounds.
    { // Set up the input and exercise the contract under test.
        var space = new BoundedContinuousSearchSpace( // Keep the space local to the operation that uses it below.
            new[] { -1.0, 10.0, 100.0 }, // Supply the ordered entries as one input to the enclosing operation.
            new[] { 1.0, 20.0, 200.0 }); // Supply the ordered entries as one input to the enclosing operation.

        var firstRandom = new Xoshiro256StarStarRandomSource(123UL); // Keep the first random local to the operation that uses it below.
        var secondRandom = new Xoshiro256StarStarRandomSource(123UL); // Keep the second random local to the operation that uses it below.

        double[] first = new double[3]; // Keep the first local to the operation that uses it below.
        double[] second = new double[3]; // Keep the second local to the operation that uses it below.

        space.Sample(firstRandom, first); // Perform the sample operation before continuing with this path.
        space.Sample(secondRandom, second); // Perform the sample operation before continuing with this path.

        Assert.Equal(first, second); // Compare the observed result with the fixture's expectation.
        Assert.True(space.Contains(first)); // Require the predicate for this scenario to hold.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void Clamp_ClampsEveryCoordinate() // Verify the scenario for clamp clamps every coordinate.
    { // Set up the input and exercise the contract under test.
        var space = BoundedContinuousSearchSpace.Uniform(3, -5.0, 5.0); // Keep the space local to the operation that uses it below.
        double[] point = { -10.0, 2.0, 8.0 }; // Keep the point local to the operation that uses it below.

        space.Clamp(point); // Perform the clamp operation before continuing with this path.

        Assert.Equal(new[] { -5.0, 2.0, 5.0 }, point); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void Contains_ReturnsFalseForWrongDimension() // Verify the scenario for contains returns false for wrong dimension.
    { // Set up the input and exercise the contract under test.
        var space = BoundedContinuousSearchSpace.Uniform(3, -5.0, 5.0); // Keep the space local to the operation that uses it below.

        Assert.False(space.Contains(new double[] { 0.0, 1.0 })); // Require the predicate for this rejection case to be false.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void Constructor_RejectsInvalidBounds() // Verify the scenario for constructor rejects invalid bounds.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentException>(() => // Check how the operation rejects this invalid input or state.
            new BoundedContinuousSearchSpace( // Construct the BoundedContinuousSearchSpace value consumed at this point.
                new[] { 0.0 }, // Supply the ordered entries as one input to the enclosing operation.
                new[] { 0.0 })); // Supply the ordered entries as one input to the enclosing operation.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for ContinuousSearchSpaceTests.