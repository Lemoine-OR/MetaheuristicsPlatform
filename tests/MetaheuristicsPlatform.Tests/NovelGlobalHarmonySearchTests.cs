using MetaheuristicsPlatform.Algorithms.HarmonySearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using Xunit; // Use xUnit's test discovery and assertion APIs.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class NovelGlobalHarmonySearchTests
{ // Keep scenario setup and checks for NovelGlobalHarmonySearchTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorUsesZouGaoWuLiStableIdAndPrimaryDoi()
    { // Set up the input and exercise the contract under test.
        var optimizer =
            new NovelGlobalHarmonySearchOptimizer();

        Assert.Equal(
            "novel-global-harmony-search-zou-gao-wu-li-2010",
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.True(
            optimizer.Descriptor.Families.HasFlag(
                MetaheuristicFamily.Other));

        Assert.Contains(
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference =>
                reference.Doi ==
                "10.1016/j.cie.2009.11.003");
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DefaultsMatchCanonicalContinuousNghsSettings()
    { // Set up the input and exercise the contract under test.
        var parameters =
            new NovelGlobalHarmonySearchParameters();

        Assert.Equal(
            5,
            parameters.HarmonyMemorySize);

        Assert.Equal(
            0.005,
            parameters.MutationProbability,
            12);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PublicParametersExcludeHmcrParAndBandwidth()
    { // Set up the input and exercise the contract under test.
        string[] names =
            typeof(NovelGlobalHarmonySearchParameters)
                .GetProperties()
                .Select(static property => property.Name)
                .ToArray();

        Assert.DoesNotContain(
            names,
            name =>
                name.Contains(
                    "HarmonyMemoryConsiderationRate",
                    StringComparison.OrdinalIgnoreCase));

        Assert.DoesNotContain(
            names,
            name =>
                name.Contains(
                    "PitchAdjustmentRate",
                    StringComparison.OrdinalIgnoreCase));

        Assert.DoesNotContain(
            names,
            name =>
                name.Contains(
                    "Bandwidth",
                    StringComparison.OrdinalIgnoreCase));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReplacementIsUnconditionalEvenWithoutStrictImprovement()
    { // Set up the input and exercise the contract under test.
        var callback =
            new StateCaptureCallback();

        _ =
            new NovelGlobalHarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateConstantProblem(2),
                new NovelGlobalHarmonySearchParameters
                {
                    HarmonyMemorySize = 3,
                    MaximumImprovisations = 1,
                    MutationProbability = 0.0
                },
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 901UL }, // Control the input random stream so repeated runs can be compared.
                callback,
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        NovelGlobalHarmonySearchState state =
            Assert.Single(
                callback.CompletedStates);

        Assert.True(
            state.UnconditionallyReplacedWorstHarmony);

        Assert.False(
            state.CandidateWasStrictlyBetterThanReplacedWorst);

        Assert.Equal(
            0.0,
            state.CandidateFitness);

        Assert.Equal(
            0.0,
            state.ReplacedWorstFitness);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void MutationProbabilityOneMutatesEveryCoordinate()
    { // Set up the input and exercise the contract under test.
        var callback =
            new StateCaptureCallback();

        _ =
            new NovelGlobalHarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateSphere(4),
                new NovelGlobalHarmonySearchParameters
                {
                    HarmonyMemorySize = 3,
                    MaximumImprovisations = 1,
                    MutationProbability = 1.0
                },
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 902UL }, // Control the input random stream so repeated runs can be compared.
                callback,
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        NovelGlobalHarmonySearchState state =
            Assert.Single(
                callback.CompletedStates);

        Assert.Equal(
            4,
            state.MutatedCoordinateCount);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OneImprovisationUsesOneEvaluationAfterHarmonyMemoryInitialization()
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result =
            new NovelGlobalHarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateSphere(3),
                new NovelGlobalHarmonySearchParameters
                {
                    HarmonyMemorySize = 4,
                    MaximumImprovisations = 1
                },
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 17UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(
            5,
            result.Statistics.Evaluations);

        Assert.Equal(
            1,
            result.Statistics.Iterations);

        Assert.Equal(
            "MaximumNovelGlobalHarmonySearchImprovisations",
            result.StopDecision.Criterion);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EvaluationBudgetMayStopDuringHarmonyMemoryInitialization()
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result =
            new NovelGlobalHarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateSphere(2),
                new NovelGlobalHarmonySearchParameters
                {
                    HarmonyMemorySize = 5,
                    MaximumImprovisations = 10
                },
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new MaxEvaluationsStoppingCriterion(3),
                new OptimizationOptions { Seed = 23UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(
            3,
            result.Statistics.Evaluations);

        Assert.Equal(
            0,
            result.Statistics.Iterations);

        Assert.Equal(
            "MaxEvaluations",
            result.StopDecision.Criterion);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void MaximizationIsSupported()
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result =
            new NovelGlobalHarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateLinearProblem(
                    OptimizationSense.Maximize),
                new NovelGlobalHarmonySearchParameters
                {
                    HarmonyMemorySize = 3,
                    MaximumImprovisations = 4
                },
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 31UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(
            7,
            result.Statistics.Evaluations);

        Assert.Equal(
            4,
            result.Statistics.Iterations);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SameSeedProducesSameResult() // Exercise reproducibility when both runs use the same seed.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> first =
            RunDeterministic();

        OptimizationResult<double[]> second =
            RunDeterministic();

        Assert.Equal(
            first.BestFitness,
            second.BestFitness);

        Assert.Equal(
            first.BestSolution,
            second.BestSolution);

        Assert.Equal(
            first.Statistics.Evaluations,
            second.Statistics.Evaluations);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void InvalidMutationProbabilityIsRejected()
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () =>
                new NovelGlobalHarmonySearchParameters
                {
                    MutationProbability = -0.01
                }.Validate());

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () =>
                new NovelGlobalHarmonySearchParameters
                {
                    MutationProbability = 1.01
                }.Validate());
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FactoryCreatesFiveDistinctHarmonySearchIdentities()
    { // Set up the input and exercise the contract under test.
        string[] ids =
        [
            MetaheuristicFactory
                .Create<HarmonySearchOptimizer>(
                    MetaheuristicAlgorithmIds.HarmonySearch)
                .Descriptor.Id,
            MetaheuristicFactory
                .Create<ImprovedHarmonySearchOptimizer>(
                    MetaheuristicAlgorithmIds.ImprovedHarmonySearch)
                .Descriptor.Id,
            MetaheuristicFactory
                .Create<GlobalBestHarmonySearchOptimizer>(
                    MetaheuristicAlgorithmIds.GlobalBestHarmonySearch)
                .Descriptor.Id,
            MetaheuristicFactory
                .Create<SelfAdaptiveGlobalBestHarmonySearchOptimizer>(
                    MetaheuristicAlgorithmIds.SelfAdaptiveGlobalBestHarmonySearch)
                .Descriptor.Id,
            MetaheuristicFactory
                .Create<NovelGlobalHarmonySearchOptimizer>(
                    MetaheuristicAlgorithmIds.NovelGlobalHarmonySearch)
                .Descriptor.Id
        ];

        Assert.Equal(
            5,
            ids.Distinct(
                StringComparer.Ordinal).Count());
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<double[]> RunDeterministic() =>
        new NovelGlobalHarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
            CreateSphere(5),
            new NovelGlobalHarmonySearchParameters
            {
                HarmonyMemorySize = 5,
                MaximumImprovisations = 20,
                MutationProbability = 0.005
            },
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
            new OptimizationOptions { Seed = 12345UL }, // Control the input random stream so repeated runs can be compared.
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

    private static ContinuousOptimizationProblem CreateSphere(
        int dimension) =>
        new(
            BoundedContinuousSearchSpace.Uniform(
                dimension,
                -5.0,
                5.0),
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            Sphere);

    private static ContinuousOptimizationProblem CreateConstantProblem(
        int dimension) =>
        new(
            BoundedContinuousSearchSpace.Uniform(
                dimension,
                -5.0,
                5.0),
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            static _ => 0.0);

    private static ContinuousOptimizationProblem CreateLinearProblem(
        OptimizationSense sense) =>
        new(
            BoundedContinuousSearchSpace.Uniform(
                1,
                -10.0,
                10.0),
            sense,
            static x => x[0]);

    private static double Sphere(
        ReadOnlySpan<double> x)
    {
        double sum = 0.0;

        for (int i = 0; i < x.Length; i++) // Visit each element of x in index order.
        {
            sum +=
                x[i] *
                x[i];
        }

        return sum;
    }

    private sealed class NeverStoppingCriterion :
        IStoppingCriterion
    { // Keep scenario setup and checks for NeverStoppingCriterion together.
        public string Name =>
            "Never";

        public StoppingDecision Evaluate(
            in OptimizationState state, // Read the current run snapshot without modifying it.
            OptimizationSense sense) =>
            StoppingDecision.Continue(
                Name);
    } // End the fixture scope for NeverStoppingCriterion.

    private sealed class StateCaptureCallback :
        IOptimizationCallback<double[]>
    { // Keep scenario setup and checks for StateCaptureCallback together.
        public OptimizationCallbackEvents Events =>
            OptimizationCallbackEvents.IterationCompleted;

        public List<NovelGlobalHarmonySearchState>
            CompletedStates { get; } =
            [];

        public void OnEvent(
            in OptimizationEvent<double[]> optimizationEvent)
        {
            if (optimizationEvent.AlgorithmData is
                NovelGlobalHarmonySearchState state &&
                state.Phase ==
                    HarmonySearchPhase.CompletedImprovisation)
            {
                CompletedStates.Add(
                    state);
            }
        }
    } // End the fixture scope for StateCaptureCallback.
} // End the fixture scope for NovelGlobalHarmonySearchTests.
