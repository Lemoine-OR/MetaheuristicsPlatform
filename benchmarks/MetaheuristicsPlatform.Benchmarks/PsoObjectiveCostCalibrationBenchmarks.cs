using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.PSO; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Dynamics; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Execution; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Social; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

/// <summary>
/// Measures how objective-function cost changes the value of parallel evaluation.
/// </summary>
[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class PsoObjectiveCostCalibrationBenchmarks
{ // Keep scenario setup and checks for PsoObjectiveCostCalibrationBenchmarks together.
    private ParticleSwarmOptimizer _optimizer = null!;
    private ContinuousOptimizationProblem _cheapProblem = null!;
    private ContinuousOptimizationProblem _mediumProblem = null!;
    private PsoParameters _sequential = null!;
    private PsoParameters _parallel = null!;
    private OptimizationOptions _runtime = null!;
    private IStoppingCriterion _stopping = null!;

    [Params(64, 256)]
    public int SwarmSize { get; set; }

    [Params(32, 128)]
    public int Dimension { get; set; }

    [GlobalSetup] // Prepare fixture state outside the timed benchmark iterations.
    public void Setup()
    { // Prepare reusable inputs outside the timed benchmark iterations.
        _optimizer = new ParticleSwarmOptimizer();

        IBoundedContinuousSearchSpace space =
            BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                Dimension,
                -5.12,
                5.12);

        _cheapProblem = new ContinuousOptimizationProblem(
            space,
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            static position =>
            {
                double sum = 0.0;

                for (int i = 0; i < position.Length; i++) // Visit each element of position in index order.
                { // Process the current item selected by the i index.
                    sum += position[i] * position[i];
                } // Finish the current indexed update before advancing i.

                return sum;
            },
            supportsParallelEvaluation: true,
            evaluationCostHint:
                EvaluationCostHint.Trivial,
            evaluationVariabilityHint:
                EvaluationVariabilityHint.Uniform);

        _mediumProblem = new ContinuousOptimizationProblem(
            space,
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            static position =>
            {
                double sum = 0.0;

                for (int i = 0; i < position.Length; i++) // Visit each element of position in index order.
                { // Process the current item selected by the i index.
                    double x = position[i];

                    // Deliberately more CPU-intensive but deterministic/pure.
                    double local = x * x;
                    local += 10.0 * (1.0 - Math.Cos(2.0 * Math.PI * x));
                    local += Math.Abs(Math.Sin(x)) * 0.01;
                    sum += local;
                } // Finish the current indexed update before advancing i.

                return sum;
            },
            supportsParallelEvaluation: true,
            evaluationCostHint:
                EvaluationCostHint.Medium,
            evaluationVariabilityHint:
                EvaluationVariabilityHint.Uniform);

        _sequential = CreateParameters(
            PsoExecutionMode.Sequential);

        _parallel = CreateParameters(
            PsoExecutionMode.Parallel);

        _runtime = new OptimizationOptions
        { // Supply the configuration values before the constructed object is used.
            Seed = 0x0BADF00DUL,
            CallbackEvents = OptimizationCallbackEvents.None
        };

        _stopping = new MaxIterationsStoppingCriterion(20);
    } // Leave the timed benchmark with its prepared inputs.

    [Benchmark(Baseline = true)]
    public OptimizationResult<double[]> CheapSequential() =>
        Run(_cheapProblem, _sequential);

    [Benchmark] // Include this operation in the benchmark workload.
    public OptimizationResult<double[]> CheapParallel() =>
        Run(_cheapProblem, _parallel);

    [Benchmark] // Include this operation in the benchmark workload.
    public OptimizationResult<double[]> MediumSequential() =>
        Run(_mediumProblem, _sequential);

    [Benchmark] // Include this operation in the benchmark workload.
    public OptimizationResult<double[]> MediumParallel() =>
        Run(_mediumProblem, _parallel);

    private PsoParameters CreateParameters(
        PsoExecutionMode mode) =>
        new()
        { // Supply the configuration values before the constructed object is used.
            SwarmSize = SwarmSize,
            Topology = new FullyConnectedTopology(),
            InfluencePolicy =
                new CanonicalBestInfluencePolicy(
                    2.05,
                    2.05),
            VelocityDynamics =
                new ClercKennedyConstrictionDynamics(4.10),
            Execution = new PsoExecutionOptions
            { // Supply the configuration values before the constructed object is used.
                Mode = mode,
                MinimumParallelWork = 0
            }, // Finish setting the selected fields before passing the constructed object onward.
            EnableParallelObjectiveEvaluation = true
        };

    private OptimizationResult<double[]> Run(
        ContinuousOptimizationProblem problem,
        PsoParameters parameters) =>
        _optimizer.Optimize(
            problem, // Supply the objective, search space, and optimization sense for this run.
            parameters, // Apply the method-specific configuration selected by the caller.
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            _stopping,
            _runtime);
} // End the fixture scope for PsoObjectiveCostCalibrationBenchmarks.