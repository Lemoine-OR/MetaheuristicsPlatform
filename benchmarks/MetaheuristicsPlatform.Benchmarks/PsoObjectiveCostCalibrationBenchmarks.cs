using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.PSO; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Dynamics; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Execution; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Social; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

/// <summary>
/// Measures how objective-function cost changes the value of parallel evaluation.
/// </summary>
[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class PsoObjectiveCostCalibrationBenchmarks // Keep the benchmark operation with the reusable inputs that define its workload.
{ // Keep scenario setup and checks for PsoObjectiveCostCalibrationBenchmarks together.
    private ParticleSwarmOptimizer _optimizer = null!; // Retain the fixture's optimizer for use across its operations.
    private ContinuousOptimizationProblem _cheapProblem = null!; // Retain the fixture's cheap problem for use across its operations.
    private ContinuousOptimizationProblem _mediumProblem = null!; // Retain the fixture's medium problem for use across its operations.
    private PsoParameters _sequential = null!; // Retain the fixture's sequential for use across its operations.
    private PsoParameters _parallel = null!; // Retain the fixture's parallel for use across its operations.
    private OptimizationOptions _runtime = null!; // Retain the fixture's runtime for use across its operations.
    private IStoppingCriterion _stopping = null!; // Retain the fixture's stopping for use across its operations.

    [Params(64, 256)] // Measure separate cases for the supplied parameter values.
    public int SwarmSize { get; set; } // Expose the swarm size through the declared property accessors.

    [Params(32, 128)] // Measure separate cases for the supplied parameter values.
    public int Dimension { get; set; } // Allow the benchmark runner to set the representation dimension for each case.

    [GlobalSetup] // Prepare fixture state outside the timed benchmark iterations.
    public void Setup() // Prepare reusable input outside the measured workload.
    { // Prepare reusable inputs outside the timed benchmark iterations.
        _optimizer = new ParticleSwarmOptimizer(); // Set the optimizer for later work on this path.

        IBoundedContinuousSearchSpace space = // Keep the space local to the operation that uses it below.
            BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                Dimension, // Size this bounded fixture to the required number of coordinates.
                -5.12, // Apply the same lower endpoint to every decision coordinate.
                5.12); // Apply the same upper endpoint to every decision coordinate.

        _cheapProblem = new ContinuousOptimizationProblem( // Set the cheap problem for later work on this path.
            space, // Supply space as input 1 to ContinuousOptimizationProblem.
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
            supportsParallelEvaluation: true, // Set the supports parallel evaluation input explicitly for ContinuousOptimizationProblem.
            evaluationCostHint: // Set the evaluation cost hint input explicitly for ContinuousOptimizationProblem.
                EvaluationCostHint.Trivial, // Supply the ContinuousOptimizationProblem instance constructed for this argument.
            evaluationVariabilityHint: // Set the evaluation variability hint input explicitly for ContinuousOptimizationProblem.
                EvaluationVariabilityHint.Uniform); // Treat the fixture's evaluation times as sufficiently similar for its scheduling policy.

        _mediumProblem = new ContinuousOptimizationProblem( // Set the medium problem for later work on this path.
            space, // Supply space as input 1 to ContinuousOptimizationProblem.
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            static position => // Supply a callback that the enclosing operation invokes with its current input.
            { // Keep the callback's work scoped to the current invocation.
                double sum = 0.0; // Initialize the running sum before accumulating contributions.

                for (int i = 0; i < position.Length; i++) // Visit each element of position in index order.
                { // Process the current item selected by the i index.
                    double x = position[i]; // Keep the x local to the operation that uses it below.

                    // Deliberately more CPU-intensive but deterministic/pure.
                    double local = x * x; // Keep the local local to the operation that uses it below.
                    local += 10.0 * (1.0 - Math.Cos(2.0 * Math.PI * x)); // Accumulate this contribution in the local.
                    local += Math.Abs(Math.Sin(x)) * 0.01; // Accumulate this contribution in the local.
                    sum += local; // Accumulate this contribution in the running sum.
                } // Finish the current indexed update before advancing i.

                return sum; // Return the running sum to the caller.
            }, // Finish the fixture input before running or checking the operation.
            supportsParallelEvaluation: true, // Set the supports parallel evaluation input explicitly for ContinuousOptimizationProblem.
            evaluationCostHint: // Set the evaluation cost hint input explicitly for ContinuousOptimizationProblem.
                EvaluationCostHint.Medium, // Supply the ContinuousOptimizationProblem instance constructed for this argument.
            evaluationVariabilityHint: // Set the evaluation variability hint input explicitly for ContinuousOptimizationProblem.
                EvaluationVariabilityHint.Uniform); // Treat the fixture's evaluation times as sufficiently similar for its scheduling policy.

        _sequential = CreateParameters( // Replace the sequential with the value returned by CreateParameters.
            PsoExecutionMode.Sequential); // Use PsoExecutionMode's sequential as an input to CreateParameters.

        _parallel = CreateParameters( // Replace the parallel with the value returned by CreateParameters.
            PsoExecutionMode.Parallel); // Use PsoExecutionMode's parallel as an input to CreateParameters.

        _runtime = new OptimizationOptions // Set the runtime for later work on this path.
        { // Supply the configuration values before the constructed object is used.
            Seed = 0x0BADF00DUL, // Set the constructed object's seed before using it.
            CallbackEvents = OptimizationCallbackEvents.None // Set the constructed object's callback events before using it.
        }; // Keep the completed fixture settings together as one input.

        _stopping = new MaxIterationsStoppingCriterion(20); // Set the stopping for later work on this path.
    } // Leave the timed benchmark with its prepared inputs.

    [Benchmark(Baseline = true)] // Use this workload as the benchmark ratio reference.
    public OptimizationResult<double[]> CheapSequential() => // Expose the result of cheap sequential through the OptimizationResult<double[]> contract.
        Run(_cheapProblem, _sequential); // Execute the configured operation with the inputs provided here.

    [Benchmark] // Include this operation in the benchmark workload.
    public OptimizationResult<double[]> CheapParallel() => // Expose the result of cheap parallel through the OptimizationResult<double[]> contract.
        Run(_cheapProblem, _parallel); // Execute the configured operation with the inputs provided here.

    [Benchmark] // Include this operation in the benchmark workload.
    public OptimizationResult<double[]> MediumSequential() => // Expose the result of medium sequential through the OptimizationResult<double[]> contract.
        Run(_mediumProblem, _sequential); // Execute the configured operation with the inputs provided here.

    [Benchmark] // Include this operation in the benchmark workload.
    public OptimizationResult<double[]> MediumParallel() => // Expose the result of medium parallel through the OptimizationResult<double[]> contract.
        Run(_mediumProblem, _parallel); // Execute the configured operation with the inputs provided here.

    private PsoParameters CreateParameters( // Construct the parameters consumed by the caller.
        PsoExecutionMode mode) => // Receive the mode through the PsoExecutionMode contract.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            SwarmSize = SwarmSize, // Set the constructed object's swarm size before using it.
            Topology = new FullyConnectedTopology(), // Set the constructed object's topology before using it.
            InfluencePolicy = // Set the constructed object's influence policy before using it.
                new CanonicalBestInfluencePolicy( // Use this value for the influence policy update.
                    2.05, // Supply this fixed value at argument 1 of CanonicalBestInfluencePolicy.
                    2.05), // Supply this fixed value at argument 2 of CanonicalBestInfluencePolicy.
            VelocityDynamics = // Set the constructed object's velocity dynamics before using it.
                new ClercKennedyConstrictionDynamics(4.10), // Use this value for the velocity dynamics update.
            Execution = new PsoExecutionOptions // Select the execution policy used by this test or benchmark.
            { // Supply the configuration values before the constructed object is used.
                Mode = mode, // Select the behavior branch that this fixture is intended to exercise.
                MinimumParallelWork = 0 // Set the constructed object's minimum parallel work before using it.
            }, // Finish setting the selected fields before passing the constructed object onward.
            EnableParallelObjectiveEvaluation = true // Set the constructed object's enable parallel objective evaluation before using it.
        }; // Keep the completed fixture settings together as one input.

    private OptimizationResult<double[]> Run( // Run the scenario with the fixture inputs and report its observed result.
        ContinuousOptimizationProblem problem, // Use the problem definition supplied by the caller.
        PsoParameters parameters) => // Use the method-specific settings supplied by the caller.
        _optimizer.Optimize( // Run the configured optimizer against the supplied problem.
            problem, // Supply the objective, search space, and optimization sense for this run.
            parameters, // Apply the method-specific configuration selected by the caller.
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            _stopping, // Supply _stopping as input 4 to Optimize.
            _runtime); // Supply _runtime as input 5 to Optimize.
} // End the fixture scope for PsoObjectiveCostCalibrationBenchmarks.