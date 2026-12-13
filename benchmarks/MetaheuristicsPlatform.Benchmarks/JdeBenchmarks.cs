using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.DE; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.DE.Execution; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class JdeBenchmarks // Keep the benchmark operation with the reusable inputs that define its workload.
{ // Keep scenario setup and checks for JdeBenchmarks together.
    private ContinuousOptimizationProblem _problem = null!; // Leave the problem for benchmark setup to initialize before measurements begin.

    [Params(64, 256)] // Measure separate cases for the supplied parameter values.
    public int PopulationSize { get; set; } // Allow benchmark or fixture setup to choose the starting population size.

    [Params(32, 128)] // Measure separate cases for the supplied parameter values.
    public int Dimension { get; set; } // Allow the benchmark runner to set the representation dimension for each case.

    [GlobalSetup] // Prepare fixture state outside the timed benchmark iterations.
    public void Setup() // Prepare reusable input outside the measured workload.
    { // Prepare reusable inputs outside the timed benchmark iterations.
        _problem = // Update the problem definition for the current search step.
            new ContinuousOptimizationProblem( // Use this value for the problem update.
                BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                    Dimension, // Size this bounded fixture to the required number of coordinates.
                    -5.12, // Apply the same lower endpoint to every decision coordinate.
                    5.12), // Apply the same upper endpoint to every decision coordinate.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                static position => // Supply a callback that the enclosing operation invokes with its current input.
                { // Keep the callback's work scoped to the current invocation.
                    double sum = 0.0; // Initialize the running sum before accumulating contributions.

                    for (int i = 0; // Process the indexed range using i to select the current entry.
                         i < position.Length; // Keep this pass within the range ending at position.Length.
                         i++) // Advance the traversal index only after processing the current entry.
                    { // Process the current item selected by the i index.
                        sum += // Accumulate this contribution in the running sum.
                            position[i] * // Use this value as a factor in the product.
                            position[i]; // Use this value as a factor in the product.
                    } // Finish the current indexed update before advancing i.

                    return sum; // Return the running sum to the caller.
                }, // Finish the fixture input before running or checking the operation.
                supportsParallelEvaluation: true, // Set the supports parallel evaluation input explicitly for ContinuousOptimizationProblem.
                evaluationCostHint: // Set the evaluation cost hint input explicitly for ContinuousOptimizationProblem.
                    EvaluationCostHint.Light, // Treat individual objective evaluations as inexpensive for the execution policy.
                evaluationVariabilityHint: // Set the evaluation variability hint input explicitly for ContinuousOptimizationProblem.
                    EvaluationVariabilityHint.Uniform); // Treat the fixture's evaluation times as sufficiently similar for its scheduling policy.
    } // Leave the timed benchmark with its prepared inputs.

    [Benchmark(Baseline = true)] // Use this workload as the benchmark ratio reference.
    public double ClassicalDe() // Expose the result of classical de through the double contract.
    { // Enter the measured operation after fixture setup.
        OptimizationResult<double[]> result = // Keep the result local to the operation that uses it below.
            new DifferentialEvolutionOptimizer() // Use the result of Optimize as the result for subsequent work.
                .Optimize( // Measure or verify the production search with the configured fixture.
                    _problem, // Supply the objective, search space, and optimization sense for this run.
                    new DifferentialEvolutionParameters // Construct the value consumed as input 2 to Optimize.
                    { // Supply the configuration values before the constructed object is used.
                        PopulationSize = // Fix the initial population size for this scenario.
                            PopulationSize, // Use this value for the population size update.
                        DifferentialWeight = 0.5, // Set the constructed object's differential weight before using it.
                        CrossoverProbability = 0.9, // Set the constructed object's crossover probability before using it.
                        MutationStrategy = // Set the constructed object's mutation strategy before using it.
                            DeMutationStrategy.Rand1, // Use this value for the mutation strategy update.
                        CrossoverStrategy = // Set the constructed object's crossover strategy before using it.
                            DeCrossoverStrategy.Binomial, // Use this value for the crossover strategy update.
                        BoundaryHandling = // Set the constructed object's boundary handling before using it.
                            DeBoundaryHandling.Clamp // Use this value for the boundary handling update.
                    }, // Keep the completed fixture settings together as one input.
                    new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                    new MaxIterationsStoppingCriterion(30), // Construct the value consumed as input 4 to Optimize.
                    new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
                    { // Supply the configuration values before the constructed object is used.
                        Seed = 20260814UL // Fix the random stream for repeatable execution of this fixture.
                    }); // Complete the initialized argument before invoking the surrounding operation.

        return result.BestFitness; // Return the best recorded fitness to the caller.
    } // Finish the measurement workload after returning its observable result.

    [Benchmark] // Include this operation in the benchmark workload.
    public double Jde() // Expose the result of jde through the double contract.
    { // Enter the measured operation after fixture setup.
        OptimizationResult<double[]> result = // Keep the result local to the operation that uses it below.
            new SelfAdaptiveDifferentialEvolutionOptimizer() // Use the result of Optimize as the result for subsequent work.
                .Optimize( // Measure or verify the production search with the configured fixture.
                    _problem, // Supply the objective, search space, and optimization sense for this run.
                    new JdeParameters // Construct the value consumed as input 2 to Optimize.
                    { // Supply the configuration values before the constructed object is used.
                        PopulationSize = // Fix the initial population size for this scenario.
                            PopulationSize // Use this value for the population size update.
                    }, // Keep the completed fixture settings together as one input.
                    new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                    new MaxIterationsStoppingCriterion(30), // Construct the value consumed as input 4 to Optimize.
                    new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
                    { // Supply the configuration values before the constructed object is used.
                        Seed = 20260814UL // Fix the random stream for repeatable execution of this fixture.
                    }); // Complete the initialized argument before invoking the surrounding operation.

        return result.BestFitness; // Return the best recorded fitness to the caller.
    } // Finish the measurement workload after returning its observable result.
} // End the fixture scope for JdeBenchmarks.