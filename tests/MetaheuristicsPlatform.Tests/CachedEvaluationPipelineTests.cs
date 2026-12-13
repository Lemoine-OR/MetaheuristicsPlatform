using MetaheuristicsPlatform.Evaluation; // Use shared objective evaluation and result-handling services.
using MetaheuristicsPlatform.Evaluation.Caching;
using MetaheuristicsPlatform.Evaluation.Delegates;
using MetaheuristicsPlatform.Evaluation.Instrumentation;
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
                new DelegateSolutionDecoder<int, MutableSolution>(
                    static (candidate, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        new MutableSolution(candidate)),
                new DelegateSolutionEvaluator<MutableSolution>(
                    (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                    { // Keep the callback's work scoped to the current invocation.
                        Interlocked.Increment(
                            ref evaluations); // Pass the objective-evaluation count to Increment.

                        return solution.Value;
                    }),
                new EvaluationCharacteristics(
                    true, // Supply this fixed value at argument 1 of EvaluationCharacteristics.
                    EvaluationCostHint.Heavy,
                    EvaluationVariabilityHint.Uniform),
                improver: // Set the improver input explicitly for EvaluationPipeline<int, MutableSolution>.
                    new DelegateSolutionImprover<MutableSolution>(
                        static (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        { // Keep the callback's work scoped to the current invocation.
                            solution.Value /= 2;
                            return true;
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
                    static candidate => candidate),
                cache,
                new DelegateEvaluationSnapshotCloner<MutableSolution>(
                    static solution => // Supply a callback that the enclosing operation invokes with its current input.
                        new MutableSolution(
                            solution.Value)));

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
                new DelegateSolutionDecoder<int, MutableSolution>(
                    static (candidate, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        new MutableSolution(candidate)),
                new DelegateSolutionEvaluator<MutableSolution>(
                    (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                    { // Keep the callback's work scoped to the current invocation.
                        Interlocked.Increment(
                            ref evaluations); // Pass the objective-evaluation count to Increment.

                        return solution.Value;
                    }),
                new EvaluationCharacteristics(
                    true, // Supply this fixed value at argument 1 of EvaluationCharacteristics.
                    EvaluationCostHint.Heavy,
                    EvaluationVariabilityHint.Uniform),
                improver: // Set the improver input explicitly for EvaluationPipeline<int, MutableSolution>.
                    new DelegateSolutionImprover<MutableSolution>(
                        static (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        { // Keep the callback's work scoped to the current invocation.
                            solution.Value -= 3;
                            return true;
                        }),
                feedbackMode: // Set the feedback mode input explicitly for EvaluationPipeline<int, MutableSolution>.
                    ImprovementFeedbackMode.Lamarckian,
                feedback: // Set the feedback input explicitly for EvaluationPipeline<int, MutableSolution>.
                    new DelegateLamarckianFeedback<int, MutableSolution>(
                        static (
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
                    static candidate => candidate),
                new ConcurrentEvaluationCache<
                    int,
                    EvaluationCacheEntry<int, MutableSolution>>(),
                new DelegateEvaluationSnapshotCloner<MutableSolution>(
                    static solution => // Supply a callback that the enclosing operation invokes with its current input.
                        new MutableSolution(
                            solution.Value)),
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
                new DelegateSolutionDecoder<int, MutableSolution>(
                    static (candidate, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        new MutableSolution(candidate)),
                new DelegateSolutionEvaluator<MutableSolution>(
                    static (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        solution.Value),
                new EvaluationCharacteristics(false));

        var cached =
            new CachedEvaluationPipeline< // Construct the value used for cached before invoking its consumers.
                int,
                MutableSolution,
                int>(
                inner,
                new DelegateEvaluationCacheKeySelector<int, int>(
                    static candidate => candidate),
                new ConcurrentEvaluationCache<
                    int,
                    EvaluationCacheEntry<int, MutableSolution>>(),
                new DelegateEvaluationSnapshotCloner<MutableSolution>(
                    static solution => // Supply a callback that the enclosing operation invokes with its current input.
                        new MutableSolution(
                            solution.Value)),
                metricsSink:
                    metrics);

        int candidate = 42;

        cached.Evaluate(
            ref candidate, // Supply the candidate solution to the evaluation operation.
            TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        candidate = 42;

        cached.Evaluate(
            ref candidate, // Supply the candidate solution to the evaluation operation.
            TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        EvaluationPipelineMetricsSnapshot snapshot =
            metrics.Snapshot();

        Assert.Equal(1, snapshot.CacheMissCount); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1, snapshot.CacheHitCount); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0.5, snapshot.CacheHitRatio); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void LamarckianCache_RequiresCandidateCloner()
    { // Set up the input and exercise the contract under test.
        var inner =
            new EvaluationPipeline<int, MutableSolution>( // Construct the value used for inner before invoking its consumers.
                new DelegateSolutionDecoder<int, MutableSolution>(
                    static (candidate, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        new MutableSolution(candidate)),
                new DelegateSolutionEvaluator<MutableSolution>(
                    static (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        solution.Value),
                new EvaluationCharacteristics(false),
                improver: // Set the improver input explicitly for EvaluationPipeline<int, MutableSolution>.
                    new DelegateSolutionImprover<MutableSolution>(
                        static (_, _) => false),
                feedbackMode: // Set the feedback mode input explicitly for EvaluationPipeline<int, MutableSolution>.
                    ImprovementFeedbackMode.Lamarckian,
                feedback: // Set the feedback input explicitly for EvaluationPipeline<int, MutableSolution>.
                    new DelegateLamarckianFeedback<int, MutableSolution>(
                        static (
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
                        static candidate => candidate),
                    new ConcurrentEvaluationCache<
                        int,
                        EvaluationCacheEntry<int, MutableSolution>>(),
                    new DelegateEvaluationSnapshotCloner<MutableSolution>(
                        static solution => // Supply a callback that the enclosing operation invokes with its current input.
                            new MutableSolution(
                                solution.Value))));
    } // End the scenario after all assertions have been evaluated.

    private sealed class MutableSolution
    { // Keep scenario setup and checks for MutableSolution together.
        internal MutableSolution(int value)
        { // Establish the initial state of MutableSolution.
            Value = value;
        } // Complete MutableSolution construction after its initialization steps.

        internal int Value { get; set; }
    } // End the fixture scope for MutableSolution.
} // End the fixture scope for CachedEvaluationPipelineTests.