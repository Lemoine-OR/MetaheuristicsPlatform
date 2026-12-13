using MetaheuristicsPlatform.Evaluation.Caching; // Bring the MetaheuristicsPlatform.Evaluation.Caching contracts into scope for this file.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ConcurrentEvaluationCacheTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for ConcurrentEvaluationCacheTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public async Task ConcurrentDuplicateKeys_EvaluateFactoryOnce() // Verify the scenario for concurrent duplicate keys evaluate factory once.
    { // Set up the input and exercise the contract under test.
        var cache = // Keep the cache local to the operation that uses it below.
            new ConcurrentEvaluationCache<int, int>(); // Construct the value used for cache before invoking its consumers.

        int factoryCalls = 0; // Keep the factory calls local to the operation that uses it below.

        Task<int>[] tasks = // Keep the tasks local to the operation that uses it below.
            Enumerable.Range(0, 32) // Use the result of ToArray as the tasks for subsequent work.
                .Select( // Project each input entry to the form consumed by the next stage.
                    _ => // Supply a callback that the enclosing operation invokes with its current input.
                        Task.Run( // Execute the configured operation with the inputs provided here.
                            () => // Supply a callback that the enclosing operation invokes with its current input.
                                cache.GetOrAdd( // Supply the final input to GetOrAdd before using its outcome.
                                    7, // Use this fixed numeric input at argument 1 of GetOrAdd.
                                    _ => // Supply a callback that the enclosing operation invokes with its current input.
                                    { // Keep the callback's work scoped to the current invocation.
                                        Interlocked.Increment( // Account for this event atomically across concurrent workers.
                                            ref factoryCalls); // Allow Increment to update factoryCalls in the caller's storage.

                                        Thread.Sleep(10); // Perform the sleep operation before continuing with this path.

                                        return 49; // Use this fixed outcome to exercise the caller's handling of the fixture.
                                    }).Value)) // Finish passing the inputs required by this operation.
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        int[] values = // Keep the values local to the operation that uses it below.
            await Task.WhenAll(tasks); // Wait for the asynchronous operation before consuming the values.

        Assert.All( // Apply the property being tested to every returned element.
            values, // Pass the coordinate values to All.
            static value => // Supply a callback that the enclosing operation invokes with its current input.
                Assert.Equal(49, value)); // Compare the observed result with the fixture's expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1, // Supply the expected value from the fixture's contract.
            factoryCalls); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1, // Supply the expected value from the fixture's contract.
            cache.Count); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FaultedFactory_DoesNotPoisonCache() // Verify the scenario for faulted factory does not poison cache.
    { // Set up the input and exercise the contract under test.
        var cache = // Keep the cache local to the operation that uses it below.
            new ConcurrentEvaluationCache<int, int>(); // Construct the value used for cache before invoking its consumers.

        Assert.Throws<InvalidOperationException>( // Check how the operation rejects this invalid input or state.
            () => // Defer the invalid call until the assertion can observe its exception.
                cache.GetOrAdd( // Supply the final input to GetOrAdd before using its outcome.
                    1, // Use this fixed numeric input at argument 1 of GetOrAdd.
                    static _ => // Supply a callback that the enclosing operation invokes with its current input.
                        throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                            "Transient failure"))); // Supply this fixed value at argument 1 of InvalidOperationException.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0, // Supply the expected value from the fixture's contract.
            cache.Count); // Read the observed result to compare against the expectation.

        EvaluationCacheLookup<int> retry = // Keep the retry local to the operation that uses it below.
            cache.GetOrAdd( // Compute retry from the inputs supplied in the following call.
                1, // Use this fixed numeric input at argument 1 of GetOrAdd.
                static _ => 10); // Provide the callback that supplies this argument's behavior when invoked.

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            retry.IsHit); // Use retry's is hit as an input to False.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            10, // Supply the expected value from the fixture's contract.
            retry.Value); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CanceledFactory_AllowsRetryForSameKey() // Verify the scenario for canceled factory allows retry for same key.
    { // Set up the input and exercise the contract under test.
        var cache = new ConcurrentEvaluationCache<int, int>(); // Keep the cache local to the operation that uses it below.
        var cancellationToken = new CancellationToken(canceled: true); // Keep the cancellation token local to the operation that uses it below.

        Assert.Throws<OperationCanceledException>( // Check how the operation rejects this invalid input or state.
            () => cache.GetOrAdd( // Defer the invalid call until the assertion can observe its exception.
                1, // Use this fixed numeric input at argument 1 of GetOrAdd.
                _ => // Supply a callback that the enclosing operation invokes with its current input.
                { // Keep the callback's work scoped to the current invocation.
                    cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
                    return 0; // Use this fixed outcome to exercise the caller's handling of the fixture.
                })); // Apply Throws at this point before continuing.
        Assert.Equal(0, cache.Count); // Compare the observed result with the fixture's expectation.

        EvaluationCacheLookup<int> retry = cache.GetOrAdd(1, static _ => 10); // Keep the retry local to the operation that uses it below.

        Assert.False(retry.IsHit); // Require the predicate for this rejection case to be false.
        Assert.Equal(10, retry.Value); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for ConcurrentEvaluationCacheTests.