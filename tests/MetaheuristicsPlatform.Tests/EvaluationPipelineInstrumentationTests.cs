using MetaheuristicsPlatform.Evaluation; // Use shared objective evaluation and result-handling services.
using MetaheuristicsPlatform.Evaluation.Delegates;
using MetaheuristicsPlatform.Evaluation.Instrumentation;
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class EvaluationPipelineInstrumentationTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for EvaluationPipelineInstrumentationTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void InstrumentedPipeline_RecordsAllConfiguredStages()
    { // Set up the input and exercise the contract under test.
        var metrics =
            new EvaluationPipelineMetrics();

        var pipeline =
            new EvaluationPipeline<int, MutableSolution>(
                new DelegateSolutionDecoder<int, MutableSolution>(
                    static (candidate, _) =>
                        new MutableSolution(candidate)),
                new DelegateSolutionEvaluator<MutableSolution>(
                    static (solution, _) =>
                        solution.Value),
                new EvaluationCharacteristics(false),
                repair:
                    new DelegateSolutionRepair<MutableSolution>(
                        static (solution, _) =>
                        { // Keep the callback's work scoped to the current invocation.
                            solution.Value++;
                            return true;
                        }),
                improver:
                    new DelegateSolutionImprover<MutableSolution>(
                        static (solution, _) =>
                        { // Keep the callback's work scoped to the current invocation.
                            solution.Value++;
                            return true;
                        }),
                feedbackMode:
                    ImprovementFeedbackMode.Lamarckian,
                feedback:
                    new DelegateLamarckianFeedback<int, MutableSolution>(
                        static (
                            MutableSolution solution,
                            ref int candidate,
                            CancellationToken _) => // Receive the cancellation signal owned by the caller.
                        { // Keep the callback's work scoped to the current invocation.
                            candidate = // Update the candidate solution for the current search step.
                                solution.Value;
                        }),
                metricsSink:
                    metrics);

        int candidate = 5;

        EvaluationPipelineResult<MutableSolution> result =
            pipeline.Evaluate(
                ref candidate, // Supply the candidate solution to the evaluation operation.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        EvaluationPipelineMetricsSnapshot snapshot =
            metrics.Snapshot();

        Assert.Equal(7.0, result.Fitness);
        Assert.Equal(7, candidate);
        Assert.Equal(1, snapshot.EvaluationCount);
        Assert.Equal(1, snapshot.RepairCount);
        Assert.Equal(1, snapshot.ImprovementCount);
        Assert.Equal(1, snapshot.FeedbackCount);
        Assert.True(snapshot.TotalTicks > 0);
        Assert.True(snapshot.DecodeTicks >= 0);
        Assert.True(snapshot.RepairTicks >= 0);
        Assert.True(snapshot.ImproveTicks >= 0);
        Assert.True(snapshot.EvaluateTicks >= 0);
        Assert.True(snapshot.FeedbackTicks >= 0);
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1, // Supply the expected value from the fixture's contract.
            metrics // Read the observed result to compare against the expectation.
                .GetTotalLatencyHistogram()
                .TotalObservations);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void Metrics_ResetClearsCounters()
    { // Set up the input and exercise the contract under test.
        var metrics =
            new EvaluationPipelineMetrics();

        metrics.RecordCacheHit();
        metrics.RecordCacheMiss();

        metrics.Reset();

        EvaluationPipelineMetricsSnapshot snapshot =
            metrics.Snapshot();

        Assert.Equal(0, snapshot.CacheHitCount);
        Assert.Equal(0, snapshot.CacheMissCount);
        Assert.Equal(0, snapshot.EvaluationCount);
    } // End the scenario after all assertions have been evaluated.

    private sealed class MutableSolution
    { // Keep scenario setup and checks for MutableSolution together.
        internal MutableSolution(int value)
        { // Establish the initial state of MutableSolution.
            Value = value;
        } // Complete MutableSolution construction after its initialization steps.

        internal int Value { get; set; }
    } // End the fixture scope for MutableSolution.
} // End the fixture scope for EvaluationPipelineInstrumentationTests.