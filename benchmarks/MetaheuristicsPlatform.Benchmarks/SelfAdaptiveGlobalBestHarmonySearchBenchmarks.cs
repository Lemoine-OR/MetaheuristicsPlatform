using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.HarmonySearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class SelfAdaptiveGlobalBestHarmonySearchBenchmarks // Keep the benchmark operation with the reusable inputs that define its workload.
{ // Keep scenario setup and checks for SelfAdaptiveGlobalBestHarmonySearchBenchmarks together.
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

    private readonly SelfAdaptiveGlobalBestHarmonySearchParameters _parameters = // Retain the fixture's parameters for use across its operations.
        new() // Construct the value that holds the method-specific settings.
        { // Supply the configuration values before the constructed object is used.
            HarmonyMemorySize = 5, // Fix the number of retained harmonies in the fixture.
            MaximumImprovisations = 200, // Set the constructed object's maximum improvisations before using it.
            InitialMeanHarmonyMemoryConsiderationRate = 0.98, // Set the constructed object's initial mean harmony memory consideration rate before using it.
            InitialMeanPitchAdjustmentRate = 0.9, // Set the constructed object's initial mean pitch adjustment rate before using it.
            LearningPeriod = 100, // Set the constructed object's learning period before using it.
            MinimumPitchAdjustmentBandwidth = 0.0005, // Set the constructed object's minimum pitch adjustment bandwidth before using it.
            MaximumPitchAdjustmentBandwidthFractionOfRange = 0.1 // Set the constructed object's maximum pitch adjustment bandwidth fraction of range before using it.
        }; // Keep the completed fixture settings together as one input.

    [Benchmark] // Include this operation in the benchmark workload.
    public double SelfAdaptiveGlobalBestHarmonySearch() => // Expose the result of self adaptive global best harmony search through the double contract.
        new SelfAdaptiveGlobalBestHarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
            _problem, // Supply the objective, search space, and optimization sense for this run.
            _parameters, // Pass the method-specific settings to Optimize.
            _cloner, // Use the selected cloning policy when a solution snapshot must be retained.
            new MaxEvaluationsStoppingCriterion(1000), // Construct the value consumed as input 4 to Optimize.
            new OptimizationOptions { Seed = 123456UL }).BestFitness; // Use a fixed input stream and return the final best objective as the benchmark result.

    private static double Sphere( // Define the sum-of-squares objective used to exercise this optimizer.
        ReadOnlySpan<double> x) // Read the candidate coordinates without copying them for the sphere objective.
    { // Compute a sum of squares without changing the decision vector.
        double sum = 0.0; // Start the coordinate sum from its additive identity.

        for (int i = 0; i < x.Length; i++) // Visit each element of x in index order.
        { // Process the current item selected by the i index.
            sum += // Accumulate this contribution in the running sum.
                x[i] * // Use this value as a factor in the product.
                x[i]; // Use this value as a factor in the product.
        } // Finish the current indexed update before advancing i.

        return sum; // Return the contributions accumulated over the input coordinates.
    } // Complete evaluation after accounting for every coordinate.
} // End the fixture scope for SelfAdaptiveGlobalBestHarmonySearchBenchmarks.
