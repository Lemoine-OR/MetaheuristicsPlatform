using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.CMAES; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class AdvancedCmaEsBenchmarks
{ // Keep scenario setup and checks for AdvancedCmaEsBenchmarks together.
    private readonly ContinuousOptimizationProblem _problem =
        new(
            BoundedContinuousSearchSpace.Uniform(
                30,
                -5.0,
                5.0),
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            Sphere);

    private readonly ArraySolutionCloner<double> _cloner =
        new();

    private readonly CmaEsParameters _parameters =
        new()
        {
            PopulationSize = 20,
            ParentCount = 10,
            MaximumGenerations = 15,
            InitialStepSize = 1.0
        };

    [Benchmark] // Include this operation in the benchmark workload.
    public double ActiveCmaEs() =>
        new ActiveCmaEsOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
            _problem,
            _parameters,
            _cloner,
            new MaxEvaluationsStoppingCriterion(300),
            new OptimizationOptions { Seed = 123456UL }).BestFitness;

    [Benchmark] // Include this operation in the benchmark workload.
    public double SeparableCmaEs() =>
        new SeparableCmaEsOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
            _problem,
            _parameters,
            _cloner,
            new MaxEvaluationsStoppingCriterion(300),
            new OptimizationOptions { Seed = 123456UL }).BestFitness;

    private static double Sphere(
        ReadOnlySpan<double> x)
    {
        double sum = 0.0;

        for (int i = 0; i < x.Length; i++) // Visit each element of x in index order.
        {
            sum += x[i] * x[i];
        }

        return sum;
    }
} // End the fixture scope for AdvancedCmaEsBenchmarks.
