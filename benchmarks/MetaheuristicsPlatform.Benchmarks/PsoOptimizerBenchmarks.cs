using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.PSO; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Dynamics; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Execution; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Social; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class PsoOptimizerBenchmarks // Keep the benchmark operation with the reusable inputs that define its workload.
{ // Keep scenario setup and checks for PsoOptimizerBenchmarks together.
    private ContinuousOptimizationProblem _problem = null!; // Leave the problem for benchmark setup to initialize before measurements begin.
    private ParticleSwarmOptimizer _optimizer = null!; // Retain the fixture's optimizer for use across its operations.

    [Params(32, 128)] // Measure separate cases for the supplied parameter values.
    public int Dimension { get; set; } // Allow the benchmark runner to set the representation dimension for each case.

    [Params(40, 256)] // Measure separate cases for the supplied parameter values.
    public int SwarmSize { get; set; } // Expose the swarm size through the declared property accessors.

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
                supportsParallelEvaluation: true); // Set the supports parallel evaluation input explicitly for ContinuousOptimizationProblem.

        _optimizer = // Set the optimizer for later work on this path.
            new ParticleSwarmOptimizer(); // Use this value for the optimizer update.
    } // Leave the timed benchmark with its prepared inputs.

    [Benchmark(Baseline = true)] // Use this workload as the benchmark ratio reference.
    public OptimizationResult<double[]> SequentialCanonical() => // Expose the result of sequential canonical through the OptimizationResult<double[]> contract.
        Run(PsoExecutionMode.Sequential); // Execute the configured operation with the inputs provided here.

    [Benchmark] // Include this operation in the benchmark workload.
    public OptimizationResult<double[]> ParallelCanonical() => // Expose the result of parallel canonical through the OptimizationResult<double[]> contract.
        Run(PsoExecutionMode.Parallel); // Execute the configured operation with the inputs provided here.

    private OptimizationResult<double[]> Run( // Run the scenario with the fixture inputs and report its observed result.
        PsoExecutionMode mode) // Receive the mode through the PsoExecutionMode contract.
    { // Prepare the local state needed to produce the result of Run.
        var parameters = // Collect the settings used to define this fixture's search behavior.
            new PsoParameters // Construct the value used for the method-specific settings before invoking its consumers.
            { // Supply the configuration values before the constructed object is used.
                SwarmSize = SwarmSize, // Set the constructed object's swarm size before using it.
                Topology = // Set the constructed object's topology before using it.
                    new RingTopology(), // Use this value for the topology update.
                InfluencePolicy = // Set the constructed object's influence policy before using it.
                    new CanonicalBestInfluencePolicy( // Use this value for the influence policy update.
                        2.05, // Supply this fixed value at argument 1 of CanonicalBestInfluencePolicy.
                        2.05), // Supply this fixed value at argument 2 of CanonicalBestInfluencePolicy.
                VelocityDynamics = // Set the constructed object's velocity dynamics before using it.
                    new ClercKennedyConstrictionDynamics( // Use this value for the velocity dynamics update.
                        4.10), // Supply this fixed value at argument 1 of ClercKennedyConstrictionDynamics.
                Execution = // Select the execution policy used by this test or benchmark.
                    new PsoExecutionOptions // Use this value for the execution update.
                    { // Supply the configuration values before the constructed object is used.
                        Mode = mode, // Select the behavior branch that this fixture is intended to exercise.
                        MinimumParallelWork = 0 // Set the constructed object's minimum parallel work before using it.
                    } // Finish setting the selected fields before passing the constructed object onward.
            }; // Keep the completed fixture settings together as one input.

        return _optimizer.Optimize( // Return the result of the operation configured by the following arguments.
            _problem, // Supply the objective, search space, and optimization sense for this run.
            parameters, // Apply the method-specific configuration selected by the caller.
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            new MaxIterationsStoppingCriterion(50), // Construct the value consumed as input 4 to Optimize.
            new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
            { // Supply the configuration values before the constructed object is used.
                Seed = 123UL, // Fix the random stream for repeatable execution of this fixture.
                CallbackEvents = // Set the constructed object's callback events before using it.
                    MetaheuristicsPlatform.Callbacks // Use this value for the callback events update.
                        .OptimizationCallbackEvents.None // Run the configured optimizer against the supplied problem.
            }); // Complete the initialized argument before invoking the surrounding operation.
    } // End Run after resolving its result or failure path.
} // End the fixture scope for PsoOptimizerBenchmarks.