namespace MetaheuristicsPlatform.Core; // Keep the following types in the MetaheuristicsPlatform.Core namespace.

/// <summary>
/// Creates independent snapshots of one-dimensional array solutions.
/// </summary>
/// <typeparam name="T">Array element type.</typeparam>
public sealed class ArraySolutionCloner<T> : ISolutionCloner<T[]>
{ // Keep the implementation and owned state for ArraySolutionCloner within this type.
    /// <inheritdoc />
    public T[] Clone(T[] solution)
    { // Prepare the local state needed to produce the result of Clone.
        ArgumentNullException.ThrowIfNull(solution); // Apply the ThrowIfNull guard before using the current inputs.
        return (T[])solution.Clone();
    } // End Clone after resolving its result or failure path.
} // End the scope of the members that make up ArraySolutionCloner.