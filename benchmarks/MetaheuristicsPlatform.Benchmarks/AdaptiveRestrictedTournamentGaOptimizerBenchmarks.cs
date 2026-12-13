using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.Multimodal.AdaptiveRestrictedTournamentGa; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multimodal;
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class AdaptiveRestrictedTournamentGaOptimizerBenchmarks
{ // Keep scenario setup and checks for AdaptiveRestrictedTournamentGaOptimizerBenchmarks together.
    private readonly ContinuousMultimodalOptimizationProblem _problem =
        new(
            BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                4,
                -1.0,
                1.0),
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            static x =>
                Math.Sin(3.0 * Math.PI * x[0]) *
                Math.Sin(3.0 * Math.PI * x[0]) +
                Math.Sin(3.0 * Math.PI * x[1]) *
                Math.Sin(3.0 * Math.PI * x[1]) +
                x[2] * x[2] +
                x[3] * x[3]);

    [Benchmark] // Include this operation in the benchmark workload.
    public double Optimize() // Run the configured optimizer as the workload measured by the benchmark.
    {
        return new AdaptiveRestrictedTournamentGaOptimizer()
            .Optimize( // Measure or verify the production search with the configured fixture.
                _problem, // Supply the objective, search space, and optimization sense for this run.
                new AdaptiveRestrictedTournamentGaParameters { MaximumGenerations = 2, PopulationSize = 24 }, // Bound the search effort so the fixture exercises a small, known run.
                new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
                { // Supply the configuration values before the constructed object is used.
                    Seed = 123456UL // Fix the random stream for repeatable execution of this fixture.
                })
            .Optima[0].Objective;
    }
} // End the fixture scope for AdaptiveRestrictedTournamentGaOptimizerBenchmarks.
