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
            new EvaluationPipeline<int, MutableSolution>(
                new DelegateSolutionDecoder<int, MutableSolution>(
                    static (candidate, _) =>
                        new MutableSolution(candidate)),
                new DelegateSolutionEvaluator<MutableSolution>(
                    (solution, _) =>
                    { // Keep the callback's work scoped to the current invocation.
                        Interlocked.Increment(
                            ref evaluations); // Pass the objective-evaluation count to Increment.

                        return solution.Value;
                    }),
                new EvaluationCharacteristics(
                    true,
                    EvaluationCostHint.Heavy,
                    EvaluationVariabilityHint.Uniform),
                improver:
                    new DelegateSolutionImprover<MutableSolution>(
                        static (solution, _) =>
                        { // Keep the callback's work scoped to the current invocation.
                            solution.Value /= 2;
                            return true;
                        }),
                feedbackMode:
                    ImprovementFeedbackMode.Baldwinian);

        var cache =
            new ConcurrentEvaluationCache<
                int,
                EvaluationCacheEntry<int, MutableSolution>>();

        var cached =
            new CachedEvaluationPipeline<
                int,
                MutableSolution,
                int>(
                inner,
                new DelegateEvaluationCacheKeySelector<int, int>(
                    static candidate => candidate),
                cache,
                new DelegateEvaluationSnapshotCloner<MutableSolution>(
                    static solution =>
                        new MutableSolution(
                            solution.Value)));

        int firstCandidate = 10;

        EvaluationPipelineResult<MutableSolution> first =
            cached.Evaluate(
                ref firstCandidate,
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        first.Solution.Value = 999;

        int secondCandidate = 10;

        EvaluationPipelineResult<MutableSolution> second =
            cached.Evaluate(
                ref secondCandidate,
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(1, evaluations);
        Assert.Equal(5.0, second.Fitness);
        Assert.Equal(5, second.Solution.Value);
        Assert.NotSame(
            first.Solution,
            second.Solution);
        Assert.Equal(10, secondCandidate);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void LamarckianCache_HitReplaysCandidateFeedback()
    { // Set up the input and exercise the contract under test.
        int evaluations = 0; // Start local evaluation accounting before this operation makes any objective calls.

        var inner =
            new EvaluationPipeline<int, MutableSolution>(
                new DelegateSolutionDecoder<int, MutableSolution>(
                    static (candidate, _) =>
                        new MutableSolution(candidate)),
                new DelegateSolutionEvaluator<MutableSolution>(
                    (solution, _) =>
                    { // Keep the callback's work scoped to the current invocation.
                        Interlocked.Increment(
                            ref evaluations); // Pass the objective-evaluation count to Increment.

                        return solution.Value;
                    }),
                new EvaluationCharacteristics(
                    true,
                    EvaluationCostHint.Heavy,
                    EvaluationVariabilityHint.Uniform),
                improver:
                    new DelegateSolutionImprover<MutableSolution>(
                        static (solution, _) =>
                        { // Keep the callback's work scoped to the current invocation.
                            solution.Value -= 3;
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
                        }));

        var cached =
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
                    static solution =>
                        new MutableSolution(
                            solution.Value)),
                new ImmutableEvaluationSnapshotCloner<int>());

        int firstCandidate = 10;

        cached.Evaluate(
            ref firstCandidate,
            TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(7, firstCandidate);

        int secondCandidate = 10;

        EvaluationPipelineResult<MutableSolution> second =
            cached.Evaluate(
                ref secondCandidate,
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(1, evaluations);
        Assert.Equal(7, secondCandidate);
        Assert.Equal(7.0, second.Fitness);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CacheMetrics_DistinguishMissAndHit()
    { // Set up the input and exercise the contract under test.
        var metrics =
            new EvaluationPipelineMetrics();

        var inner =
            new EvaluationPipeline<int, MutableSolution>(
                new DelegateSolutionDecoder<int, MutableSolution>(
                    static (candidate, _) =>
                        new MutableSolution(candidate)),
                new DelegateSolutionEvaluator<MutableSolution>(
                    static (solution, _) =>
                        solution.Value),
                new EvaluationCharacteristics(false));

        var cached =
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
                    static solution =>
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

        Assert.Equal(1, snapshot.CacheMissCount);
        Assert.Equal(1, snapshot.CacheHitCount);
        Assert.Equal(0.5, snapshot.CacheHitRatio);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void LamarckianCache_RequiresCandidateCloner()
    { // Set up the input and exercise the contract under test.
        var inner =
            new EvaluationPipeline<int, MutableSolution>(
                new DelegateSolutionDecoder<int, MutableSolution>(
                    static (candidate, _) =>
                        new MutableSolution(candidate)),
                new DelegateSolutionEvaluator<MutableSolution>(
                    static (solution, _) =>
                        solution.Value),
                new EvaluationCharacteristics(false),
                improver:
                    new DelegateSolutionImprover<MutableSolution>(
                        static (_, _) => false),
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
                        }));

        Assert.Throws<ArgumentException>(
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
                        static solution =>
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