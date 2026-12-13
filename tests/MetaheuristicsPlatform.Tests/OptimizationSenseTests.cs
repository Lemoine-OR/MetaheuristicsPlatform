using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class OptimizationSenseTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for OptimizationSenseTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Minimize_RecognizesStrictImprovement() // Verify the scenario for minimize recognizes strict improvement.
    { // Set up the input and exercise the contract under test.
        Assert.True(OptimizationSense.Minimize.IsBetter(4.0, 5.0)); // Require the predicate for this scenario to hold.
        Assert.False(OptimizationSense.Minimize.IsBetter(5.0, 5.0)); // Require the predicate for this rejection case to be false.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void Maximize_RecognizesStrictImprovement() // Verify the scenario for maximize recognizes strict improvement.
    { // Set up the input and exercise the contract under test.
        Assert.True(OptimizationSense.Maximize.IsBetter(6.0, 5.0)); // Require the predicate for this scenario to hold.
        Assert.False(OptimizationSense.Maximize.IsBetter(5.0, 5.0)); // Require the predicate for this rejection case to be false.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void NaNCandidate_IsNeverBetter() // Verify the scenario for na ncandidate is never better.
    { // Set up the input and exercise the contract under test.
        Assert.False(OptimizationSense.Minimize.IsBetter(double.NaN, 1.0)); // Require the predicate for this rejection case to be false.
        Assert.False(OptimizationSense.Maximize.IsBetter(double.NaN, 1.0)); // Require the predicate for this rejection case to be false.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for OptimizationSenseTests.