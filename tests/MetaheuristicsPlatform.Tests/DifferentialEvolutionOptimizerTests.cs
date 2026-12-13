using MetaheuristicsPlatform.Algorithms.DE; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.DE.Execution; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.DE.Random; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class DifferentialEvolutionOptimizerTests
{ // Keep scenario setup and checks for DifferentialEvolutionOptimizerTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void SameSeed_ProducesSameResult()
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> first =
            Run(
                987654321UL,
                DeExecutionMode.Sequential,
                EvaluationExecutionMode.Sequential,
                DeMutationStrategy.Rand1,
                DeCrossoverStrategy.Binomial);

        OptimizationResult<double[]> second =
            Run(
                987654321UL,
                DeExecutionMode.Sequential,
                EvaluationExecutionMode.Sequential,
                DeMutationStrategy.Rand1,
                DeCrossoverStrategy.Binomial);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.BestFitness, // Supply the expected value from the fixture's contract.
            second.BestFitness); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.BestSolution, // Supply the expected value from the fixture's contract.
            second.BestSolution); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SequentialAndParallelVariation_AreDeterministicallyEquivalent()
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> sequential =
            Run(
                123456UL,
                DeExecutionMode.Sequential,
                EvaluationExecutionMode.Sequential,
                DeMutationStrategy.Rand1,
                DeCrossoverStrategy.Binomial);

        OptimizationResult<double[]> parallel =
            Run(
                123456UL,
                DeExecutionMode.Parallel,
                EvaluationExecutionMode.Parallel,
                DeMutationStrategy.Rand1,
                DeCrossoverStrategy.Binomial);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            sequential.BestFitness, // Supply the expected value from the fixture's contract.
            parallel.BestFitness); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            sequential.BestSolution, // Supply the expected value from the fixture's contract.
            parallel.BestSolution); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Theory] // Run the scenario for each supplied input case.
    [InlineData(
        DeMutationStrategy.Rand1,
        DeCrossoverStrategy.Binomial)]
    [InlineData(
        DeMutationStrategy.Best1,
        DeCrossoverStrategy.Binomial)]
    [InlineData(
        DeMutationStrategy.CurrentToBest1,
        DeCrossoverStrategy.Binomial)]
    [InlineData(
        DeMutationStrategy.Rand2,
        DeCrossoverStrategy.Binomial)]
    [InlineData(
        DeMutationStrategy.Rand1,
        DeCrossoverStrategy.Exponential)]
    [InlineData(
        DeMutationStrategy.Best1,
        DeCrossoverStrategy.Exponential)]
    public void ClassicalStrategies_RunAndRemainInsideBounds(
        DeMutationStrategy mutation,
        DeCrossoverStrategy crossover)
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            Run(
                42UL,
                DeExecutionMode.Sequential,
                EvaluationExecutionMode.Sequential,
                mutation,
                crossover);

        Assert.All( // Apply the property being tested to every returned element.
            result.BestSolution,
            value =>
                Assert.InRange( // Check that the measured value satisfies the fixture's permitted interval.
                    value,
                    -5.12,
                    5.12));

        Assert.True( // Require the predicate below to hold for the resulting state.
            double.IsFinite(
                result.BestFitness));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OptimizerImprovesSphereFromInitialPopulationInTypicalRun()
    { // Set up the input and exercise the contract under test.
        const int populationSize = 64;
        const ulong seed = 20260814UL;

        ContinuousOptimizationProblem problem =
            CreateSphereProblem();

        double initialBest =
            ComputeInitialPopulationBest(
                problem,
                populationSize,
                seed);

        var optimizer =
            new DifferentialEvolutionOptimizer();

        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            optimizer.Optimize(
                problem, // Supply the objective, search space, and optimization sense for this run.
                new DifferentialEvolutionParameters
                { // Supply the configuration values before the constructed object is used.
                    PopulationSize = populationSize,
                    DifferentialWeight = 0.7,
                    CrossoverProbability = 0.9,
                    MutationStrategy =
                        DeMutationStrategy.Rand1,
                    CrossoverStrategy =
                        DeCrossoverStrategy.Binomial,
                    VariationExecution =
                        new DeExecutionOptions
                        { // Supply the configuration values before the constructed object is used.
                            Mode =
                                DeExecutionMode.Sequential
                        }, // Finish setting the selected fields before passing the constructed object onward.
                    EvaluationExecution =
                        new EvaluationExecutionOptions
                        { // Supply the configuration values before the constructed object is used.
                            Mode =
                                EvaluationExecutionMode.Sequential
                        } // Finish setting the selected fields before passing the constructed object onward.
                },
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new MaxIterationsStoppingCriterion(50),
                new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
                { // Supply the configuration values before the constructed object is used.
                    Seed = seed, // Fix the random stream for repeatable execution of this fixture.
                    RandomSourceFactory =
                        Xoshiro256StarStarRandomSourceFactory.Instance
                },
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.True( // Require the predicate below to hold for the resulting state.
            result.BestFitness < initialBest,
            $"Expected DE to improve the initial best. " +
            $"Initial={initialBest:R}, Final={result.BestFitness:R}.");
    } // End the scenario after all assertions have been evaluated.

    private static double ComputeInitialPopulationBest(
        ContinuousOptimizationProblem problem,
        int populationSize,
        ulong seed)
    {
        var streams =
            new DeTargetRandomStreams(
                populationSize,
                seed,
                Xoshiro256StarStarRandomSourceFactory.Instance);

        double best =
            double.PositiveInfinity;

        double[] candidate =
            new double[
                problem.SearchSpace.Dimension];

        for (int target = 0;
             target < populationSize;
             target++)
        { // Process the current item selected by the target index.
            problem.SearchSpace.Sample(
                streams.Get(target),
                candidate);

            double fitness =
                problem.Evaluate(
                    candidate);

            if (fitness < best)
            {
                best =
                    fitness;
            }
        } // Finish the current indexed update before advancing target.

        return best;
    }

    private static OptimizationResult<double[]> Run(
        ulong seed,
        DeExecutionMode variationMode,
        EvaluationExecutionMode evaluationMode,
        DeMutationStrategy mutation,
        DeCrossoverStrategy crossover)
    {
        var optimizer =
            new DifferentialEvolutionOptimizer();

        return optimizer.Optimize(
            CreateSphereProblem(),
            new DifferentialEvolutionParameters
            { // Supply the configuration values before the constructed object is used.
                PopulationSize =
                    mutation == DeMutationStrategy.Rand2
                        ? 72
                        : 64,
                DifferentialWeight = 0.7,
                CrossoverProbability = 0.9,
                MutationStrategy = mutation,
                CrossoverStrategy = crossover,
                BoundaryHandling =
                    DeBoundaryHandling.Reflect,
                VariationExecution =
                    new DeExecutionOptions
                    { // Supply the configuration values before the constructed object is used.
                        Mode =
                            variationMode,
                        MaxDegreeOfParallelism = 4
                    }, // Finish setting the selected fields before passing the constructed object onward.
                EvaluationExecution =
                    new EvaluationExecutionOptions
                    { // Supply the configuration values before the constructed object is used.
                        Mode =
                            evaluationMode,
                        MaxDegreeOfParallelism = 4
                    } // Finish setting the selected fields before passing the constructed object onward.
            },
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            new MaxIterationsStoppingCriterion(20),
            new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
            { // Supply the configuration values before the constructed object is used.
                Seed = seed // Fix the random stream for repeatable execution of this fixture.
            },
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.
    }

    private static ContinuousOptimizationProblem
        CreateSphereProblem() =>
        new(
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
            supportsParallelEvaluation: true,
            evaluationCostHint:
                EvaluationCostHint.Light,
            evaluationVariabilityHint:
                EvaluationVariabilityHint.Uniform);
} // End the fixture scope for DifferentialEvolutionOptimizerTests.