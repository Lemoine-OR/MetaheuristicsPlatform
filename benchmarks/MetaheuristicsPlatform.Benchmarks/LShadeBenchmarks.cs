using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class LShadeBenchmarks
{ // Keep scenario setup and checks for LShadeBenchmarks together.
    private ContinuousOptimizationProblem _problem = null!;

    [Params(32, 128)]
    public int Dimension { get; set; }

    [GlobalSetup] // Prepare fixture state outside the timed benchmark iterations.
    public void Setup()
    { // Prepare reusable inputs outside the timed benchmark iterations.
        _problem =
            new ContinuousOptimizationProblem(
                BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                    Dimension,
                    -5.12,
                    5.12),
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                static position =>
                {
                    double sum = 0.0;

                    for (int i = 0;
                         i < position.Length;
                         i++)
                    { // Process the current item selected by the i index.
                        sum +=
                            position[i] *
                            position[i];
                    } // Finish the current indexed update before advancing i.

                    return sum;
                },
                supportsParallelEvaluation: true);
    } // Leave the timed benchmark with its prepared inputs.

    [Benchmark(Baseline = true)]
    public double ShadeFixedPopulation()
    {
        OptimizationResult<double[]> result =
            new ShadeOptimizer()
                .Optimize( // Measure or verify the production search with the configured fixture.
                    _problem, // Supply the objective, search space, and optimization sense for this run.
                    new ShadeParameters
                    { // Supply the configuration values before the constructed object is used.
                        PopulationSize =
                            18 * Dimension,
                        MemorySize = 6,
                        PBestFraction = 0.11
                    },
                    new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                    new MaxIterationsStoppingCriterion(20),
                    new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
                    { // Supply the configuration values before the constructed object is used.
                        Seed = 20260814UL // Fix the random stream for repeatable execution of this fixture.
                    });

        return result.BestFitness;
    }

    [Benchmark] // Include this operation in the benchmark workload.
    public double LShadeLinearPopulation()
    {
        OptimizationResult<double[]> result =
            new LShadeOptimizer()
                .Optimize( // Measure or verify the production search with the configured fixture.
                    _problem, // Supply the objective, search space, and optimization sense for this run.
                    new LShadeParameters
                    { // Supply the configuration values before the constructed object is used.
                        MaximumFunctionEvaluations =
                            10_000L * Dimension
                    },
                    new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                    new MaxIterationsStoppingCriterion(20),
                    new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
                    { // Supply the configuration values before the constructed object is used.
                        Seed = 20260814UL // Fix the random stream for repeatable execution of this fixture.
                    });

        return result.BestFitness;
    }
} // End the fixture scope for LShadeBenchmarks.