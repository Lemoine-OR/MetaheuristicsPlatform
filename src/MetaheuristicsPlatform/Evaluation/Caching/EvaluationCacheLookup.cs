namespace MetaheuristicsPlatform.Evaluation.Caching; // Keep lookup results beside the cache interfaces that return them.

/// <summary>Pairs a cached evaluation outcome with its lookup classification.</summary>
/// <typeparam name="TValue">Type of the outcome stored in the cache.</typeparam>
/// <param name="Value">Outcome selected for the requested key.</param>
/// <param name="IsHit">Whether the lookup reused an entry instead of installing its own.</param>
public readonly record struct EvaluationCacheLookup<TValue>( // Return the outcome and cache-use signal together without allocating a result object.
    TValue Value, // Expose the outcome actually selected for the requested key.
    bool IsHit); // Let callers distinguish reused work from an entry installed by this lookup.
