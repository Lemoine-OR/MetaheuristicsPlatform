namespace MetaheuristicsPlatform.Core;

/// <summary>
/// Creates independent snapshots of one-dimensional array solutions.
/// </summary>
/// <typeparam name="T">Array element type.</typeparam>
public sealed class ArraySolutionCloner<T> : ISolutionCloner<T[]>
{ // Keep the implementation and owned state for ArraySolutionCloner within this type.
    /// <inheritdoc />
    public T[] Clone(T[] solution)
    {
        ArgumentNullException.ThrowIfNull(solution);
        return (T[])solution.Clone();
    }
} // End the scope of the members that make up ArraySolutionCloner.