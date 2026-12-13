using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.Multimodal.AdaptiveRestrictedTournamentGa; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multimodal; // Use the shared result contract for searches reporting multiple optima.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class AdaptiveRestrictedTournamentGaOptimizerBenchmarks // Keep the benchmark operation with the reusable inputs that define its workload.
{ // Keep scenario setup and checks for AdaptiveRestrictedTournamentGaOptimizerBenchmarks together.
    private readonly ContinuousMultimodalOptimizationProblem _problem = // Reuse the bounded problem that has multiple candidate optima across invocations.
        new( // Construct the value that holds the problem definition.
            BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                4, // Size this bounded fixture to the required number of coordinates.
                -1.0, // Apply the same lower endpoint to every decision coordinate.
                1.0), // Apply the same upper endpoint to every decision coordinate.
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            static x => // Supply a callback that the enclosing operation invokes with its current input.
                Math.Sin(3.0 * Math.PI * x[0]) * // Use this value as a factor in the product.
                Math.Sin(3.0 * Math.PI * x[0]) + // Use this value as a factor in the product.
                Math.Sin(3.0 * Math.PI * x[1]) * // Use this value as a factor in the product.
                Math.Sin(3.0 * Math.PI * x[1]) + // Use this value as a factor in the product.
                x[2] * x[2] + // Add this contribution to the preceding terms.
                x[3] * x[3]); // Add this contribution to the preceding terms.

    [Benchmark] // Include this operation in the benchmark workload.
    public double Optimize() // Run the configured optimizer as the workload measured by the benchmark.
    { // Enter the measured operation after fixture setup.
        return new AdaptiveRestrictedTournamentGaOptimizer() // Include creation of the concrete search object in the measured invocation.
            .Optimize( // Measure or verify the production search with the configured fixture.
                _problem, // Supply the objective, search space, and optimization sense for this run.
                new AdaptiveRestrictedTournamentGaParameters { MaximumGenerations = 2, PopulationSize = 24 }, // Bound the search effort so the fixture exercises a small, known run.
                new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
                { // Supply the configuration values before the constructed object is used.
                    Seed = 123456UL // Fix the random stream for repeatable execution of this fixture.
                }) // Keep the completed fixture settings together as one input.
            .Optima[0].Objective; // Expose the objective of the first retained optimum as the benchmark result.
    } // Finish the measurement workload after returning its observable result.
} // End the fixture scope for AdaptiveRestrictedTournamentGaOptimizerBenchmarks.
