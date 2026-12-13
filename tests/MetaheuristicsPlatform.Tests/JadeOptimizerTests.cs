using MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.DE.Execution; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class JadeOptimizerTests
{ // Keep scenario setup and checks for JadeOptimizerTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void SameSeedProducesSameResult() // Exercise reproducibility when both runs use the same seed.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> first =
            Run(
                seed: 20260814UL,
                DeExecutionMode.Sequential,
                EvaluationExecutionMode.Sequential,
                useArchive: true);

        OptimizationResult<double[]> second =
            Run(
                seed: 20260814UL,
                DeExecutionMode.Sequential,
                EvaluationExecutionMode.Sequential,
                useArchive: true);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.BestFitness, // Supply the expected value from the fixture's contract.
            second.BestFitness); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.BestSolution, // Supply the expected value from the fixture's contract.
            second.BestSolution); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SequentialAndParallelAreDeterministicallyEquivalent()
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> sequential =
            Run(
                seed: 987654321UL,
                DeExecutionMode.Sequential,
                EvaluationExecutionMode.Sequential,
                useArchive: true);

        OptimizationResult<double[]> parallel =
            Run(
                seed: 987654321UL,
                DeExecutionMode.Parallel,
                EvaluationExecutionMode.Parallel,
                useArchive: true);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            sequential.BestFitness, // Supply the expected value from the fixture's contract.
            parallel.BestFitness); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            sequential.BestSolution, // Supply the expected value from the fixture's contract.
            parallel.BestSolution); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Theory] // Run the scenario for each supplied input case.
    [InlineData(true)]
    [InlineData(false)]
    public void OptionalArchiveModesRunAndImproveInitialPopulation(
        bool useArchive)
    { // Set up the input and exercise the contract under test.
        const int populationSize = 64;
        const ulong seed = 123456UL;

        ContinuousOptimizationProblem problem =
            CreateSphereProblem();

        double initialBest =
            ComputeInitialBest(
                problem,
                populationSize,
                seed);

        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new JadeOptimizer()
                .Optimize( // Measure or verify the production search with the configured fixture.
                    problem, // Supply the objective, search space, and optimization sense for this run.
                    new JadeParameters
                    { // Supply the configuration values before the constructed object is used.
                        PopulationSize = populationSize,
                        UseExternalArchive = useArchive,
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
            $"Expected JADE to improve its exact initial population. " +
            $"Initial={initialBest:R}; Final={result.BestFitness:R}.");
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorContainsCanonicalReferenceAndAdaptiveMemoryMechanisms()
    { // Set up the input and exercise the contract under test.
        var descriptor =
            new JadeOptimizer()
                .Descriptor;

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "JADE", // Supply the expected value from the fixture's contract.
            descriptor.Acronym); // Read the observed result to compare against the expectation.

        Assert.True( // Require the predicate below to hold for the resulting state.
            descriptor.Mechanisms.HasFlag(
                MetaheuristicsPlatform.Classification.MetaheuristicMechanism.Adaptive));

        Assert.True( // Require the predicate below to hold for the resulting state.
            descriptor.Mechanisms.HasFlag(
                MetaheuristicsPlatform.Classification.MetaheuristicMechanism.MemoryBased));

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            descriptor.References, // Supply the value or collection used by this containment assertion.
            reference =>
                reference.Doi ==
                "10.1109/TEVC.2009.2014613");
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<double[]> Run(
        ulong seed,
        DeExecutionMode variationMode,
        EvaluationExecutionMode evaluationMode,
        bool useArchive)
    {
        return new JadeOptimizer()
            .Optimize( // Measure or verify the production search with the configured fixture.
                CreateSphereProblem(),
                new JadeParameters
                { // Supply the configuration values before the constructed object is used.
                    PopulationSize = 64,
                    UseExternalArchive = useArchive,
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

    private static double ComputeInitialBest(
        ContinuousOptimizationProblem problem,
        int populationSize,
        ulong seed)
    {
        var streams =
            new MetaheuristicsPlatform.Algorithms.DE.Random.DeTargetRandomStreams(
                populationSize,
                seed,
                Xoshiro256StarStarRandomSourceFactory.Instance);

        double[] candidate =
            new double[
                problem.SearchSpace.Dimension];

        double best =
            double.PositiveInfinity;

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
                best = fitness;
            }
        } // Finish the current indexed update before advancing target.

        return best;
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
} // End the fixture scope for JadeOptimizerTests.