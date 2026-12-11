namespace MetaheuristicsPlatform.Evaluation.Caching; // Keep the key mapping contract next to the cache that uses it.

/// <summary>Maps a candidate to a key for evaluation-cache lookup.</summary>
/// <typeparam name="TCandidate">Representation presented for evaluation.</typeparam>
/// <typeparam name="TKey">Non-null cache key.</typeparam>
/// <remarks>Keys that compare equal must represent outcomes that the caller can safely reuse. Their equality and hash code must stay stable while cached.</remarks>
public interface IEvaluationCacheKeySelector<in TCandidate, out TKey> // Let the caller determine when two search representations can reuse an outcome.
    where TKey : notnull // Require a key that can be used in a non-null-key cache.
{ // Keep key selection independent of the objective pipeline.
    /// <summary>Determines the cache identity of a candidate.</summary>
    /// <param name="candidate">Candidate in its pre-evaluation representation.</param>
    /// <returns>The key used to look up or store its outcome.</returns>
    TKey GetKey(TCandidate candidate); // Derive the key from the candidate presented before evaluation.
} // The caller must keep key equality stable while entries are cached.
