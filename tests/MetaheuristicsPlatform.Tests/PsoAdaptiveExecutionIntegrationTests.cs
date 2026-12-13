using MetaheuristicsPlatform.Algorithms.PSO; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Dynamics; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Execution; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Social; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Execution;
using EvaluationParallelMode = MetaheuristicsPlatform.Execution.EvaluationExecutionMode;
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class PsoAdaptiveExecutionIntegrationTests
{ // Keep scenario setup and checks for PsoAdaptiveExecutionIntegrationTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void AutoAndForcedSequential_RemainDeterministicallyEquivalent()
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> sequential =
            Run(
                PsoExecutionMode.Sequential,
                EvaluationParallelMode.Sequential);

        OptimizationResult<double[]> auto =
            Run(
                PsoExecutionMode.Auto,
                EvaluationParallelMode.Auto);

        Assert.Equal(
            sequential.BestFitness,
            auto.BestFitness);

        Assert.Equal(
            sequential.BestSolution,
            auto.BestSolution);
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<double[]> Run(
        PsoExecutionMode movementMode,
        EvaluationParallelMode evaluationMode)
    {
        var problem =
            new ContinuousOptimizationProblem(
                BoundedContinuousSearchSpace.Uniform(
                    32,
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
                        double x = position[i];

                        sum +=
                            x * x +
                            10.0 *
                            (1.0 -
                             Math.Cos(
                                 2.0 *
                                 Math.PI *
                                 x));
                    }

                    return sum;
                },
                supportsParallelEvaluation: true,
                evaluationCostHint:
                    EvaluationCostHint.Medium,
                evaluationVariabilityHint:
                    EvaluationVariabilityHint.Uniform);

        return new ParticleSwarmOptimizer().Optimize(
            problem,
            new PsoParameters
            {
                SwarmSize = 80,
                Topology =
                    new FullyConnectedTopology(),
                InfluencePolicy =
                    new CanonicalBestInfluencePolicy(
                        2.05,
                        2.05),
                VelocityDynamics =
                    new ClercKennedyConstrictionDynamics(
                        4.10),
                MovementExecution =
                    new PsoExecutionOptions
                    {
                        Mode = movementMode
                    },
                EvaluationExecution =
                    new EvaluationExecutionOptions
                    {
                        Mode = evaluationMode
                    }
            },
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            new MaxIterationsStoppingCriterion(10),
            new OptimizationOptions
            {
                Seed = 20260814UL
            },
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.
    }
} // End the fixture scope for PsoAdaptiveExecutionIntegrationTests.