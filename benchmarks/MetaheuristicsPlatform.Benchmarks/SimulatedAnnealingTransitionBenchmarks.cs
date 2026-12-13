using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.SA; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Trajectory; // Bring the MetaheuristicsPlatform.Trajectory contracts into scope for this file.
using MetaheuristicsPlatform.Trajectory.Moves; // Use the platform contracts for proposing, evaluating, and applying moves.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class SimulatedAnnealingTransitionBenchmarks // Keep the benchmark operation with the reusable inputs that define its workload.
{ // Keep scenario setup and checks for SimulatedAnnealingTransitionBenchmarks together.
    private double[] _deltaSolution = null!; // Retain the fixture's delta solution for use across its operations.
    private double[] _fullSolution = null!; // Retain the fixture's full solution for use across its operations.
    private IRandomSource _deltaRandom = null!; // Retain the fixture's delta random for use across its operations.
    private IRandomSource _fullRandom = null!; // Retain the fixture's full random for use across its operations.

    private ReversibleTrajectoryStepExecutor< // Retain the fixture's delta executor for use across its operations.
        double[], // Bind ReversibleTrajectoryStepExecutor's generic slot 1 to double[].
        SetComponentMove, // Bind ReversibleTrajectoryStepExecutor's generic slot 2 to SetComponentMove.
        double> _deltaExecutor = null!; // Bind ReversibleTrajectoryStepExecutor's generic slot 3 to double.

    private ReversibleTrajectoryStepExecutor< // Retain the fixture's full executor for use across its operations.
        double[], // Bind ReversibleTrajectoryStepExecutor's generic slot 1 to double[].
        SetComponentMove, // Bind ReversibleTrajectoryStepExecutor's generic slot 2 to SetComponentMove.
        double> _fullExecutor = null!; // Bind ReversibleTrajectoryStepExecutor's generic slot 3 to double.

    private SetComponentMove _move; // Retain the fixture's move for use across its operations.

    [Params(128, 1024, 8192)] // Measure separate cases for the supplied parameter values.
    public int Dimension { get; set; } // Allow the benchmark runner to set the representation dimension for each case.

    [GlobalSetup] // Prepare fixture state outside the timed benchmark iterations.
    public void Setup() // Prepare reusable input outside the measured workload.
    { // Prepare reusable inputs outside the timed benchmark iterations.
        _deltaSolution = // Set the delta solution for later work on this path.
            new double[Dimension]; // Use this value for the delta solution update.

        _fullSolution = // Set the full solution for later work on this path.
            new double[Dimension]; // Use this value for the full solution update.

        _move = // Set the move for later work on this path.
            new SetComponentMove( // Use this value for the move update.
                Index: Dimension / 2, // Set the index input explicitly for SetComponentMove.
                NewValue: 1.0); // Supply this fixed value at argument 2 of SetComponentMove.

        var moveOperator = // Keep the move operator local to the operation that uses it below.
            new SetComponentMoveOperator(); // Construct the value used for move operator before invoking its consumers.

        _deltaExecutor = // Set the delta executor for later work on this path.
            new ReversibleTrajectoryStepExecutor< // Use this value for the delta executor update.
                double[], // Bind ReversibleTrajectoryStepExecutor's generic slot 1 to double[].
                SetComponentMove, // Bind ReversibleTrajectoryStepExecutor's generic slot 2 to SetComponentMove.
                double>( // Bind ReversibleTrajectoryStepExecutor's generic slot 3 to double.
                moveOperator, // Supply the fixture's move implementation to exercise the real transition path.
                EvaluateSphere, // Use the sphere objective when scoring the changed candidate.
                new MetropolisAcceptancePolicy( // Construct the value consumed as argument 3.
                    temperature: 1e-9), // Supply this fixed value at argument 1 of MetropolisAcceptancePolicy.
                new SphereSetDeltaEvaluator()); // Construct the value consumed as argument 4.

        _fullExecutor = // Set the full executor for later work on this path.
            new ReversibleTrajectoryStepExecutor< // Use this value for the full executor update.
                double[], // Bind ReversibleTrajectoryStepExecutor's generic slot 1 to double[].
                SetComponentMove, // Bind ReversibleTrajectoryStepExecutor's generic slot 2 to SetComponentMove.
                double>( // Bind ReversibleTrajectoryStepExecutor's generic slot 3 to double.
                moveOperator, // Supply the fixture's move implementation to exercise the real transition path.
                EvaluateSphere, // Use the sphere objective when scoring the changed candidate.
                new MetropolisAcceptancePolicy( // Construct the value consumed as argument 3.
                    temperature: 1e-9)); // Supply this fixed value at argument 1 of MetropolisAcceptancePolicy.

        _deltaRandom = // Replace the delta random with the value returned by Create.
            Xoshiro256StarStarRandomSourceFactory // Use the result of Create to refresh the delta random.
                .Instance // Read or invoke the instance member on the value produced above.
                .Create(123UL); // Read or invoke the create member on the value produced above.

        _fullRandom = // Replace the full random with the value returned by Create.
            Xoshiro256StarStarRandomSourceFactory // Use the result of Create to refresh the full random.
                .Instance // Read or invoke the instance member on the value produced above.
                .Create(456UL); // Read or invoke the create member on the value produced above.
    } // Leave the timed benchmark with its prepared inputs.

    [Benchmark(Baseline = true)] // Use this workload as the benchmark ratio reference.
    public TrajectoryStepResult FullEvaluationReject() // Expose the result of full evaluation reject through the TrajectoryStepResult contract.
    { // Prepare the local state needed to produce the result of FullEvaluationReject.
        SetComponentMove move = // Keep the move local to the operation that uses it below.
            _move; // Keep _move as the initial move for this operation.

        return // Return the result produced by Execute directly to the caller.
            _fullExecutor.Execute( // Compute the value returned to the caller at this exit point.
                ref _fullSolution, // Allow Execute to update _fullSolution in the caller's storage.
                currentObjective: 0.0, // Set the current objective input explicitly for Execute.
                bestObjective: 0.0, // Set the best objective input explicitly for Execute.
                in move, // Pass move by read-only reference to Execute.
                iteration: 1, // Set the iteration input explicitly for Execute.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                _fullRandom); // Supply _fullRandom as input 7 to Execute.
    } // End FullEvaluationReject after resolving its result or failure path.

    [Benchmark] // Include this operation in the benchmark workload.
    public TrajectoryStepResult DeltaEvaluationReject() // Expose the result of delta evaluation reject through the TrajectoryStepResult contract.
    { // Prepare the local state needed to produce the result of DeltaEvaluationReject.
        SetComponentMove move = // Keep the move local to the operation that uses it below.
            _move; // Keep _move as the initial move for this operation.

        return // Return the result produced by Execute directly to the caller.
            _deltaExecutor.Execute( // Compute the value returned to the caller at this exit point.
                ref _deltaSolution, // Allow Execute to update _deltaSolution in the caller's storage.
                currentObjective: 0.0, // Set the current objective input explicitly for Execute.
                bestObjective: 0.0, // Set the best objective input explicitly for Execute.
                in move, // Pass move by read-only reference to Execute.
                iteration: 1, // Set the iteration input explicitly for Execute.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                _deltaRandom); // Supply _deltaRandom as input 7 to Execute.
    } // End DeltaEvaluationReject after resolving its result or failure path.

    private static double EvaluateSphere( // Expose the result of evaluate sphere through the double contract.
        in double[] solution) // Use the solution representation supplied by the caller.
    { // Prepare the local state needed to produce the result of EvaluateSphere.
        double sum = 0.0; // Initialize the running sum before accumulating contributions.

        for (int i = 0; // Process the indexed range using i to select the current entry.
             i < solution.Length; // Keep this pass within the range ending at solution.Length.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            sum += // Accumulate this contribution in the sum.
                solution[i] * // Use the indexed entry from the solution representation in the multiplicative term.
                solution[i]; // Use the indexed entry from the solution representation in the multiplicative term.
        } // Finish the current indexed update before advancing i.

        return sum; // Pass the resulting sum back to the caller.
    } // End EvaluateSphere after resolving its result or failure path.

    private readonly record struct SetComponentMove( // Keep the supplied values together in the SetComponentMove record.
        int Index, // Use the caller's index to scope this operation.
        double NewValue); // Receive the new value through the double contract.

    private sealed class SetComponentMoveOperator : // Keep the fixture inputs and operations supplied by SetComponentMoveOperator together.
        IReversibleMoveOperator< // Supply the type arguments used by IReversibleMoveOperator.
            double[], // Bind IReversibleMoveOperator's generic slot 1 to double[].
            SetComponentMove, // Bind IReversibleMoveOperator's generic slot 2 to SetComponentMove.
            double> // Bind IReversibleMoveOperator's generic slot 3 to double.
    { // Keep scenario setup and checks for SetComponentMoveOperator together.
        public double CaptureUndo( // Expose the result of capture undo through the double contract.
            in double[] solution, // Use the solution representation supplied by the caller.
            in SetComponentMove move) => // Receive the move through the SetComponentMove contract.
            solution[move.Index]; // Produce the result of CaptureUndo from this expression.

        public void Apply( // Apply the selected operation to the supplied candidate or search state.
            ref double[] solution, // Allow this operation to update the solution representation in the caller.
            in SetComponentMove move) // Receive the move through the SetComponentMove contract.
        { // Limit intermediate state for Apply to the current operation.
            // Write the changed coordinate identified by the move.
            solution[move.Index] =
                move.NewValue; // Store the updated value for later work in this operation.
        } // Return control to the caller after Apply completes.

        public void Undo( // Restore fixture state using the information captured before the update.
            ref double[] solution, // Allow this operation to update the solution representation in the caller.
            in SetComponentMove move, // Receive the move through the SetComponentMove contract.
            in double undo) // Receive the undo through the double contract.
        { // Limit intermediate state for Undo to the current operation.
            // Write the changed coordinate identified by the move.
            solution[move.Index] =
                undo; // Store the updated value for later work in this operation.
        } // Return control to the caller after Undo completes.
    } // End the fixture scope for SetComponentMoveOperator.

    private sealed class SphereSetDeltaEvaluator : // Keep the fixture inputs and operations supplied by SphereSetDeltaEvaluator together.
        IMoveObjectiveDeltaEvaluator< // Supply the type arguments used by IMoveObjectiveDeltaEvaluator.
            double[], // Bind IMoveObjectiveDeltaEvaluator's generic slot 1 to double[].
            SetComponentMove> // Bind IMoveObjectiveDeltaEvaluator's generic slot 2 to SetComponentMove.
    { // Keep scenario setup and checks for SphereSetDeltaEvaluator together.
        public bool TryEvaluateCandidateObjective( // Attempt a candidate evaluation and use the success flag to indicate whether an objective is available.
            in double[] solution, // Use the solution representation supplied by the caller.
            double currentObjective, // Receive the objective already associated with the incumbent solution.
            in SetComponentMove move, // Receive the move through the SetComponentMove contract.
            out double candidateObjective) // Use the proposed candidate objective supplied by the caller.
        { // Prepare the local state needed to produce the result of TryEvaluateCandidateObjective.
            double old = // Keep the old local to the operation that uses it below.
                solution[move.Index]; // Provide the initial value for the old.

            candidateObjective = // Update the proposed candidate objective for the current search step.
                currentObjective - // Use the incumbent objective as the starting value of the difference.
                old * old + // Deduct this term from the preceding value.
                move.NewValue * // Use this value as a factor in the product.
                move.NewValue; // Use this value as a factor in the product.

            return true; // Report that the attempted operation succeeded.
        } // End TryEvaluateCandidateObjective after resolving its result or failure path.
    } // End the fixture scope for SphereSetDeltaEvaluator.
} // End the fixture scope for SimulatedAnnealingTransitionBenchmarks.