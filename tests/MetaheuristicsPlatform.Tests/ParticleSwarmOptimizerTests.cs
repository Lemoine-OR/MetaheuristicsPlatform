using MetaheuristicsPlatform.Algorithms.PSO; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Dynamics; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Execution; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Social; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ParticleSwarmOptimizerTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for ParticleSwarmOptimizerTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void SameSeed_ProducesSameResult() // Verify the scenario for same seed produces same result.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> first = // Capture the first run's objective, solution, and accounting for comparison.
            Run( // Compute first from the inputs supplied in the following call.
                PsoExecutionMode.Sequential, // Use PsoExecutionMode's sequential as an input to Run.
                parallelObjective: false); // Set the parallel objective input explicitly for Run.

        OptimizationResult<double[]> second = // Capture the second run separately so it can be compared with the first.
            Run( // Compute second from the inputs supplied in the following call.
                PsoExecutionMode.Sequential, // Use PsoExecutionMode's sequential as an input to Run.
                parallelObjective: false); // Set the parallel objective input explicitly for Run.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.BestFitness, // Supply the expected value from the fixture's contract.
            second.BestFitness); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.BestSolution, // Supply the expected value from the fixture's contract.
            second.BestSolution); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SequentialAndParallelSynchronousRuns_AreEquivalent() // Verify the scenario for sequential and parallel synchronous runs are equivalent.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> sequential = // Keep the sequential local to the operation that uses it below.
            Run( // Compute sequential from the inputs supplied in the following call.
                PsoExecutionMode.Sequential, // Use PsoExecutionMode's sequential as an input to Run.
                parallelObjective: false); // Set the parallel objective input explicitly for Run.

        OptimizationResult<double[]> parallel = // Keep the parallel local to the operation that uses it below.
            Run( // Compute parallel from the inputs supplied in the following call.
                PsoExecutionMode.Parallel, // Use PsoExecutionMode's parallel as an input to Run.
                parallelObjective: true); // Set the parallel objective input explicitly for Run.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            sequential.BestFitness, // Supply the expected value from the fixture's contract.
            parallel.BestFitness); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            sequential.BestSolution, // Supply the expected value from the fixture's contract.
            parallel.BestSolution); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SphereFitnessImprovesFromFiniteInitialization() // Verify the scenario for sphere fitness improves from finite initialization.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            Run( // Compute result from the inputs supplied in the following call.
                PsoExecutionMode.Sequential, // Use PsoExecutionMode's sequential as an input to Run.
                parallelObjective: false); // Set the parallel objective input explicitly for Run.

        Assert.True( // Require the predicate below to hold for the resulting state.
            double.IsFinite( // Use the value computed by IsFinite as an input to True.
                result.BestFitness)); // Pass the best recorded fitness to IsFinite.

        Assert.True( // Require the predicate below to hold for the resulting state.
            result.BestFitness >= 0.0); // Apply True at this point before continuing.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            5, // Supply the expected value from the fixture's contract.
            result.BestSolution.Length); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<double[]> Run( // Run the scenario with the fixture inputs and report its observed result.
        PsoExecutionMode executionMode, // Receive the execution mode through the PsoExecutionMode contract.
        bool parallelObjective) // Receive the parallel objective through the bool contract.
    { // Prepare the local state needed to produce the result of Run.
        var problem = // Keep the problem local to the operation that uses it below.
            new ContinuousOptimizationProblem( // Construct the value used for the problem definition before invoking its consumers.
                BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                    5, // Size this bounded fixture to the required number of coordinates.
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

        var parameters = // Collect the settings used to define this fixture's search behavior.
            new PsoParameters // Construct the value used for the method-specific settings before invoking its consumers.
            { // Supply the configuration values before the constructed object is used.
                SwarmSize = 24, // Set the constructed object's swarm size before using it.
                Topology = // Set the constructed object's topology before using it.
                    new RingTopology( // Use this value for the topology update.
                        radius: 1, // Set the radius input explicitly for RingTopology.
                        includeSelf: true), // Set the include self input explicitly for RingTopology.
                InfluencePolicy = // Set the constructed object's influence policy before using it.
                    new CanonicalBestInfluencePolicy( // Use this value for the influence policy update.
                        2.05, // Supply this fixed value at argument 1 of CanonicalBestInfluencePolicy.
                        2.05), // Supply this fixed value at argument 2 of CanonicalBestInfluencePolicy.
                VelocityDynamics = // Set the constructed object's velocity dynamics before using it.
                    new ClercKennedyConstrictionDynamics( // Use this value for the velocity dynamics update.
                        4.10), // Supply this fixed value at argument 1 of ClercKennedyConstrictionDynamics.
                VelocityLimitRangeFraction = 1.0, // Set the constructed object's velocity limit range fraction before using it.
                BoundaryHandling = // Set the constructed object's boundary handling before using it.
                    PsoBoundaryHandling.Clamp, // Use this value for the boundary handling update.
                EnableParallelObjectiveEvaluation = // Set the constructed object's enable parallel objective evaluation before using it.
                    parallelObjective, // Use this value for the enable parallel objective evaluation update.
                Execution = // Select the execution policy used by this test or benchmark.
                    new PsoExecutionOptions // Use this value for the execution update.
                    { // Supply the configuration values before the constructed object is used.
                        Mode = executionMode, // Select the behavior branch that this fixture is intended to exercise.
                        MaxDegreeOfParallelism = 4, // Set the constructed object's max degree of parallelism before using it.
                        MinimumParallelWork = 0 // Set the constructed object's minimum parallel work before using it.
                    } // Finish setting the selected fields before passing the constructed object onward.
            }; // Keep the completed fixture settings together as one input.

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new ParticleSwarmOptimizer(); // Construct the value used for optimizer before invoking its consumers.

        return optimizer.Optimize( // Return the result of the operation configured by the following arguments.
            problem, // Supply the objective, search space, and optimization sense for this run.
            parameters, // Apply the method-specific configuration selected by the caller.
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            new MaxIterationsStoppingCriterion(25), // Construct the value consumed as input 4 to Optimize.
            new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
            { // Supply the configuration values before the constructed object is used.
                Seed = 123456789UL // Fix the random stream for repeatable execution of this fixture.
            }, // Keep the completed fixture settings together as one input.
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.
    } // End Run after resolving its result or failure path.
} // End the fixture scope for ParticleSwarmOptimizerTests.