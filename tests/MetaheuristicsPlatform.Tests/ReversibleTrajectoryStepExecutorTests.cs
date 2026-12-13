using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Trajectory;
using MetaheuristicsPlatform.Trajectory.Acceptance;
using MetaheuristicsPlatform.Trajectory.Moves;

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ReversibleTrajectoryStepExecutorTests
{ // Keep scenario setup and checks for ReversibleTrajectoryStepExecutorTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DeltaRejectedMoveIsNeverApplied()
    { // Set up the input and exercise the contract under test.
        var moveOperator =
            new CountingAddMoveOperator();

        var executor =
            new ReversibleTrajectoryStepExecutor<
                IntSolution,
                AddMove,
                int>(
                moveOperator,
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
            new(+5);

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

        Assert.True( // Require the predicate below to hold for the resulting state.
            result.UsedDeltaEvaluation);

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            result.MoveApplied);

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            result.MoveUndone);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            10, // Supply the expected value from the fixture's contract.
            solution.Value); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0, // Supply the expected value from the fixture's contract.
            moveOperator.ApplyCount); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0, // Supply the expected value from the fixture's contract.
            moveOperator.UndoCount); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DeltaAcceptedMoveIsAppliedOnceWithoutUndo()
    { // Set up the input and exercise the contract under test.
        var moveOperator =
            new CountingAddMoveOperator();

        var executor =
            new ReversibleTrajectoryStepExecutor<
                IntSolution,
                AddMove,
                int>(
                moveOperator,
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
            new(-3);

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
            7, // Supply the expected value from the fixture's contract.
            solution.Value); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1, // Supply the expected value from the fixture's contract.
            moveOperator.ApplyCount); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0, // Supply the expected value from the fixture's contract.
            moveOperator.UndoCount); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FullEvaluationRejectedMoveIsUndone()
    { // Set up the input and exercise the contract under test.
        var moveOperator =
            new CountingAddMoveOperator();

        var executor =
            new ReversibleTrajectoryStepExecutor<
                IntSolution,
                AddMove,
                int>(
                moveOperator,
                static (
                    in IntSolution solution) =>
                    solution.Value,
                new GreedyAcceptancePolicy());

        IntSolution solution =
            new(10);

        IRandomSource random = // Resolve the random source used by the operations that follow.
            CreateRandom();

        AddMove move =
            new(+4);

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

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            result.UsedDeltaEvaluation);

        Assert.True( // Require the predicate below to hold for the resulting state.
            result.MoveApplied);

        Assert.True( // Require the predicate below to hold for the resulting state.
            result.MoveUndone);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            10, // Supply the expected value from the fixture's contract.
            solution.Value); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1, // Supply the expected value from the fixture's contract.
            moveOperator.ApplyCount); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1, // Supply the expected value from the fixture's contract.
            moveOperator.UndoCount); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EvaluationExceptionRestoresSolution()
    { // Set up the input and exercise the contract under test.
        var moveOperator =
            new CountingAddMoveOperator();

        var executor =
            new ReversibleTrajectoryStepExecutor<
                IntSolution,
                AddMove,
                int>(
                moveOperator,
                static (
                    in IntSolution _) =>
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "test"),
                new GreedyAcceptancePolicy());

        IntSolution solution =
            new(10);

        IRandomSource random = // Resolve the random source used by the operations that follow.
            CreateRandom();

        AddMove move =
            new(+4);

        Assert.Throws<InvalidOperationException>(
            () =>
                executor.Execute(
                    ref solution,
                    currentObjective: 10.0,
                    bestObjective: 10.0,
                    in move,
                    iteration: 1,
                    OptimizationSense.Minimize, // Treat lower objective values as preferable.
                    random,
                    TestContext.Current.CancellationToken));

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            10, // Supply the expected value from the fixture's contract.
            solution.Value); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1, // Supply the expected value from the fixture's contract.
            moveOperator.UndoCount); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    private static IRandomSource CreateRandom() =>
        Xoshiro256StarStarRandomSourceFactory
            .Instance
            .Create(123UL);

    private readonly record struct IntSolution(
        int Value);

    private readonly record struct AddMove(
        int Delta);

    private sealed class CountingAddMoveOperator :
        IReversibleMoveOperator<
            IntSolution,
            AddMove,
            int>
    { // Keep scenario setup and checks for CountingAddMoveOperator together.
        public int ApplyCount { get; private set; }

        public int UndoCount { get; private set; }

        public int CaptureUndo(
            in IntSolution solution,
            in AddMove move) =>
            solution.Value;

        public void Apply(
            ref IntSolution solution,
            in AddMove move)
        {
            ApplyCount++;

            solution =
                new IntSolution(
                    solution.Value +
                    move.Delta);
        }

        public void Undo(
            ref IntSolution solution,
            in AddMove move,
            in int undo)
        {
            UndoCount++;

            solution =
                new IntSolution(
                    undo);
        }
    } // End the fixture scope for CountingAddMoveOperator.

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
} // End the fixture scope for ReversibleTrajectoryStepExecutorTests.