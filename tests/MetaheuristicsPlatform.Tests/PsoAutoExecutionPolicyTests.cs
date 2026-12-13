using MetaheuristicsPlatform.Algorithms.PSO.Execution; // Bring the algorithm family under evaluation into scope.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class PsoAutoExecutionPolicyTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for PsoAutoExecutionPolicyTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void CalibratedPolicy_MatchesMeasuredCrossoverOnSixteenProcessors()
    { // Set up the input and exercise the contract under test.
        const int processors = 16;

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            PsoAutoExecutionPolicy.ShouldParallelize(
                particleCount: 64,
                dimension: 32,
                processorCount: processors));

        Assert.True( // Require the predicate below to hold for the resulting state.
            PsoAutoExecutionPolicy.ShouldParallelize(
                particleCount: 80,
                dimension: 32,
                processorCount: processors));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CalibratedPolicy_IsShapeAwareAtEqualWork()
    { // Set up the input and exercise the contract under test.
        const int processors = 16;

        Assert.True( // Require the predicate below to hold for the resulting state.
            PsoAutoExecutionPolicy.ShouldParallelize(
                particleCount: 32,
                dimension: 128,
                processorCount: processors));

        Assert.True( // Require the predicate below to hold for the resulting state.
            PsoAutoExecutionPolicy.ShouldParallelize(
                particleCount: 256,
                dimension: 16,
                processorCount: processors));
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for PsoAutoExecutionPolicyTests.