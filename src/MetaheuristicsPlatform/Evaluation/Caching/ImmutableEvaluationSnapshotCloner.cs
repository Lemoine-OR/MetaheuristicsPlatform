namespace MetaheuristicsPlatform.Evaluation.Caching; // Keep the identity implementation beside the snapshot contract.

/// <summary>
/// Identity cloner for values that are genuinely immutable.
/// Do not use for mutable reference types.
/// </summary>
/// <typeparam name="T">A value whose observable state is immutable.</typeparam>
public sealed class ImmutableEvaluationSnapshotCloner<T> : // Use this implementation only when sharing the value cannot expose mutable state.
    IEvaluationSnapshotCloner<T> // Plug the identity operation into the same interface as copying cloners.
{ // This implementation stores no cloning configuration.
    /// <summary>Returns the original immutable value without copying.</summary>
    /// <param name="value">Immutable value that can be shared safely.</param>
    /// <returns>The input value itself.</returns>
    public T Clone(T value) => // Use the value directly as its own snapshot.
        value; // Avoid a copy because immutable state can be shared.
} // The cache and caller can retain the same immutable value.
