using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.Multiobjective.TwoArch2; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class TwoArch2Benchmarks // Keep the benchmark operation with the reusable inputs that define its workload.
{ // Keep scenario setup and checks for TwoArch2Benchmarks together.
    private readonly ContinuousMultiobjectiveOptimizationProblem _problem = // Share one fixed multiobjective problem across benchmark invocations.
        new( // Construct the value that holds the problem definition.
            BoundedContinuousSearchSpace.Uniform(6, 0.0, 1.0), // Use six decision coordinates in the unit interval.
            new[] // Construct the value that holds the problem definition.
            { // List the values in the order expected by the receiving operation.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                OptimizationSense.Minimize // Treat lower objective values as preferable.
            }, // Complete the ordered fixture data before the next operation.
            static (ReadOnlySpan<double> x, Span<double> f) => // Read the decision vector and write objective values directly into the caller's buffer.
            { // Evaluate both objective slots directly from the decision vector.
                f[0] = x[0]; // Use the first coordinate as the first objective in this trade-off fixture.
                double sum = 0.0; // Initialize the running sum before accumulating contributions.

                for (int i = 1; i < x.Length; i++) // Accumulate only the coordinates that do not directly set the first objective.
                    sum += x[i]; // Accumulate this contribution in the running sum.

                double g = // Compute the scale for the second objective from the trailing coordinates.
                    1.0 + // Set a positive baseline so the normalized coordinate has a nonzero denominator.
                    9.0 * // Scale the contribution of the trailing-coordinate average.
                    sum / // Use the running sum in the multiplicative term.
                    (x.Length - 1); // Normalize by the number of trailing coordinates included in the sum.

                f[1] = // Write the objective that creates a trade-off with the first coordinate.
                    g * // Scale the curved trade-off using the trailing-coordinate term.
                    (1.0 - Math.Sqrt(x[0] / g)); // Apply the square-root curve to the normalized first coordinate.
            }); // Finish the evaluator after filling both objective slots.

    [Benchmark] // Include this operation in the benchmark workload.
    public int Optimize() // Exercise the production search and expose the size of its reported front.
    { // Enter the measured operation after fixture setup.
        return new TwoArch2Optimizer() // Include creation of the concrete search object in the measured invocation.
            .Optimize( // Measure or verify the production search with the configured fixture.
                _problem, // Supply the objective, search space, and optimization sense for this run.
                new TwoArch2Parameters { MaximumGenerations = 3 }, // Bound the search effort so the fixture exercises a small, known run.
                new OptimizationOptions { Seed = 123456UL }) // Pass a fixed starting random stream to make this fixture repeatable.
            .ParetoFront.Count; // Return the number of retained trade-offs as the observable benchmark result.
    } // Finish the measurement workload after returning its observable result.
} // End the fixture scope for TwoArch2Benchmarks.
