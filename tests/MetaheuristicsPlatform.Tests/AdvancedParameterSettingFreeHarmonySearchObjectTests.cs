using MetaheuristicsPlatform.Algorithms.HarmonySearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using Xunit; // Use xUnit's test discovery and assertion APIs.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class AdvancedParameterSettingFreeHarmonySearchObjectTests
{ // Keep scenario setup and checks for AdvancedParameterSettingFreeHarmonySearchObjectTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorUsesObjectStableIdAndJeongParkGeemSimDoi()
    { // Set up the input and exercise the contract under test.
        var optimizer =
            new AdvancedParameterSettingFreeHarmonySearchObjectOptimizer();

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "advanced-parameter-setting-free-harmony-search-object-jeong-park-geem-sim-2020", // Supply the expected value from the fixture's contract.
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference =>
                reference.Doi ==
                "10.3390/app10072586");
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PublishedObjectHmcrEquationIsMatched()
    { // Set up the input and exercise the contract under test.
        var parameters =
            new AdvancedParameterSettingFreeHarmonySearchObjectParameters
            {
                TargetObjective = 0.0
            };

        const double lossStart = 10.0;
        const double lossMean = 5.0;
        const int dimension = 32;

        double argument =
            10.0 -
            (10.0 * ((lossMean - 0.0) / (lossStart - 0.0))) -
            (5.0 / Math.Log(dimension));

        double expected =
            0.5 +
            (0.5 /
             (1.0 +
              Math.Exp(-argument)));

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            expected, // Supply the expected value from the fixture's contract.
            parameters.GetObjectHarmonyMemoryConsiderationRate( // Read the observed result to compare against the expectation.
                lossMean,
                lossStart,
                dimension),
            12);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PublishedParEquationIsMatched()
    { // Set up the input and exercise the contract under test.
        const double hmcr = 0.8;

        double expected =
            hmcr /
            (1.0 +
             Math.Exp(
                 -((4.0 / 32.0) - 2.0)));

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            expected, // Supply the expected value from the fixture's contract.
            AdvancedParameterSettingFreeHarmonySearchObjectParameters // Read the observed result to compare against the expectation.
                .GetPitchAdjustmentRate(
                    hmcr,
                    32),
            12);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EquationNineUsesImprovementBranchAtThreshold()
    { // Set up the input and exercise the contract under test.
        var parameters =
            new AdvancedParameterSettingFreeHarmonySearchObjectParameters
            {
                TargetObjective = 0.0
            };

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.01, // Supply the expected value from the fixture's contract.
            parameters.GetAdaptiveBandwidthFraction( // Read the observed result to compare against the expectation.
                previousBlockMean: 8.0,
                currentBlockMean: 7.9,
                lossStart: 10.0),
            12);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EquationNineUsesFallbackWhenImprovementIsTooSmall()
    { // Set up the input and exercise the contract under test.
        var parameters =
            new AdvancedParameterSettingFreeHarmonySearchObjectParameters
            {
                TargetObjective = 0.0
            };

        double expected =
            (1.0 -
             ((10.0 - 8.0) /
              10.0)) *
            0.1;

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            expected, // Supply the expected value from the fixture's contract.
            parameters.GetAdaptiveBandwidthFraction( // Read the observed result to compare against the expectation.
                previousBlockMean: 8.00001,
                currentBlockMean: 8.0,
                lossStart: 10.0),
            12);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OneDimensionUsesDocumentedRightHandLimit()
    { // Set up the input and exercise the contract under test.
        var parameters =
            new AdvancedParameterSettingFreeHarmonySearchObjectParameters
            {
                TargetObjective = 0.0
            };

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.5, // Supply the expected value from the fixture's contract.
            parameters.GetObjectHarmonyMemoryConsiderationRate( // Read the observed result to compare against the expectation.
                lossMean: 5.0,
                lossStart: 10.0,
                dimension: 1),
            12);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void MaximizationIsRejectedBecausePublishedEquationIsForMinimum()
    { // Set up the input and exercise the contract under test.
        Assert.Throws<NotSupportedException>(
            () =>
                new AdvancedParameterSettingFreeHarmonySearchObjectOptimizer()
                    .Optimize( // Measure or verify the production search with the configured fixture.
                        CreateLinearProblem(
                            OptimizationSense.Maximize),
                        new AdvancedParameterSettingFreeHarmonySearchObjectParameters
                        {
                            TargetObjective = 0.0,
                            HarmonyMemorySize = 3,
                            MaximumImprovisations = 5
                        },
                        new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                        new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                        new OptimizationOptions { Seed = 10UL }, // Control the input random stream so repeated runs can be compared.
                        cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                            TestContext.Current.CancellationToken));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void TargetCanStopDuringInitialization()
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result =
            new AdvancedParameterSettingFreeHarmonySearchObjectOptimizer()
                .Optimize( // Measure or verify the production search with the configured fixture.
                    CreateConstantProblem(
                        value: 0.0),
                    new AdvancedParameterSettingFreeHarmonySearchObjectParameters
                    {
                        TargetObjective = 0.0,
                        HarmonyMemorySize = 5,
                        MaximumImprovisations = 20
                    },
                    new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                    new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                    new OptimizationOptions { Seed = 11UL }, // Control the input random stream so repeated runs can be compared.
                    cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                        TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1, // Supply the expected value from the fixture's contract.
            result.Statistics.Evaluations); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "AdvancedParameterSettingFreeHarmonySearchObjectTarget", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SameSeedProducesSameResult() // Exercise reproducibility when both runs use the same seed.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> first =
            RunDeterministic();

        OptimizationResult<double[]> second =
            RunDeterministic();

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.BestFitness, // Supply the expected value from the fixture's contract.
            second.BestFitness); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.BestSolution, // Supply the expected value from the fixture's contract.
            second.BestSolution); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.Statistics.Evaluations, // Supply the expected value from the fixture's contract.
            second.Statistics.Evaluations); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FactoryCreatesEightDistinctHarmonySearchIdentities()
    { // Set up the input and exercise the contract under test.
        string[] ids =
        [
            MetaheuristicFactory.Create<HarmonySearchOptimizer>(
                MetaheuristicAlgorithmIds.HarmonySearch).Descriptor.Id,
            MetaheuristicFactory.Create<ImprovedHarmonySearchOptimizer>(
                MetaheuristicAlgorithmIds.ImprovedHarmonySearch).Descriptor.Id,
            MetaheuristicFactory.Create<GlobalBestHarmonySearchOptimizer>(
                MetaheuristicAlgorithmIds.GlobalBestHarmonySearch).Descriptor.Id,
            MetaheuristicFactory.Create<SelfAdaptiveGlobalBestHarmonySearchOptimizer>(
                MetaheuristicAlgorithmIds.SelfAdaptiveGlobalBestHarmonySearch).Descriptor.Id,
            MetaheuristicFactory.Create<NovelGlobalHarmonySearchOptimizer>(
                MetaheuristicAlgorithmIds.NovelGlobalHarmonySearch).Descriptor.Id,
            MetaheuristicFactory.Create<ParameterSettingFreeHarmonySearchOptimizer>(
                MetaheuristicAlgorithmIds.ParameterSettingFreeHarmonySearch).Descriptor.Id,
            MetaheuristicFactory.Create<AdvancedParameterSettingFreeHarmonySearchIterationOptimizer>(
                MetaheuristicAlgorithmIds.AdvancedParameterSettingFreeHarmonySearchIteration).Descriptor.Id,
            MetaheuristicFactory.Create<AdvancedParameterSettingFreeHarmonySearchObjectOptimizer>(
                MetaheuristicAlgorithmIds.AdvancedParameterSettingFreeHarmonySearchObject).Descriptor.Id
        ];

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            8, // Supply the expected value from the fixture's contract.
            ids.Distinct( // Read the observed result to compare against the expectation.
                StringComparer.Ordinal).Count());
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<double[]> RunDeterministic() =>
        new AdvancedParameterSettingFreeHarmonySearchObjectOptimizer()
            .Optimize( // Measure or verify the production search with the configured fixture.
                CreateShiftedSphere(
                    dimension: 5,
                    offset: 100.0),
                new AdvancedParameterSettingFreeHarmonySearchObjectParameters
                {
                    TargetObjective = 100.0,
                    HarmonyMemorySize = 5,
                    MaximumImprovisations = 30,
                    InitialPitchAdjustmentBandwidthFractionOfRange = 0.001
                },
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 12345UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

    private static ContinuousOptimizationProblem CreateShiftedSphere(
        int dimension,
        double offset) =>
        new(
            BoundedContinuousSearchSpace.Uniform(
                dimension,
                -5.0,
                5.0),
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            x =>
                offset +
                Sphere(x));

    private static ContinuousOptimizationProblem CreateConstantProblem(
        double value) =>
        new(
            BoundedContinuousSearchSpace.Uniform(
                2,
                -5.0,
                5.0),
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            _ => value);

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
        double sum = 0.0; // Start the coordinate sum from its additive identity.

        for (int i = 0;
             i < x.Length;
             i++)
        { // Process the current item selected by the i index.
            sum +=
                x[i] *
                x[i];
        } // Finish the current indexed update before advancing i.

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
} // End the fixture scope for AdvancedParameterSettingFreeHarmonySearchObjectTests.
