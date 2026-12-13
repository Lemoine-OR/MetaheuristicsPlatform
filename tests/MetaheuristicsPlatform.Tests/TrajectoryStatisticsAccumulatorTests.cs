using MetaheuristicsPlatform.Trajectory;

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class TrajectoryStatisticsAccumulatorTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for TrajectoryStatisticsAccumulatorTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void StatisticsSeparateEvaluationAndTransitionKinds()
    { // Set up the input and exercise the contract under test.
        var statistics =
            new TrajectoryStatisticsAccumulator();

        var improving =
            new TrajectoryStepResult(
                Accepted: true,
                UsedDeltaEvaluation: true,
                MoveApplied: true,
                MoveUndone: false,
                PreviousObjective: 10.0,
                CandidateObjective: 8.0,
                ResultingObjective: 8.0,
                Quality:
                    TrajectoryTransitionQuality.Improving);

        var worsening =
            new TrajectoryStepResult(
                Accepted: false,
                UsedDeltaEvaluation: false,
                MoveApplied: true,
                MoveUndone: true,
                PreviousObjective: 8.0,
                CandidateObjective: 9.0,
                ResultingObjective: 8.0,
                Quality:
                    TrajectoryTransitionQuality.Worsening);

        statistics.Record(
            in improving);

        statistics.Record(
            in worsening);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            2, // Supply the expected value from the fixture's contract.
            statistics.Attempts); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1, // Supply the expected value from the fixture's contract.
            statistics.Accepted); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1, // Supply the expected value from the fixture's contract.
            statistics.Rejected); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1, // Supply the expected value from the fixture's contract.
            statistics.Improving); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1, // Supply the expected value from the fixture's contract.
            statistics.Worsening); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1, // Supply the expected value from the fixture's contract.
            statistics.DeltaEvaluations); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1, // Supply the expected value from the fixture's contract.
            statistics.FullEvaluations); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            2, // Supply the expected value from the fixture's contract.
            statistics.AppliedMoves); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1, // Supply the expected value from the fixture's contract.
            statistics.UndoneMoves); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.5, // Supply the expected value from the fixture's contract.
            statistics.AcceptanceRatio); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for TrajectoryStatisticsAccumulatorTests.