using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.HarmonySearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class AdaptiveHarmonySearchDifferentialEvolutionBenchmarks // Keep the benchmark operation with the reusable inputs that define its workload.
{ // Keep scenario setup and checks for AdaptiveHarmonySearchDifferentialEvolutionBenchmarks together.
    private readonly ContinuousOptimizationProblem _problem = // Reuse one bounded continuous problem across benchmark invocations.
        new( // Construct the value that holds the problem definition.
            BoundedContinuousSearchSpace.Uniform(10, -5.0, 5.0), // Use a ten-dimensional continuous cube centered on the origin.
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            Sphere); // Use the sum-of-squares objective with its known minimum at the origin.

    private readonly ArraySolutionCloner<double> _cloner = new(); // Reuse the snapshot policy that copies mutable decision vectors.
    private readonly AdaptiveHarmonySearchDifferentialEvolutionParameters _parameters = new AdaptiveHarmonySearchDifferentialEvolutionParameters { HarmonyMemorySize = 90, MaximumImprovisations = 25, MaximumHarmonyMemorySizePerDimension = 5, MaximumFunctionEvaluationsPerDimension = 100 }; // Retain the fixture's parameters for use across its operations.

    [Benchmark] // Include this operation in the benchmark workload.
    public double AdaptiveHarmonySearchDifferentialEvolution() => // Expose the result of adaptive harmony search differential evolution through the double contract.
        new AdaptiveHarmonySearchDifferentialEvolutionOptimizer() // Run the configured optimizer against the supplied problem.
            .Optimize( // Measure or verify the production search with the configured fixture.
                _problem, // Supply the objective, search space, and optimization sense for this run.
                _parameters, // Pass the method-specific settings to Optimize.
                _cloner, // Use the selected cloning policy when a solution snapshot must be retained.
                new MaxEvaluationsStoppingCriterion(500), // Cap work at five hundred objective evaluations.
                new OptimizationOptions { Seed = 123456UL }) // Pass a fixed starting random stream to make this fixture repeatable.
            .BestFitness; // Return the best objective observed by this benchmark invocation.

    private static double Sphere(ReadOnlySpan<double> x) // Provide the sum-of-squares objective used by the bounded-vector fixture.
    { // Compute a sum of squares without changing the decision vector.
        double sum = 0.0; // Start the coordinate sum from its additive identity.
        for (int i = 0; i < x.Length; i++) // Visit each element of x in index order.
        { // Process the current item selected by the i index.
            sum += x[i] * x[i]; // Accumulate this contribution in the running sum.
        } // Finish the current indexed update before advancing i.
        return sum; // Return the contributions accumulated over the input coordinates.
    } // Complete evaluation after accounting for every coordinate.
} // End the fixture scope for AdaptiveHarmonySearchDifferentialEvolutionBenchmarks.
