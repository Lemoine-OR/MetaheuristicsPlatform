using System.Collections.Concurrent;

namespace MetaheuristicsPlatform.Evaluation.Caching;

/// <summary>
/// Concurrent cache that suppresses duplicate evaluation work for equal keys.
/// Faulted or cancelled factories are removed and may be retried later.
/// </summary>
/// <typeparam name="TKey">Non-null key used to identify an evaluation.</typeparam>
/// <typeparam name="TValue">Outcome produced by an evaluation factory.</typeparam>
public sealed class ConcurrentEvaluationCache<TKey, TValue> :
    IEvaluationCache<TKey, TValue>
    where TKey : notnull
{ // Keep the implementation and owned state for ConcurrentEvaluationCache within this type.
    private readonly ConcurrentDictionary<TKey, Lazy<TValue>> _entries;

    /// <summary>Creates an empty concurrent evaluation cache.</summary>
    /// <param name="comparer">Optional equality comparer for lookup keys. The default comparer is used when omitted.</param>
    public ConcurrentEvaluationCache( // Creates an empty concurrent evaluation cache.
        IEqualityComparer<TKey>? comparer = null) // Optional equality comparer for lookup keys. The default comparer is used when omitted.
    { // Establish the initial state of ConcurrentEvaluationCache.
        _entries =
            new ConcurrentDictionary<TKey, Lazy<TValue>>(
                comparer ??
                EqualityComparer<TKey>.Default); // Supply the fallback when the preferred value is unavailable.
    } // Complete ConcurrentEvaluationCache construction after its initialization steps.

    /// <summary>Gets the dictionary entry count, including pending evaluations.</summary>
    public int Count =>
        _entries.Count;

    /// <summary>Looks up an entry and obtains its outcome.</summary>
    /// <param name="key">Non-null lookup key.</param>
    /// <param name="value">Outcome on a successful lookup, or the default value when no entry exists.</param>
    /// <returns>True when the lookup found an entry and obtained its outcome.</returns>
    /// <exception cref="ArgumentNullException">The key is null.</exception>
    /// <remarks>A lookup can wait for an in-progress factory. Factory failures are propagated to the caller.</remarks>
    public bool TryGet( // Looks up an entry and obtains its outcome.
        TKey key, // Non-null lookup key.
        out TValue value) // Outcome on a successful lookup, or the default value when no entry exists.
    { // Attempt the operation while keeping an explicit outcome for the caller.
        if (_entries.TryGetValue(
                key,
                out Lazy<TValue>? lazy)) // Receive the lazy produced by TryGetValue in this scope.
        { // Use the lookup result only on the path that found a stored value.
            try
            { // Enter the operation covered by the following error handling.
                value = lazy.Value;
                return true; // Report that the attempted operation succeeded.
            } // Leave the protected operation before applying its handlers.
            catch
            { // Enter the recovery path for the handled failure.
                RemoveIfCurrent(
                    key,
                    lazy);

                throw;
            } // Finish handling the failure before leaving this recovery path.
        } // Finish handling the existing entry before leaving the lookup branch.

        value = default!;
        return false; // Report that this attempt could not produce a usable result.
    } // Return the outcome after resolving the method's success and failure paths.

    /// <summary>Obtains an outcome through the entry chosen by the concurrent dictionary.</summary>
    /// <param name="key">Non-null lookup key.</param>
    /// <param name="valueFactory">Function used if this call installs the selected entry.</param>
    /// <returns>The selected outcome and whether this call reused an existing entry.</returns>
    /// <exception cref="ArgumentNullException">The key or value factory is null.</exception>
    /// <remarks>Concurrent calls can allocate multiple lazy wrappers for one key. Only the selected wrapper supplies the outcome to those calls.</remarks>
    public EvaluationCacheLookup<TValue> GetOrAdd( // Obtains an outcome through the entry chosen by the concurrent dictionary.
        TKey key, // Non-null lookup key.
        Func<TKey, TValue> valueFactory) // Function used if this call installs the selected entry.
    { // Resolve the requested value from the available inputs and state.
        ArgumentNullException.ThrowIfNull(
            valueFactory);

        if (_entries.TryGetValue(
                key,
                out Lazy<TValue>? existing)) // Receive the existing produced by TryGetValue in this scope.
        { // Use the lookup result only on the path that found a stored value.
            return new EvaluationCacheLookup<TValue>( // Package this path's result using EvaluationCacheLookup<TValue>.
                GetValueOrRemove( // Use the value computed by GetValueOrRemove as an input to EvaluationCacheLookup<TValue>.
                    key,
                    existing),
                IsHit: true); // Set the is hit input explicitly for EvaluationCacheLookup<TValue>.
        } // Finish handling the existing entry before leaving the lookup branch.

        // Competing callers can create wrappers, but each wrapper defers evaluation until its value is requested.
        var created =
            new Lazy<TValue>( // Construct the value used for created before invoking its consumers.
                () => // Supply a callback that the enclosing operation invokes with its current input.
                    valueFactory(key),
                LazyThreadSafetyMode.ExecutionAndPublication);

        Lazy<TValue> selected =
            _entries.GetOrAdd( // Compute selected from the inputs supplied in the following call.
                key,
                created);

        // A caller whose wrapper lost the insertion race reuses the winning wrapper.
        bool isHit =
            !ReferenceEquals(
                selected,
                created);

        return new EvaluationCacheLookup<TValue>( // Package this path's result using EvaluationCacheLookup<TValue>.
            GetValueOrRemove( // Use the value computed by GetValueOrRemove as an input to EvaluationCacheLookup<TValue>.
                key,
                selected),
            isHit);
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>Removes the dictionary entries.</summary>
    /// <remarks>This operation does not cancel factories already running in callers that obtained an entry.</remarks>
    public void Clear() => // Removes the dictionary entries.
        _entries.Clear(); // Discard the previous contents before this storage is reused.

    // Propagate the original exception after attempting to remove the failed entry.
    private TValue GetValueOrRemove(
        TKey key, // Receive the key through the TKey contract.
        Lazy<TValue> lazy) // Receive the lazy through the Lazy<TValue> contract.
    { // Resolve the requested value from the available inputs and state.
        try
        { // Enter the operation covered by the following error handling.
            return lazy.Value;
        } // Leave the protected operation before applying its handlers.
        catch
        { // Enter the recovery path for the handled failure.
            RemoveIfCurrent(
                key,
                lazy);

            throw;
        } // Finish handling the failure before leaving this recovery path.
    } // End the lookup after resolving the requested value or its failure path.

    // Compare the stored wrapper before attempting key-based removal.
    private void RemoveIfCurrent(
        TKey key, // Receive the key through the TKey contract.
        Lazy<TValue> lazy) // Receive the lazy through the Lazy<TValue> contract.
    { // Limit intermediate state for RemoveIfCurrent to the current operation.
        if (_entries.TryGetValue(
                key,
                out Lazy<TValue>? current) && // Receive the current produced by TryGetValue in this scope.
            ReferenceEquals( // Require this additional condition before taking the guarded path.
                current, // Pass the incumbent solution to ReferenceEquals.
                lazy))
        { // Keep the work that depends on this condition within the guarded path.
            _entries.TryRemove(
                key,
                out _);
        } // Rejoin the enclosing operation after handling this condition.
    } // Return control to the caller after RemoveIfCurrent completes.
} // End the scope of the members that make up ConcurrentEvaluationCache.