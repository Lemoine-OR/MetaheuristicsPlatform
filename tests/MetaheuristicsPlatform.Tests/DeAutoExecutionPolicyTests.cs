using MetaheuristicsPlatform.Algorithms.DE.Execution; // Bring the algorithm family under evaluation into scope.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class DeAutoExecutionPolicyTests
{ // Keep scenario setup and checks for DeAutoExecutionPolicyTests together.
    [Theory] // Run the scenario for each supplied input case.
    [InlineData(16, 128, false)]
    [InlineData(32, 32, false)]
    [InlineData(40, 32, false)]
    [InlineData(48, 32, true)]
    [InlineData(56, 32, true)]
    [InlineData(64, 32, true)]
    [InlineData(80, 32, true)]
    [InlineData(32, 64, true)]
    [InlineData(128, 16, true)]
    public void ReferenceSixteenThreadPolicy_MatchesCalibration(
        int populationSize,
        int dimension,
        bool expected)
    { // Set up the input and exercise the contract under test.
        bool actual =
            DeAutoExecutionPolicy.ShouldParallelize(
                populationSize,
                dimension,
                processorCount: 16);

        Assert.Equal(
            expected,
            actual);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReferenceSixteenThreadThresholds_AreExpected()
    { // Set up the input and exercise the contract under test.
        Assert.Equal(
            32,
            DeAutoExecutionPolicy.GetMinimumPopulation(
                processorCount: 16));

        Assert.Equal(
            1536,
            DeAutoExecutionPolicy.GetMinimumWork(
                processorCount: 16));
    } // End the scenario after all assertions have been evaluated.

    [Theory] // Run the scenario for each supplied input case.
    [InlineData(1)]
    [InlineData(0)]
    [InlineData(-1)]
    public void OneOrInvalidProcessorCount_DoesNotParallelize(
        int processorCount)
    { // Set up the input and exercise the contract under test.
        Assert.False(
            DeAutoExecutionPolicy.ShouldParallelize(
                populationSize: 256,
                dimension: 256,
                processorCount));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ExplicitMinimumParallelWork_RemainsAnOverride()
    { // Set up the input and exercise the contract under test.
        var options =
            new DeExecutionOptions
            {
                Mode =
                    DeExecutionMode.Auto,
                MinimumParallelWork = 1
            };

        if (Environment.ProcessorCount > 1)
        {
            Assert.True(
                options.ShouldParallelize(
                    populationSize: 2,
                    dimension: 1));
        }
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for DeAutoExecutionPolicyTests.