using MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Bring the algorithm family under evaluation into scope.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class LShadeSuccessHistoryTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for LShadeSuccessHistoryTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void MemoryInitializesToHalf() // Verify the scenario for memory initializes to half.
    { // Set up the input and exercise the contract under test.
        var memory = // Keep the memory local to the operation that uses it below.
            new LShadeSuccessHistoryMemory( // Construct the value used for memory before invoking its consumers.
                capacity: 6); // Set the capacity input explicitly for LShadeSuccessHistoryMemory.

        for (int i = 0; // Process the indexed range using i to select the current entry.
             i < 6; // Keep this pass within the range ending at 6.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            Assert.Equal( // Compare the observed result with the value required by this scenario.
                0.5, // Supply the expected value from the fixture's contract.
                memory.GetDifferentialWeight(i)); // Read the observed result to compare against the expectation.

            Assert.Equal( // Compare the observed result with the value required by this scenario.
                0.5, // Supply the expected value from the fixture's contract.
                memory.GetCrossoverProbability(i)); // Read the observed result to compare against the expectation.

            Assert.False( // Require the scenario's rejection or negative predicate to hold.
                memory.IsCrossoverTerminal(i)); // Use the value computed by IsCrossoverTerminal as an input to False.
        } // Finish the current indexed update before advancing i.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void TerminalCrossoverStaysTerminalWhenItsSlotReturns() // Verify the scenario for terminal crossover stays terminal when its slot returns.
    { // Set up the input and exercise the contract under test.
        var memory = // Keep the memory local to the operation that uses it below.
            new LShadeSuccessHistoryMemory( // Construct the value used for memory before invoking its consumers.
                capacity: 1); // Set the capacity input explicitly for LShadeSuccessHistoryMemory.

        memory.UpdateTerminalCrossover(); // Apply the change through UpdateTerminalCrossover before the following search work.

        Assert.True( // Require the predicate below to hold for the resulting state.
            memory.IsCrossoverTerminal(0)); // Use the value computed by IsCrossoverTerminal as an input to True.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.0, // Supply the expected value from the fixture's contract.
            memory.GetCrossoverProbability(0)); // Read the observed result to compare against the expectation.

        memory.Update( // Apply the change through Update before the following search work.
            weightedLehmerMeanCr: 0.8, // Set the weighted lehmer mean cr input explicitly for Update.
            weightedLehmerMeanF: 0.7); // Set the weighted lehmer mean f input explicitly for Update.

        Assert.True( // Require the predicate below to hold for the resulting state.
            memory.IsCrossoverTerminal(0)); // Use the value computed by IsCrossoverTerminal as an input to True.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.0, // Supply the expected value from the fixture's contract.
            memory.GetCrossoverProbability(0)); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SuccessfulCrAndFUseWeightedLehmerMeans() // Verify the scenario for successful cr and fuse weighted lehmer means.
    { // Set up the input and exercise the contract under test.
        var buffers = // Keep the buffers local to the operation that uses it below.
            new DeParameterBuffers(2); // Construct the value used for the search workspace before invoking its consumers.

        var policy = // Keep the policy local to the operation that uses it below.
            new LShadeParameterAdaptationPolicy( // Construct the value used for policy before invoking its consumers.
                memorySize: 6); // Set the memory size input explicitly for LShadeParameterAdaptationPolicy.

        policy.Initialize( // Prepare state through Initialize before consuming it.
            buffers, // Use the search workspace when building the requested state or component.
            activePopulationSize: 2); // Set the active population size input explicitly for Initialize.

        var first = // Keep the first local to the operation that uses it below.
            new DeControlParameters( // Construct the value used for first before invoking its consumers.
                DifferentialWeight: 0.2, // Set the differential weight input explicitly for DeControlParameters.
                CrossoverProbability: 0.3); // Set the crossover probability input explicitly for DeControlParameters.

        var second = // Keep the second local to the operation that uses it below.
            new DeControlParameters( // Construct the value used for second before invoking its consumers.
                DifferentialWeight: 0.8, // Set the differential weight input explicitly for DeControlParameters.
                CrossoverProbability: 0.9); // Set the crossover probability input explicitly for DeControlParameters.

        buffers.SetTrial( // Write the proposed candidate into trial storage before comparing it with its parent.
            0, // Use this fixed numeric input at argument 1 of SetTrial.
            in first); // Pass first by read-only reference to SetTrial.

        buffers.SetTrial( // Write the proposed candidate into trial storage before comparing it with its parent.
            1, // Use this fixed numeric input at argument 1 of SetTrial.
            in second); // Pass second by read-only reference to SetTrial.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new DeGenerationAdaptationContext( // Construct the value used for the context carrying run state and services before invoking its consumers.
                Generation: 1, // Set the generation input explicitly for DeGenerationAdaptationContext.
                ActivePopulationSize: 2, // Set the active population size input explicitly for DeGenerationAdaptationContext.
                FunctionEvaluations: 4, // Supply the objective-call accounting for this operation or result.
                MaximumFunctionEvaluations: 100); // Supply the objective-call accounting for this operation or result.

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
                    Accepted: true, // Set the accepted input explicitly for DeSelectionFeedback.
                    ParentFitness: 10.0, // Set the parent fitness input explicitly for DeSelectionFeedback.
                    TrialFitness: 7.0, // Set the trial fitness input explicitly for DeSelectionFeedback.
                    Improvement: 3.0) // Set the improvement input explicitly for DeSelectionFeedback.
            }; // Complete the ordered fixture data before the next operation.

        policy.CompleteGeneration( // Perform the complete generation operation before continuing with this path.
            in context, // Carry the context carrying run state and services across the search step boundary.
            buffers, // Pass the storage that separates current candidates from generation work.
            feedback); // Supply feedback as input 3 to CompleteGeneration.

        double expectedCr = // Keep the expected cr local to the operation that uses it below.
            (0.25 * 0.3 * 0.3 + // Use this value as the numerator.
             0.75 * 0.9 * 0.9) / // Add this contribution to the preceding terms.
            (0.25 * 0.3 + // Use this denominator to scale the numerator.
             0.75 * 0.9); // Add this contribution to the preceding terms.

        double expectedF = // Keep the expected f local to the operation that uses it below.
            (0.25 * 0.2 * 0.2 + // Use this value as the numerator.
             0.75 * 0.8 * 0.8) / // Add this contribution to the preceding terms.
            (0.25 * 0.2 + // Use this denominator to scale the numerator.
             0.75 * 0.8); // Add this contribution to the preceding terms.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            expectedCr, // Supply the expected value from the fixture's contract.
            policy.Memory.GetCrossoverProbability(0), // Read the observed result to compare against the expectation.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            expectedF, // Supply the expected value from the fixture's contract.
            policy.Memory.GetDifferentialWeight(0), // Read the observed result to compare against the expectation.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1, // Supply the expected value from the fixture's contract.
            policy.MemoryPosition); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AllZeroSuccessfulCrCreatesTerminalMemory() // Verify the scenario for all zero successful cr creates terminal memory.
    { // Set up the input and exercise the contract under test.
        var buffers = // Keep the buffers local to the operation that uses it below.
            new DeParameterBuffers(1); // Construct the value used for the search workspace before invoking its consumers.

        var policy = // Keep the policy local to the operation that uses it below.
            new LShadeParameterAdaptationPolicy( // Construct the value used for policy before invoking its consumers.
                memorySize: 1); // Set the memory size input explicitly for LShadeParameterAdaptationPolicy.

        policy.Initialize( // Prepare state through Initialize before consuming it.
            buffers, // Use the search workspace when building the requested state or component.
            activePopulationSize: 1); // Set the active population size input explicitly for Initialize.

        var zeroCr = // Keep the zero cr local to the operation that uses it below.
            new DeControlParameters( // Construct the value used for zero cr before invoking its consumers.
                DifferentialWeight: 0.6, // Set the differential weight input explicitly for DeControlParameters.
                CrossoverProbability: 0.0); // Set the crossover probability input explicitly for DeControlParameters.

        buffers.SetTrial( // Write the proposed candidate into trial storage before comparing it with its parent.
            0, // Use this fixed numeric input at argument 1 of SetTrial.
            in zeroCr); // Pass zeroCr by read-only reference to SetTrial.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new DeGenerationAdaptationContext( // Construct the value used for the context carrying run state and services before invoking its consumers.
                Generation: 1, // Set the generation input explicitly for DeGenerationAdaptationContext.
                ActivePopulationSize: 1, // Set the active population size input explicitly for DeGenerationAdaptationContext.
                FunctionEvaluations: 2, // Supply the objective-call accounting for this operation or result.
                MaximumFunctionEvaluations: 100); // Supply the objective-call accounting for this operation or result.

        DeSelectionFeedback[] feedback = // Keep the feedback local to the operation that uses it below.
            new[] // Build the sequence from the typed elements supplied below.
            { // List the values in the order expected by the receiving operation.
                new DeSelectionFeedback( // Capture the observed parent–trial comparison for the generation's adaptation policy.
                    0, // Supply this fixed value at argument 1 of DeSelectionFeedback.
                    Accepted: true, // Set the accepted input explicitly for DeSelectionFeedback.
                    ParentFitness: 2.0, // Set the parent fitness input explicitly for DeSelectionFeedback.
                    TrialFitness: 1.0, // Set the trial fitness input explicitly for DeSelectionFeedback.
                    Improvement: 1.0) // Set the improvement input explicitly for DeSelectionFeedback.
            }; // Complete the ordered fixture data before the next operation.

        policy.CompleteGeneration( // Perform the complete generation operation before continuing with this path.
            in context, // Carry the context carrying run state and services across the search step boundary.
            buffers, // Pass the storage that separates current candidates from generation work.
            feedback); // Supply feedback as input 3 to CompleteGeneration.

        Assert.True( // Require the predicate below to hold for the resulting state.
            policy.Memory.IsCrossoverTerminal(0)); // Use the value computed by IsCrossoverTerminal as an input to True.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for LShadeSuccessHistoryTests.