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
/// Measures the performance cost of representative topology/influence combinations.
/// </summary>
[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class PsoSocialTopologyCalibrationBenchmarks
{ // Keep scenario setup and checks for PsoSocialTopologyCalibrationBenchmarks together.
    private ParticleSwarmOptimizer _optimizer = null!;
    private ContinuousOptimizationProblem _problem = null!;
    private OptimizationOptions _runtime = null!;
    private IStoppingCriterion _stopping = null!;

    [GlobalSetup] // Prepare fixture state outside the timed benchmark iterations.
    public void Setup()
    { // Prepare reusable inputs outside the timed benchmark iterations.
        const int dimension = 64;

        _optimizer = new ParticleSwarmOptimizer();

        _problem = new ContinuousOptimizationProblem(
            BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                dimension,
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

        _runtime = new OptimizationOptions
        { // Supply the configuration values before the constructed object is used.
            Seed = 0xC0FFEEUL,
            CallbackEvents = OptimizationCallbackEvents.None
        };

        _stopping = new MaxIterationsStoppingCriterion(25);
    } // Leave the timed benchmark with its prepared inputs.

    [Benchmark(Baseline = true)]
    public OptimizationResult<double[]> CanonicalFullyConnected() =>
        Run(
            128,
            new FullyConnectedTopology(),
            new CanonicalBestInfluencePolicy(
                2.05,
                2.05));

    [Benchmark] // Include this operation in the benchmark workload.
    public OptimizationResult<double[]> CanonicalRing() =>
        Run(
            128,
            new RingTopology(),
            new CanonicalBestInfluencePolicy(
                2.05,
                2.05));

    [Benchmark] // Include this operation in the benchmark workload.
    public OptimizationResult<double[]> FipsFullyConnected() =>
        Run(
            128,
            new FullyConnectedTopology(),
            new FullyInformedInfluencePolicy(4.10));

    [Benchmark] // Include this operation in the benchmark workload.
    public OptimizationResult<double[]> FipsRing() =>
        Run(
            128,
            new RingTopology(),
            new FullyInformedInfluencePolicy(4.10));

    [Benchmark] // Include this operation in the benchmark workload.
    public OptimizationResult<double[]> DClusterFips() =>
        Run(
            110,
            new DClusterTopology(clusterSize: 10),
            new FullyInformedInfluencePolicy(4.10));

    private OptimizationResult<double[]> Run(
        int swarmSize,
        IPsoTopology topology,
        IPsoInfluencePolicy influence)
    {
        var parameters = new PsoParameters
        { // Supply the configuration values before the constructed object is used.
            SwarmSize = swarmSize,
            Topology = topology,
            InfluencePolicy = influence,
            VelocityDynamics =
                new ClercKennedyConstrictionDynamics(4.10),
            Execution = new PsoExecutionOptions
            { // Supply the configuration values before the constructed object is used.
                Mode = PsoExecutionMode.Parallel,
                MinimumParallelWork = 0
            }, // Finish setting the selected fields before passing the constructed object onward.
            EnableParallelObjectiveEvaluation = true
        };

        return _optimizer.Optimize(
            _problem, // Supply the objective, search space, and optimization sense for this run.
            parameters, // Apply the method-specific configuration selected by the caller.
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            _stopping,
            _runtime);
    }
} // End the fixture scope for PsoSocialTopologyCalibrationBenchmarks.