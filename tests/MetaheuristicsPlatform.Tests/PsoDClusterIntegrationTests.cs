using MetaheuristicsPlatform.Algorithms.PSO; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Dynamics; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Execution; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Social; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class PsoDClusterIntegrationTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for PsoDClusterIntegrationTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void ExactDCluster_RunsInsideOptimizer() // Verify the scenario for exact dcluster runs inside optimizer.
    { // Set up the input and exercise the contract under test.
        var problem = // Keep the problem local to the operation that uses it below.
            new ContinuousOptimizationProblem( // Construct the value used for the problem definition before invoking its consumers.
                BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                    3, // Size this bounded fixture to the required number of coordinates.
                    -5.0, // Apply the same lower endpoint to every decision coordinate.
                    5.0), // Apply the same upper endpoint to every decision coordinate.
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
                }); // Finish supplying the callback before returning from the enclosing call.

        var parameters = // Collect the settings used to define this fixture's search behavior.
            new PsoParameters // Construct the value used for the method-specific settings before invoking its consumers.
            { // Supply the configuration values before the constructed object is used.
                SwarmSize = 20, // Set the constructed object's swarm size before using it.
                Topology = // Set the constructed object's topology before using it.
                    new DClusterTopology( // Use this value for the topology update.
                        clusterSize: 4), // Set the cluster size input explicitly for DClusterTopology.
                InfluencePolicy = // Set the constructed object's influence policy before using it.
                    new FullyInformedInfluencePolicy( // Use this value for the influence policy update.
                        4.10), // Supply this fixed value at argument 1 of FullyInformedInfluencePolicy.
                VelocityDynamics = // Set the constructed object's velocity dynamics before using it.
                    new ClercKennedyConstrictionDynamics( // Use this value for the velocity dynamics update.
                        4.10), // Supply this fixed value at argument 1 of ClercKennedyConstrictionDynamics.
                Execution = // Select the execution policy used by this test or benchmark.
                    new PsoExecutionOptions // Use this value for the execution update.
                    { // Supply the configuration values before the constructed object is used.
                        Mode = // Select the behavior branch that this fixture is intended to exercise.
                            PsoExecutionMode.Sequential // Use this value for the mode update.
                    } // Finish setting the selected fields before passing the constructed object onward.
            }; // Keep the completed fixture settings together as one input.

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new ParticleSwarmOptimizer(); // Construct the value used for optimizer before invoking its consumers.

        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                problem, // Supply the objective, search space, and optimization sense for this run.
                parameters, // Apply the method-specific configuration selected by the caller.
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new MaxIterationsStoppingCriterion(5), // Construct the value consumed as input 4 to Optimize.
                new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
                { // Supply the configuration values before the constructed object is used.
                    Seed = 42UL // Fix the random stream for repeatable execution of this fixture.
                }, // Keep the completed fixture settings together as one input.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.True( // Require the predicate below to hold for the resulting state.
            double.IsFinite( // Use the value computed by IsFinite as an input to True.
                result.BestFitness)); // Pass the best recorded fitness to IsFinite.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for PsoDClusterIntegrationTests.