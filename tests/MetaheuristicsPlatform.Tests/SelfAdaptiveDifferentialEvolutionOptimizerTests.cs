using MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.DE.Execution; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.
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

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.BestFitness, // Supply the expected value from the fixture's contract.
            second.BestFitness); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.BestSolution, // Supply the expected value from the fixture's contract.
            second.BestSolution); // Read the observed result to compare against the expectation.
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

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            sequential.BestFitness, // Supply the expected value from the fixture's contract.
            parallel.BestFitness); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            sequential.BestSolution, // Supply the expected value from the fixture's contract.
            parallel.BestSolution); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CanonicalJdeImprovesSphere()
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new SelfAdaptiveDifferentialEvolutionOptimizer()
                .Optimize( // Measure or verify the production search with the configured fixture.
                    CreateSphereProblem(),
                    new JdeParameters
                    { // Supply the configuration values before the constructed object is used.
                        PopulationSize = 100,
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
                    new MaxIterationsStoppingCriterion(100),
                    new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
                    { // Supply the configuration values before the constructed object is used.
                        Seed = 20260814UL // Fix the random stream for repeatable execution of this fixture.
                    },
                    cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                        TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.True( // Require the predicate below to hold for the resulting state.
            result.BestFitness < 1.0,
            $"Expected canonical jDE to make substantial progress on Sphere; final={result.BestFitness:R}.");
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void Descriptor_ContainsBrestReferenceAndAdaptiveMechanism()
    { // Set up the input and exercise the contract under test.
        var descriptor =
            new SelfAdaptiveDifferentialEvolutionOptimizer()
                .Descriptor;

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "jDE", // Supply the expected value from the fixture's contract.
            descriptor.Acronym); // Read the observed result to compare against the expectation.

        Assert.True( // Require the predicate below to hold for the resulting state.
            descriptor.Mechanisms.HasFlag(
                MetaheuristicsPlatform.Classification.MetaheuristicMechanism.Adaptive));

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            descriptor.References, // Supply the value or collection used by this containment assertion.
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
            .Optimize( // Measure or verify the production search with the configured fixture.
                CreateSphereProblem(),
                new JdeParameters
                { // Supply the configuration values before the constructed object is used.
                    PopulationSize = 64,
                    VariationExecution =
                        new DeExecutionOptions
                        { // Supply the configuration values before the constructed object is used.
                            Mode = variationMode,
                            MaxDegreeOfParallelism = 4
                        }, // Finish setting the selected fields before passing the constructed object onward.
                    EvaluationExecution =
                        new EvaluationExecutionOptions
                        { // Supply the configuration values before the constructed object is used.
                            Mode = evaluationMode,
                            MaxDegreeOfParallelism = 4
                        } // Finish setting the selected fields before passing the constructed object onward.
                },
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new MaxIterationsStoppingCriterion(30),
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
} // End the fixture scope for SelfAdaptiveDifferentialEvolutionOptimizerTests.