using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class StoppingCriterionTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for StoppingCriterionTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void MaxIterations_StopsAtLimit() // Verify the scenario for max iterations stops at limit.
    { // Set up the input and exercise the contract under test.
        var criterion = new MaxIterationsStoppingCriterion(10); // Keep the criterion local to the operation that uses it below.
        var state = new OptimizationState(10, 50, TimeSpan.Zero, true, 1.0, 8, 40, 4); // Keep the state local to the operation that uses it below.

        StoppingDecision decision = criterion.Evaluate(in state, OptimizationSense.Minimize); // Compute the checkpoint decision once for the operations that follow.

        Assert.True(decision.ShouldStop); // Require the predicate for this scenario to hold.
        Assert.Equal("MaxIterations", decision.Criterion); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void TargetFitness_RespectsMinimization() // Verify the scenario for target fitness respects minimization.
    { // Set up the input and exercise the contract under test.
        var criterion = new TargetFitnessStoppingCriterion(10.0); // Keep the criterion local to the operation that uses it below.
        var state = new OptimizationState(1, 1, TimeSpan.Zero, true, 9.5, 0, 1, 1); // Keep the state local to the operation that uses it below.

        StoppingDecision decision = criterion.Evaluate(in state, OptimizationSense.Minimize); // Compute the checkpoint decision once for the operations that follow.

        Assert.True(decision.ShouldStop); // Require the predicate for this scenario to hold.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void Any_StopsWhenOneChildStops() // Verify the scenario for any stops when one child stops.
    { // Set up the input and exercise the contract under test.
        var criterion = new AnyStoppingCriterion( // Keep the criterion local to the operation that uses it below.
            new MaxIterationsStoppingCriterion(100), // Construct the value consumed as input 1 to AnyStoppingCriterion.
            new MaxEvaluationsStoppingCriterion(10)); // Construct the value consumed as input 2 to AnyStoppingCriterion.

        var state = new OptimizationState(2, 10, TimeSpan.Zero, true, 1.0, 1, 5, 2); // Keep the state local to the operation that uses it below.

        StoppingDecision decision = criterion.Evaluate(in state, OptimizationSense.Minimize); // Compute the checkpoint decision once for the operations that follow.

        Assert.True(decision.ShouldStop); // Require the predicate for this scenario to hold.
        Assert.Equal("MaxEvaluations", decision.Criterion); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for StoppingCriterionTests.