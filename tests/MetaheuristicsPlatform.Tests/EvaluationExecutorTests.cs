using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class EvaluationExecutorTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for EvaluationExecutorTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void SequentialEvaluation_VisitsEveryCandidateOnce() // Verify the scenario for sequential evaluation visits every candidate once.
    { // Set up the input and exercise the contract under test.
        int[] visits = new int[100]; // Keep the visits local to the operation that uses it below.

        EvaluationExecutor.ForCandidates( // Dispatch the evaluation work using the requested execution policy.
            100, // Use this fixed numeric input at argument 1 of ForCandidates.
            10, // Use this fixed numeric input at argument 2 of ForCandidates.
            new EvaluationCharacteristics( // Construct the value consumed as input 3 to ForCandidates.
                true, // Supply this fixed value at argument 1 of EvaluationCharacteristics.
                EvaluationCostHint.Light, // Read the light value for EvaluationCharacteristics.
                EvaluationVariabilityHint.Uniform), // Read the uniform value for EvaluationCharacteristics.
            new EvaluationExecutionOptions // Configure evaluation scheduling for the scenario.
            { // Supply the configuration values before the constructed object is used.
                Mode = // Select the behavior branch that this fixture is intended to exercise.
                    EvaluationExecutionMode.Sequential // Use this value for the mode update.
            }, // Keep the completed fixture settings together as one input.
            (start, end) => // Supply a callback that the enclosing operation invokes with its current input.
            { // Keep the callback's work scoped to the current invocation.
                for (int i = start; i < end; i++) // Process the indexed range using i to select the current entry.
                { // Process the current item selected by the i index.
                    visits[i]++; // Advance the count or index after processing the current entry.
                } // Finish the current indexed update before advancing i.
            }, // Finish the fixture input before running or checking the operation.
            TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.All( // Apply the property being tested to every returned element.
            visits, // Supply visits as input 1 to All.
            static count => // Supply a callback that the enclosing operation invokes with its current input.
                Assert.Equal(1, count)); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void HeavyVariableParallelEvaluation_VisitsEveryCandidateOnce() // Verify the scenario for heavy variable parallel evaluation visits every candidate once.
    { // Set up the input and exercise the contract under test.
        int[] visits = new int[100]; // Keep the visits local to the operation that uses it below.

        EvaluationExecutor.ForCandidates( // Dispatch the evaluation work using the requested execution policy.
            100, // Use this fixed numeric input at argument 1 of ForCandidates.
            1, // Use this fixed numeric input at argument 2 of ForCandidates.
            new EvaluationCharacteristics( // Construct the value consumed as input 3 to ForCandidates.
                true, // Supply this fixed value at argument 1 of EvaluationCharacteristics.
                EvaluationCostHint.Heavy, // Read the heavy value for EvaluationCharacteristics.
                EvaluationVariabilityHint.High), // Read the high value for EvaluationCharacteristics.
            new EvaluationExecutionOptions // Configure evaluation scheduling for the scenario.
            { // Supply the configuration values before the constructed object is used.
                Mode = // Select the behavior branch that this fixture is intended to exercise.
                    EvaluationExecutionMode.Parallel, // Use this value for the mode update.
                MaxDegreeOfParallelism = 4 // Set the constructed object's max degree of parallelism before using it.
            }, // Keep the completed fixture settings together as one input.
            (start, end) => // Supply a callback that the enclosing operation invokes with its current input.
            { // Keep the callback's work scoped to the current invocation.
                for (int i = start; i < end; i++) // Process the indexed range using i to select the current entry.
                { // Process the current item selected by the i index.
                    Interlocked.Increment( // Account for this event atomically across concurrent workers.
                        ref visits[i]); // Pass the selected entry from visits to Increment.
                } // Finish the current indexed update before advancing i.
            }, // Finish the fixture input before running or checking the operation.
            TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.All( // Apply the property being tested to every returned element.
            visits, // Supply visits as input 1 to All.
            static count => // Supply a callback that the enclosing operation invokes with its current input.
                Assert.Equal(1, count)); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for EvaluationExecutorTests.