using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.DE; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.DE.Execution; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class DifferentialEvolutionBenchmarks // Keep the benchmark operation with the reusable inputs that define its workload.
{ // Keep scenario setup and checks for DifferentialEvolutionBenchmarks together.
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
        _problem = // Update the problem definition for the current search step.
            new ContinuousOptimizationProblem(
                BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                    Dimension, // Size this bounded fixture to the required number of coordinates.
                    -5.12, // Apply the same lower endpoint to every decision coordinate.
                    5.12), // Apply the same upper endpoint to every decision coordinate.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                static position =>
                { // Keep the callback's work scoped to the current invocation.
                    double sum = 0.0; // Initialize the running sum before accumulating contributions.

                    for (int i = 0;
                         i < position.Length;
                         i++)
                    { // Process the current item selected by the i index.
                        sum += // Accumulate this contribution in the running sum.
                            position[i] *
                            position[i];
                    } // Finish the current indexed update before advancing i.

                    return sum; // Return the running sum to the caller.
                },
                supportsParallelEvaluation: true,
                evaluationCostHint:
                    EvaluationCostHint.Light,
                evaluationVariabilityHint:
                    EvaluationVariabilityHint.Uniform);
    } // Leave the timed benchmark with its prepared inputs.

    [Benchmark(Baseline = true)] // Use this workload as the benchmark ratio reference.
    public double Sequential()
    { // Enter the measured operation after fixture setup.
        OptimizationResult<double[]> result =
            Run(
                DeExecutionMode.Sequential, // Exercise the execution policy that processes differential evolution targets serially.
                EvaluationExecutionMode.Sequential);

        return result.BestFitness; // Return the best recorded fitness to the caller.
    } // Finish the measurement workload after returning its observable result.

    [Benchmark] // Include this operation in the benchmark workload.
    public double Parallel()
    { // Enter the measured operation after fixture setup.
        OptimizationResult<double[]> result =
            Run(
                DeExecutionMode.Parallel,
                EvaluationExecutionMode.Parallel);

        return result.BestFitness; // Return the best recorded fitness to the caller.
    } // Finish the measurement workload after returning its observable result.

    private OptimizationResult<double[]> Run(
        DeExecutionMode variationMode,
        EvaluationExecutionMode evaluationMode) =>
        _optimizer.Optimize(
            _problem, // Supply the objective, search space, and optimization sense for this run.
            new DifferentialEvolutionParameters
            { // Supply the configuration values before the constructed object is used.
                PopulationSize = PopulationSize, // Fix the initial population size for this scenario.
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
                        Mode = variationMode // Select the behavior branch that this fixture is intended to exercise.
                    }, // Finish setting the selected fields before passing the constructed object onward.
                EvaluationExecution =
                    new EvaluationExecutionOptions // Configure evaluation scheduling for the scenario.
                    { // Supply the configuration values before the constructed object is used.
                        Mode = evaluationMode // Select the behavior branch that this fixture is intended to exercise.
                    } // Finish setting the selected fields before passing the constructed object onward.
            }, // Keep the completed fixture settings together as one input.
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            new MaxIterationsStoppingCriterion(30),
            new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
            { // Supply the configuration values before the constructed object is used.
                Seed = 20260814UL // Fix the random stream for repeatable execution of this fixture.
            });
} // End the fixture scope for DifferentialEvolutionBenchmarks.