using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.SA; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Trajectory;
using MetaheuristicsPlatform.Trajectory.Moves; // Use the platform contracts for proposing, evaluating, and applying moves.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class SimulatedAnnealingTransitionBenchmarks
{ // Keep scenario setup and checks for SimulatedAnnealingTransitionBenchmarks together.
    private double[] _deltaSolution = null!;
    private double[] _fullSolution = null!;
    private IRandomSource _deltaRandom = null!;
    private IRandomSource _fullRandom = null!;

    private ReversibleTrajectoryStepExecutor<
        double[],
        SetComponentMove,
        double> _deltaExecutor = null!;

    private ReversibleTrajectoryStepExecutor<
        double[],
        SetComponentMove,
        double> _fullExecutor = null!;

    private SetComponentMove _move;

    [Params(128, 1024, 8192)]
    public int Dimension { get; set; }

    [GlobalSetup] // Prepare fixture state outside the timed benchmark iterations.
    public void Setup()
    { // Prepare reusable inputs outside the timed benchmark iterations.
        _deltaSolution =
            new double[Dimension];

        _fullSolution =
            new double[Dimension];

        _move =
            new SetComponentMove(
                Index: Dimension / 2,
                NewValue: 1.0);

        var moveOperator =
            new SetComponentMoveOperator();

        _deltaExecutor =
            new ReversibleTrajectoryStepExecutor<
                double[],
                SetComponentMove,
                double>(
                moveOperator,
                EvaluateSphere,
                new MetropolisAcceptancePolicy(
                    temperature: 1e-9),
                new SphereSetDeltaEvaluator());

        _fullExecutor =
            new ReversibleTrajectoryStepExecutor<
                double[],
                SetComponentMove,
                double>(
                moveOperator,
                EvaluateSphere,
                new MetropolisAcceptancePolicy(
                    temperature: 1e-9));

        _deltaRandom =
            Xoshiro256StarStarRandomSourceFactory
                .Instance
                .Create(123UL);

        _fullRandom =
            Xoshiro256StarStarRandomSourceFactory
                .Instance
                .Create(456UL);
    } // Leave the timed benchmark with its prepared inputs.

    [Benchmark(Baseline = true)]
    public TrajectoryStepResult FullEvaluationReject()
    {
        SetComponentMove move =
            _move;

        return
            _fullExecutor.Execute(
                ref _fullSolution,
                currentObjective: 0.0,
                bestObjective: 0.0,
                in move,
                iteration: 1,
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                _fullRandom);
    }

    [Benchmark] // Include this operation in the benchmark workload.
    public TrajectoryStepResult DeltaEvaluationReject()
    {
        SetComponentMove move =
            _move;

        return
            _deltaExecutor.Execute(
                ref _deltaSolution,
                currentObjective: 0.0,
                bestObjective: 0.0,
                in move,
                iteration: 1,
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                _deltaRandom);
    }

    private static double EvaluateSphere(
        in double[] solution)
    {
        double sum = 0.0;

        for (int i = 0;
             i < solution.Length;
             i++)
        { // Process the current item selected by the i index.
            sum +=
                solution[i] *
                solution[i];
        } // Finish the current indexed update before advancing i.

        return sum;
    }

    private readonly record struct SetComponentMove(
        int Index,
        double NewValue);

    private sealed class SetComponentMoveOperator :
        IReversibleMoveOperator<
            double[],
            SetComponentMove,
            double>
    { // Keep scenario setup and checks for SetComponentMoveOperator together.
        public double CaptureUndo(
            in double[] solution,
            in SetComponentMove move) =>
            solution[move.Index];

        public void Apply(
            ref double[] solution,
            in SetComponentMove move)
        {
            solution[move.Index] =
                move.NewValue;
        }

        public void Undo(
            ref double[] solution,
            in SetComponentMove move,
            in double undo)
        {
            solution[move.Index] =
                undo;
        }
    } // End the fixture scope for SetComponentMoveOperator.

    private sealed class SphereSetDeltaEvaluator :
        IMoveObjectiveDeltaEvaluator<
            double[],
            SetComponentMove>
    { // Keep scenario setup and checks for SphereSetDeltaEvaluator together.
        public bool TryEvaluateCandidateObjective(
            in double[] solution,
            double currentObjective, // Receive the objective already associated with the incumbent solution.
            in SetComponentMove move,
            out double candidateObjective)
        {
            double old =
                solution[move.Index];

            candidateObjective =
                currentObjective -
                old * old +
                move.NewValue *
                move.NewValue;

            return true;
        }
    } // End the fixture scope for SphereSetDeltaEvaluator.
} // End the fixture scope for SimulatedAnnealingTransitionBenchmarks.