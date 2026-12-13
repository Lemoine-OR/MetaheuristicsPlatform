using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Trajectory; // Bring the MetaheuristicsPlatform.Trajectory contracts into scope for this file.
using MetaheuristicsPlatform.Trajectory.Acceptance; // Bring the MetaheuristicsPlatform.Trajectory.Acceptance contracts into scope for this file.
using MetaheuristicsPlatform.Trajectory.Moves; // Use the platform contracts for proposing, evaluating, and applying moves.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ClonedTrajectoryStepExecutorTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for ClonedTrajectoryStepExecutorTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DeltaRejectedMoveDoesNotClone() // Verify the scenario for delta rejected move does not clone.
    { // Set up the input and exercise the contract under test.
        int cloneCount = 0; // Track the clone count separately from the candidate data.

        var executor = // Keep the executor local to the operation that uses it below.
            new ClonedTrajectoryStepExecutor< // Construct the value used for executor before invoking its consumers.
                IntSolution, // Bind ClonedTrajectoryStepExecutor's generic slot 1 to IntSolution.
                AddMove>( // Bind ClonedTrajectoryStepExecutor's generic slot 2 to AddMove.
                new AddMoveOperator(), // Construct the value consumed as argument 1.
                ( // Provide the callback that supplies this argument's behavior when invoked.
                    in IntSolution solution) => // Use the solution representation supplied by the caller.
                { // Keep the callback's work scoped to the current invocation.
                    cloneCount++; // Advance the clone count before processing the next candidate.
                    return solution; // Return the solution representation to the caller.
                }, // Finish the fixture input before running or checking the operation.
                static ( // Provide the callback that supplies this argument's behavior when invoked.
                    in IntSolution solution) => // Use the solution representation supplied by the caller.
                    solution.Value, // Pass the current scalar value used by the fixture objective.
                new GreedyAcceptancePolicy(), // Construct the value consumed as argument 4.
                new AddMoveDeltaEvaluator()); // Construct the value consumed as argument 5.

        IntSolution solution = // Keep the solution local to the operation that uses it below.
            new(10); // Construct the value used for the solution representation before invoking its consumers.

        IRandomSource random = // Resolve the random source used by the operations that follow.
            CreateRandom(); // Compute the caller's random stream using the operation and inputs below.

        AddMove move = // Keep the move local to the operation that uses it below.
            new(+1); // Construct the value used for move before invoking its consumers.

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

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0, // Supply the expected value from the fixture's contract.
            cloneCount); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            10, // Supply the expected value from the fixture's contract.
            solution.Value); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AcceptedMoveReplacesValueTypeSolution() // Verify the scenario for accepted move replaces value type solution.
    { // Set up the input and exercise the contract under test.
        var executor = // Keep the executor local to the operation that uses it below.
            new ClonedTrajectoryStepExecutor< // Construct the value used for executor before invoking its consumers.
                IntSolution, // Bind ClonedTrajectoryStepExecutor's generic slot 1 to IntSolution.
                AddMove>( // Bind ClonedTrajectoryStepExecutor's generic slot 2 to AddMove.
                new AddMoveOperator(), // Construct the value consumed as argument 1.
                static ( // Provide the callback that supplies this argument's behavior when invoked.
                    in IntSolution solution) => // Use the solution representation supplied by the caller.
                    solution, // Pass the fixture solution whose transition is being checked.
                static ( // Provide the callback that supplies this argument's behavior when invoked.
                    in IntSolution solution) => // Use the solution representation supplied by the caller.
                    solution.Value, // Pass the current scalar value used by the fixture objective.
                new GreedyAcceptancePolicy()); // Construct the value consumed as argument 4.

        IntSolution solution = // Keep the solution local to the operation that uses it below.
            new(10); // Construct the value used for the solution representation before invoking its consumers.

        IRandomSource random = // Resolve the random source used by the operations that follow.
            CreateRandom(); // Compute the caller's random stream using the operation and inputs below.

        AddMove move = // Keep the move local to the operation that uses it below.
            new(-2); // Construct the value used for move before invoking its consumers.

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
            8, // Supply the expected value from the fixture's contract.
            solution.Value); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    private static IRandomSource CreateRandom() => // Construct the random consumed by the caller.
        Xoshiro256StarStarRandomSourceFactory // Produce the result of CreateRandom from this expression.
            .Instance // Read or invoke the instance member on the value produced above.
            .Create(456UL); // Read or invoke the create member on the value produced above.

    private readonly record struct IntSolution( // Keep the supplied values together in the IntSolution record.
        int Value); // Receive the value through the int contract.

    private readonly record struct AddMove( // Keep the supplied values together in the AddMove record.
        int Delta); // Receive the delta through the int contract.

    private sealed class AddMoveOperator : // Keep the fixture inputs and operations supplied by AddMoveOperator together.
        IMoveOperator< // Supply the type arguments used by IMoveOperator.
            IntSolution, // Bind IMoveOperator's generic slot 1 to IntSolution.
            AddMove> // Bind IMoveOperator's generic slot 2 to AddMove.
    { // Keep scenario setup and checks for AddMoveOperator together.
        public void Apply( // Apply the selected operation to the supplied candidate or search state.
            ref IntSolution solution, // Allow this operation to update the solution representation in the caller.
            in AddMove move) // Receive the move through the AddMove contract.
        { // Apply the proposed operation to the supplied candidate or state.
            solution = // Update the solution representation for the current search step.
                new IntSolution( // Use this value for the solution update.
                    solution.Value + // Include this value in the accumulated sum.
                    move.Delta); // Include this value in the accumulated sum.
        } // End the update before the surrounding search consumes the resulting state.
    } // End the fixture scope for AddMoveOperator.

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
} // End the fixture scope for ClonedTrajectoryStepExecutorTests.