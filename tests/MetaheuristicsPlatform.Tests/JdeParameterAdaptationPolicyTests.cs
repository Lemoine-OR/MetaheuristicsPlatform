using MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.DE.Random; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class JdeParameterAdaptationPolicyTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for JdeParameterAdaptationPolicyTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DefaultsMatchCanonicalJdeSettings()
    { // Set up the input and exercise the contract under test.
        var policy =
            new JdeParameterAdaptationPolicy();

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            new DeControlParameters(0.5, 0.9), // Supply the expected value from the fixture's contract.
            policy.InitialParameters); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.1, // Supply the expected value from the fixture's contract.
            policy.DifferentialWeightLowerBound); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.9, // Supply the expected value from the fixture's contract.
            policy.DifferentialWeightRange); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.1, // Supply the expected value from the fixture's contract.
            policy.DifferentialWeightAdaptationProbability); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.1, // Supply the expected value from the fixture's contract.
            policy.CrossoverAdaptationProbability); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PrepareGeneration_GeneratesCanonicalRanges()
    { // Set up the input and exercise the contract under test.
        const int populationSize = 256;

        var buffers =
            new DeParameterBuffers(
                populationSize); // Pass the active population size to DeParameterBuffers.

        var policy =
            new JdeParameterAdaptationPolicy();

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

        bool observedChangedF = false;
        bool observedChangedCr = false;

        for (int target = 0; // Index this pass using the active population size as its boundary.
             target < populationSize;
             target++) // Advance the target candidate index after accounting for the current item.
        { // Process the current item selected by the target index.
            DeControlParameters trial = // Compute the proposed trial representation once for the operations that follow.
                buffers.GetTrial( // Compute the proposed trial representation using the operation and inputs below.
                    target); // Pass the target candidate index to GetTrial.

            Assert.InRange( // Check that the measured value satisfies the fixture's permitted interval.
                trial.DifferentialWeight,
                0.1,
                1.0);

            Assert.InRange( // Check that the measured value satisfies the fixture's permitted interval.
                trial.CrossoverProbability,
                0.0,
                1.0);

            observedChangedF |=
                trial.DifferentialWeight != 0.5;

            observedChangedCr |=
                trial.CrossoverProbability != 0.9;
        } // Finish the current indexed update before advancing target.

        Assert.True( // Require the predicate below to hold for the resulting state.
            observedChangedF);

        Assert.True( // Require the predicate below to hold for the resulting state.
            observedChangedCr);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CompleteGeneration_CommitsOnlyAcceptedTrialParameters()
    { // Set up the input and exercise the contract under test.
        var buffers =
            new DeParameterBuffers(2);

        var policy =
            new JdeParameterAdaptationPolicy();

        policy.Initialize(
            buffers, // Use the search workspace when building the requested state or component.
            activePopulationSize: 2);

        var acceptedTrial =
            new DeControlParameters(
                0.25,
                0.35);

        var rejectedTrial =
            new DeControlParameters(
                0.75,
                0.15);

        buffers.SetTrial(
            0,
            in acceptedTrial);

        buffers.SetTrial(
            1,
            in rejectedTrial);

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
                    Accepted: false,
                    ParentFitness: 10.0,
                    TrialFitness: 11.0,
                    Improvement: 0.0)
            }; // Complete the ordered fixture data before the next operation.

        policy.CompleteGeneration(
            in context, // Carry the context carrying run state and services across the search step boundary.
            buffers, // Pass the storage that separates current candidates from generation work.
            feedback);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            acceptedTrial, // Supply the expected value from the fixture's contract.
            buffers.GetParent(0)); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            new DeControlParameters(0.5, 0.9), // Supply the expected value from the fixture's contract.
            buffers.GetParent(1)); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for JdeParameterAdaptationPolicyTests.