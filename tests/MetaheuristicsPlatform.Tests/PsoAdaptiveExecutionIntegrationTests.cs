using MetaheuristicsPlatform.Algorithms.PSO; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Dynamics; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Execution; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Social; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.
using EvaluationParallelMode = MetaheuristicsPlatform.Execution.EvaluationExecutionMode; // Bring the MetaheuristicsPlatform.Execution.EvaluationExecutionMode contracts into scope for this file.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class PsoAdaptiveExecutionIntegrationTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for PsoAdaptiveExecutionIntegrationTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void AutoAndForcedSequential_RemainDeterministicallyEquivalent() // Verify the scenario for auto and forced sequential remain deterministically equivalent.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> sequential = // Keep the sequential local to the operation that uses it below.
            Run( // Compute sequential from the inputs supplied in the following call.
                PsoExecutionMode.Sequential, // Use PsoExecutionMode's sequential as an input to Run.
                EvaluationParallelMode.Sequential); // Use EvaluationParallelMode's sequential as an input to Run.

        OptimizationResult<double[]> auto = // Keep the auto local to the operation that uses it below.
            Run( // Compute auto from the inputs supplied in the following call.
                PsoExecutionMode.Auto, // Use PsoExecutionMode's auto as an input to Run.
                EvaluationParallelMode.Auto); // Use EvaluationParallelMode's auto as an input to Run.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            sequential.BestFitness, // Supply the expected value from the fixture's contract.
            auto.BestFitness); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            sequential.BestSolution, // Supply the expected value from the fixture's contract.
            auto.BestSolution); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<double[]> Run( // Run the scenario with the fixture inputs and report its observed result.
        PsoExecutionMode movementMode, // Receive the movement mode through the PsoExecutionMode contract.
        EvaluationParallelMode evaluationMode) // Receive the evaluation mode through the EvaluationParallelMode contract.
    { // Prepare the local state needed to produce the result of Run.
        var problem = // Keep the problem local to the operation that uses it below.
            new ContinuousOptimizationProblem( // Construct the value used for the problem definition before invoking its consumers.
                BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                    32, // Size this bounded fixture to the required number of coordinates.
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
                        double x = position[i]; // Keep the x local to the operation that uses it below.

                        sum += // Accumulate this contribution in the running sum.
                            x * x + // Compute the next sum from the following expression.
                            10.0 * // Use this value as a factor in the product.
                            (1.0 - // Use this value as a factor in the product.
                             Math.Cos( // Compute the problem definition using the operation and inputs below.
                                 2.0 * // Use this value as a factor in the product.
                                 Math.PI * // Use this value as a factor in the product.
                                 x)); // Use this value as a factor in the product.
                    } // Finish the current indexed update before advancing i.

                    return sum; // Return the running sum to the caller.
                }, // Finish the fixture input before running or checking the operation.
                supportsParallelEvaluation: true, // Set the supports parallel evaluation input explicitly for ContinuousOptimizationProblem.
                evaluationCostHint: // Set the evaluation cost hint input explicitly for ContinuousOptimizationProblem.
                    EvaluationCostHint.Medium, // Supply the ContinuousOptimizationProblem instance constructed for this argument.
                evaluationVariabilityHint: // Set the evaluation variability hint input explicitly for ContinuousOptimizationProblem.
                    EvaluationVariabilityHint.Uniform); // Treat the fixture's evaluation times as sufficiently similar for its scheduling policy.

        return new ParticleSwarmOptimizer().Optimize( // Return the result of the operation configured by the following arguments.
            problem, // Supply the objective, search space, and optimization sense for this run.
            new PsoParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                SwarmSize = 80, // Set the constructed object's swarm size before using it.
                Topology = // Set the constructed object's topology before using it.
                    new FullyConnectedTopology(), // Use this value for the topology update.
                InfluencePolicy = // Set the constructed object's influence policy before using it.
                    new CanonicalBestInfluencePolicy( // Use this value for the influence policy update.
                        2.05, // Supply this fixed value at argument 1 of CanonicalBestInfluencePolicy.
                        2.05), // Supply this fixed value at argument 2 of CanonicalBestInfluencePolicy.
                VelocityDynamics = // Set the constructed object's velocity dynamics before using it.
                    new ClercKennedyConstrictionDynamics( // Use this value for the velocity dynamics update.
                        4.10), // Supply this fixed value at argument 1 of ClercKennedyConstrictionDynamics.
                MovementExecution = // Set the constructed object's movement execution before using it.
                    new PsoExecutionOptions // Use this value for the movement execution update.
                    { // Supply the configuration values before the constructed object is used.
                        Mode = movementMode // Select the behavior branch that this fixture is intended to exercise.
                    }, // Finish setting the selected fields before passing the constructed object onward.
                EvaluationExecution = // Set the constructed object's evaluation execution before using it.
                    new EvaluationExecutionOptions // Configure evaluation scheduling for the scenario.
                    { // Supply the configuration values before the constructed object is used.
                        Mode = evaluationMode // Select the behavior branch that this fixture is intended to exercise.
                    } // Finish setting the selected fields before passing the constructed object onward.
            }, // Keep the completed fixture settings together as one input.
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            new MaxIterationsStoppingCriterion(10), // Construct the value consumed as input 4 to Optimize.
            new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
            { // Supply the configuration values before the constructed object is used.
                Seed = 20260814UL // Fix the random stream for repeatable execution of this fixture.
            }, // Keep the completed fixture settings together as one input.
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.
    } // End Run after resolving its result or failure path.
} // End the fixture scope for PsoAdaptiveExecutionIntegrationTests.