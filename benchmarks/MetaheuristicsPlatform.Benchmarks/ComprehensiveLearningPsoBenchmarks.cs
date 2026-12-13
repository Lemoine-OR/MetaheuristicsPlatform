using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.PSO.ComprehensiveLearning; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class ComprehensiveLearningPsoScientificBenchmarks // Keep the benchmark operation with the reusable inputs that define its workload.
{ // Keep scenario setup and checks for ComprehensiveLearningPsoScientificBenchmarks together.
    private readonly ContinuousOptimizationProblem _problem = // Reuse one bounded continuous problem across benchmark invocations.
        new( // Construct the value that holds the problem definition.
            BoundedContinuousSearchSpace.Uniform(30, -5.0, 5.0), // Use the value computed by Uniform as argument 1.
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            Sphere); // Use the sum-of-squares objective with its known minimum at the origin.

    private readonly ArraySolutionCloner<double> _cloner = new(); // Reuse the snapshot policy that copies mutable decision vectors.
    private readonly ComprehensiveLearningPsoParameters _parameters = new ComprehensiveLearningPsoParameters { SwarmSize = 20, MaximumIterations = 10 }; // Retain the fixture's parameters for use across its operations.

    [Benchmark] // Include this operation in the benchmark workload.
    public double Optimize() => // Run the configured search and return the benchmark's numeric result.
        new ComprehensiveLearningParticleSwarmOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
            _problem, // Supply the objective, search space, and optimization sense for this run.
            _parameters, // Pass the method-specific settings to Optimize.
            _cloner, // Use the selected cloning policy when a solution snapshot must be retained.
            new MaxEvaluationsStoppingCriterion(10000), // Construct the value consumed as input 4 to Optimize.
            new OptimizationOptions { Seed = 123456UL }).BestFitness; // Use a fixed input stream and return the final best objective as the benchmark result.

    private static double Sphere(ReadOnlySpan<double> x) // Provide the sum-of-squares objective used by the bounded-vector fixture.
    { // Compute a sum of squares without changing the decision vector.
        double sum = 0.0; // Start the coordinate sum from its additive identity.
        for (int i = 0; i < x.Length; i++) sum += x[i] * x[i]; // Accumulate one squared term per coordinate of the sphere objective.
        return sum; // Return the contributions accumulated over the input coordinates.
    } // Complete evaluation after accounting for every coordinate.
} // End the fixture scope for ComprehensiveLearningPsoScientificBenchmarks.
