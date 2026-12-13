namespace MetaheuristicsPlatform.Algorithms.TS; // Keep tabu search policies and trajectory implementations in the same family.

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
public sealed class ExpirationTabuMemory<TAttribute> : // Keep the state and operations for ExpirationTabuMemory together.
    ITabuMemory<TAttribute> // Provide the ITabuMemory<TAttribute> contract through this implementation.
    where TAttribute : notnull // Require TAttribute to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for ExpirationTabuMemory within this type.
    private readonly Dictionary<TAttribute, long> _tabuUntil; // Keep the tabu until as state owned by this type.
    private readonly PriorityQueue<ExpirationEntry, long> _expirations; // Keep the expirations as state owned by this type.

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="initialCapacity">Initial storage capacity requested for the component.</param>
    /// <param name="comparer">Equality comparer used by the component.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public ExpirationTabuMemory( // Initializes the component with the supplied settings.
        int initialCapacity = 128, // Initial storage capacity requested for the component.
        IEqualityComparer<TAttribute>? comparer = null) // Equality comparer used by the component.
    { // Establish the initial state of ExpirationTabuMemory.
        if (initialCapacity < 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(initialCapacity)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        _tabuUntil = new Dictionary<TAttribute, long>(initialCapacity, comparer); // Set the tabu until for later work on this path.
        _expirations = new PriorityQueue<ExpirationEntry, long>(initialCapacity); // Set the expirations for later work on this path.
    } // Complete ExpirationTabuMemory construction after its initialization steps.

    /// <summary>Gets the number of attributes currently retained in memory.</summary>
    public int Count => _tabuUntil.Count; // Gets the number of attributes currently retained in memory.

    /// <summary>Advances memory to the supplied search iteration.</summary>
    /// <param name="iteration">Current iteration used to expire obsolete restrictions.</param>
    public void Advance(long iteration) // Advances memory to the supplied search iteration.
    { // Limit intermediate state for Advance to the current operation.
        while (_expirations.TryPeek( // Recheck the continuation condition before performing another pass.
                   out ExpirationEntry entry, // Receive the entry produced by TryPeek in this scope.
                   out long expiration) && // Receive the expiration produced by TryPeek in this scope.
               expiration < iteration) // Finish the continuation test before attempting the next pass.
        { // Perform one pass while the loop condition still permits progress.
            _expirations.Dequeue(); // Perform the dequeue operation before continuing with this path.

            if (_tabuUntil.TryGetValue(entry.Attribute, out long current) && // Require all the stated predicates before taking this branch.
                current == entry.TabuUntilIteration) // Require this additional predicate before entering the guarded branch.
            { // Keep the work that depends on this condition within the guarded path.
                _tabuUntil.Remove(entry.Attribute); // Exclude the selected entry from the collection before later consumers inspect it.
            } // Rejoin the enclosing operation after handling this condition.
        } // Return to the condition before attempting another pass.
    } // Return control to the caller after Advance completes.

    /// <summary>Checks whether an attribute is forbidden at a search iteration.</summary>
    /// <param name="attribute">Domain attribute to look up.</param>
    /// <param name="iteration">Search iteration at which to test the restriction.</param>
    /// <returns>True when the attribute remains tabu.</returns>
    public bool IsTabu( // Checks whether an attribute is forbidden at a search iteration.
        in TAttribute attribute, // Domain attribute to look up.
        long iteration) // Search iteration at which to test the restriction.
    { // Prepare the local state needed to produce the result of IsTabu.
        if (!_tabuUntil.TryGetValue(attribute, out long tabuUntilIteration)) // Handle the case rejected by the predicate.
        { // Resolve this case immediately instead of running the rest of the operation.
            return false; // Report that the tested condition fails on this path.
        } // Continue into the remaining work only when this early-return condition does not hold.

        if (tabuUntilIteration >= iteration) // Enter this case when the value reaches the upper side of the comparison boundary.
        { // Resolve this case immediately instead of running the rest of the operation.
            return true; // Report that the tested condition holds on this path.
        } // Continue into the remaining work only when this early-return condition does not hold.

        _tabuUntil.Remove(attribute); // Exclude the selected entry from the collection before later consumers inspect it.
        return false; // Report that the tested condition fails on this path.
    } // End IsTabu after resolving its result or failure path.

    /// <summary>Registers a tabu restriction for one domain attribute.</summary>
    /// <param name="attribute">Domain attribute to forbid.</param>
    /// <param name="tabuUntilIteration">Iteration boundary stored for the restriction.</param>
    public void Register( // Registers a tabu restriction for one domain attribute.
        in TAttribute attribute, // Domain attribute to forbid.
        long tabuUntilIteration) // Iteration boundary stored for the restriction.
    { // Limit intermediate state for Register to the current operation.
        if (tabuUntilIteration < 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(tabuUntilIteration)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        _tabuUntil[attribute] = tabuUntilIteration; // Store this step's value in the selected entry of _tabuUntil.
        _expirations.Enqueue( // Perform the enqueue operation before continuing with this path.
            new ExpirationEntry(attribute, tabuUntilIteration), // Construct the value consumed as input 1 to Enqueue.
            tabuUntilIteration); // Supply tabuUntilIteration as input 2 to Enqueue.
    } // Return control to the caller after Register completes.

    private readonly struct ExpirationEntry // Carry the values associated with ExpirationEntry in a value type.
    { // Keep the implementation and owned state for ExpirationEntry within this type.
        public ExpirationEntry( // Initialize a ExpirationEntry with the state supplied by its caller.
            TAttribute attribute, // Receive the attribute through the TAttribute contract.
            long tabuUntilIteration) // Receive the tabu until iteration through the long contract.
        { // Establish the initial state of ExpirationEntry.
            Attribute = attribute; // Set the attribute for later work on this path.
            TabuUntilIteration = tabuUntilIteration; // Set the tabu until iteration for later work on this path.
        } // Complete ExpirationEntry construction after its initialization steps.

        public TAttribute Attribute { get; } // Expose the attribute through this member.
        public long TabuUntilIteration { get; } // Expose the tabu until iteration through this member.
    } // End the scope of the members that make up ExpirationEntry.
} // End the scope of the members that make up ExpirationTabuMemory.
