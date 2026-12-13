using MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.DE.Random; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class JadeParameterAdaptationPolicyTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for JadeParameterAdaptationPolicyTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DefaultsMatchCanonicalJadeValues()
    { // Set up the input and exercise the contract under test.
        var policy =
            new JadeParameterAdaptationPolicy();

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.5, // Supply the expected value from the fixture's contract.
            policy.MeanDifferentialWeight); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.5, // Supply the expected value from the fixture's contract.
            policy.MeanCrossoverProbability); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.1, // Supply the expected value from the fixture's contract.
            policy.AdaptationRate); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.1, // Supply the expected value from the fixture's contract.
            policy.DistributionScale); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void GeneratedParametersRespectJadeRanges()
    { // Set up the input and exercise the contract under test.
        const int populationSize = 256;

        var buffers =
            new DeParameterBuffers(
                populationSize); // Pass the active population size to DeParameterBuffers.

        var policy =
            new JadeParameterAdaptationPolicy();

        policy.Initialize(
            buffers, // Use the search workspace when building the requested state or component.
            populationSize); // Use the active population size when building the requested state or component.

        var streams =
            new DeTargetRandomStreams(
                populationSize, // Pass the active population size to DeTargetRandomStreams.
                20260814UL,
                Xoshiro256StarStarRandomSourceFactory.Instance);

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new DeGenerationAdaptationContext(
                Generation: 1,
                ActivePopulationSize: populationSize, // Carry the active population size across the search step boundary.
                FunctionEvaluations: populationSize, // Carry the active population size across the search step boundary.
                MaximumFunctionEvaluations: null); // Supply the objective-call accounting for this operation or result.

        policy.PrepareGeneration(
            in context, // Carry the context carrying run state and services across the search step boundary.
            buffers, // Pass the storage that separates current candidates from generation work.
            streams);

        for (int target = 0; // Index this pass using the active population size as its boundary.
             target < populationSize;
             target++) // Advance the target candidate index after accounting for the current item.
        { // Process the current item selected by the target index.
            DeControlParameters sampled =
                buffers.GetTrial(
                    target); // Pass the target candidate index to GetTrial.

            Assert.InRange( // Check that the measured value satisfies the fixture's permitted interval.
                sampled.DifferentialWeight,
                double.Epsilon,
                1.0);

            Assert.InRange( // Check that the measured value satisfies the fixture's permitted interval.
                sampled.CrossoverProbability,
                0.0,
                1.0);
        } // Finish the current indexed update before advancing target.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SuccessfulParametersUpdateArithmeticAndLehmerMeans()
    { // Set up the input and exercise the contract under test.
        var buffers =
            new DeParameterBuffers(2);

        var policy =
            new JadeParameterAdaptationPolicy(
                initialMeanDifferentialWeight: 0.5,
                initialMeanCrossoverProbability: 0.5,
                adaptationRate: 0.1,
                distributionScale: 0.1);

        policy.Initialize(
            buffers, // Use the search workspace when building the requested state or component.
            activePopulationSize: 2);

        var first =
            new DeControlParameters(
                0.2,
                0.3);

        var second =
            new DeControlParameters(
                0.8,
                0.9);

        buffers.SetTrial(
            0,
            in first);

        buffers.SetTrial(
            1,
            in second);

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new DeGenerationAdaptationContext(
                Generation: 1,
                ActivePopulationSize: 2,
                FunctionEvaluations: 4, // Supply the objective-call accounting for this operation or result.
                MaximumFunctionEvaluations: null); // Supply the objective-call accounting for this operation or result.

        DeSelectionFeedback[] feedback =
            new[] // Build the sequence from the typed elements supplied below.
            { // List the values in the order expected by the receiving operation.
                new DeSelectionFeedback(
                    0,
                    Accepted: true,
                    ParentFitness: 10.0,
                    TrialFitness: 9.0,
                    Improvement: 1.0),
                new DeSelectionFeedback(
                    1,
                    Accepted: true,
                    ParentFitness: 12.0,
                    TrialFitness: 11.0,
                    Improvement: 1.0)
            }; // Complete the ordered fixture data before the next operation.

        policy.CompleteGeneration(
            in context, // Carry the context carrying run state and services across the search step boundary.
            buffers, // Pass the storage that separates current candidates from generation work.
            feedback);

        // Arithmetic mean CR = (0.3 + 0.9)/2 = 0.6
        // mu_CR' = 0.9*0.5 + 0.1*0.6 = 0.51
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.51, // Supply the expected value from the fixture's contract.
            policy.MeanCrossoverProbability, // Read the observed result to compare against the expectation.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.

        // Lehmer F = (0.2^2 + 0.8^2)/(0.2+0.8) = 0.68
        // mu_F' = 0.9*0.5 + 0.1*0.68 = 0.518
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.518, // Supply the expected value from the fixture's contract.
            policy.MeanDifferentialWeight, // Read the observed result to compare against the expectation.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void NoSuccessLeavesMeansUnchanged()
    { // Set up the input and exercise the contract under test.
        var buffers =
            new DeParameterBuffers(1);

        var policy =
            new JadeParameterAdaptationPolicy();

        policy.Initialize(
            buffers, // Use the search workspace when building the requested state or component.
            activePopulationSize: 1);

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new DeGenerationAdaptationContext(
                Generation: 1,
                ActivePopulationSize: 1,
                FunctionEvaluations: 2, // Supply the objective-call accounting for this operation or result.
                MaximumFunctionEvaluations: null); // Supply the objective-call accounting for this operation or result.

        DeSelectionFeedback[] feedback =
            new[] // Build the sequence from the typed elements supplied below.
            { // List the values in the order expected by the receiving operation.
                new DeSelectionFeedback(
                    0,
                    Accepted: false,
                    ParentFitness: 1.0,
                    TrialFitness: 2.0,
                    Improvement: 0.0)
            }; // Complete the ordered fixture data before the next operation.

        policy.CompleteGeneration(
            in context, // Carry the context carrying run state and services across the search step boundary.
            buffers, // Pass the storage that separates current candidates from generation work.
            feedback);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.5, // Supply the expected value from the fixture's contract.
            policy.MeanDifferentialWeight); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.5, // Supply the expected value from the fixture's contract.
            policy.MeanCrossoverProbability); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for JadeParameterAdaptationPolicyTests.