using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.PSO; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Dynamics; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Execution; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Social; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

/// <summary>
/// End-to-end calibration for the particle-level parallelism crossover point.
/// Workload is encoded as swarmSize x dimension.
/// </summary>
[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class PsoParallelCalibrationBenchmarks
{ // Keep scenario setup and checks for PsoParallelCalibrationBenchmarks together.
    private ParticleSwarmOptimizer _optimizer = null!;
    private ContinuousOptimizationProblem _problem = null!;
    private PsoParameters _sequential = null!;
    private PsoParameters _parallel = null!;
    private OptimizationOptions _runtime = null!;
    private IStoppingCriterion _stopping = null!;
    private int _swarmSize;
    private int _dimension;

    [Params(
        "32x8",
        "40x32",
        "64x64",
        "128x64",
        "256x64",
        "256x256")]
    public string Workload { get; set; } = null!;

    [GlobalSetup] // Prepare fixture state outside the timed benchmark iterations.
    public void Setup()
    { // Prepare reusable inputs outside the timed benchmark iterations.
        string[] parts = Workload.Split('x');
        _swarmSize = int.Parse(parts[0]);
        _dimension = int.Parse(parts[1]);

        _optimizer = new ParticleSwarmOptimizer();

        _problem = new ContinuousOptimizationProblem(
            BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                _dimension,
                -5.12,
                5.12),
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
            supportsParallelEvaluation: true);

        _sequential = CreateParameters(
            PsoExecutionMode.Sequential);

        _parallel = CreateParameters(
            PsoExecutionMode.Parallel);

        _runtime = new OptimizationOptions
        { // Supply the configuration values before the constructed object is used.
            Seed = 0x0123456789ABCDEFUL,
            CallbackEvents = OptimizationCallbackEvents.None
        };

        _stopping = new MaxIterationsStoppingCriterion(30);
    } // Leave the timed benchmark with its prepared inputs.

    [Benchmark(Baseline = true)]
    public OptimizationResult<double[]> Sequential() =>
        Run(_sequential);

    [Benchmark] // Include this operation in the benchmark workload.
    public OptimizationResult<double[]> Parallel() =>
        Run(_parallel);

    private PsoParameters CreateParameters(
        PsoExecutionMode mode) =>
        new()
        { // Supply the configuration values before the constructed object is used.
            SwarmSize = _swarmSize,
            Topology = new FullyConnectedTopology(),
            InfluencePolicy =
                new CanonicalBestInfluencePolicy(
                    2.05,
                    2.05),
            VelocityDynamics =
                new ClercKennedyConstrictionDynamics(4.10),
            BoundaryHandling =
                PsoBoundaryHandling.Clamp,
            VelocityLimitRangeFraction = 1.0,
            EnableParallelObjectiveEvaluation = true,
            Execution = new PsoExecutionOptions
            { // Supply the configuration values before the constructed object is used.
                Mode = mode,
                MinimumParallelWork = 0
            } // Finish setting the selected fields before passing the constructed object onward.
        };

    private OptimizationResult<double[]> Run(
        PsoParameters parameters) =>
        _optimizer.Optimize(
            _problem, // Supply the objective, search space, and optimization sense for this run.
            parameters, // Apply the method-specific configuration selected by the caller.
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            _stopping,
            _runtime);
} // End the fixture scope for PsoParallelCalibrationBenchmarks.