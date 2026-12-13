namespace MetaheuristicsPlatform.Algorithms.TS;

/// <summary>
/// Expiration-based attribute memory with ordered removal of expired entries.
/// </summary>
/// <remarks>
/// The dictionary provides expected constant-time tabu lookup. A min-priority queue orders
/// expiration records by iteration, so varying tabu tenures are cleaned correctly even when
/// later registrations expire before earlier ones. Re-registering an attribute is safe:
/// stale priority-queue records are ignored when their expiration no longer matches the
/// dictionary.
/// </remarks>
public sealed class ExpirationTabuMemory<TAttribute> :
    ITabuMemory<TAttribute>
    where TAttribute : notnull
{ // Keep the implementation and owned state for ExpirationTabuMemory within this type.
    private readonly Dictionary<TAttribute, long> _tabuUntil;
    private readonly PriorityQueue<ExpirationEntry, long> _expirations;

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="initialCapacity">Initial storage capacity requested for the component.</param>
    /// <param name="comparer">Equality comparer used by the component.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public ExpirationTabuMemory( // Initializes the component with the supplied settings.
        int initialCapacity = 128, // Initial storage capacity requested for the component.
        IEqualityComparer<TAttribute>? comparer = null) // Equality comparer used by the component.
    { // Establish the initial state of ExpirationTabuMemory.
        if (initialCapacity < 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(initialCapacity));
        } // Continue into the operation only when the guard permits it.

        _tabuUntil = new Dictionary<TAttribute, long>(initialCapacity, comparer);
        _expirations = new PriorityQueue<ExpirationEntry, long>(initialCapacity);
    } // Complete ExpirationTabuMemory construction after its initialization steps.

    /// <summary>Gets the number of attributes currently retained in memory.</summary>
    public int Count => _tabuUntil.Count; // Gets the number of attributes currently retained in memory.

    /// <summary>Advances memory to the supplied search iteration.</summary>
    /// <param name="iteration">Current iteration used to expire obsolete restrictions.</param>
    public void Advance(long iteration) // Advances memory to the supplied search iteration.
    {
        while (_expirations.TryPeek(
                   out ExpirationEntry entry,
                   out long expiration) &&
               expiration < iteration)
        { // Perform one pass while the loop condition still permits progress.
            _expirations.Dequeue();

            if (_tabuUntil.TryGetValue(entry.Attribute, out long current) &&
                current == entry.TabuUntilIteration)
            {
                _tabuUntil.Remove(entry.Attribute);
            }
        } // Return to the condition before attempting another pass.
    }

    /// <summary>Checks whether an attribute is forbidden at a search iteration.</summary>
    /// <param name="attribute">Domain attribute to look up.</param>
    /// <param name="iteration">Search iteration at which to test the restriction.</param>
    /// <returns>True when the attribute remains tabu.</returns>
    public bool IsTabu( // Checks whether an attribute is forbidden at a search iteration.
        in TAttribute attribute, // Domain attribute to look up.
        long iteration) // Search iteration at which to test the restriction.
    {
        if (!_tabuUntil.TryGetValue(attribute, out long tabuUntilIteration))
        {
            return false;
        }

        if (tabuUntilIteration >= iteration)
        {
            return true;
        }

        _tabuUntil.Remove(attribute);
        return false;
    }

    /// <summary>Registers a tabu restriction for one domain attribute.</summary>
    /// <param name="attribute">Domain attribute to forbid.</param>
    /// <param name="tabuUntilIteration">Iteration boundary stored for the restriction.</param>
    public void Register( // Registers a tabu restriction for one domain attribute.
        in TAttribute attribute, // Domain attribute to forbid.
        long tabuUntilIteration) // Iteration boundary stored for the restriction.
    {
        if (tabuUntilIteration < 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(tabuUntilIteration));
        } // Continue into the operation only when the guard permits it.

        _tabuUntil[attribute] = tabuUntilIteration;
        _expirations.Enqueue(
            new ExpirationEntry(attribute, tabuUntilIteration),
            tabuUntilIteration);
    }

    private readonly struct ExpirationEntry
    { // Keep the implementation and owned state for ExpirationEntry within this type.
        public ExpirationEntry(
            TAttribute attribute,
            long tabuUntilIteration)
        { // Establish the initial state of ExpirationEntry.
            Attribute = attribute;
            TabuUntilIteration = tabuUntilIteration;
        } // Complete ExpirationEntry construction after its initialization steps.

        public TAttribute Attribute { get; }
        public long TabuUntilIteration { get; }
    } // End the scope of the members that make up ExpirationEntry.
} // End the scope of the members that make up ExpirationTabuMemory.
