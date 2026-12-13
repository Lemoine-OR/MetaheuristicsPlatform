using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Trajectory;
using MetaheuristicsPlatform.Trajectory.Acceptance;
using MetaheuristicsPlatform.Trajectory.Moves;

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ClonedTrajectoryStepExecutorTests
{ // Keep scenario setup and checks for ClonedTrajectoryStepExecutorTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DeltaRejectedMoveDoesNotClone()
    { // Set up the input and exercise the contract under test.
        int cloneCount = 0;

        var executor =
            new ClonedTrajectoryStepExecutor<
                IntSolution,
                AddMove>(
                new AddMoveOperator(),
                (
                    in IntSolution solution) =>
                {
                    cloneCount++;
                    return solution;
                },
                static (
                    in IntSolution solution) =>
                    solution.Value,
                new GreedyAcceptancePolicy(),
                new AddMoveDeltaEvaluator());

        IntSolution solution =
            new(10);

        IRandomSource random = // Resolve the random source used by the operations that follow.
            CreateRandom();

        AddMove move =
            new(+1);

        TrajectoryStepResult result =
            executor.Execute(
                ref solution,
                currentObjective: 10.0,
                bestObjective: 10.0,
                in move,
                iteration: 1,
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                random,
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            result.Accepted);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0, // Supply the expected value from the fixture's contract.
            cloneCount); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            10, // Supply the expected value from the fixture's contract.
            solution.Value); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AcceptedMoveReplacesValueTypeSolution()
    { // Set up the input and exercise the contract under test.
        var executor =
            new ClonedTrajectoryStepExecutor<
                IntSolution,
                AddMove>(
                new AddMoveOperator(),
                static (
                    in IntSolution solution) =>
                    solution,
                static (
                    in IntSolution solution) =>
                    solution.Value,
                new GreedyAcceptancePolicy());

        IntSolution solution =
            new(10);

        IRandomSource random = // Resolve the random source used by the operations that follow.
            CreateRandom();

        AddMove move =
            new(-2);

        TrajectoryStepResult result =
            executor.Execute(
                ref solution,
                currentObjective: 10.0,
                bestObjective: 10.0,
                in move,
                iteration: 1,
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                random,
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.True( // Require the predicate below to hold for the resulting state.
            result.Accepted);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            8, // Supply the expected value from the fixture's contract.
            solution.Value); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    private static IRandomSource CreateRandom() =>
        Xoshiro256StarStarRandomSourceFactory
            .Instance
            .Create(456UL);

    private readonly record struct IntSolution(
        int Value);

    private readonly record struct AddMove(
        int Delta);

    private sealed class AddMoveOperator :
        IMoveOperator<
            IntSolution,
            AddMove>
    { // Keep scenario setup and checks for AddMoveOperator together.
        public void Apply(
            ref IntSolution solution,
            in AddMove move)
        {
            solution =
                new IntSolution(
                    solution.Value +
                    move.Delta);
        }
    } // End the fixture scope for AddMoveOperator.

    private sealed class AddMoveDeltaEvaluator :
        IMoveObjectiveDeltaEvaluator<
            IntSolution,
            AddMove>
    { // Keep scenario setup and checks for AddMoveDeltaEvaluator together.
        public bool TryEvaluateCandidateObjective(
            in IntSolution solution,
            double currentObjective,
            in AddMove move,
            out double candidateObjective)
        {
            candidateObjective =
                currentObjective +
                move.Delta;

            return true;
        }
    } // End the fixture scope for AddMoveDeltaEvaluator.
} // End the fixture scope for ClonedTrajectoryStepExecutorTests.