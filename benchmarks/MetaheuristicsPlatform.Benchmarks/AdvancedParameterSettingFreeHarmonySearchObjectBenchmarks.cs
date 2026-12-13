using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.HarmonySearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class AdvancedParameterSettingFreeHarmonySearchObjectBenchmarks // Keep the benchmark operation with the reusable inputs that define its workload.
{ // Keep scenario setup and checks for AdvancedParameterSettingFreeHarmonySearchObjectBenchmarks together.
    private readonly ContinuousOptimizationProblem _problem = // Reuse one bounded continuous problem across benchmark invocations.
        new( // Construct the value that holds the problem definition.
            BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                30, // Size this bounded fixture to the required number of coordinates.
                -5.0, // Apply the same lower endpoint to every decision coordinate.
                5.0), // Apply the same upper endpoint to every decision coordinate.
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            Sphere); // Use the sum-of-squares objective with its known minimum at the origin.

    private readonly ArraySolutionCloner<double> _cloner = // Retain the cloning policy that gives mutable decision vectors independent snapshots.
        new(); // Construct the value that holds the solution snapshot policy.

    private readonly AdvancedParameterSettingFreeHarmonySearchObjectParameters // Retain the fixture's parameters for use across its operations.
        _parameters = // Supply the initializer used before this value is subsequently accessed.
        new() // Construct the value that holds the method-specific settings.
        { // Supply the configuration values before the constructed object is used.
            HarmonyMemorySize = 50, // Fix the number of retained harmonies in the fixture.
            MaximumImprovisations = 500, // Set the constructed object's maximum improvisations before using it.
            TargetObjective = 0.0, // Set the constructed object's target objective before using it.
            InitialPitchAdjustmentBandwidthFractionOfRange = 0.001 // Set the constructed object's initial pitch adjustment bandwidth fraction of range before using it.
        }; // Keep the completed fixture settings together as one input.

    [Benchmark] // Include this operation in the benchmark workload.
    public double AdvancedParameterSettingFreeHarmonySearchObject() => // Expose the result of advanced parameter setting free harmony search object through the double contract.
        new AdvancedParameterSettingFreeHarmonySearchObjectOptimizer() // Run the configured optimizer against the supplied problem.
            .Optimize( // Measure or verify the production search with the configured fixture.
                _problem, // Supply the objective, search space, and optimization sense for this run.
                _parameters, // Pass the method-specific settings to Optimize.
                _cloner, // Use the selected cloning policy when a solution snapshot must be retained.
                new MaxEvaluationsStoppingCriterion(1000), // Construct the value consumed as input 4 to Optimize.
                new OptimizationOptions { Seed = 123456UL }) // Pass a fixed starting random stream to make this fixture repeatable.
            .BestFitness; // Return the best objective observed by this benchmark invocation.

    private static double Sphere( // Define the sum-of-squares objective used to exercise this optimizer.
        ReadOnlySpan<double> x) // Read the candidate coordinates without copying them for the sphere objective.
    { // Compute a sum of squares without changing the decision vector.
        double sum = 0.0; // Start the coordinate sum from its additive identity.

        for (int i = 0; // Process the indexed range using i to select the current entry.
             i < x.Length; // Keep this pass within the range ending at x.Length.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            sum += // Accumulate this contribution in the running sum.
                x[i] * // Use this value as a factor in the product.
                x[i]; // Use this value as a factor in the product.
        } // Finish the current indexed update before advancing i.

        return sum; // Return the contributions accumulated over the input coordinates.
    } // Complete evaluation after accounting for every coordinate.
} // End the fixture scope for AdvancedParameterSettingFreeHarmonySearchObjectBenchmarks.
