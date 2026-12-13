namespace MetaheuristicsPlatform.Evaluation.Caching; // Keep the following types in the MetaheuristicsPlatform.Evaluation.Caching namespace.

/// <summary>
/// Thread-safe cache contract for evaluation outcomes.
/// </summary>
/// <typeparam name="TKey">Non-null key used to identify an evaluation.</typeparam>
/// <typeparam name="TValue">Outcome retained for the key.</typeparam>
public interface IEvaluationCache<TKey, TValue> // Define the contract that implementations of IEvaluationCache must supply.
    where TKey : notnull // Require TKey to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for IEvaluationCache within this type.
    /// <summary>Gets the number of entries currently retained by the cache.</summary>
    int Count { get; } // Gets the number of entries currently retained by the cache.

    /// <summary>Attempts to retrieve an existing entry.</summary>
    /// <param name="key">Lookup key.</param>
    /// <param name="value">Cached outcome on a successful lookup.</param>
    /// <returns>True when the cache finds an entry and returns its outcome.</returns>
    bool TryGet( // Attempts to retrieve an existing entry.
        TKey key, // Lookup key.
        out TValue value); // Cached outcome on a successful lookup.

    /// <summary>Obtains an existing outcome or produces one for a missing key.</summary>
    /// <param name="key">Lookup key.</param>
    /// <param name="valueFactory">Function used to produce an outcome for the key.</param>
    /// <returns>The selected outcome and an indication of whether the lookup reused an entry.</returns>
    EvaluationCacheLookup<TValue> GetOrAdd( // Obtains an existing outcome or produces one for a missing key.
        TKey key, // Lookup key.
        Func<TKey, TValue> valueFactory); // Function used to produce an outcome for the key.

    /// <summary>Removes the entries retained by the cache.</summary>
    void Clear(); // Removes the entries retained by the cache.
} // End the scope of the members that make up IEvaluationCache.