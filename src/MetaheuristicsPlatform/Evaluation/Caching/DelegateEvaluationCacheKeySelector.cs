namespace MetaheuristicsPlatform.Evaluation.Caching; // Keep the following types in the MetaheuristicsPlatform.Evaluation.Caching namespace.

/// <summary>Adapts a caller-supplied key function to the evaluation cache.</summary>
/// <typeparam name="TCandidate">Candidate type accepted by the function.</typeparam>
/// <typeparam name="TKey">Non-null cache key returned by the function.</typeparam>
public sealed class DelegateEvaluationCacheKeySelector<TCandidate, TKey> : // Keep the state and operations for DelegateEvaluationCacheKeySelector together.
    IEvaluationCacheKeySelector<TCandidate, TKey> // Provide the IEvaluationCacheKeySelector<TCandidate, TKey> contract through this implementation.
    where TKey : notnull // Require TKey to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for DelegateEvaluationCacheKeySelector within this type.
    private readonly Func<TCandidate, TKey> _selector; // Keep the selector as state owned by this type.

    /// <summary>Stores the function used for candidate lookup keys.</summary>
    /// <param name="selector">Function that maps each candidate to its cache identity.</param>
    /// <exception cref="ArgumentNullException">The selector is null.</exception>
    public DelegateEvaluationCacheKeySelector( // Stores the function used for candidate lookup keys.
        Func<TCandidate, TKey> selector) // Function that maps each candidate to its cache identity.
    { // Establish the initial state of DelegateEvaluationCacheKeySelector.
        _selector = // Set the selector for later work on this path.
            selector ?? // Compute the next selector from the following expression.
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(selector)); // Use the value computed by nameof as an input to ArgumentNullException.
    } // Complete DelegateEvaluationCacheKeySelector construction after its initialization steps.

    /// <summary>Invokes the configured key function.</summary>
    /// <param name="candidate">Candidate passed to the function.</param>
    /// <returns>The function's cache key for this candidate.</returns>
    public TKey GetKey(TCandidate candidate) => // Invokes the configured key function.
        _selector(candidate); // Produce the result of GetKey from this expression.
} // End the scope of the members that make up DelegateEvaluationCacheKeySelector.