using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.Multiobjective.TwoArch2; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class TwoArch2Benchmarks
{ // Keep scenario setup and checks for TwoArch2Benchmarks together.
    private readonly ContinuousMultiobjectiveOptimizationProblem _problem =
        new(
            BoundedContinuousSearchSpace.Uniform(6, 0.0, 1.0),
            new[]
            { // List the values in the order expected by the receiving operation.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                OptimizationSense.Minimize // Treat lower objective values as preferable.
            },
            static (ReadOnlySpan<double> x, Span<double> f) =>
            {
                f[0] = x[0];
                double sum = 0.0;

                for (int i = 1; i < x.Length; i++)
                    sum += x[i];

                double g =
                    1.0 +
                    9.0 *
                    sum /
                    (x.Length - 1);

                f[1] =
                    g *
                    (1.0 - Math.Sqrt(x[0] / g));
            });

    [Benchmark] // Include this operation in the benchmark workload.
    public int Optimize()
    {
        return new TwoArch2Optimizer()
            .Optimize( // Measure or verify the production search with the configured fixture.
                _problem, // Supply the objective, search space, and optimization sense for this run.
                new TwoArch2Parameters { MaximumGenerations = 3 }, // Bound the search effort so the fixture exercises a small, known run.
                new OptimizationOptions { Seed = 123456UL })
            .ParetoFront.Count;
    }
} // End the fixture scope for TwoArch2Benchmarks.
