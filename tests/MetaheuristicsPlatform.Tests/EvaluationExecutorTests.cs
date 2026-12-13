using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class EvaluationExecutorTests
{ // Keep scenario setup and checks for EvaluationExecutorTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void SequentialEvaluation_VisitsEveryCandidateOnce()
    { // Set up the input and exercise the contract under test.
        int[] visits = new int[100];

        EvaluationExecutor.ForCandidates(
            100,
            10,
            new EvaluationCharacteristics(
                true,
                EvaluationCostHint.Light,
                EvaluationVariabilityHint.Uniform),
            new EvaluationExecutionOptions
            { // Supply the configuration values before the constructed object is used.
                Mode =
                    EvaluationExecutionMode.Sequential
            },
            (start, end) =>
            {
                for (int i = start; i < end; i++)
                { // Process the current item selected by the i index.
                    visits[i]++;
                } // Finish the current indexed update before advancing i.
            },
            TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.All( // Apply the property being tested to every returned element.
            visits,
            static count =>
                Assert.Equal(1, count));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void HeavyVariableParallelEvaluation_VisitsEveryCandidateOnce()
    { // Set up the input and exercise the contract under test.
        int[] visits = new int[100];

        EvaluationExecutor.ForCandidates(
            100,
            1,
            new EvaluationCharacteristics(
                true,
                EvaluationCostHint.Heavy,
                EvaluationVariabilityHint.High),
            new EvaluationExecutionOptions
            { // Supply the configuration values before the constructed object is used.
                Mode =
                    EvaluationExecutionMode.Parallel,
                MaxDegreeOfParallelism = 4
            },
            (start, end) =>
            {
                for (int i = start; i < end; i++)
                { // Process the current item selected by the i index.
                    Interlocked.Increment(
                        ref visits[i]);
                } // Finish the current indexed update before advancing i.
            },
            TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.All( // Apply the property being tested to every returned element.
            visits,
            static count =>
                Assert.Equal(1, count));
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for EvaluationExecutorTests.