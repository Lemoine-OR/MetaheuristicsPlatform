using MetaheuristicsPlatform.Evaluation; // Use shared objective evaluation and result-handling services.
using MetaheuristicsPlatform.Evaluation.Caching; // Bring the MetaheuristicsPlatform.Evaluation.Caching contracts into scope for this file.
using MetaheuristicsPlatform.Evaluation.Delegates; // Bring the MetaheuristicsPlatform.Evaluation.Delegates contracts into scope for this file.
using MetaheuristicsPlatform.Evaluation.Instrumentation; // Bring the MetaheuristicsPlatform.Evaluation.Instrumentation contracts into scope for this file.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class CachedEvaluationPipelineTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for CachedEvaluationPipelineTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void BaldwinianCache_HitDoesNotAliasCachedSolution() // Verify the scenario for baldwinian cache hit does not alias cached solution.
    { // Set up the input and exercise the contract under test.
        int evaluations = 0; // Start local evaluation accounting before this operation makes any objective calls.

        var inner = // Keep the inner local to the operation that uses it below.
            new EvaluationPipeline<int, MutableSolution>( // Construct the value used for inner before invoking its consumers.
                new DelegateSolutionDecoder<int, MutableSolution>( // Construct the value consumed as input 1 to EvaluationPipeline<int, MutableSolution>.
                    static (candidate, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        new MutableSolution(candidate)), // Wrap the candidate in the mutable fixture representation before passing it on.
                new DelegateSolutionEvaluator<MutableSolution>( // Construct the value consumed as input 2 to EvaluationPipeline<int, MutableSolution>.
                    (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                    { // Keep the callback's work scoped to the current invocation.
                        Interlocked.Increment( // Account for this event atomically across concurrent workers.
                            ref evaluations); // Pass the objective-evaluation count to Increment.

                        return solution.Value; // Expose the resulting value to the caller.
                    }), // Finish the fixture input before running or checking the operation.
                new EvaluationCharacteristics( // Construct the value consumed as input 3 to EvaluationPipeline<int, MutableSolution>.
                    true, // Supply this fixed value at argument 1 of EvaluationCharacteristics.
                    EvaluationCostHint.Heavy, // Read the heavy value for EvaluationCharacteristics.
                    EvaluationVariabilityHint.Uniform), // Read the uniform value for EvaluationCharacteristics.
                improver: // Set the improver input explicitly for EvaluationPipeline<int, MutableSolution>.
                    new DelegateSolutionImprover<MutableSolution>( // Construct the DelegateSolutionImprover<MutableSolution> value consumed at this point.
                        static (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        { // Keep the callback's work scoped to the current invocation.
                            solution.Value /= 2; // Normalize the value by this divisor.
                            return true; // Report the affirmative outcome for this path.
                        }), // Finish the fixture input before running or checking the operation.
                feedbackMode: // Set the feedback mode input explicitly for EvaluationPipeline<int, MutableSolution>.
                    ImprovementFeedbackMode.Baldwinian); // Finish establishing the local inner before using it below.

        var cache = // Keep the cache local to the operation that uses it below.
            new ConcurrentEvaluationCache< // Construct the value used for cache before invoking its consumers.
                int, // Bind ConcurrentEvaluationCache's generic slot 1 to int.
                EvaluationCacheEntry<int, MutableSolution>>(); // Bind ConcurrentEvaluationCache's generic slot 2 to EvaluationCacheEntry<int, MutableSolution>.

        var cached = // Keep the cached local to the operation that uses it below.
            new CachedEvaluationPipeline< // Construct the value used for cached before invoking its consumers.
                int, // Bind CachedEvaluationPipeline's generic slot 1 to int.
                MutableSolution, // Bind CachedEvaluationPipeline's generic slot 2 to MutableSolution.
                int>( // Bind CachedEvaluationPipeline's generic slot 3 to int.
                inner, // Pass the underlying evaluator whose calls the fixture measures.
                new DelegateEvaluationCacheKeySelector<int, int>( // Construct the value consumed as argument 2.
                    static candidate => candidate), // Provide the callback that supplies this argument's behavior when invoked.
                cache, // Pass the cache whose reuse the test is checking.
                new DelegateEvaluationSnapshotCloner<MutableSolution>( // Construct the value consumed as argument 4.
                    static solution => // Supply a callback that the enclosing operation invokes with its current input.
                        new MutableSolution( // Construct the MutableSolution value consumed at this point.
                            solution.Value))); // Read the value value for MutableSolution.

        int firstCandidate = 10; // Keep the first candidate local to the operation that uses it below.

        EvaluationPipelineResult<MutableSolution> first = // Keep the first local to the operation that uses it below.
            cached.Evaluate( // Compute first from the inputs supplied in the following call.
                ref firstCandidate, // Allow Evaluate to update firstCandidate in the caller's storage.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        first.Solution.Value = 999; // Update the value on the existing instance.

        int secondCandidate = 10; // Keep the second candidate local to the operation that uses it below.

        EvaluationPipelineResult<MutableSolution> second = // Keep the second local to the operation that uses it below.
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
    public void LamarckianCache_HitReplaysCandidateFeedback() // Verify the scenario for lamarckian cache hit replays candidate feedback.
    { // Set up the input and exercise the contract under test.
        int evaluations = 0; // Start local evaluation accounting before this operation makes any objective calls.

        var inner = // Keep the inner local to the operation that uses it below.
            new EvaluationPipeline<int, MutableSolution>( // Construct the value used for inner before invoking its consumers.
                new DelegateSolutionDecoder<int, MutableSolution>( // Construct the value consumed as input 1 to EvaluationPipeline<int, MutableSolution>.
                    static (candidate, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        new MutableSolution(candidate)), // Wrap the candidate in the mutable fixture representation before passing it on.
                new DelegateSolutionEvaluator<MutableSolution>( // Construct the value consumed as input 2 to EvaluationPipeline<int, MutableSolution>.
                    (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                    { // Keep the callback's work scoped to the current invocation.
                        Interlocked.Increment( // Account for this event atomically across concurrent workers.
                            ref evaluations); // Pass the objective-evaluation count to Increment.

                        return solution.Value; // Expose the resulting value to the caller.
                    }), // Finish the fixture input before running or checking the operation.
                new EvaluationCharacteristics( // Construct the value consumed as input 3 to EvaluationPipeline<int, MutableSolution>.
                    true, // Supply this fixed value at argument 1 of EvaluationCharacteristics.
                    EvaluationCostHint.Heavy, // Read the heavy value for EvaluationCharacteristics.
                    EvaluationVariabilityHint.Uniform), // Read the uniform value for EvaluationCharacteristics.
                improver: // Set the improver input explicitly for EvaluationPipeline<int, MutableSolution>.
                    new DelegateSolutionImprover<MutableSolution>( // Construct the DelegateSolutionImprover<MutableSolution> value consumed at this point.
                        static (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        { // Keep the callback's work scoped to the current invocation.
                            solution.Value -= 3; // Store the updated value for later work in this operation.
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
                        })); // Finish establishing the local inner before using it below.

        var cached = // Keep the cached local to the operation that uses it below.
            new CachedEvaluationPipeline< // Construct the value used for cached before invoking its consumers.
                int, // Bind CachedEvaluationPipeline's generic slot 1 to int.
                MutableSolution, // Bind CachedEvaluationPipeline's generic slot 2 to MutableSolution.
                int>( // Bind CachedEvaluationPipeline's generic slot 3 to int.
                inner, // Pass the underlying evaluator whose calls the fixture measures.
                new DelegateEvaluationCacheKeySelector<int, int>( // Construct the value consumed as argument 2.
                    static candidate => candidate), // Provide the callback that supplies this argument's behavior when invoked.
                new ConcurrentEvaluationCache< // Construct the value consumed as argument 3.
                    int, // Bind ConcurrentEvaluationCache's generic slot 1 to int.
                    EvaluationCacheEntry<int, MutableSolution>>(), // Bind ConcurrentEvaluationCache's generic slot 2 to EvaluationCacheEntry<int, MutableSolution>.
                new DelegateEvaluationSnapshotCloner<MutableSolution>( // Construct the value consumed as argument 4.
                    static solution => // Supply a callback that the enclosing operation invokes with its current input.
                        new MutableSolution( // Construct the MutableSolution value consumed at this point.
                            solution.Value)), // Read the value value for MutableSolution.
                new ImmutableEvaluationSnapshotCloner<int>()); // Construct the value consumed as argument 5.

        int firstCandidate = 10; // Keep the first candidate local to the operation that uses it below.

        cached.Evaluate( // Evaluate this input using the supplied objective contract.
            ref firstCandidate, // Allow Evaluate to update firstCandidate in the caller's storage.
            TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(7, firstCandidate); // Compare the observed result with the fixture's expectation.

        int secondCandidate = 10; // Keep the second candidate local to the operation that uses it below.

        EvaluationPipelineResult<MutableSolution> second = // Keep the second local to the operation that uses it below.
            cached.Evaluate( // Compute second from the inputs supplied in the following call.
                ref secondCandidate, // Allow Evaluate to update secondCandidate in the caller's storage.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(1, evaluations); // Compare the observed result with the fixture's expectation.
        Assert.Equal(7, secondCandidate); // Compare the observed result with the fixture's expectation.
        Assert.Equal(7.0, second.Fitness); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CacheMetrics_DistinguishMissAndHit() // Verify the scenario for cache metrics distinguish miss and hit.
    { // Set up the input and exercise the contract under test.
        var metrics = // Keep the metrics local to the operation that uses it below.
            new EvaluationPipelineMetrics(); // Construct the value used for metrics before invoking its consumers.

        var inner = // Keep the inner local to the operation that uses it below.
            new EvaluationPipeline<int, MutableSolution>( // Construct the value used for inner before invoking its consumers.
                new DelegateSolutionDecoder<int, MutableSolution>( // Construct the value consumed as input 1 to EvaluationPipeline<int, MutableSolution>.
                    static (candidate, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        new MutableSolution(candidate)), // Wrap the candidate in the mutable fixture representation before passing it on.
                new DelegateSolutionEvaluator<MutableSolution>( // Construct the value consumed as input 2 to EvaluationPipeline<int, MutableSolution>.
                    static (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        solution.Value), // Supply the EvaluationPipeline<int, MutableSolution> instance constructed for this argument.
                new EvaluationCharacteristics(false)); // Construct the value consumed as input 3 to EvaluationPipeline<int, MutableSolution>.

        var cached = // Keep the cached local to the operation that uses it below.
            new CachedEvaluationPipeline< // Construct the value used for cached before invoking its consumers.
                int, // Bind CachedEvaluationPipeline's generic slot 1 to int.
                MutableSolution, // Bind CachedEvaluationPipeline's generic slot 2 to MutableSolution.
                int>( // Bind CachedEvaluationPipeline's generic slot 3 to int.
                inner, // Pass the underlying evaluator whose calls the fixture measures.
                new DelegateEvaluationCacheKeySelector<int, int>( // Construct the value consumed as argument 2.
                    static candidate => candidate), // Provide the callback that supplies this argument's behavior when invoked.
                new ConcurrentEvaluationCache< // Construct the value consumed as argument 3.
                    int, // Bind ConcurrentEvaluationCache's generic slot 1 to int.
                    EvaluationCacheEntry<int, MutableSolution>>(), // Bind ConcurrentEvaluationCache's generic slot 2 to EvaluationCacheEntry<int, MutableSolution>.
                new DelegateEvaluationSnapshotCloner<MutableSolution>( // Construct the value consumed as argument 4.
                    static solution => // Supply a callback that the enclosing operation invokes with its current input.
                        new MutableSolution( // Construct the MutableSolution value consumed at this point.
                            solution.Value)), // Read the value value for MutableSolution.
                metricsSink: // Attach the collector used to verify evaluation and cache metrics.
                    metrics); // Finish establishing the local cached before using it below.

        int candidate = 42; // Keep the candidate local to the operation that uses it below.

        cached.Evaluate( // Evaluate this input using the supplied objective contract.
            ref candidate, // Supply the candidate solution to the evaluation operation.
            TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        candidate = 42; // Set the candidate for later work on this path.

        cached.Evaluate( // Evaluate this input using the supplied objective contract.
            ref candidate, // Supply the candidate solution to the evaluation operation.
            TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        EvaluationPipelineMetricsSnapshot snapshot = // Keep the snapshot local to the operation that uses it below.
            metrics.Snapshot(); // Use the result of Snapshot as the snapshot for subsequent work.

        Assert.Equal(1, snapshot.CacheMissCount); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1, snapshot.CacheHitCount); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0.5, snapshot.CacheHitRatio); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void LamarckianCache_RequiresCandidateCloner() // Verify the scenario for lamarckian cache requires candidate cloner.
    { // Set up the input and exercise the contract under test.
        var inner = // Keep the inner local to the operation that uses it below.
            new EvaluationPipeline<int, MutableSolution>( // Construct the value used for inner before invoking its consumers.
                new DelegateSolutionDecoder<int, MutableSolution>( // Construct the value consumed as input 1 to EvaluationPipeline<int, MutableSolution>.
                    static (candidate, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        new MutableSolution(candidate)), // Wrap the candidate in the mutable fixture representation before passing it on.
                new DelegateSolutionEvaluator<MutableSolution>( // Construct the value consumed as input 2 to EvaluationPipeline<int, MutableSolution>.
                    static (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        solution.Value), // Supply the EvaluationPipeline<int, MutableSolution> instance constructed for this argument.
                new EvaluationCharacteristics(false), // Construct the value consumed as input 3 to EvaluationPipeline<int, MutableSolution>.
                improver: // Set the improver input explicitly for EvaluationPipeline<int, MutableSolution>.
                    new DelegateSolutionImprover<MutableSolution>( // Construct the DelegateSolutionImprover<MutableSolution> value consumed at this point.
                        static (_, _) => false), // Provide the callback that supplies this argument's behavior when invoked.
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
                        })); // Finish establishing the local inner before using it below.

        Assert.Throws<ArgumentException>( // Check how the operation rejects this invalid input or state.
            () => // Defer the invalid call until the assertion can observe its exception.
                new CachedEvaluationPipeline< // Supply the type arguments used by CachedEvaluationPipeline.
                    int, // Bind CachedEvaluationPipeline's generic slot 1 to int.
                    MutableSolution, // Bind CachedEvaluationPipeline's generic slot 2 to MutableSolution.
                    int>( // Bind CachedEvaluationPipeline's generic slot 3 to int.
                    inner, // Pass the underlying evaluator whose calls the fixture measures.
                    new DelegateEvaluationCacheKeySelector<int, int>( // Construct the value consumed as argument 2.
                        static candidate => candidate), // Provide the callback that supplies this argument's behavior when invoked.
                    new ConcurrentEvaluationCache< // Construct the value consumed as argument 3.
                        int, // Bind ConcurrentEvaluationCache's generic slot 1 to int.
                        EvaluationCacheEntry<int, MutableSolution>>(), // Bind ConcurrentEvaluationCache's generic slot 2 to EvaluationCacheEntry<int, MutableSolution>.
                    new DelegateEvaluationSnapshotCloner<MutableSolution>( // Construct the value consumed as argument 4.
                        static solution => // Supply a callback that the enclosing operation invokes with its current input.
                            new MutableSolution( // Construct the MutableSolution value consumed at this point.
                                solution.Value)))); // Read the value value for MutableSolution.
    } // End the scenario after all assertions have been evaluated.

    private sealed class MutableSolution // Keep the fixture inputs and operations supplied by MutableSolution together.
    { // Keep scenario setup and checks for MutableSolution together.
        internal MutableSolution(int value) // Initialize a MutableSolution with the state supplied by its caller.
        { // Establish the initial state of MutableSolution.
            Value = value; // Set the value for later work on this path.
        } // Complete MutableSolution construction after its initialization steps.

        internal int Value { get; set; } // Expose the value through this member.
    } // End the fixture scope for MutableSolution.
} // End the fixture scope for CachedEvaluationPipelineTests.