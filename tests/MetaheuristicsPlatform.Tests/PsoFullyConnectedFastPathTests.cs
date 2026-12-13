using MetaheuristicsPlatform.Algorithms.PSO; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Dynamics; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Execution; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Social; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class PsoFullyConnectedFastPathTests
{ // Keep scenario setup and checks for PsoFullyConnectedFastPathTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void FullyConnectedCanonicalFastPath_IsDeterministic()
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> first = Run();
        OptimizationResult<double[]> second = Run();

        Assert.Equal(first.BestFitness, second.BestFitness); // Check that both runs reach the same best objective value.
        Assert.Equal(first.BestSolution, second.BestSolution); // Check that both runs retain the same best solution.
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<double[]> Run()
    {
        var problem =
            new ContinuousOptimizationProblem(
                BoundedContinuousSearchSpace.Uniform(
                    4,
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
                },
                supportsParallelEvaluation: true);

        var optimizer =
            new ParticleSwarmOptimizer();

        return optimizer.Optimize(
            problem, // Supply the objective, search space, and optimization sense for this run.
            new PsoParameters
            {
                SwarmSize = 32,
                Topology =
                    new FullyConnectedTopology(),
                InfluencePolicy =
                    new CanonicalBestInfluencePolicy(
                        2.05,
                        2.05),
                VelocityDynamics =
                    new ClercKennedyConstrictionDynamics(
                        4.10),
                Execution =
                    new PsoExecutionOptions
                    {
                        Mode =
                            PsoExecutionMode.Parallel,
                        MaxDegreeOfParallelism = 4,
                        MinimumParallelWork = 0
                    }
            },
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            new MaxIterationsStoppingCriterion(10),
            new OptimizationOptions
            {
                Seed = 987654321UL // Fix the random stream for repeatable execution of this fixture.
            },
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.
    }
} // End the fixture scope for PsoFullyConnectedFastPathTests.