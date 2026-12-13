using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.CMAES; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class RestartCmaEsBenchmarks
{ // Keep scenario setup and checks for RestartCmaEsBenchmarks together.
    private readonly ContinuousOptimizationProblem _problem = // Reuse one bounded continuous problem across benchmark invocations.
        new(
            BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                20,
                -5.0,
                5.0),
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            Sphere); // Use the sum-of-squares objective with its known minimum at the origin.

    private readonly ArraySolutionCloner<double> _cloner =
        new();

    private readonly RestartCmaEsParameters _parameters =
        new()
        { // Supply the configuration values before the constructed object is used.
            InitialPopulationSize = 10,
            MaximumRestarts = 2,
            MaximumGenerationsPerRestart = 5,
            InitialStepSize = 1.0
        };

    [Benchmark] // Include this operation in the benchmark workload.
    public double IpopCmaEs() =>
        new IpopCmaEsOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
            _problem, // Supply the objective, search space, and optimization sense for this run.
            _parameters,
            _cloner, // Use the selected cloning policy when a solution snapshot must be retained.
            new MaxEvaluationsStoppingCriterion(350),
            new OptimizationOptions { Seed = 123UL }).BestFitness;

    [Benchmark] // Include this operation in the benchmark workload.
    public double BipopCmaEs() =>
        new BipopCmaEsOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
            _problem, // Supply the objective, search space, and optimization sense for this run.
            _parameters,
            _cloner, // Use the selected cloning policy when a solution snapshot must be retained.
            new MaxEvaluationsStoppingCriterion(350),
            new OptimizationOptions { Seed = 123UL }).BestFitness;

    private static double Sphere(
        ReadOnlySpan<double> x)
    {
        double sum = 0.0; // Start the coordinate sum from its additive identity.

        for (int i = 0; i < x.Length; i++) // Visit each element of x in index order.
        { // Process the current item selected by the i index.
            sum += x[i] * x[i];
        } // Finish the current indexed update before advancing i.

        return sum; // Return the contributions accumulated over the input coordinates.
    }
} // End the fixture scope for RestartCmaEsBenchmarks.
