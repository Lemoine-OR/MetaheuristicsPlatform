using MetaheuristicsPlatform.Evaluation.Caching;

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ConcurrentEvaluationCacheTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for ConcurrentEvaluationCacheTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public async Task ConcurrentDuplicateKeys_EvaluateFactoryOnce()
    { // Set up the input and exercise the contract under test.
        var cache =
            new ConcurrentEvaluationCache<int, int>(); // Construct the value used for cache before invoking its consumers.

        int factoryCalls = 0;

        Task<int>[] tasks =
            Enumerable.Range(0, 32)
                .Select(
                    _ =>
                        Task.Run(
                            () =>
                                cache.GetOrAdd(
                                    7,
                                    _ =>
                                    { // Keep the callback's work scoped to the current invocation.
                                        Interlocked.Increment(
                                            ref factoryCalls); // Allow Increment to update factoryCalls in the caller's storage.

                                        Thread.Sleep(10);

                                        return 49;
                                    }).Value))
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        int[] values =
            await Task.WhenAll(tasks);

        Assert.All( // Apply the property being tested to every returned element.
            values, // Pass the coordinate values to All.
            static value =>
                Assert.Equal(49, value));

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1, // Supply the expected value from the fixture's contract.
            factoryCalls); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1, // Supply the expected value from the fixture's contract.
            cache.Count); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FaultedFactory_DoesNotPoisonCache()
    { // Set up the input and exercise the contract under test.
        var cache =
            new ConcurrentEvaluationCache<int, int>(); // Construct the value used for cache before invoking its consumers.

        Assert.Throws<InvalidOperationException>(
            () => // Defer the invalid call until the assertion can observe its exception.
                cache.GetOrAdd(
                    1,
                    static _ =>
                        throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                            "Transient failure")));

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0, // Supply the expected value from the fixture's contract.
            cache.Count); // Read the observed result to compare against the expectation.

        EvaluationCacheLookup<int> retry =
            cache.GetOrAdd( // Compute retry from the inputs supplied in the following call.
                1,
                static _ => 10);

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            retry.IsHit);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            10, // Supply the expected value from the fixture's contract.
            retry.Value); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CanceledFactory_AllowsRetryForSameKey()
    { // Set up the input and exercise the contract under test.
        var cache = new ConcurrentEvaluationCache<int, int>();
        var cancellationToken = new CancellationToken(canceled: true);

        Assert.Throws<OperationCanceledException>(
            () => cache.GetOrAdd( // Defer the invalid call until the assertion can observe its exception.
                1,
                _ =>
                { // Keep the callback's work scoped to the current invocation.
                    cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
                    return 0;
                }));
        Assert.Equal(0, cache.Count);

        EvaluationCacheLookup<int> retry = cache.GetOrAdd(1, static _ => 10);

        Assert.False(retry.IsHit);
        Assert.Equal(10, retry.Value);
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for ConcurrentEvaluationCacheTests.