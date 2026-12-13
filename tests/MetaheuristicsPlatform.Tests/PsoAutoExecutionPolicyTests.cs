using MetaheuristicsPlatform.Algorithms.PSO.Execution; // Bring the algorithm family under evaluation into scope.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class PsoAutoExecutionPolicyTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for PsoAutoExecutionPolicyTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void CalibratedPolicy_MatchesMeasuredCrossoverOnSixteenProcessors()
    { // Set up the input and exercise the contract under test.
        const int processors = 16;

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            PsoAutoExecutionPolicy.ShouldParallelize( // Use the value computed by ShouldParallelize as an input to False.
                particleCount: 64, // Set the particle count input explicitly for ShouldParallelize.
                dimension: 32, // Set the dimension input explicitly for ShouldParallelize.
                processorCount: processors)); // Set the processor count input explicitly for ShouldParallelize.

        Assert.True( // Require the predicate below to hold for the resulting state.
            PsoAutoExecutionPolicy.ShouldParallelize( // Use the value computed by ShouldParallelize as an input to True.
                particleCount: 80, // Set the particle count input explicitly for ShouldParallelize.
                dimension: 32, // Set the dimension input explicitly for ShouldParallelize.
                processorCount: processors)); // Set the processor count input explicitly for ShouldParallelize.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CalibratedPolicy_IsShapeAwareAtEqualWork()
    { // Set up the input and exercise the contract under test.
        const int processors = 16;

        Assert.True( // Require the predicate below to hold for the resulting state.
            PsoAutoExecutionPolicy.ShouldParallelize( // Use the value computed by ShouldParallelize as an input to True.
                particleCount: 32, // Set the particle count input explicitly for ShouldParallelize.
                dimension: 128, // Set the dimension input explicitly for ShouldParallelize.
                processorCount: processors)); // Set the processor count input explicitly for ShouldParallelize.

        Assert.True( // Require the predicate below to hold for the resulting state.
            PsoAutoExecutionPolicy.ShouldParallelize( // Use the value computed by ShouldParallelize as an input to True.
                particleCount: 256, // Set the particle count input explicitly for ShouldParallelize.
                dimension: 16, // Set the dimension input explicitly for ShouldParallelize.
                processorCount: processors)); // Set the processor count input explicitly for ShouldParallelize.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for PsoAutoExecutionPolicyTests.