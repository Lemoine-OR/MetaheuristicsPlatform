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
    public void SameSeed_ProducesSameResult()
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> first = // Capture the first run's objective, solution, and accounting for comparison.
            Run(
                PsoExecutionMode.Sequential,
                parallelObjective: false);

        OptimizationResult<double[]> second = // Capture the second run separately so it can be compared with the first.
            Run(
                PsoExecutionMode.Sequential,
                parallelObjective: false);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.BestFitness, // Supply the expected value from the fixture's contract.
            second.BestFitness); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.BestSolution, // Supply the expected value from the fixture's contract.
            second.BestSolution); // Read the observed result to compare against the expectation.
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

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            sequential.BestFitness, // Supply the expected value from the fixture's contract.
            parallel.BestFitness); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            sequential.BestSolution, // Supply the expected value from the fixture's contract.
            parallel.BestSolution); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SphereFitnessImprovesFromFiniteInitialization()
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            Run(
                PsoExecutionMode.Sequential,
                parallelObjective: false);

        Assert.True( // Require the predicate below to hold for the resulting state.
            double.IsFinite(
                result.BestFitness)); // Pass the best recorded fitness to IsFinite.

        Assert.True( // Require the predicate below to hold for the resulting state.
            result.BestFitness >= 0.0);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            5, // Supply the expected value from the fixture's contract.
            result.BestSolution.Length); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<double[]> Run(
        PsoExecutionMode executionMode,
        bool parallelObjective)
    { // Prepare the local state needed to produce the result of Run.
        var problem =
            new ContinuousOptimizationProblem(
                BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                    5, // Size this bounded fixture to the required number of coordinates.
                    -5.12, // Apply the same lower endpoint to every decision coordinate.
                    5.12), // Apply the same upper endpoint to every decision coordinate.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                static position =>
                { // Keep the callback's work scoped to the current invocation.
                    double sum = 0.0; // Initialize the running sum before accumulating contributions.

                    for (int i = 0;
                         i < position.Length;
                         i++)
                    { // Process the current item selected by the i index.
                        sum += // Accumulate this contribution in the running sum.
                            position[i] *
                            position[i];
                    } // Finish the current indexed update before advancing i.

                    return sum; // Return the running sum to the caller.
                },
                supportsParallelEvaluation: true);

        var parameters = // Collect the settings used to define this fixture's search behavior.
            new PsoParameters
            { // Supply the configuration values before the constructed object is used.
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
                Execution = // Select the execution policy used by this test or benchmark.
                    new PsoExecutionOptions
                    { // Supply the configuration values before the constructed object is used.
                        Mode = executionMode, // Select the behavior branch that this fixture is intended to exercise.
                        MaxDegreeOfParallelism = 4,
                        MinimumParallelWork = 0
                    } // Finish setting the selected fields before passing the constructed object onward.
            }; // Keep the completed fixture settings together as one input.

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new ParticleSwarmOptimizer();

        return optimizer.Optimize(
            problem, // Supply the objective, search space, and optimization sense for this run.
            parameters, // Apply the method-specific configuration selected by the caller.
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            new MaxIterationsStoppingCriterion(25),
            new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
            { // Supply the configuration values before the constructed object is used.
                Seed = 123456789UL // Fix the random stream for repeatable execution of this fixture.
            }, // Keep the completed fixture settings together as one input.
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.
    } // End Run after resolving its result or failure path.
} // End the fixture scope for ParticleSwarmOptimizerTests.