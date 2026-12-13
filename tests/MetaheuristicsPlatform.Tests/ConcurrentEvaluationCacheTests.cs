using MetaheuristicsPlatform.Evaluation.Caching;

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ConcurrentEvaluationCacheTests
{ // Keep scenario setup and checks for ConcurrentEvaluationCacheTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public async Task ConcurrentDuplicateKeys_EvaluateFactoryOnce()
    { // Set up the input and exercise the contract under test.
        var cache =
            new ConcurrentEvaluationCache<int, int>();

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
                                    {
                                        Interlocked.Increment(
                                            ref factoryCalls);

                                        Thread.Sleep(10);

                                        return 49;
                                    }).Value))
                .ToArray();

        int[] values =
            await Task.WhenAll(tasks);

        Assert.All(
            values,
            static value =>
                Assert.Equal(49, value));

        Assert.Equal(
            1,
            factoryCalls);

        Assert.Equal(
            1,
            cache.Count);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FaultedFactory_DoesNotPoisonCache()
    { // Set up the input and exercise the contract under test.
        var cache =
            new ConcurrentEvaluationCache<int, int>();

        Assert.Throws<InvalidOperationException>(
            () =>
                cache.GetOrAdd(
                    1,
                    static _ =>
                        throw new InvalidOperationException(
                            "Transient failure")));

        Assert.Equal(
            0,
            cache.Count);

        EvaluationCacheLookup<int> retry =
            cache.GetOrAdd(
                1,
                static _ => 10);

        Assert.False(
            retry.IsHit);

        Assert.Equal(
            10,
            retry.Value);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CanceledFactory_AllowsRetryForSameKey()
    { // Set up the input and exercise the contract under test.
        var cache = new ConcurrentEvaluationCache<int, int>();
        var cancellationToken = new CancellationToken(canceled: true);

        Assert.Throws<OperationCanceledException>(
            () => cache.GetOrAdd(
                1,
                _ =>
                {
                    cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
                    return 0;
                }));
        Assert.Equal(0, cache.Count);

        EvaluationCacheLookup<int> retry = cache.GetOrAdd(1, static _ => 10);

        Assert.False(retry.IsHit);
        Assert.Equal(10, retry.Value);
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for ConcurrentEvaluationCacheTests.