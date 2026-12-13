using MetaheuristicsPlatform.Algorithms.DE; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.DE.Execution; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.DE.Random; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Execution;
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

        Assert.Equal(
            first.BestFitness,
            second.BestFitness);

        Assert.Equal(
            first.BestSolution,
            second.BestSolution);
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

        Assert.Equal(
            sequential.BestFitness,
            parallel.BestFitness);

        Assert.Equal(
            sequential.BestSolution,
            parallel.BestSolution);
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
        OptimizationResult<double[]> result =
            Run(
                42UL,
                DeExecutionMode.Sequential,
                EvaluationExecutionMode.Sequential,
                mutation,
                crossover);

        Assert.All(
            result.BestSolution,
            value =>
                Assert.InRange(
                    value,
                    -5.12,
                    5.12));

        Assert.True(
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

        OptimizationResult<double[]> result =
            optimizer.Optimize(
                problem,
                new DifferentialEvolutionParameters
                {
                    PopulationSize = populationSize,
                    DifferentialWeight = 0.7,
                    CrossoverProbability = 0.9,
                    MutationStrategy =
                        DeMutationStrategy.Rand1,
                    CrossoverStrategy =
                        DeCrossoverStrategy.Binomial,
                    VariationExecution =
                        new DeExecutionOptions
                        {
                            Mode =
                                DeExecutionMode.Sequential
                        },
                    EvaluationExecution =
                        new EvaluationExecutionOptions
                        {
                            Mode =
                                EvaluationExecutionMode.Sequential
                        }
                },
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new MaxIterationsStoppingCriterion(50),
                new OptimizationOptions
                {
                    Seed = seed,
                    RandomSourceFactory =
                        Xoshiro256StarStarRandomSourceFactory.Instance
                },
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.True(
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
        {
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
        }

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
            {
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
                    {
                        Mode =
                            variationMode,
                        MaxDegreeOfParallelism = 4
                    },
                EvaluationExecution =
                    new EvaluationExecutionOptions
                    {
                        Mode =
                            evaluationMode,
                        MaxDegreeOfParallelism = 4
                    }
            },
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            new MaxIterationsStoppingCriterion(20),
            new OptimizationOptions
            {
                Seed = seed
            },
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.
    }

    private static ContinuousOptimizationProblem
        CreateSphereProblem() =>
        new(
            BoundedContinuousSearchSpace.Uniform(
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
                {
                    sum +=
                        position[i] *
                        position[i];
                }

                return sum;
            },
            supportsParallelEvaluation: true,
            evaluationCostHint:
                EvaluationCostHint.Light,
            evaluationVariabilityHint:
                EvaluationVariabilityHint.Uniform);
} // End the fixture scope for DifferentialEvolutionOptimizerTests.