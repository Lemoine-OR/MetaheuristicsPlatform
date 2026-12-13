using MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.DE.Random; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class DeAdaptiveArchitectureTests // Group the scenarios that exercise this feature or implementation.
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
            in trial); // Pass the proposed trial representation to SetTrial.

        buffers.AcceptTrial(1);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            trial, // Supply the expected value from the fixture's contract.
            buffers.GetParent(1)); // Read the observed result to compare against the expectation.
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
            buffers, // Use the search workspace when building the requested state or component.
            activePopulationSize: 8);

        for (int target = 0; // Process one target candidate per pass of this generation loop.
             target < 8;
             target++) // Advance the target candidate index after accounting for the current item.
        { // Process the current item selected by the target index.
            Assert.Equal( // Compare the observed result with the value required by this scenario.
                new DeControlParameters(0.7, 0.9), // Supply the expected value from the fixture's contract.
                buffers.GetParent(target)); // Read the observed result to compare against the expectation.

            Assert.Equal( // Compare the observed result with the value required by this scenario.
                new DeControlParameters(0.7, 0.9), // Supply the expected value from the fixture's contract.
                buffers.GetTrial(target)); // Read the observed result to compare against the expectation.
        } // Finish the current indexed update before advancing target.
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
            buffers, // Use the search workspace when building the requested state or component.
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

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new DeGenerationAdaptationContext(
                Generation: 1,
                ActivePopulationSize: 4,
                FunctionEvaluations: 8, // Supply the objective-call accounting for this operation or result.
                MaximumFunctionEvaluations: 100); // Supply the objective-call accounting for this operation or result.

        policy.PrepareGeneration(
            in context, // Carry the context carrying run state and services across the search step boundary.
            buffers, // Pass the storage that separates current candidates from generation work.
            streams);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            new DeControlParameters(0.6, 0.4), // Supply the expected value from the fixture's contract.
            buffers.GetTrial(0)); // Read the observed result to compare against the expectation.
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
                FunctionEvaluations: 0, // Supply the objective-call accounting for this operation or result.
                MaximumFunctionEvaluations: 1000); // Supply the objective-call accounting for this operation or result.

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

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            100, // Supply the expected value from the fixture's contract.
            policy.GetTargetPopulationSize( // Read the observed result to compare against the expectation.
                in start));

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            52, // Supply the expected value from the fixture's contract.
            policy.GetTargetPopulationSize( // Read the observed result to compare against the expectation.
                in middle));

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            4, // Supply the expected value from the fixture's contract.
            policy.GetTargetPopulationSize( // Read the observed result to compare against the expectation.
                in end));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ExternalArchive_CopiesVectorsAndDoesNotAliasCaller()
    { // Set up the input and exercise the contract under test.
        var archive =
            new DeExternalArchive(
                capacity: 3,
                dimension: 2);

        IRandomSource random = // Resolve the random source used by the operations that follow.
            Xoshiro256StarStarRandomSourceFactory // Compute the caller's random stream using the operation and inputs below.
                .Instance
                .Create(99UL);

        double[] source =
            new[] { 1.0, 2.0 };

        archive.Add(
            source,
            random); // Pass the caller's random stream to Add.

        source[0] = 999.0;

        double[] sampled =
            new double[2];

        archive.CopyRandomTo(
            random, // Pass the caller's random stream to CopyRandomTo.
            sampled);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            new[] { 1.0, 2.0 }, // Supply the expected value from the fixture's contract.
            sampled); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ExternalArchive_NeverExceedsCapacity()
    { // Set up the input and exercise the contract under test.
        var archive =
            new DeExternalArchive(
                capacity: 4,
                dimension: 3);

        IRandomSource random = // Resolve the random source used by the operations that follow.
            Xoshiro256StarStarRandomSourceFactory // Compute the caller's random stream using the operation and inputs below.
                .Instance
                .Create(1234UL);

        for (int i = 0;
             i < 100;
             i++)
        { // Process the current item selected by the i index.
            double[] vector =
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    (double)i,
                    i + 1.0,
                    i + 2.0
                }; // Complete the ordered fixture data before the next operation.

            archive.Add(
                vector,
                random); // Pass the caller's random stream to Add.

            Assert.InRange( // Check that the measured value satisfies the fixture's permitted interval.
                archive.Count,
                1,
                archive.Capacity);
        } // Finish the current indexed update before advancing i.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            4, // Supply the expected value from the fixture's contract.
            archive.Count); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AdaptiveReferences_ContainCanonicalDois()
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "10.1109/TEVC.2006.872133", // Supply the expected value from the fixture's contract.
            DeAdaptiveReferences.BrestEtAl2006.Doi); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "10.1109/TEVC.2009.2014613", // Supply the expected value from the fixture's contract.
            DeAdaptiveReferences.ZhangSanderson2009.Doi); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "10.1109/CEC.2013.6557555", // Supply the expected value from the fixture's contract.
            DeAdaptiveReferences.TanabeFukunaga2013.Doi); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "10.1109/CEC.2014.6900380", // Supply the expected value from the fixture's contract.
            DeAdaptiveReferences.TanabeFukunaga2014.Doi); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for DeAdaptiveArchitectureTests.