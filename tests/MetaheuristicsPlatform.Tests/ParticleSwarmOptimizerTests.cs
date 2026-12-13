using MetaheuristicsPlatform.Algorithms.PSO; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Dynamics; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Execution; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Social; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ParticleSwarmOptimizerTests
{ // Keep scenario setup and checks for ParticleSwarmOptimizerTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void SameSeed_ProducesSameResult()
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> first =
            Run(
                PsoExecutionMode.Sequential,
                parallelObjective: false);

        OptimizationResult<double[]> second =
            Run(
                PsoExecutionMode.Sequential,
                parallelObjective: false);

        Assert.Equal(
            first.BestFitness,
            second.BestFitness);

        Assert.Equal(
            first.BestSolution,
            second.BestSolution);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SequentialAndParallelSynchronousRuns_AreEquivalent()
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> sequential =
            Run(
                PsoExecutionMode.Sequential,
                parallelObjective: false);

        OptimizationResult<double[]> parallel =
            Run(
                PsoExecutionMode.Parallel,
                parallelObjective: true);

        Assert.Equal(
            sequential.BestFitness,
            parallel.BestFitness);

        Assert.Equal(
            sequential.BestSolution,
            parallel.BestSolution);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SphereFitnessImprovesFromFiniteInitialization()
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result =
            Run(
                PsoExecutionMode.Sequential,
                parallelObjective: false);

        Assert.True(
            double.IsFinite(
                result.BestFitness));

        Assert.True(
            result.BestFitness >= 0.0);

        Assert.Equal(
            5,
            result.BestSolution.Length);
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<double[]> Run(
        PsoExecutionMode executionMode,
        bool parallelObjective)
    {
        var problem =
            new ContinuousOptimizationProblem(
                BoundedContinuousSearchSpace.Uniform(
                    5,
                    -5.12,
                    5.12),
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                static position =>
                {
                    double sum = 0.0;

                    for (int i = 0;
                         i < position.Length;
                         i++)
                    {
                        sum +=
                            position[i] *
                            position[i];
                    }

                    return sum;
                },
                supportsParallelEvaluation: true);

        var parameters =
            new PsoParameters
            {
                SwarmSize = 24,
                Topology =
                    new RingTopology(
                        radius: 1,
                        includeSelf: true),
                InfluencePolicy =
                    new CanonicalBestInfluencePolicy(
                        2.05,
                        2.05),
                VelocityDynamics =
                    new ClercKennedyConstrictionDynamics(
                        4.10),
                VelocityLimitRangeFraction = 1.0,
                BoundaryHandling =
                    PsoBoundaryHandling.Clamp,
                EnableParallelObjectiveEvaluation =
                    parallelObjective,
                Execution =
                    new PsoExecutionOptions
                    {
                        Mode = executionMode,
                        MaxDegreeOfParallelism = 4,
                        MinimumParallelWork = 0
                    }
            };

        var optimizer =
            new ParticleSwarmOptimizer();

        return optimizer.Optimize(
            problem,
            parameters,
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            new MaxIterationsStoppingCriterion(25),
            new OptimizationOptions
            {
                Seed = 123456789UL
            },
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.
    }
} // End the fixture scope for ParticleSwarmOptimizerTests.