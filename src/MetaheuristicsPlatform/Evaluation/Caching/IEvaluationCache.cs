namespace MetaheuristicsPlatform.Evaluation.Caching;

/// <summary>
/// Thread-safe cache contract for evaluation outcomes.
/// </summary>
/// <typeparam name="TKey">Non-null key used to identify an evaluation.</typeparam>
/// <typeparam name="TValue">Outcome retained for the key.</typeparam>
public interface IEvaluationCache<TKey, TValue>
    where TKey : notnull
{
    /// <summary>Gets the number of entries currently retained by the cache.</summary>
    int Count { get; }

    /// <summary>Attempts to retrieve an existing entry.</summary>
    /// <param name="key">Lookup key.</param>
    /// <param name="value">Cached outcome on a successful lookup.</param>
    /// <returns>True when the cache finds an entry and returns its outcome.</returns>
    bool TryGet(
        TKey key,
        out TValue value);

    /// <summary>Obtains an existing outcome or produces one for a missing key.</summary>
    /// <param name="key">Lookup key.</param>
    /// <param name="valueFactory">Function used to produce an outcome for the key.</param>
    /// <returns>The selected outcome and an indication of whether the lookup reused an entry.</returns>
    EvaluationCacheLookup<TValue> GetOrAdd(
        TKey key,
        Func<TKey, TValue> valueFactory);

    /// <summary>Removes the entries retained by the cache.</summary>
    void Clear();
}