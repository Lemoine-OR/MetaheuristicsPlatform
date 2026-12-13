using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Trajectory;

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class TrajectoryObjectiveComparisonTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for TrajectoryObjectiveComparisonTests together.
    [Theory] // Run the scenario for each supplied input case.
    [InlineData(
        OptimizationSense.Minimize, // Treat lower objective values as preferable.
        1.0,
        2.0,
        TrajectoryTransitionQuality.Improving)]
    [InlineData(
        OptimizationSense.Minimize, // Treat lower objective values as preferable.
        2.0,
        1.0,
        TrajectoryTransitionQuality.Worsening)]
    [InlineData(
        OptimizationSense.Maximize, // Treat higher objective values as preferable.
        2.0,
        1.0,
        TrajectoryTransitionQuality.Improving)]
    [InlineData(
        OptimizationSense.Maximize, // Treat higher objective values as preferable.
        1.0,
        2.0,
        TrajectoryTransitionQuality.Worsening)]
    [InlineData(
        OptimizationSense.Minimize, // Treat lower objective values as preferable.
        2.0,
        2.0,
        TrajectoryTransitionQuality.Equal)]
    [InlineData(
        OptimizationSense.Maximize, // Treat higher objective values as preferable.
        2.0,
        2.0,
        TrajectoryTransitionQuality.Equal)]
    public void ClassificationIsSenseAware(
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        double candidate, // Use the candidate solution supplied by the caller.
        double current, // Use the incumbent solution supplied by the caller.
        TrajectoryTransitionQuality expected) // Receive the expected through the TrajectoryTransitionQuality contract.
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            expected, // Supply the expected value from the fixture's contract.
            TrajectoryObjectiveComparison.Classify( // Read the observed result to compare against the expectation.
                sense, // Pass the objective direction to Classify.
                candidate, // Pass the candidate solution to Classify.
                current)); // Pass the incumbent solution to Classify.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for TrajectoryObjectiveComparisonTests.