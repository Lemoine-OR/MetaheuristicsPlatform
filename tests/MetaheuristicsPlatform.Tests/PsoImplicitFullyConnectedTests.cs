using MetaheuristicsPlatform.Algorithms.PSO; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Dynamics; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Execution; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Social; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class PsoImplicitFullyConnectedTests
{ // Keep scenario setup and checks for PsoImplicitFullyConnectedTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void GraphlessSocialContext_RejectsExplicitGraphAccess()
    { // Set up the input and exercise the contract under test.
        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new PsoSocialContext(
                new double[8],
                new double[8],
                new double[2],
                swarmSize: 2,
                dimension: 4,
                OptimizationSense.Minimize);

        Assert.False(context.HasGraph);

        Assert.Throws<InvalidOperationException>(
            () => _ = context.Graph);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FullyConnectedCanonical_SequentialAndParallelRemainEquivalent()
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> sequential =
            Run(PsoExecutionMode.Sequential);

        OptimizationResult<double[]> parallel =
            Run(PsoExecutionMode.Parallel);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            sequential.BestFitness, // Supply the expected value from the fixture's contract.
            parallel.BestFitness); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            sequential.BestSolution, // Supply the expected value from the fixture's contract.
            parallel.BestSolution); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<double[]> Run(
        PsoExecutionMode mode)
    {
        var problem =
            new ContinuousOptimizationProblem(
                BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                    16,
                    -5.12,
                    5.12),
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

        return new ParticleSwarmOptimizer().Optimize(
            problem, // Supply the objective, search space, and optimization sense for this run.
            new PsoParameters
            { // Supply the configuration values before the constructed object is used.
                SwarmSize = 64,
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
                    { // Supply the configuration values before the constructed object is used.
                        Mode = mode,
                        MaxDegreeOfParallelism = 4,
                        MinimumParallelWork = 0
                    } // Finish setting the selected fields before passing the constructed object onward.
            },
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            new MaxIterationsStoppingCriterion(15),
            new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
            { // Supply the configuration values before the constructed object is used.
                Seed = 20260814UL // Fix the random stream for repeatable execution of this fixture.
            },
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.
    }
} // End the fixture scope for PsoImplicitFullyConnectedTests.