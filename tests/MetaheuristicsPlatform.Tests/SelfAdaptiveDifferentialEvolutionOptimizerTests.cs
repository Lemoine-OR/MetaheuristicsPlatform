using MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.DE.Execution; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Execution;
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class SelfAdaptiveDifferentialEvolutionOptimizerTests
{ // Keep scenario setup and checks for SelfAdaptiveDifferentialEvolutionOptimizerTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void SameSeed_ProducesSameResult()
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> first =
            Run(
                123456789UL,
                DeExecutionMode.Sequential,
                EvaluationExecutionMode.Sequential);

        OptimizationResult<double[]> second =
            Run(
                123456789UL,
                DeExecutionMode.Sequential,
                EvaluationExecutionMode.Sequential);

        Assert.Equal(
            first.BestFitness,
            second.BestFitness);

        Assert.Equal(
            first.BestSolution,
            second.BestSolution);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SequentialAndParallel_AreDeterministicallyEquivalent()
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> sequential =
            Run(
                987654321UL,
                DeExecutionMode.Sequential,
                EvaluationExecutionMode.Sequential);

        OptimizationResult<double[]> parallel =
            Run(
                987654321UL,
                DeExecutionMode.Parallel,
                EvaluationExecutionMode.Parallel);

        Assert.Equal(
            sequential.BestFitness,
            parallel.BestFitness);

        Assert.Equal(
            sequential.BestSolution,
            parallel.BestSolution);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CanonicalJdeImprovesSphere()
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result =
            new SelfAdaptiveDifferentialEvolutionOptimizer()
                .Optimize(
                    CreateSphereProblem(),
                    new JdeParameters
                    {
                        PopulationSize = 100,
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
                    new MaxIterationsStoppingCriterion(100),
                    new OptimizationOptions
                    {
                        Seed = 20260814UL
                    },
                    cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                        TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.True(
            result.BestFitness < 1.0,
            $"Expected canonical jDE to make substantial progress on Sphere; final={result.BestFitness:R}.");
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void Descriptor_ContainsBrestReferenceAndAdaptiveMechanism()
    { // Set up the input and exercise the contract under test.
        var descriptor =
            new SelfAdaptiveDifferentialEvolutionOptimizer()
                .Descriptor;

        Assert.Equal(
            "jDE",
            descriptor.Acronym);

        Assert.True(
            descriptor.Mechanisms.HasFlag(
                MetaheuristicsPlatform.Classification.MetaheuristicMechanism.Adaptive));

        Assert.Contains(
            descriptor.References,
            reference =>
                reference.Doi ==
                "10.1109/TEVC.2006.872133");
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<double[]> Run(
        ulong seed,
        DeExecutionMode variationMode,
        EvaluationExecutionMode evaluationMode)
    {
        return new SelfAdaptiveDifferentialEvolutionOptimizer()
            .Optimize(
                CreateSphereProblem(),
                new JdeParameters
                {
                    PopulationSize = 64,
                    VariationExecution =
                        new DeExecutionOptions
                        {
                            Mode = variationMode,
                            MaxDegreeOfParallelism = 4
                        },
                    EvaluationExecution =
                        new EvaluationExecutionOptions
                        {
                            Mode = evaluationMode,
                            MaxDegreeOfParallelism = 4
                        }
                },
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new MaxIterationsStoppingCriterion(30),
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
} // End the fixture scope for SelfAdaptiveDifferentialEvolutionOptimizerTests.