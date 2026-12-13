namespace MetaheuristicsPlatform.Algorithms.TS; // Keep tabu search policies and trajectory implementations in the same family.

/// <summary>
/// Long-term frequency memory for domain-defined tabu attributes.
/// </summary>
/// <remarks>
/// Frequency memory is one of the classical longer-term memory mechanisms described by
/// Glover for diversification and strategic bias. The memory stores only visit counts; the
/// optimizer decides how those counts influence candidate ranking.
/// </remarks>
public sealed class AttributeFrequencyMemory<TAttribute> // Keep the state and operations for AttributeFrequencyMemory together.
    where TAttribute : notnull // Require TAttribute to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for AttributeFrequencyMemory within this type.
    private readonly Dictionary<TAttribute, long> _frequency; // Keep the frequency as state owned by this type.

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="initialCapacity">Initial storage capacity requested for the component.</param>
    /// <param name="comparer">Equality comparer used by the component.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public AttributeFrequencyMemory( // Initializes the component with the supplied settings.
        int initialCapacity = 128, // Initial storage capacity requested for the component.
        IEqualityComparer<TAttribute>? comparer = null) // Equality comparer used by the component.
    { // Establish the initial state of AttributeFrequencyMemory.
        if (initialCapacity < 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(initialCapacity)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        _frequency = new Dictionary<TAttribute, long>( // Set the frequency for later work on this path.
            initialCapacity, // Supply initialCapacity as input 1 to Dictionary<TAttribute, long>.
            comparer); // Supply comparer as input 2 to Dictionary<TAttribute, long>.
    } // Complete AttributeFrequencyMemory construction after its initialization steps.

    /// <summary>Number of entries currently represented by the component.</summary>
    public int Count => _frequency.Count; // Number of entries currently represented by the component.

    /// <summary>Looks up the number of times a tabu attribute has been recorded.</summary>
    /// <param name="attribute">The attribute tracked by the tabu memory.</param>
    /// <returns>The stored occurrence count.</returns>
    public long GetFrequency(in TAttribute attribute) => // Looks up the number of times a tabu attribute has been recorded.
        _frequency.TryGetValue(attribute, out long count) // Look up the requested key and use the success flag before reading its value.
            ? count // Use this value when the preceding condition holds.
            : 0L; // Use this alternative when the preceding condition fails.

    /// <summary>Increments the occurrence count of a tabu attribute.</summary>
    /// <param name="attribute">The attribute tracked by the tabu memory.</param>
    /// <returns>The updated count for the recorded attribute.</returns>
    public long Record(in TAttribute attribute) // Increments the occurrence count of a tabu attribute.
    { // Prepare the local state needed to produce the result of Record.
        long next = checked(GetFrequency(in attribute) + 1L); // Keep the next local to the operation that uses it below.
        _frequency[attribute] = next; // Store this step's value in the selected entry of _frequency.
        return next; // Pass the resulting next back to the caller.
    } // End Record after resolving its result or failure path.

    /// <summary>Discards the stored observations and resets the memory.</summary>
    public void Clear() => _frequency.Clear(); // Discards the stored observations and resets the memory.
} // End the scope of the members that make up AttributeFrequencyMemory.
