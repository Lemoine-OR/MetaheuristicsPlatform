using MetaheuristicsPlatform.Evaluation; // Use shared objective evaluation and result-handling services.
using MetaheuristicsPlatform.Evaluation.Caching; // Bring the MetaheuristicsPlatform.Evaluation.Caching contracts into scope for this file.
using MetaheuristicsPlatform.Evaluation.Delegates; // Bring the MetaheuristicsPlatform.Evaluation.Delegates contracts into scope for this file.
using MetaheuristicsPlatform.Evaluation.Instrumentation; // Bring the MetaheuristicsPlatform.Evaluation.Instrumentation contracts into scope for this file.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class CachedEvaluationPipelineTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for CachedEvaluationPipelineTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void BaldwinianCache_HitDoesNotAliasCachedSolution()
    { // Set up the input and exercise the contract under test.
        int evaluations = 0; // Start local evaluation accounting before this operation makes any objective calls.

        var inner =
            new EvaluationPipeline<int, MutableSolution>( // Construct the value used for inner before invoking its consumers.
                new DelegateSolutionDecoder<int, MutableSolution>( // Construct the value consumed as input 1 to EvaluationPipeline<int, MutableSolution>.
                    static (candidate, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        new MutableSolution(candidate)),
                new DelegateSolutionEvaluator<MutableSolution>( // Construct the value consumed as input 2 to EvaluationPipeline<int, MutableSolution>.
                    (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                    { // Keep the callback's work scoped to the current invocation.
                        Interlocked.Increment(
                            ref evaluations); // Pass the objective-evaluation count to Increment.

                        return solution.Value; // Expose the resulting value to the caller.
                    }),
                new EvaluationCharacteristics( // Construct the value consumed as input 3 to EvaluationPipeline<int, MutableSolution>.
                    true, // Supply this fixed value at argument 1 of EvaluationCharacteristics.
                    EvaluationCostHint.Heavy, // Read the heavy value for EvaluationCharacteristics.
                    EvaluationVariabilityHint.Uniform), // Read the uniform value for EvaluationCharacteristics.
                improver: // Set the improver input explicitly for EvaluationPipeline<int, MutableSolution>.
                    new DelegateSolutionImprover<MutableSolution>(
                        static (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        { // Keep the callback's work scoped to the current invocation.
                            solution.Value /= 2; // Normalize the value by this divisor.
                            return true; // Report the affirmative outcome for this path.
                        }),
                feedbackMode: // Set the feedback mode input explicitly for EvaluationPipeline<int, MutableSolution>.
                    ImprovementFeedbackMode.Baldwinian);

        var cache =
            new ConcurrentEvaluationCache< // Construct the value used for cache before invoking its consumers.
                int,
                EvaluationCacheEntry<int, MutableSolution>>();

        var cached =
            new CachedEvaluationPipeline< // Construct the value used for cached before invoking its consumers.
                int,
                MutableSolution,
                int>(
                inner,
                new DelegateEvaluationCacheKeySelector<int, int>(
                    static candidate => candidate), // Provide the callback that supplies this argument's behavior when invoked.
                cache,
                new DelegateEvaluationSnapshotCloner<MutableSolution>(
                    static solution => // Supply a callback that the enclosing operation invokes with its current input.
                        new MutableSolution(
                            solution.Value))); // Read the value value for MutableSolution.

        int firstCandidate = 10;

        EvaluationPipelineResult<MutableSolution> first =
            cached.Evaluate( // Compute first from the inputs supplied in the following call.
                ref firstCandidate, // Allow Evaluate to update firstCandidate in the caller's storage.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        first.Solution.Value = 999; // Update the value on the existing instance.

        int secondCandidate = 10;

        EvaluationPipelineResult<MutableSolution> second =
            cached.Evaluate( // Compute second from the inputs supplied in the following call.
                ref secondCandidate, // Allow Evaluate to update secondCandidate in the caller's storage.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(1, evaluations); // Compare the observed result with the fixture's expectation.
        Assert.Equal(5.0, second.Fitness); // Compare the observed result with the fixture's expectation.
        Assert.Equal(5, second.Solution.Value); // Compare the observed result with the fixture's expectation.
        Assert.NotSame( // Verify that the result is a separate instance.
            first.Solution, // Use first's solution as an input to NotSame.
            second.Solution); // Use second's solution as an input to NotSame.
        Assert.Equal(10, secondCandidate); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void LamarckianCache_HitReplaysCandidateFeedback()
    { // Set up the input and exercise the contract under test.
        int evaluations = 0; // Start local evaluation accounting before this operation makes any objective calls.

        var inner =
            new EvaluationPipeline<int, MutableSolution>( // Construct the value used for inner before invoking its consumers.
                new DelegateSolutionDecoder<int, MutableSolution>( // Construct the value consumed as input 1 to EvaluationPipeline<int, MutableSolution>.
                    static (candidate, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        new MutableSolution(candidate)),
                new DelegateSolutionEvaluator<MutableSolution>( // Construct the value consumed as input 2 to EvaluationPipeline<int, MutableSolution>.
                    (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                    { // Keep the callback's work scoped to the current invocation.
                        Interlocked.Increment(
                            ref evaluations); // Pass the objective-evaluation count to Increment.

                        return solution.Value; // Expose the resulting value to the caller.
                    }),
                new EvaluationCharacteristics( // Construct the value consumed as input 3 to EvaluationPipeline<int, MutableSolution>.
                    true, // Supply this fixed value at argument 1 of EvaluationCharacteristics.
                    EvaluationCostHint.Heavy, // Read the heavy value for EvaluationCharacteristics.
                    EvaluationVariabilityHint.Uniform), // Read the uniform value for EvaluationCharacteristics.
                improver: // Set the improver input explicitly for EvaluationPipeline<int, MutableSolution>.
                    new DelegateSolutionImprover<MutableSolution>(
                        static (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        { // Keep the callback's work scoped to the current invocation.
                            solution.Value -= 3;
                            return true; // Report the affirmative outcome for this path.
                        }),
                feedbackMode: // Set the feedback mode input explicitly for EvaluationPipeline<int, MutableSolution>.
                    ImprovementFeedbackMode.Lamarckian,
                feedback: // Set the feedback input explicitly for EvaluationPipeline<int, MutableSolution>.
                    new DelegateLamarckianFeedback<int, MutableSolution>(
                        static ( // Provide the callback that supplies this argument's behavior when invoked.
                            MutableSolution solution, // Use the solution representation supplied by the caller.
                            ref int candidate, // Allow this operation to update the candidate solution in the caller.
                            CancellationToken _) => // Receive the cancellation signal owned by the caller.
                        { // Keep the callback's work scoped to the current invocation.
                            candidate = // Update the candidate solution for the current search step.
                                solution.Value;
                        }));

        var cached =
            new CachedEvaluationPipeline< // Construct the value used for cached before invoking its consumers.
                int,
                MutableSolution,
                int>(
                inner,
                new DelegateEvaluationCacheKeySelector<int, int>(
                    static candidate => candidate), // Provide the callback that supplies this argument's behavior when invoked.
                new ConcurrentEvaluationCache<
                    int,
                    EvaluationCacheEntry<int, MutableSolution>>(),
                new DelegateEvaluationSnapshotCloner<MutableSolution>(
                    static solution => // Supply a callback that the enclosing operation invokes with its current input.
                        new MutableSolution(
                            solution.Value)), // Read the value value for MutableSolution.
                new ImmutableEvaluationSnapshotCloner<int>());

        int firstCandidate = 10;

        cached.Evaluate(
            ref firstCandidate, // Allow Evaluate to update firstCandidate in the caller's storage.
            TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(7, firstCandidate); // Compare the observed result with the fixture's expectation.

        int secondCandidate = 10;

        EvaluationPipelineResult<MutableSolution> second =
            cached.Evaluate( // Compute second from the inputs supplied in the following call.
                ref secondCandidate, // Allow Evaluate to update secondCandidate in the caller's storage.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(1, evaluations); // Compare the observed result with the fixture's expectation.
        Assert.Equal(7, secondCandidate); // Compare the observed result with the fixture's expectation.
        Assert.Equal(7.0, second.Fitness); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CacheMetrics_DistinguishMissAndHit()
    { // Set up the input and exercise the contract under test.
        var metrics =
            new EvaluationPipelineMetrics(); // Construct the value used for metrics before invoking its consumers.

        var inner =
            new EvaluationPipeline<int, MutableSolution>( // Construct the value used for inner before invoking its consumers.
                new DelegateSolutionDecoder<int, MutableSolution>( // Construct the value consumed as input 1 to EvaluationPipeline<int, MutableSolution>.
                    static (candidate, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        new MutableSolution(candidate)),
                new DelegateSolutionEvaluator<MutableSolution>( // Construct the value consumed as input 2 to EvaluationPipeline<int, MutableSolution>.
                    static (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        solution.Value),
                new EvaluationCharacteristics(false)); // Construct the value consumed as input 3 to EvaluationPipeline<int, MutableSolution>.

        var cached =
            new CachedEvaluationPipeline< // Construct the value used for cached before invoking its consumers.
                int,
                MutableSolution,
                int>(
                inner,
                new DelegateEvaluationCacheKeySelector<int, int>(
                    static candidate => candidate), // Provide the callback that supplies this argument's behavior when invoked.
                new ConcurrentEvaluationCache<
                    int,
                    EvaluationCacheEntry<int, MutableSolution>>(),
                new DelegateEvaluationSnapshotCloner<MutableSolution>(
                    static solution => // Supply a callback that the enclosing operation invokes with its current input.
                        new MutableSolution(
                            solution.Value)), // Read the value value for MutableSolution.
                metricsSink:
                    metrics);

        int candidate = 42;

        cached.Evaluate(
            ref candidate, // Supply the candidate solution to the evaluation operation.
            TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        candidate = 42; // Set the candidate for later work on this path.

        cached.Evaluate(
            ref candidate, // Supply the candidate solution to the evaluation operation.
            TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        EvaluationPipelineMetricsSnapshot snapshot =
            metrics.Snapshot(); // Use the result of Snapshot as the snapshot for subsequent work.

        Assert.Equal(1, snapshot.CacheMissCount); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1, snapshot.CacheHitCount); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0.5, snapshot.CacheHitRatio); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void LamarckianCache_RequiresCandidateCloner()
    { // Set up the input and exercise the contract under test.
        var inner =
            new EvaluationPipeline<int, MutableSolution>( // Construct the value used for inner before invoking its consumers.
                new DelegateSolutionDecoder<int, MutableSolution>( // Construct the value consumed as input 1 to EvaluationPipeline<int, MutableSolution>.
                    static (candidate, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        new MutableSolution(candidate)),
                new DelegateSolutionEvaluator<MutableSolution>( // Construct the value consumed as input 2 to EvaluationPipeline<int, MutableSolution>.
                    static (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        solution.Value),
                new EvaluationCharacteristics(false), // Construct the value consumed as input 3 to EvaluationPipeline<int, MutableSolution>.
                improver: // Set the improver input explicitly for EvaluationPipeline<int, MutableSolution>.
                    new DelegateSolutionImprover<MutableSolution>(
                        static (_, _) => false), // Provide the callback that supplies this argument's behavior when invoked.
                feedbackMode: // Set the feedback mode input explicitly for EvaluationPipeline<int, MutableSolution>.
                    ImprovementFeedbackMode.Lamarckian,
                feedback: // Set the feedback input explicitly for EvaluationPipeline<int, MutableSolution>.
                    new DelegateLamarckianFeedback<int, MutableSolution>(
                        static ( // Provide the callback that supplies this argument's behavior when invoked.
                            MutableSolution solution, // Use the solution representation supplied by the caller.
                            ref int candidate, // Allow this operation to update the candidate solution in the caller.
                            CancellationToken _) => // Receive the cancellation signal owned by the caller.
                        { // Keep the callback's work scoped to the current invocation.
                            candidate = // Update the candidate solution for the current search step.
                                solution.Value;
                        }));

        Assert.Throws<ArgumentException>( // Check how the operation rejects this invalid input or state.
            () => // Defer the invalid call until the assertion can observe its exception.
                new CachedEvaluationPipeline<
                    int,
                    MutableSolution,
                    int>(
                    inner,
                    new DelegateEvaluationCacheKeySelector<int, int>(
                        static candidate => candidate), // Provide the callback that supplies this argument's behavior when invoked.
                    new ConcurrentEvaluationCache<
                        int,
                        EvaluationCacheEntry<int, MutableSolution>>(),
                    new DelegateEvaluationSnapshotCloner<MutableSolution>(
                        static solution => // Supply a callback that the enclosing operation invokes with its current input.
                            new MutableSolution(
                                solution.Value)))); // Read the value value for MutableSolution.
    } // End the scenario after all assertions have been evaluated.

    private sealed class MutableSolution
    { // Keep scenario setup and checks for MutableSolution together.
        internal MutableSolution(int value)
        { // Establish the initial state of MutableSolution.
            Value = value; // Set the value for later work on this path.
        } // Complete MutableSolution construction after its initialization steps.

        internal int Value { get; set; }
    } // End the fixture scope for MutableSolution.
} // End the fixture scope for CachedEvaluationPipelineTests.