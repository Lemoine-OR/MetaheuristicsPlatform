using MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.DE.Random; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ShadeParameterAdaptationPolicyTests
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
                populationSize);

        var policy =
            new ShadeParameterAdaptationPolicy();

        policy.Initialize(
            buffers,
            populationSize);

        var streams =
            new DeTargetRandomStreams(
                populationSize,
                20260814UL,
                Xoshiro256StarStarRandomSourceFactory.Instance);

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new DeGenerationAdaptationContext(
                Generation: 1,
                ActivePopulationSize: populationSize,
                FunctionEvaluations: populationSize,
                MaximumFunctionEvaluations: null);

        policy.PrepareGeneration(
            in context,
            buffers,
            streams);

        for (int target = 0;
             target < populationSize;
             target++)
        { // Process the current item selected by the target index.
            DeControlParameters value =
                buffers.GetTrial(
                    target);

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
            buffers,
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
                FunctionEvaluations: 4,
                MaximumFunctionEvaluations: null);

        DeSelectionFeedback[] feedback =
            new[]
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
            };

        policy.CompleteGeneration(
            in context,
            buffers,
            feedback);

        // Weights = 0.25 and 0.75.
        // weighted arithmetic CR = 0.25*0.3 + 0.75*0.9 = 0.75.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.75, // Supply the expected value from the fixture's contract.
            policy.Memory.GetCrossoverProbability(0), // Read the observed result to compare against the expectation.
            precision: 12);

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
            precision: 12);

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
            buffers,
            activePopulationSize: 1);

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new DeGenerationAdaptationContext(
                Generation: 1,
                ActivePopulationSize: 1,
                FunctionEvaluations: 2,
                MaximumFunctionEvaluations: null);

        DeSelectionFeedback[] feedback =
            new[]
            { // List the values in the order expected by the receiving operation.
                new DeSelectionFeedback(
                    TargetIndex: 0,
                    Accepted: false,
                    ParentFitness: 1.0,
                    TrialFitness: 1.0,
                    Improvement: 0.0)
            };

        policy.CompleteGeneration(
            in context,
            buffers,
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