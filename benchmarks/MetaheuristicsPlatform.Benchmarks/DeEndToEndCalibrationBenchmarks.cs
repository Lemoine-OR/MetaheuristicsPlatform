using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.DE; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.DE.Execution; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class DeEndToEndCalibrationBenchmarks
{ // Keep scenario setup and checks for DeEndToEndCalibrationBenchmarks together.
    private readonly DifferentialEvolutionOptimizer _optimizer =
        new();

    private ContinuousOptimizationProblem _problem = null!;

    [Params(64, 256)]
    public int PopulationSize { get; set; }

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
                supportsParallelEvaluation: true,
                evaluationCostHint:
                    EvaluationCostHint.Light,
                evaluationVariabilityHint:
                    EvaluationVariabilityHint.Uniform);
    } // Leave the timed benchmark with its prepared inputs.

    [Benchmark(Baseline = true)]
    public double Sequential() =>
        Run(
            DeExecutionMode.Sequential,
            EvaluationExecutionMode.Sequential);

    [Benchmark] // Include this operation in the benchmark workload.
    public double Parallel() =>
        Run(
            DeExecutionMode.Parallel,
            EvaluationExecutionMode.Parallel);

    private double Run(
        DeExecutionMode variationMode,
        EvaluationExecutionMode evaluationMode)
    {
        OptimizationResult<double[]> result =
            _optimizer.Optimize(
                _problem, // Supply the objective, search space, and optimization sense for this run.
                new DifferentialEvolutionParameters
                { // Supply the configuration values before the constructed object is used.
                    PopulationSize =
                        PopulationSize,
                    DifferentialWeight = 0.7,
                    CrossoverProbability = 0.9,
                    MutationStrategy =
                        DeMutationStrategy.Rand1,
                    CrossoverStrategy =
                        DeCrossoverStrategy.Binomial,
                    BoundaryHandling =
                        DeBoundaryHandling.Reflect,
                    VariationExecution =
                        new DeExecutionOptions
                        { // Supply the configuration values before the constructed object is used.
                            Mode =
                                variationMode
                        }, // Finish setting the selected fields before passing the constructed object onward.
                    EvaluationExecution =
                        new EvaluationExecutionOptions
                        { // Supply the configuration values before the constructed object is used.
                            Mode =
                                evaluationMode
                        } // Finish setting the selected fields before passing the constructed object onward.
                },
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new MaxIterationsStoppingCriterion(30),
                new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
                { // Supply the configuration values before the constructed object is used.
                    Seed = 20260814UL // Fix the random stream for repeatable execution of this fixture.
                });

        return result.BestFitness;
    }
} // End the fixture scope for DeEndToEndCalibrationBenchmarks.