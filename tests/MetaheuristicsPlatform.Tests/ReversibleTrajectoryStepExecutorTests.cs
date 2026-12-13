using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Trajectory; // Bring the MetaheuristicsPlatform.Trajectory contracts into scope for this file.
using MetaheuristicsPlatform.Trajectory.Acceptance; // Bring the MetaheuristicsPlatform.Trajectory.Acceptance contracts into scope for this file.
using MetaheuristicsPlatform.Trajectory.Moves; // Use the platform contracts for proposing, evaluating, and applying moves.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ReversibleTrajectoryStepExecutorTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for ReversibleTrajectoryStepExecutorTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DeltaRejectedMoveIsNeverApplied() // Verify the scenario for delta rejected move is never applied.
    { // Set up the input and exercise the contract under test.
        var moveOperator = // Keep the move operator local to the operation that uses it below.
            new CountingAddMoveOperator(); // Construct the value used for move operator before invoking its consumers.

        var executor = // Keep the executor local to the operation that uses it below.
            new ReversibleTrajectoryStepExecutor< // Construct the value used for executor before invoking its consumers.
                IntSolution, // Bind ReversibleTrajectoryStepExecutor's generic slot 1 to IntSolution.
                AddMove, // Bind ReversibleTrajectoryStepExecutor's generic slot 2 to AddMove.
                int>( // Bind ReversibleTrajectoryStepExecutor's generic slot 3 to int.
                moveOperator, // Supply the fixture's move implementation to exercise the real transition path.
                static ( // Provide the callback that supplies this argument's behavior when invoked.
                    in IntSolution solution) => // Use the solution representation supplied by the caller.
                    solution.Value, // Pass the current scalar value used by the fixture objective.
                new GreedyAcceptancePolicy(), // Construct the value consumed as argument 3.
                new AddMoveDeltaEvaluator()); // Construct the value consumed as argument 4.

        IntSolution solution = // Keep the solution local to the operation that uses it below.
            new(10); // Construct the value used for the solution representation before invoking its consumers.

        IRandomSource random = // Resolve the random source used by the operations that follow.
            CreateRandom(); // Compute the caller's random stream using the operation and inputs below.

        AddMove move = // Keep the move local to the operation that uses it below.
            new(+5); // Construct the value used for move before invoking its consumers.

        TrajectoryStepResult result = // Keep the result local to the operation that uses it below.
            executor.Execute( // Compute result from the inputs supplied in the following call.
                ref solution, // Pass the solution representation to Execute.
                currentObjective: 10.0, // Set the current objective input explicitly for Execute.
                bestObjective: 10.0, // Set the best objective input explicitly for Execute.
                in move, // Pass the existing move by read-only reference without copying its representation.
                iteration: 1, // Supply the iteration value explicitly at this interface boundary.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                random, // Pass the caller's random stream to Execute.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            result.Accepted); // Use result's accepted as an input to False.

        Assert.True( // Require the predicate below to hold for the resulting state.
            result.UsedDeltaEvaluation); // Use result's used delta evaluation as an input to True.

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            result.MoveApplied); // Use result's move applied as an input to False.

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            result.MoveUndone); // Use result's move undone as an input to False.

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
    public void DeltaAcceptedMoveIsAppliedOnceWithoutUndo() // Verify the scenario for delta accepted move is applied once without undo.
    { // Set up the input and exercise the contract under test.
        var moveOperator = // Keep the move operator local to the operation that uses it below.
            new CountingAddMoveOperator(); // Construct the value used for move operator before invoking its consumers.

        var executor = // Keep the executor local to the operation that uses it below.
            new ReversibleTrajectoryStepExecutor< // Construct the value used for executor before invoking its consumers.
                IntSolution, // Bind ReversibleTrajectoryStepExecutor's generic slot 1 to IntSolution.
                AddMove, // Bind ReversibleTrajectoryStepExecutor's generic slot 2 to AddMove.
                int>( // Bind ReversibleTrajectoryStepExecutor's generic slot 3 to int.
                moveOperator, // Supply the fixture's move implementation to exercise the real transition path.
                static ( // Provide the callback that supplies this argument's behavior when invoked.
                    in IntSolution solution) => // Use the solution representation supplied by the caller.
                    solution.Value, // Pass the current scalar value used by the fixture objective.
                new GreedyAcceptancePolicy(), // Construct the value consumed as argument 3.
                new AddMoveDeltaEvaluator()); // Construct the value consumed as argument 4.

        IntSolution solution = // Keep the solution local to the operation that uses it below.
            new(10); // Construct the value used for the solution representation before invoking its consumers.

        IRandomSource random = // Resolve the random source used by the operations that follow.
            CreateRandom(); // Compute the caller's random stream using the operation and inputs below.

        AddMove move = // Keep the move local to the operation that uses it below.
            new(-3); // Construct the value used for move before invoking its consumers.

        TrajectoryStepResult result = // Keep the result local to the operation that uses it below.
            executor.Execute( // Compute result from the inputs supplied in the following call.
                ref solution, // Pass the solution representation to Execute.
                currentObjective: 10.0, // Set the current objective input explicitly for Execute.
                bestObjective: 10.0, // Set the best objective input explicitly for Execute.
                in move, // Pass the existing move by read-only reference without copying its representation.
                iteration: 1, // Supply the iteration value explicitly at this interface boundary.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                random, // Pass the caller's random stream to Execute.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.True( // Require the predicate below to hold for the resulting state.
            result.Accepted); // Use result's accepted as an input to True.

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
    public void FullEvaluationRejectedMoveIsUndone() // Verify the scenario for full evaluation rejected move is undone.
    { // Set up the input and exercise the contract under test.
        var moveOperator = // Keep the move operator local to the operation that uses it below.
            new CountingAddMoveOperator(); // Construct the value used for move operator before invoking its consumers.

        var executor = // Keep the executor local to the operation that uses it below.
            new ReversibleTrajectoryStepExecutor< // Construct the value used for executor before invoking its consumers.
                IntSolution, // Bind ReversibleTrajectoryStepExecutor's generic slot 1 to IntSolution.
                AddMove, // Bind ReversibleTrajectoryStepExecutor's generic slot 2 to AddMove.
                int>( // Bind ReversibleTrajectoryStepExecutor's generic slot 3 to int.
                moveOperator, // Supply the fixture's move implementation to exercise the real transition path.
                static ( // Provide the callback that supplies this argument's behavior when invoked.
                    in IntSolution solution) => // Use the solution representation supplied by the caller.
                    solution.Value, // Pass the current scalar value used by the fixture objective.
                new GreedyAcceptancePolicy()); // Construct the value consumed as argument 3.

        IntSolution solution = // Keep the solution local to the operation that uses it below.
            new(10); // Construct the value used for the solution representation before invoking its consumers.

        IRandomSource random = // Resolve the random source used by the operations that follow.
            CreateRandom(); // Compute the caller's random stream using the operation and inputs below.

        AddMove move = // Keep the move local to the operation that uses it below.
            new(+4); // Construct the value used for move before invoking its consumers.

        TrajectoryStepResult result = // Keep the result local to the operation that uses it below.
            executor.Execute( // Compute result from the inputs supplied in the following call.
                ref solution, // Pass the solution representation to Execute.
                currentObjective: 10.0, // Set the current objective input explicitly for Execute.
                bestObjective: 10.0, // Set the best objective input explicitly for Execute.
                in move, // Pass the existing move by read-only reference without copying its representation.
                iteration: 1, // Supply the iteration value explicitly at this interface boundary.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                random, // Pass the caller's random stream to Execute.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            result.Accepted); // Use result's accepted as an input to False.

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            result.UsedDeltaEvaluation); // Use result's used delta evaluation as an input to False.

        Assert.True( // Require the predicate below to hold for the resulting state.
            result.MoveApplied); // Use result's move applied as an input to True.

        Assert.True( // Require the predicate below to hold for the resulting state.
            result.MoveUndone); // Use result's move undone as an input to True.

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
    public void EvaluationExceptionRestoresSolution() // Verify the scenario for evaluation exception restores solution.
    { // Set up the input and exercise the contract under test.
        var moveOperator = // Keep the move operator local to the operation that uses it below.
            new CountingAddMoveOperator(); // Construct the value used for move operator before invoking its consumers.

        var executor = // Keep the executor local to the operation that uses it below.
            new ReversibleTrajectoryStepExecutor< // Construct the value used for executor before invoking its consumers.
                IntSolution, // Bind ReversibleTrajectoryStepExecutor's generic slot 1 to IntSolution.
                AddMove, // Bind ReversibleTrajectoryStepExecutor's generic slot 2 to AddMove.
                int>( // Bind ReversibleTrajectoryStepExecutor's generic slot 3 to int.
                moveOperator, // Supply the fixture's move implementation to exercise the real transition path.
                static ( // Provide the callback that supplies this argument's behavior when invoked.
                    in IntSolution _) => // Provide the callback evaluated by the enclosing operation.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "test"), // Supply this fixed value at argument 1 of InvalidOperationException.
                new GreedyAcceptancePolicy()); // Construct the value consumed as argument 3.

        IntSolution solution = // Keep the solution local to the operation that uses it below.
            new(10); // Construct the value used for the solution representation before invoking its consumers.

        IRandomSource random = // Resolve the random source used by the operations that follow.
            CreateRandom(); // Compute the caller's random stream using the operation and inputs below.

        AddMove move = // Keep the move local to the operation that uses it below.
            new(+4); // Construct the value used for move before invoking its consumers.

        Assert.Throws<InvalidOperationException>( // Check how the operation rejects this invalid input or state.
            () => // Defer the invalid call until the assertion can observe its exception.
                executor.Execute( // Supply the final input to Execute before using its outcome.
                    ref solution, // Pass the solution representation to Execute.
                    currentObjective: 10.0, // Set the current objective input explicitly for Execute.
                    bestObjective: 10.0, // Set the best objective input explicitly for Execute.
                    in move, // Pass the existing move by read-only reference without copying its representation.
                    iteration: 1, // Supply the iteration value explicitly at this interface boundary.
                    OptimizationSense.Minimize, // Treat lower objective values as preferable.
                    random, // Pass the caller's random stream to Execute.
                    TestContext.Current.CancellationToken)); // Pass the caller's cancellation signal to Execute.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            10, // Supply the expected value from the fixture's contract.
            solution.Value); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1, // Supply the expected value from the fixture's contract.
            moveOperator.UndoCount); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    private static IRandomSource CreateRandom() => // Construct the random consumed by the caller.
        Xoshiro256StarStarRandomSourceFactory // Produce the result of CreateRandom from this expression.
            .Instance // Read or invoke the instance member on the value produced above.
            .Create(123UL); // Read or invoke the create member on the value produced above.

    private readonly record struct IntSolution( // Keep the supplied values together in the IntSolution record.
        int Value); // Receive the value through the int contract.

    private readonly record struct AddMove( // Keep the supplied values together in the AddMove record.
        int Delta); // Receive the delta through the int contract.

    private sealed class CountingAddMoveOperator : // Keep the fixture inputs and operations supplied by CountingAddMoveOperator together.
        IReversibleMoveOperator< // Supply the type arguments used by IReversibleMoveOperator.
            IntSolution, // Bind IReversibleMoveOperator's generic slot 1 to IntSolution.
            AddMove, // Bind IReversibleMoveOperator's generic slot 2 to AddMove.
            int> // Bind IReversibleMoveOperator's generic slot 3 to int.
    { // Keep scenario setup and checks for CountingAddMoveOperator together.
        public int ApplyCount { get; private set; } // Expose the apply count through this member.

        public int UndoCount { get; private set; } // Expose the undo count through this member.

        public int CaptureUndo( // Capture the fixture's undo information before the proposed mutation can change the solution.
            in IntSolution solution, // Use the solution representation supplied by the caller.
            in AddMove move) => // Receive the move through the AddMove contract.
            solution.Value; // Produce the result of CaptureUndo from this expression.

        public void Apply( // Apply the selected operation to the supplied candidate or search state.
            ref IntSolution solution, // Allow this operation to update the solution representation in the caller.
            in AddMove move) // Receive the move through the AddMove contract.
        { // Apply the proposed operation to the supplied candidate or state.
            ApplyCount++; // Advance the apply count before processing the next candidate.

            solution = // Update the solution representation for the current search step.
                new IntSolution( // Use this value for the solution update.
                    solution.Value + // Include this value in the accumulated sum.
                    move.Delta); // Include this value in the accumulated sum.
        } // End the update before the surrounding search consumes the resulting state.

        public void Undo( // Restore fixture state using the information captured before the update.
            ref IntSolution solution, // Allow this operation to update the solution representation in the caller.
            in AddMove move, // Receive the move through the AddMove contract.
            in int undo) // Receive the undo through the int contract.
        { // Limit intermediate state for Undo to the current operation.
            UndoCount++; // Advance the undo count before processing the next candidate.

            solution = // Update the solution representation for the current search step.
                new IntSolution( // Use this value for the solution update.
                    undo); // Supply undo as input 1 to IntSolution.
        } // Return control to the caller after Undo completes.
    } // End the fixture scope for CountingAddMoveOperator.

    private sealed class AddMoveDeltaEvaluator : // Keep the fixture inputs and operations supplied by AddMoveDeltaEvaluator together.
        IMoveObjectiveDeltaEvaluator< // Supply the type arguments used by IMoveObjectiveDeltaEvaluator.
            IntSolution, // Bind IMoveObjectiveDeltaEvaluator's generic slot 1 to IntSolution.
            AddMove> // Bind IMoveObjectiveDeltaEvaluator's generic slot 2 to AddMove.
    { // Keep scenario setup and checks for AddMoveDeltaEvaluator together.
        public bool TryEvaluateCandidateObjective( // Attempt a candidate evaluation and use the success flag to indicate whether an objective is available.
            in IntSolution solution, // Use the solution representation supplied by the caller.
            double currentObjective, // Receive the objective already associated with the incumbent solution.
            in AddMove move, // Receive the move through the AddMove contract.
            out double candidateObjective) // Use the proposed candidate objective supplied by the caller.
        { // Attempt the operation while keeping an explicit outcome for the caller.
            candidateObjective = // Update the proposed candidate objective for the current search step.
                currentObjective + // Include the incumbent objective as an additive contribution.
                move.Delta; // Include this value in the accumulated sum.

            return true; // Report that the attempted operation succeeded.
        } // Return the outcome after resolving the method's success and failure paths.
    } // End the fixture scope for AddMoveDeltaEvaluator.
} // End the fixture scope for ReversibleTrajectoryStepExecutorTests.