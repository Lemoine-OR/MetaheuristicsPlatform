using MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.DE.Random; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class DeAdaptiveArchitectureTests
{ // Keep scenario setup and checks for DeAdaptiveArchitectureTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void ParameterBuffers_AcceptTrialCopiesTrialToParent()
    { // Set up the input and exercise the contract under test.
        var buffers =
            new DeParameterBuffers(4);

        var parent =
            new DeControlParameters(0.5, 0.2);

        var trial =
            new DeControlParameters(0.8, 0.9);

        buffers.SetParent(
            1,
            in parent);

        buffers.SetTrial(
            1,
            in trial);

        buffers.AcceptTrial(1);

        Assert.Equal(
            trial,
            buffers.GetParent(1));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FixedPolicy_FillsParentAndTrialParameters()
    { // Set up the input and exercise the contract under test.
        var buffers =
            new DeParameterBuffers(8);

        var policy =
            new FixedDeParameterAdaptationPolicy(
                0.7,
                0.9);

        policy.Initialize(
            buffers,
            activePopulationSize: 8);

        for (int target = 0;
             target < 8;
             target++)
        {
            Assert.Equal(
                new DeControlParameters(0.7, 0.9),
                buffers.GetParent(target));

            Assert.Equal(
                new DeControlParameters(0.7, 0.9),
                buffers.GetTrial(target));
        }
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FixedPolicy_IsGenerationStable()
    { // Set up the input and exercise the contract under test.
        var buffers =
            new DeParameterBuffers(4);

        var policy =
            new FixedDeParameterAdaptationPolicy(
                0.6,
                0.4);

        policy.Initialize(
            buffers,
            activePopulationSize: 4);

        var changed =
            new DeControlParameters(1.5, 0.1);

        buffers.SetTrial(
            0,
            in changed);

        var streams =
            new DeTargetRandomStreams(
                4,
                123UL,
                Xoshiro256StarStarRandomSourceFactory.Instance);

        var context =
            new DeGenerationAdaptationContext(
                Generation: 1,
                ActivePopulationSize: 4,
                FunctionEvaluations: 8,
                MaximumFunctionEvaluations: 100);

        policy.PrepareGeneration(
            in context,
            buffers,
            streams);

        Assert.Equal(
            new DeControlParameters(0.6, 0.4),
            buffers.GetTrial(0));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void LinearPopulationReduction_HitsEndpointsAndMidpoint()
    { // Set up the input and exercise the contract under test.
        var policy =
            new LinearDePopulationSizeReductionPolicy();

        var start =
            new DePopulationSizeContext(
                InitialPopulationSize: 100,
                CurrentPopulationSize: 100,
                MinimumPopulationSize: 4,
                FunctionEvaluations: 0,
                MaximumFunctionEvaluations: 1000);

        var middle =
            start with
            {
                FunctionEvaluations = 500
            };

        var end =
            start with
            {
                FunctionEvaluations = 1000
            };

        Assert.Equal(
            100,
            policy.GetTargetPopulationSize(
                in start));

        Assert.Equal(
            52,
            policy.GetTargetPopulationSize(
                in middle));

        Assert.Equal(
            4,
            policy.GetTargetPopulationSize(
                in end));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ExternalArchive_CopiesVectorsAndDoesNotAliasCaller()
    { // Set up the input and exercise the contract under test.
        var archive =
            new DeExternalArchive(
                capacity: 3,
                dimension: 2);

        IRandomSource random =
            Xoshiro256StarStarRandomSourceFactory
                .Instance
                .Create(99UL);

        double[] source =
            new[] { 1.0, 2.0 };

        archive.Add(
            source,
            random);

        source[0] = 999.0;

        double[] sampled =
            new double[2];

        archive.CopyRandomTo(
            random,
            sampled);

        Assert.Equal(
            new[] { 1.0, 2.0 },
            sampled);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ExternalArchive_NeverExceedsCapacity()
    { // Set up the input and exercise the contract under test.
        var archive =
            new DeExternalArchive(
                capacity: 4,
                dimension: 3);

        IRandomSource random =
            Xoshiro256StarStarRandomSourceFactory
                .Instance
                .Create(1234UL);

        for (int i = 0;
             i < 100;
             i++)
        {
            double[] vector =
                new[]
                {
                    (double)i,
                    i + 1.0,
                    i + 2.0
                };

            archive.Add(
                vector,
                random);

            Assert.InRange(
                archive.Count,
                1,
                archive.Capacity);
        }

        Assert.Equal(
            4,
            archive.Count);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AdaptiveReferences_ContainCanonicalDois()
    { // Set up the input and exercise the contract under test.
        Assert.Equal(
            "10.1109/TEVC.2006.872133",
            DeAdaptiveReferences.BrestEtAl2006.Doi);

        Assert.Equal(
            "10.1109/TEVC.2009.2014613",
            DeAdaptiveReferences.ZhangSanderson2009.Doi);

        Assert.Equal(
            "10.1109/CEC.2013.6557555",
            DeAdaptiveReferences.TanabeFukunaga2013.Doi);

        Assert.Equal(
            "10.1109/CEC.2014.6900380",
            DeAdaptiveReferences.TanabeFukunaga2014.Doi);
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for DeAdaptiveArchitectureTests.