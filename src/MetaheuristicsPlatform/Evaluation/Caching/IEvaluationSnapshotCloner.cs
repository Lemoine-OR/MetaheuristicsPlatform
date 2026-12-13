namespace MetaheuristicsPlatform.Evaluation.Caching; // Keep ownership rules with the evaluation cache interfaces.

/// <summary>
/// Produces an ownership-independent snapshot for cache storage or return.
/// </summary>
/// <typeparam name="T">Value whose state must be isolated when reused.</typeparam>
public interface IEvaluationSnapshotCloner<T> // Allow the cache to isolate mutable outcomes through caller-provided cloning.
{ // Expose only the snapshot operation required by cache storage and retrieval.
    /// <summary>Creates a snapshot suitable for the caller to own independently.</summary>
    /// <param name="value">Value to capture.</param>
    /// <returns>An independent snapshot, or the same value when it is immutable.</returns>
    T Clone(T value); // Capture semantic state while protecting the original from subsequent mutation.
} // Immutable values may be shared under the same ownership contract.
