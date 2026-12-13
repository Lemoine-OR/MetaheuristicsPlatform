using MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.DE.Random; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ShadeParameterAdaptationPolicyTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for ShadeParameterAdaptationPolicyTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DefaultsMatchCanonicalShadeMemory()
    { // Set up the input and exercise the contract under test.
        var policy =
            new ShadeParameterAdaptationPolicy();

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            100, // Supply the expected value from the fixture's contract.
            policy.MemorySize); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0, // Supply the expected value from the fixture's contract.
            policy.MemoryPosition); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.1, // Supply the expected value from the fixture's contract.
            policy.DistributionScale); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.5, // Supply the expected value from the fixture's contract.
            policy.Memory.GetDifferentialWeight(0)); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.5, // Supply the expected value from the fixture's contract.
            policy.Memory.GetCrossoverProbability(0)); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PrepareGenerationSamplesValidRanges()
    { // Set up the input and exercise the contract under test.
        const int populationSize = 256;

        var buffers =
            new DeParameterBuffers(
                populationSize); // Pass the active population size to DeParameterBuffers.

        var policy =
            new ShadeParameterAdaptationPolicy();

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
            DeControlParameters value =
                buffers.GetTrial(
                    target); // Pass the target candidate index to GetTrial.

            Assert.InRange( // Check that the measured value satisfies the fixture's permitted interval.
                value.DifferentialWeight,
                double.Epsilon,
                1.0);

            Assert.InRange( // Check that the measured value satisfies the fixture's permitted interval.
                value.CrossoverProbability,
                0.0,
                1.0);
        } // Finish the current indexed update before advancing target.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SuccessfulValuesUseImprovementWeightedMeans()
    { // Set up the input and exercise the contract under test.
        var buffers =
            new DeParameterBuffers(2);

        var policy =
            new ShadeParameterAdaptationPolicy(
                memorySize: 4);

        policy.Initialize(
            buffers, // Use the search workspace when building the requested state or component.
            activePopulationSize: 2);

        var first =
            new DeControlParameters(
                DifferentialWeight: 0.2,
                CrossoverProbability: 0.3);

        var second =
            new DeControlParameters(
                DifferentialWeight: 0.8,
                CrossoverProbability: 0.9);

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
                    TargetIndex: 0,
                    Accepted: true,
                    ParentFitness: 10.0,
                    TrialFitness: 9.0,
                    Improvement: 1.0),
                new DeSelectionFeedback(
                    TargetIndex: 1,
                    Accepted: true,
                    ParentFitness: 10.0,
                    TrialFitness: 7.0,
                    Improvement: 3.0)
            }; // Complete the ordered fixture data before the next operation.

        policy.CompleteGeneration(
            in context, // Carry the context carrying run state and services across the search step boundary.
            buffers, // Pass the storage that separates current candidates from generation work.
            feedback);

        // Weights = 0.25 and 0.75.
        // weighted arithmetic CR = 0.25*0.3 + 0.75*0.9 = 0.75.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.75, // Supply the expected value from the fixture's contract.
            policy.Memory.GetCrossoverProbability(0), // Read the observed result to compare against the expectation.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.

        // weighted Lehmer F =
        // (0.25*0.2^2 + 0.75*0.8^2) /
        // (0.25*0.2    + 0.75*0.8) = 0.753846153846...
        double expectedF =
            (0.25 * 0.2 * 0.2 +
             0.75 * 0.8 * 0.8) /
            (0.25 * 0.2 +
             0.75 * 0.8);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            expectedF, // Supply the expected value from the fixture's contract.
            policy.Memory.GetDifferentialWeight(0), // Read the observed result to compare against the expectation.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1, // Supply the expected value from the fixture's contract.
            policy.MemoryPosition); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void NoSuccessDoesNotAdvanceMemory()
    { // Set up the input and exercise the contract under test.
        var buffers =
            new DeParameterBuffers(1);

        var policy =
            new ShadeParameterAdaptationPolicy(
                memorySize: 4);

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
                    TargetIndex: 0,
                    Accepted: false,
                    ParentFitness: 1.0,
                    TrialFitness: 1.0,
                    Improvement: 0.0)
            }; // Complete the ordered fixture data before the next operation.

        policy.CompleteGeneration(
            in context, // Carry the context carrying run state and services across the search step boundary.
            buffers, // Pass the storage that separates current candidates from generation work.
            feedback);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0, // Supply the expected value from the fixture's contract.
            policy.MemoryPosition); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.5, // Supply the expected value from the fixture's contract.
            policy.Memory.GetDifferentialWeight(0)); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.5, // Supply the expected value from the fixture's contract.
            policy.Memory.GetCrossoverProbability(0)); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for ShadeParameterAdaptationPolicyTests.