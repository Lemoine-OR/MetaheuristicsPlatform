using MetaheuristicsPlatform.Algorithms.PSO; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Dynamics; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Execution; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Social; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class PsoDClusterIntegrationTests
{ // Keep scenario setup and checks for PsoDClusterIntegrationTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void ExactDCluster_RunsInsideOptimizer()
    { // Set up the input and exercise the contract under test.
        var problem =
            new ContinuousOptimizationProblem(
                BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                    3,
                    -5.0,
                    5.0),
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                static position =>
                {
                    double sum = 0.0;

                    for (int i = 0;
                         i < position.Length;
                         i++)
                    { // Process the current item selected by the i index.
                        sum +=
                            position[i] *
                            position[i];
                    } // Finish the current indexed update before advancing i.

                    return sum;
                });

        var parameters =
            new PsoParameters
            { // Supply the configuration values before the constructed object is used.
                SwarmSize = 20,
                Topology =
                    new DClusterTopology(
                        clusterSize: 4),
                InfluencePolicy =
                    new FullyInformedInfluencePolicy(
                        4.10),
                VelocityDynamics =
                    new ClercKennedyConstrictionDynamics(
                        4.10),
                Execution =
                    new PsoExecutionOptions
                    { // Supply the configuration values before the constructed object is used.
                        Mode =
                            PsoExecutionMode.Sequential
                    } // Finish setting the selected fields before passing the constructed object onward.
            };

        var optimizer =
            new ParticleSwarmOptimizer();

        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            optimizer.Optimize(
                problem, // Supply the objective, search space, and optimization sense for this run.
                parameters, // Apply the method-specific configuration selected by the caller.
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new MaxIterationsStoppingCriterion(5),
                new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
                { // Supply the configuration values before the constructed object is used.
                    Seed = 42UL // Fix the random stream for repeatable execution of this fixture.
                },
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.True( // Require the predicate below to hold for the resulting state.
            double.IsFinite(
                result.BestFitness));
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for PsoDClusterIntegrationTests.