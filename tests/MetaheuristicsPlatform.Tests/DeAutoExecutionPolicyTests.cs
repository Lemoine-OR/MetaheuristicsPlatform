using MetaheuristicsPlatform.Algorithms.DE.Execution; // Bring the algorithm family under evaluation into scope.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class DeAutoExecutionPolicyTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for DeAutoExecutionPolicyTests together.
    [Theory] // Run the scenario for each supplied input case.
    [InlineData(16, 128, false)] // Supply one fixed input case to the parameterized test.
    [InlineData(32, 32, false)] // Supply one fixed input case to the parameterized test.
    [InlineData(40, 32, false)] // Supply one fixed input case to the parameterized test.
    [InlineData(48, 32, true)] // Supply one fixed input case to the parameterized test.
    [InlineData(56, 32, true)] // Supply one fixed input case to the parameterized test.
    [InlineData(64, 32, true)] // Supply one fixed input case to the parameterized test.
    [InlineData(80, 32, true)] // Supply one fixed input case to the parameterized test.
    [InlineData(32, 64, true)] // Supply one fixed input case to the parameterized test.
    [InlineData(128, 16, true)] // Supply one fixed input case to the parameterized test.
    public void ReferenceSixteenThreadPolicy_MatchesCalibration( // Verify the scenario for reference sixteen thread policy matches calibration.
        int populationSize, // Use the number of active candidates rather than the allocated population capacity.
        int dimension, // Use the coordinate count of the representation processed by this operation.
        bool expected) // Receive the expected through the bool contract.
    { // Set up the input and exercise the contract under test.
        bool actual = // Keep the actual local to the operation that uses it below.
            DeAutoExecutionPolicy.ShouldParallelize( // Compute actual from the inputs supplied in the following call.
                populationSize, // Pass the active population size to ShouldParallelize.
                dimension, // Pass the number of decision coordinates to ShouldParallelize.
                processorCount: 16); // Set the processor count input explicitly for ShouldParallelize.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            expected, // Supply the expected value from the fixture's contract.
            actual); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReferenceSixteenThreadThresholds_AreExpected() // Verify the scenario for reference sixteen thread thresholds are expected.
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            32, // Supply the expected value from the fixture's contract.
            DeAutoExecutionPolicy.GetMinimumPopulation( // Read the observed result to compare against the expectation.
                processorCount: 16)); // Set the processor count input explicitly for GetMinimumPopulation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1536, // Supply the expected value from the fixture's contract.
            DeAutoExecutionPolicy.GetMinimumWork( // Read the observed result to compare against the expectation.
                processorCount: 16)); // Set the processor count input explicitly for GetMinimumWork.
    } // End the scenario after all assertions have been evaluated.

    [Theory] // Run the scenario for each supplied input case.
    [InlineData(1)] // Supply one fixed input case to the parameterized test.
    [InlineData(0)] // Supply one fixed input case to the parameterized test.
    [InlineData(-1)] // Supply one fixed input case to the parameterized test.
    public void OneOrInvalidProcessorCount_DoesNotParallelize( // Verify the scenario for one or invalid processor count does not parallelize.
        int processorCount) // Use the caller's processor count to scope this operation.
    { // Set up the input and exercise the contract under test.
        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            DeAutoExecutionPolicy.ShouldParallelize( // Use the value computed by ShouldParallelize as an input to False.
                populationSize: 256, // Set the population size input explicitly for ShouldParallelize.
                dimension: 256, // Set the dimension input explicitly for ShouldParallelize.
                processorCount)); // Use the current processor count for ShouldParallelize.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ExplicitMinimumParallelWork_RemainsAnOverride() // Verify the scenario for explicit minimum parallel work remains an override.
    { // Set up the input and exercise the contract under test.
        var options = // Keep the options local to the operation that uses it below.
            new DeExecutionOptions // Construct the value used for the configured execution controls before invoking its consumers.
            { // Supply the configuration values before the constructed object is used.
                Mode = // Select the behavior branch that this fixture is intended to exercise.
                    DeExecutionMode.Auto, // Use this value for the mode update.
                MinimumParallelWork = 1 // Set the constructed object's minimum parallel work before using it.
            }; // Keep the completed fixture settings together as one input.

        if (Environment.ProcessorCount > 1) // Enter this case when the value reaches the upper side of the comparison boundary.
        { // Apply the case selected by the size of the inputs or current state.
            Assert.True( // Require the predicate below to hold for the resulting state.
                options.ShouldParallelize( // Use the value computed by ShouldParallelize as an input to True.
                    populationSize: 2, // Set the population size input explicitly for ShouldParallelize.
                    dimension: 1)); // Set the dimension input explicitly for ShouldParallelize.
        } // Finish processing the size-dependent case.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for DeAutoExecutionPolicyTests.