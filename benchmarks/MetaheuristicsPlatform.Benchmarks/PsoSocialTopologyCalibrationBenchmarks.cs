using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.PSO; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Dynamics; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Execution; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Social; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

/// <summary>
/// Measures the performance cost of representative topology/influence combinations.
/// </summary>
[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class PsoSocialTopologyCalibrationBenchmarks // Keep the benchmark operation with the reusable inputs that define its workload.
{ // Keep scenario setup and checks for PsoSocialTopologyCalibrationBenchmarks together.
    private ParticleSwarmOptimizer _optimizer = null!; // Retain the fixture's optimizer for use across its operations.
    private ContinuousOptimizationProblem _problem = null!; // Leave the problem for benchmark setup to initialize before measurements begin.
    private OptimizationOptions _runtime = null!; // Retain the fixture's runtime for use across its operations.
    private IStoppingCriterion _stopping = null!; // Retain the fixture's stopping for use across its operations.

    [GlobalSetup] // Prepare fixture state outside the timed benchmark iterations.
    public void Setup() // Prepare reusable input outside the measured workload.
    { // Prepare reusable inputs outside the timed benchmark iterations.
        const int dimension = 64; // Keep the dimension local to the operation that uses it below.

        _optimizer = new ParticleSwarmOptimizer(); // Set the optimizer for later work on this path.

        _problem = new ContinuousOptimizationProblem( // Update the problem definition for the current search step.
            BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                dimension, // Pass the number of decision coordinates to Uniform.
                -5.12, // Apply the same lower endpoint to every decision coordinate.
                5.12), // Apply the same upper endpoint to every decision coordinate.
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            static position => // Supply a callback that the enclosing operation invokes with its current input.
            { // Keep the callback's work scoped to the current invocation.
                double sum = 0.0; // Initialize the running sum before accumulating contributions.

                for (int i = 0; i < position.Length; i++) // Visit each element of position in index order.
                { // Process the current item selected by the i index.
                    sum += position[i] * position[i]; // Accumulate this contribution in the running sum.
                } // Finish the current indexed update before advancing i.

                return sum; // Return the running sum to the caller.
            }, // Finish the fixture input before running or checking the operation.
            supportsParallelEvaluation: true); // Set the supports parallel evaluation input explicitly for ContinuousOptimizationProblem.

        _runtime = new OptimizationOptions // Set the runtime for later work on this path.
        { // Supply the configuration values before the constructed object is used.
            Seed = 0xC0FFEEUL, // Set the constructed object's seed before using it.
            CallbackEvents = OptimizationCallbackEvents.None // Set the constructed object's callback events before using it.
        }; // Keep the completed fixture settings together as one input.

        _stopping = new MaxIterationsStoppingCriterion(25); // Set the stopping for later work on this path.
    } // Leave the timed benchmark with its prepared inputs.

    [Benchmark(Baseline = true)] // Use this workload as the benchmark ratio reference.
    public OptimizationResult<double[]> CanonicalFullyConnected() => // Expose the result of canonical fully connected through the OptimizationResult<double[]> contract.
        Run( // Execute the configured operation with the inputs provided here.
            128, // Seed this independent run with the chosen repeatable starting state.
            new FullyConnectedTopology(), // Construct the value consumed as input 2 to Run.
            new CanonicalBestInfluencePolicy( // Construct the value consumed as input 3 to Run.
                2.05, // Supply this fixed value at argument 1 of CanonicalBestInfluencePolicy.
                2.05)); // Supply this fixed value at argument 2 of CanonicalBestInfluencePolicy.

    [Benchmark] // Include this operation in the benchmark workload.
    public OptimizationResult<double[]> CanonicalRing() => // Expose the result of canonical ring through the OptimizationResult<double[]> contract.
        Run( // Execute the configured operation with the inputs provided here.
            128, // Seed this independent run with the chosen repeatable starting state.
            new RingTopology(), // Construct the value consumed as input 2 to Run.
            new CanonicalBestInfluencePolicy( // Construct the value consumed as input 3 to Run.
                2.05, // Supply this fixed value at argument 1 of CanonicalBestInfluencePolicy.
                2.05)); // Supply this fixed value at argument 2 of CanonicalBestInfluencePolicy.

    [Benchmark] // Include this operation in the benchmark workload.
    public OptimizationResult<double[]> FipsFullyConnected() => // Expose the result of fips fully connected through the OptimizationResult<double[]> contract.
        Run( // Execute the configured operation with the inputs provided here.
            128, // Seed this independent run with the chosen repeatable starting state.
            new FullyConnectedTopology(), // Construct the value consumed as input 2 to Run.
            new FullyInformedInfluencePolicy(4.10)); // Construct the value consumed as input 3 to Run.

    [Benchmark] // Include this operation in the benchmark workload.
    public OptimizationResult<double[]> FipsRing() => // Expose the result of fips ring through the OptimizationResult<double[]> contract.
        Run( // Execute the configured operation with the inputs provided here.
            128, // Seed this independent run with the chosen repeatable starting state.
            new RingTopology(), // Construct the value consumed as input 2 to Run.
            new FullyInformedInfluencePolicy(4.10)); // Construct the value consumed as input 3 to Run.

    [Benchmark] // Include this operation in the benchmark workload.
    public OptimizationResult<double[]> DClusterFips() => // Expose the result of dcluster fips through the OptimizationResult<double[]> contract.
        Run( // Execute the configured operation with the inputs provided here.
            110, // Seed this independent run with the chosen repeatable starting state.
            new DClusterTopology(clusterSize: 10), // Construct the value consumed as input 2 to Run.
            new FullyInformedInfluencePolicy(4.10)); // Construct the value consumed as input 3 to Run.

    private OptimizationResult<double[]> Run( // Run the scenario with the fixture inputs and report its observed result.
        int swarmSize, // Use the number of particles in the swarm supplied by the caller.
        IPsoTopology topology, // Receive the topology through the IPsoTopology contract.
        IPsoInfluencePolicy influence) // Receive the influence through the IPsoInfluencePolicy contract.
    { // Prepare the local state needed to produce the result of Run.
        var parameters = new PsoParameters // Keep the parameters local to the operation that uses it below.
        { // Supply the configuration values before the constructed object is used.
            SwarmSize = swarmSize, // Set the constructed object's swarm size before using it.
            Topology = topology, // Set the constructed object's topology before using it.
            InfluencePolicy = influence, // Set the constructed object's influence policy before using it.
            VelocityDynamics = // Set the constructed object's velocity dynamics before using it.
                new ClercKennedyConstrictionDynamics(4.10), // Use this value for the velocity dynamics update.
            Execution = new PsoExecutionOptions // Select the execution policy used by this test or benchmark.
            { // Supply the configuration values before the constructed object is used.
                Mode = PsoExecutionMode.Parallel, // Select the behavior branch that this fixture is intended to exercise.
                MinimumParallelWork = 0 // Set the constructed object's minimum parallel work before using it.
            }, // Finish setting the selected fields before passing the constructed object onward.
            EnableParallelObjectiveEvaluation = true // Set the constructed object's enable parallel objective evaluation before using it.
        }; // Keep the completed fixture settings together as one input.

        return _optimizer.Optimize( // Return the result of the operation configured by the following arguments.
            _problem, // Supply the objective, search space, and optimization sense for this run.
            parameters, // Apply the method-specific configuration selected by the caller.
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            _stopping, // Supply _stopping as input 4 to Optimize.
            _runtime); // Supply _runtime as input 5 to Optimize.
    } // End Run after resolving its result or failure path.
} // End the fixture scope for PsoSocialTopologyCalibrationBenchmarks.