using MetaheuristicsPlatform.Evaluation; // Use shared objective evaluation and result-handling services.
using MetaheuristicsPlatform.Evaluation.Delegates; // Bring the MetaheuristicsPlatform.Evaluation.Delegates contracts into scope for this file.
using MetaheuristicsPlatform.Evaluation.Instrumentation; // Bring the MetaheuristicsPlatform.Evaluation.Instrumentation contracts into scope for this file.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class EvaluationPipelineInstrumentationTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for EvaluationPipelineInstrumentationTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void InstrumentedPipeline_RecordsAllConfiguredStages() // Verify the scenario for instrumented pipeline records all configured stages.
    { // Set up the input and exercise the contract under test.
        var metrics = // Keep the metrics local to the operation that uses it below.
            new EvaluationPipelineMetrics(); // Construct the value used for metrics before invoking its consumers.

        var pipeline = // Keep the pipeline local to the operation that uses it below.
            new EvaluationPipeline<int, MutableSolution>( // Construct the value used for pipeline before invoking its consumers.
                new DelegateSolutionDecoder<int, MutableSolution>( // Construct the value consumed as input 1 to EvaluationPipeline<int, MutableSolution>.
                    static (candidate, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        new MutableSolution(candidate)), // Wrap the candidate in the mutable fixture representation before passing it on.
                new DelegateSolutionEvaluator<MutableSolution>( // Construct the value consumed as input 2 to EvaluationPipeline<int, MutableSolution>.
                    static (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        solution.Value), // Supply the EvaluationPipeline<int, MutableSolution> instance constructed for this argument.
                new EvaluationCharacteristics(false), // Construct the value consumed as input 3 to EvaluationPipeline<int, MutableSolution>.
                repair: // Set the repair input explicitly for EvaluationPipeline<int, MutableSolution>.
                    new DelegateSolutionRepair<MutableSolution>( // Construct the DelegateSolutionRepair<MutableSolution> value consumed at this point.
                        static (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        { // Keep the callback's work scoped to the current invocation.
                            solution.Value++; // Advance the count or index after processing the current entry.
                            return true; // Report the affirmative outcome for this path.
                        }), // Finish the fixture input before running or checking the operation.
                improver: // Set the improver input explicitly for EvaluationPipeline<int, MutableSolution>.
                    new DelegateSolutionImprover<MutableSolution>( // Construct the DelegateSolutionImprover<MutableSolution> value consumed at this point.
                        static (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        { // Keep the callback's work scoped to the current invocation.
                            solution.Value++; // Advance the count or index after processing the current entry.
                            return true; // Report the affirmative outcome for this path.
                        }), // Finish the fixture input before running or checking the operation.
                feedbackMode: // Set the feedback mode input explicitly for EvaluationPipeline<int, MutableSolution>.
                    ImprovementFeedbackMode.Lamarckian, // Supply the EvaluationPipeline<int, MutableSolution> instance constructed for this argument.
                feedback: // Set the feedback input explicitly for EvaluationPipeline<int, MutableSolution>.
                    new DelegateLamarckianFeedback<int, MutableSolution>( // Construct the DelegateLamarckianFeedback<int, MutableSolution> value consumed at this point.
                        static ( // Provide the callback that supplies this argument's behavior when invoked.
                            MutableSolution solution, // Use the solution representation supplied by the caller.
                            ref int candidate, // Allow this operation to update the candidate solution in the caller.
                            CancellationToken _) => // Receive the cancellation signal owned by the caller.
                        { // Keep the callback's work scoped to the current invocation.
                            candidate = // Update the candidate solution for the current search step.
                                solution.Value; // Use this value for the candidate update.
                        }), // Finish the fixture input before running or checking the operation.
                metricsSink: // Set the metrics sink input explicitly for EvaluationPipeline<int, MutableSolution>.
                    metrics); // Finish establishing the local pipeline before using it below.

        int candidate = 5; // Keep the candidate local to the operation that uses it below.

        EvaluationPipelineResult<MutableSolution> result = // Keep the result local to the operation that uses it below.
            pipeline.Evaluate( // Compute result from the inputs supplied in the following call.
                ref candidate, // Supply the candidate solution to the evaluation operation.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        EvaluationPipelineMetricsSnapshot snapshot = // Keep the snapshot local to the operation that uses it below.
            metrics.Snapshot(); // Use the result of Snapshot as the snapshot for subsequent work.

        Assert.Equal(7.0, result.Fitness); // Compare the observed result with the fixture's expectation.
        Assert.Equal(7, candidate); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1, snapshot.EvaluationCount); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1, snapshot.RepairCount); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1, snapshot.ImprovementCount); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1, snapshot.FeedbackCount); // Compare the observed result with the fixture's expectation.
        Assert.True(snapshot.TotalTicks > 0); // Require the predicate for this scenario to hold.
        Assert.True(snapshot.DecodeTicks >= 0); // Require the predicate for this scenario to hold.
        Assert.True(snapshot.RepairTicks >= 0); // Require the predicate for this scenario to hold.
        Assert.True(snapshot.ImproveTicks >= 0); // Require the predicate for this scenario to hold.
        Assert.True(snapshot.EvaluateTicks >= 0); // Require the predicate for this scenario to hold.
        Assert.True(snapshot.FeedbackTicks >= 0); // Require the predicate for this scenario to hold.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1, // Supply the expected value from the fixture's contract.
            metrics // Read the observed result to compare against the expectation.
                .GetTotalLatencyHistogram() // Read or invoke the get total latency histogram member on the value produced above.
                .TotalObservations); // Read or invoke the total observations member on the value produced above.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void Metrics_ResetClearsCounters() // Verify the scenario for metrics reset clears counters.
    { // Set up the input and exercise the contract under test.
        var metrics = // Keep the metrics local to the operation that uses it below.
            new EvaluationPipelineMetrics(); // Construct the value used for metrics before invoking its consumers.

        metrics.RecordCacheHit(); // Run RecordCacheHit at this point so subsequent work observes the recorded state.
        metrics.RecordCacheMiss(); // Run RecordCacheMiss at this point so subsequent work observes the recorded state.

        metrics.Reset(); // Prepare state through Reset before consuming it.

        EvaluationPipelineMetricsSnapshot snapshot = // Keep the snapshot local to the operation that uses it below.
            metrics.Snapshot(); // Use the result of Snapshot as the snapshot for subsequent work.

        Assert.Equal(0, snapshot.CacheHitCount); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0, snapshot.CacheMissCount); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0, snapshot.EvaluationCount); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    private sealed class MutableSolution // Keep the fixture inputs and operations supplied by MutableSolution together.
    { // Keep scenario setup and checks for MutableSolution together.
        internal MutableSolution(int value) // Initialize a MutableSolution with the state supplied by its caller.
        { // Establish the initial state of MutableSolution.
            Value = value; // Set the value for later work on this path.
        } // Complete MutableSolution construction after its initialization steps.

        internal int Value { get; set; } // Expose the value through this member.
    } // End the fixture scope for MutableSolution.
} // End the fixture scope for EvaluationPipelineInstrumentationTests.