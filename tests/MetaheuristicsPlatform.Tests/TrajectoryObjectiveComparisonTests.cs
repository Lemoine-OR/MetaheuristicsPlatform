using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Trajectory; // Bring the MetaheuristicsPlatform.Trajectory contracts into scope for this file.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class TrajectoryObjectiveComparisonTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for TrajectoryObjectiveComparisonTests together.
    [Theory] // Run the scenario for each supplied input case.
    [InlineData( // Supply one fixed input case to the parameterized test.
        OptimizationSense.Minimize, // Treat lower objective values as preferable.
        1.0, // Supply metadata arguments for the attribute applied to this declaration.
        2.0, // Supply metadata arguments for the attribute applied to this declaration.
        TrajectoryTransitionQuality.Improving)] // Provide a fixed case for the parameterized test.
    [InlineData( // Supply one fixed input case to the parameterized test.
        OptimizationSense.Minimize, // Treat lower objective values as preferable.
        2.0, // Supply metadata arguments for the attribute applied to this declaration.
        1.0, // Supply metadata arguments for the attribute applied to this declaration.
        TrajectoryTransitionQuality.Worsening)] // Provide a fixed case for the parameterized test.
    [InlineData( // Supply one fixed input case to the parameterized test.
        OptimizationSense.Maximize, // Treat higher objective values as preferable.
        2.0, // Supply metadata arguments for the attribute applied to this declaration.
        1.0, // Supply metadata arguments for the attribute applied to this declaration.
        TrajectoryTransitionQuality.Improving)] // Provide a fixed case for the parameterized test.
    [InlineData( // Supply one fixed input case to the parameterized test.
        OptimizationSense.Maximize, // Treat higher objective values as preferable.
        1.0, // Supply metadata arguments for the attribute applied to this declaration.
        2.0, // Supply metadata arguments for the attribute applied to this declaration.
        TrajectoryTransitionQuality.Worsening)] // Provide a fixed case for the parameterized test.
    [InlineData( // Supply one fixed input case to the parameterized test.
        OptimizationSense.Minimize, // Treat lower objective values as preferable.
        2.0, // Supply metadata arguments for the attribute applied to this declaration.
        2.0, // Supply metadata arguments for the attribute applied to this declaration.
        TrajectoryTransitionQuality.Equal)] // Provide a fixed case for the parameterized test.
    [InlineData( // Supply one fixed input case to the parameterized test.
        OptimizationSense.Maximize, // Treat higher objective values as preferable.
        2.0, // Supply metadata arguments for the attribute applied to this declaration.
        2.0, // Supply metadata arguments for the attribute applied to this declaration.
        TrajectoryTransitionQuality.Equal)] // Provide a fixed case for the parameterized test.
    public void ClassificationIsSenseAware( // Verify the scenario for classification is sense aware.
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