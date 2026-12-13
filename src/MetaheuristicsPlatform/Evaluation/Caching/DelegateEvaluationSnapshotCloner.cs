namespace MetaheuristicsPlatform.Evaluation.Caching; // Keep the following types in the MetaheuristicsPlatform.Evaluation.Caching namespace.

/// <summary>Adapts a caller-supplied snapshot function to the evaluation cache.</summary>
/// <typeparam name="T">Value accepted and returned by the snapshot function.</typeparam>
public sealed class DelegateEvaluationSnapshotCloner<T> : // Keep the state and operations for DelegateEvaluationSnapshotCloner together.
    IEvaluationSnapshotCloner<T> // Provide the IEvaluationSnapshotCloner<T> contract through this implementation.
{ // Keep the implementation and owned state for DelegateEvaluationSnapshotCloner within this type.
    private readonly Func<T, T> _clone; // Keep the clone as state owned by this type.

    /// <summary>Stores the function used to capture snapshots.</summary>
    /// <param name="clone">Function responsible for isolating mutable state.</param>
    /// <exception cref="ArgumentNullException">The clone function is null.</exception>
    public DelegateEvaluationSnapshotCloner( // Stores the function used to capture snapshots.
        Func<T, T> clone) // Function responsible for isolating mutable state.
    { // Establish the initial state of DelegateEvaluationSnapshotCloner.
        _clone = // Set the clone for later work on this path.
            clone ?? // Compute the next clone from the following expression.
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(clone)); // Use the value computed by nameof as an input to ArgumentNullException.
    } // Complete DelegateEvaluationSnapshotCloner construction after its initialization steps.

    /// <summary>Captures a snapshot through the configured function.</summary>
    /// <param name="value">Value passed to the snapshot function.</param>
    /// <returns>The snapshot function's result.</returns>
    public T Clone(T value) => // Captures a snapshot through the configured function.
        _clone(value); // Produce the result of Clone from this expression.
} // End the scope of the members that make up DelegateEvaluationSnapshotCloner.