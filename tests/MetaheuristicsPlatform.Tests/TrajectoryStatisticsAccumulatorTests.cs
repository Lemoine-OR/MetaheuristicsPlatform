using MetaheuristicsPlatform.Trajectory;

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class TrajectoryStatisticsAccumulatorTests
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

        Assert.Equal(
            2,
            statistics.Attempts);

        Assert.Equal(
            1,
            statistics.Accepted);

        Assert.Equal(
            1,
            statistics.Rejected);

        Assert.Equal(
            1,
            statistics.Improving);

        Assert.Equal(
            1,
            statistics.Worsening);

        Assert.Equal(
            1,
            statistics.DeltaEvaluations);

        Assert.Equal(
            1,
            statistics.FullEvaluations);

        Assert.Equal(
            2,
            statistics.AppliedMoves);

        Assert.Equal(
            1,
            statistics.UndoneMoves);

        Assert.Equal(
            0.5,
            statistics.AcceptanceRatio);
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for TrajectoryStatisticsAccumulatorTests.