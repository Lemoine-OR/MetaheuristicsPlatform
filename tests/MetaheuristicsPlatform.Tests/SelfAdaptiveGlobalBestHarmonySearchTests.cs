using MetaheuristicsPlatform.Algorithms.HarmonySearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using Xunit; // Use xUnit's test discovery and assertion APIs.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class SelfAdaptiveGlobalBestHarmonySearchTests
{ // Keep scenario setup and checks for SelfAdaptiveGlobalBestHarmonySearchTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorUsesPanSuganthanTasgetirenLiangStableIdAndPrimaryDoi()
    { // Set up the input and exercise the contract under test.
        var optimizer =
            new SelfAdaptiveGlobalBestHarmonySearchOptimizer();

        Assert.Equal(
            "self-adaptive-global-best-harmony-search-pan-suganthan-tasgetiren-liang-2010",
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.True(
            optimizer.Descriptor.Families.HasFlag(
                MetaheuristicFamily.Other));

        Assert.Contains(
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference =>
                reference.Doi ==
                "10.1016/j.amc.2010.01.088");
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DefaultsMatchPublishedSghsLearningSettings()
    { // Set up the input and exercise the contract under test.
        var parameters =
            new SelfAdaptiveGlobalBestHarmonySearchParameters();

        Assert.Equal(5, parameters.HarmonyMemorySize);
        Assert.Equal(0.98, parameters.InitialMeanHarmonyMemoryConsiderationRate, 12);
        Assert.Equal(0.9, parameters.InitialMeanPitchAdjustmentRate, 12);
        Assert.Equal(100, parameters.LearningPeriod);
        Assert.Equal(0.0005, parameters.MinimumPitchAdjustmentBandwidth, 12);
        Assert.Equal(0.1, parameters.MaximumPitchAdjustmentBandwidthFractionOfRange, 12);
        Assert.Equal(
            0.01,
            SelfAdaptiveGlobalBestHarmonySearchParameters
                .HarmonyMemoryConsiderationRateStandardDeviation,
            12);
        Assert.Equal(
            0.05,
            SelfAdaptiveGlobalBestHarmonySearchParameters
                .PitchAdjustmentRateStandardDeviation,
            12);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BandwidthScheduleMatchesPublishedPiecewiseRule()
    { // Set up the input and exercise the contract under test.
        var parameters =
            new SelfAdaptiveGlobalBestHarmonySearchParameters
            {
                MaximumImprovisations = 100,
                MinimumPitchAdjustmentBandwidth = 0.0005,
                MaximumPitchAdjustmentBandwidthFractionOfRange = 0.1
            };

        double maximum =
            1.0;

        double expectedAtOne =
            maximum -
            (((maximum - 0.0005) / 100.0) * 2.0);

        Assert.Equal(
            expectedAtOne,
            parameters.GetPitchAdjustmentBandwidth(1, 10.0),
            12);

        Assert.Equal(
            0.0005,
            parameters.GetPitchAdjustmentBandwidth(50, 10.0),
            12);

        Assert.Equal(
            0.0005,
            parameters.GetPitchAdjustmentBandwidth(100, 10.0),
            12);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SampledRatesRemainInsidePublishedRanges()
    { // Set up the input and exercise the contract under test.
        var callback =
            new StateCaptureCallback();

        _ =
            new SelfAdaptiveGlobalBestHarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateSphere(3),
                new SelfAdaptiveGlobalBestHarmonySearchParameters
                {
                    HarmonyMemorySize = 4,
                    MaximumImprovisations = 20,
                    LearningPeriod = 5
                },
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 451UL }, // Control the input random stream so repeated runs can be compared.
                callback,
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.NotEmpty(
            callback.CompletedStates);

        Assert.All(
            callback.CompletedStates,
            state =>
            {
                Assert.InRange(
                    state.HarmonyMemoryConsiderationRate,
                    0.9,
                    1.0);

                Assert.InRange(
                    state.PitchAdjustmentRate,
                    0.0,
                    1.0);
            });
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EmptySuccessfulLearningPeriodPreservesMeans()
    { // Set up the input and exercise the contract under test.
        var callback =
            new StateCaptureCallback();

        _ =
            new SelfAdaptiveGlobalBestHarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateConstantProblem(2),
                new SelfAdaptiveGlobalBestHarmonySearchParameters
                {
                    HarmonyMemorySize = 3,
                    MaximumImprovisations = 2,
                    LearningPeriod = 2
                },
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 77UL }, // Control the input random stream so repeated runs can be compared.
                callback,
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(
            2,
            callback.CompletedStates.Count);

        SelfAdaptiveGlobalBestHarmonySearchState finalState =
            callback.CompletedStates[^1];

        Assert.Equal(
            2,
            finalState.Iteration);

        Assert.Equal(
            1,
            finalState.LearningUpdates);

        Assert.Equal(
            0,
            finalState.LastCompletedLearningPeriodSuccessfulSamples);

        Assert.Equal(
            0.98,
            finalState.MeanHarmonyMemoryConsiderationRate,
            12);

        Assert.Equal(
            0.9,
            finalState.MeanPitchAdjustmentRate,
            12);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OneImprovisationUsesOneEvaluationAfterHarmonyMemoryInitialization()
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result =
            new SelfAdaptiveGlobalBestHarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateSphere(3),
                new SelfAdaptiveGlobalBestHarmonySearchParameters
                {
                    HarmonyMemorySize = 4,
                    MaximumImprovisations = 1,
                    LearningPeriod = 10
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
            "MaximumSelfAdaptiveGlobalBestHarmonySearchImprovisations",
            result.StopDecision.Criterion);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EvaluationBudgetMayStopDuringHarmonyMemoryInitialization()
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result =
            new SelfAdaptiveGlobalBestHarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateSphere(2),
                new SelfAdaptiveGlobalBestHarmonySearchParameters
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
    public void FactoryCreatesFourDistinctHarmonySearchIdentities()
    { // Set up the input and exercise the contract under test.
        HarmonySearchOptimizer canonical =
            MetaheuristicFactory.Create<HarmonySearchOptimizer>(
                MetaheuristicAlgorithmIds.HarmonySearch);

        ImprovedHarmonySearchOptimizer improved =
            MetaheuristicFactory.Create<ImprovedHarmonySearchOptimizer>(
                MetaheuristicAlgorithmIds.ImprovedHarmonySearch);

        GlobalBestHarmonySearchOptimizer globalBest =
            MetaheuristicFactory.Create<GlobalBestHarmonySearchOptimizer>(
                MetaheuristicAlgorithmIds.GlobalBestHarmonySearch);

        SelfAdaptiveGlobalBestHarmonySearchOptimizer selfAdaptive =
            MetaheuristicFactory.Create<SelfAdaptiveGlobalBestHarmonySearchOptimizer>(
                MetaheuristicAlgorithmIds.SelfAdaptiveGlobalBestHarmonySearch);

        string[] ids =
        [
            canonical.Descriptor.Id,
            improved.Descriptor.Id,
            globalBest.Descriptor.Id,
            selfAdaptive.Descriptor.Id
        ];

        Assert.Equal(
            4,
            ids.Distinct(StringComparer.Ordinal).Count());
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<double[]> RunDeterministic() =>
        new SelfAdaptiveGlobalBestHarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
            CreateSphere(5),
            new SelfAdaptiveGlobalBestHarmonySearchParameters
            {
                HarmonyMemorySize = 5,
                MaximumImprovisations = 20,
                LearningPeriod = 5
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

        public List<SelfAdaptiveGlobalBestHarmonySearchState>
            CompletedStates { get; } =
            [];

        public void OnEvent(
            in OptimizationEvent<double[]> optimizationEvent)
        {
            if (optimizationEvent.AlgorithmData is
                SelfAdaptiveGlobalBestHarmonySearchState state &&
                state.Phase ==
                    HarmonySearchPhase.CompletedImprovisation)
            {
                CompletedStates.Add(
                    state);
            }
        }
    } // End the fixture scope for StateCaptureCallback.
} // End the fixture scope for SelfAdaptiveGlobalBestHarmonySearchTests.
