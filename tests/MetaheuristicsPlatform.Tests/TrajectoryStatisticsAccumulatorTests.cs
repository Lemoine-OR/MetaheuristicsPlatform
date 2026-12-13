using MetaheuristicsPlatform.Trajectory; // Bring the MetaheuristicsPlatform.Trajectory contracts into scope for this file.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class TrajectoryStatisticsAccumulatorTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for TrajectoryStatisticsAccumulatorTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void StatisticsSeparateEvaluationAndTransitionKinds() // Verify the scenario for statistics separate evaluation and transition kinds.
    { // Set up the input and exercise the contract under test.
        var statistics = // Keep the statistics local to the operation that uses it below.
            new TrajectoryStatisticsAccumulator(); // Construct the value used for statistics before invoking its consumers.

        var improving = // Keep the improving local to the operation that uses it below.
            new TrajectoryStepResult( // Construct the value used for improving before invoking its consumers.
                Accepted: true, // Set the accepted input explicitly for TrajectoryStepResult.
                UsedDeltaEvaluation: true, // Set the used delta evaluation input explicitly for TrajectoryStepResult.
                MoveApplied: true, // Set the move applied input explicitly for TrajectoryStepResult.
                MoveUndone: false, // Set the move undone input explicitly for TrajectoryStepResult.
                PreviousObjective: 10.0, // Set the previous objective input explicitly for TrajectoryStepResult.
                CandidateObjective: 8.0, // Set the candidate objective input explicitly for TrajectoryStepResult.
                ResultingObjective: 8.0, // Set the resulting objective input explicitly for TrajectoryStepResult.
                Quality: // Set the quality input explicitly for TrajectoryStepResult.
                    TrajectoryTransitionQuality.Improving); // Finish establishing the local improving before using it below.

        var worsening = // Keep the worsening local to the operation that uses it below.
            new TrajectoryStepResult( // Construct the value used for worsening before invoking its consumers.
                Accepted: false, // Set the accepted input explicitly for TrajectoryStepResult.
                UsedDeltaEvaluation: false, // Set the used delta evaluation input explicitly for TrajectoryStepResult.
                MoveApplied: true, // Set the move applied input explicitly for TrajectoryStepResult.
                MoveUndone: true, // Set the move undone input explicitly for TrajectoryStepResult.
                PreviousObjective: 8.0, // Set the previous objective input explicitly for TrajectoryStepResult.
                CandidateObjective: 9.0, // Set the candidate objective input explicitly for TrajectoryStepResult.
                ResultingObjective: 8.0, // Set the resulting objective input explicitly for TrajectoryStepResult.
                Quality: // Set the quality input explicitly for TrajectoryStepResult.
                    TrajectoryTransitionQuality.Worsening); // Finish establishing the local worsening before using it below.

        statistics.Record( // Run Record at this point so subsequent work observes the recorded state.
            in improving); // Pass improving by read-only reference to Record.

        statistics.Record( // Run Record at this point so subsequent work observes the recorded state.
            in worsening); // Pass worsening by read-only reference to Record.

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