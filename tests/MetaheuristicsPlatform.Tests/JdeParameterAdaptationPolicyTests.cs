using MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.DE.Random; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class JdeParameterAdaptationPolicyTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for JdeParameterAdaptationPolicyTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DefaultsMatchCanonicalJdeSettings() // Verify the scenario for defaults match canonical jde settings.
    { // Set up the input and exercise the contract under test.
        var policy = // Keep the policy local to the operation that uses it below.
            new JdeParameterAdaptationPolicy(); // Construct the value used for policy before invoking its consumers.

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
    public void PrepareGeneration_GeneratesCanonicalRanges() // Verify the scenario for prepare generation generates canonical ranges.
    { // Set up the input and exercise the contract under test.
        const int populationSize = 256; // Keep the population size local to the operation that uses it below.

        var buffers = // Keep the buffers local to the operation that uses it below.
            new DeParameterBuffers( // Construct the value used for the search workspace before invoking its consumers.
                populationSize); // Pass the active population size to DeParameterBuffers.

        var policy = // Keep the policy local to the operation that uses it below.
            new JdeParameterAdaptationPolicy(); // Construct the value used for policy before invoking its consumers.

        policy.Initialize( // Prepare state through Initialize before consuming it.
            buffers, // Use the search workspace when building the requested state or component.
            populationSize); // Use the active population size when building the requested state or component.

        var streams = // Keep the streams local to the operation that uses it below.
            new DeTargetRandomStreams( // Construct the value used for streams before invoking its consumers.
                populationSize, // Pass the active population size to DeTargetRandomStreams.
                20260814UL, // Supply this fixed value at argument 2 of DeTargetRandomStreams.
                Xoshiro256StarStarRandomSourceFactory.Instance); // Read the instance value for DeTargetRandomStreams.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new DeGenerationAdaptationContext( // Construct the value used for the context carrying run state and services before invoking its consumers.
                Generation: 1, // Set the generation input explicitly for DeGenerationAdaptationContext.
                ActivePopulationSize: populationSize, // Carry the active population size across the search step boundary.
                FunctionEvaluations: populationSize, // Carry the active population size across the search step boundary.
                MaximumFunctionEvaluations: null); // Supply the objective-call accounting for this operation or result.

        policy.PrepareGeneration( // Perform the prepare generation operation before continuing with this path.
            in context, // Carry the context carrying run state and services across the search step boundary.
            buffers, // Pass the storage that separates current candidates from generation work.
            streams); // Supply streams as input 3 to PrepareGeneration.

        bool observedChangedF = false; // Keep the observed changed f local to the operation that uses it below.
        bool observedChangedCr = false; // Keep the observed changed cr local to the operation that uses it below.

        for (int target = 0; // Index this pass using the active population size as its boundary.
             target < populationSize; // Keep this pass within the range ending at populationSize.
             target++) // Advance the target candidate index after accounting for the current item.
        { // Process the current item selected by the target index.
            DeControlParameters trial = // Compute the proposed trial representation once for the operations that follow.
                buffers.GetTrial( // Compute the proposed trial representation using the operation and inputs below.
                    target); // Pass the target candidate index to GetTrial.

            Assert.InRange( // Check that the measured value satisfies the fixture's permitted interval.
                trial.DifferentialWeight, // Use trial's differential weight as an input to InRange.
                0.1, // Use this fixed numeric input at argument 2 of InRange.
                1.0); // Use this fixed numeric input at argument 3 of InRange.

            Assert.InRange( // Check that the measured value satisfies the fixture's permitted interval.
                trial.CrossoverProbability, // Use trial's crossover probability as an input to InRange.
                0.0, // Use this fixed numeric input at argument 2 of InRange.
                1.0); // Use this fixed numeric input at argument 3 of InRange.

            observedChangedF |= // Store the value for the observed changed f update.
                trial.DifferentialWeight != 0.5; // Compute the next observed changed f from the following expression.

            observedChangedCr |= // Store the value for the observed changed cr update.
                trial.CrossoverProbability != 0.9; // Compute the next observed changed cr from the following expression.
        } // Finish the current indexed update before advancing target.

        Assert.True( // Require the predicate below to hold for the resulting state.
            observedChangedF); // Supply observedChangedF as input 1 to True.

        Assert.True( // Require the predicate below to hold for the resulting state.
            observedChangedCr); // Supply observedChangedCr as input 1 to True.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CompleteGeneration_CommitsOnlyAcceptedTrialParameters() // Verify the scenario for complete generation commits only accepted trial parameters.
    { // Set up the input and exercise the contract under test.
        var buffers = // Keep the buffers local to the operation that uses it below.
            new DeParameterBuffers(2); // Construct the value used for the search workspace before invoking its consumers.

        var policy = // Keep the policy local to the operation that uses it below.
            new JdeParameterAdaptationPolicy(); // Construct the value used for policy before invoking its consumers.

        policy.Initialize( // Prepare state through Initialize before consuming it.
            buffers, // Use the search workspace when building the requested state or component.
            activePopulationSize: 2); // Set the active population size input explicitly for Initialize.

        var acceptedTrial = // Keep the accepted trial local to the operation that uses it below.
            new DeControlParameters( // Construct the value used for accepted trial before invoking its consumers.
                0.25, // Supply this fixed value at argument 1 of DeControlParameters.
                0.35); // Supply this fixed value at argument 2 of DeControlParameters.

        var rejectedTrial = // Keep the rejected trial local to the operation that uses it below.
            new DeControlParameters( // Construct the value used for rejected trial before invoking its consumers.
                0.75, // Supply this fixed value at argument 1 of DeControlParameters.
                0.15); // Supply this fixed value at argument 2 of DeControlParameters.

        buffers.SetTrial( // Write the proposed candidate into trial storage before comparing it with its parent.
            0, // Use this fixed numeric input at argument 1 of SetTrial.
            in acceptedTrial); // Pass acceptedTrial by read-only reference to SetTrial.

        buffers.SetTrial( // Write the proposed candidate into trial storage before comparing it with its parent.
            1, // Use this fixed numeric input at argument 1 of SetTrial.
            in rejectedTrial); // Pass rejectedTrial by read-only reference to SetTrial.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new DeGenerationAdaptationContext( // Construct the value used for the context carrying run state and services before invoking its consumers.
                Generation: 1, // Set the generation input explicitly for DeGenerationAdaptationContext.
                ActivePopulationSize: 2, // Set the active population size input explicitly for DeGenerationAdaptationContext.
                FunctionEvaluations: 4, // Supply the objective-call accounting for this operation or result.
                MaximumFunctionEvaluations: null); // Supply the objective-call accounting for this operation or result.

        DeSelectionFeedback[] feedback = // Keep the feedback local to the operation that uses it below.
            new[] // Build the sequence from the typed elements supplied below.
            { // List the values in the order expected by the receiving operation.
                new DeSelectionFeedback( // Capture the observed parent–trial comparison for the generation's adaptation policy.
                    0, // Supply this fixed value at argument 1 of DeSelectionFeedback.
                    Accepted: true, // Set the accepted input explicitly for DeSelectionFeedback.
                    ParentFitness: 10.0, // Set the parent fitness input explicitly for DeSelectionFeedback.
                    TrialFitness: 9.0, // Set the trial fitness input explicitly for DeSelectionFeedback.
                    Improvement: 1.0), // Set the improvement input explicitly for DeSelectionFeedback.
                new DeSelectionFeedback( // Capture the observed parent–trial comparison for the generation's adaptation policy.
                    1, // Supply this fixed value at argument 1 of DeSelectionFeedback.
                    Accepted: false, // Set the accepted input explicitly for DeSelectionFeedback.
                    ParentFitness: 10.0, // Set the parent fitness input explicitly for DeSelectionFeedback.
                    TrialFitness: 11.0, // Set the trial fitness input explicitly for DeSelectionFeedback.
                    Improvement: 0.0) // Set the improvement input explicitly for DeSelectionFeedback.
            }; // Complete the ordered fixture data before the next operation.

        policy.CompleteGeneration( // Perform the complete generation operation before continuing with this path.
            in context, // Carry the context carrying run state and services across the search step boundary.
            buffers, // Pass the storage that separates current candidates from generation work.
            feedback); // Supply feedback as input 3 to CompleteGeneration.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            acceptedTrial, // Supply the expected value from the fixture's contract.
            buffers.GetParent(0)); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            new DeControlParameters(0.5, 0.9), // Supply the expected value from the fixture's contract.
            buffers.GetParent(1)); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for JdeParameterAdaptationPolicyTests.