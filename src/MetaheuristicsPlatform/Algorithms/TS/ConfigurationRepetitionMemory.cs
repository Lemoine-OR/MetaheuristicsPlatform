namespace MetaheuristicsPlatform.Algorithms.TS; // Keep tabu search policies and trajectory implementations in the same family.

/// <summary>
/// Hash-based memory of previously visited configuration signatures.
/// </summary>
/// <remarks>
/// Battiti and Tecchiolli (1994) explicitly advocate hashing or digital-tree techniques so
/// repetition lookup remains approximately constant-time as the trajectory grows. This class
/// implements the hash-table alternative with expected O(1) observation.
/// </remarks>
public sealed class ConfigurationRepetitionMemory // Keep the state and operations for ConfigurationRepetitionMemory together.
{ // Keep the implementation and owned state for ConfigurationRepetitionMemory within this type.
    private readonly Dictionary<ulong, Entry> _entries; // Keep the entries as state owned by this type.

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="initialCapacity">Initial storage capacity requested for the component.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public ConfigurationRepetitionMemory(int initialCapacity = 256) // Initializes the component with the supplied settings.
    { // Establish the initial state of ConfigurationRepetitionMemory.
        if (initialCapacity < 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(initialCapacity)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        _entries = new Dictionary<ulong, Entry>(initialCapacity); // Set the entries for later work on this path.
    } // Complete ConfigurationRepetitionMemory construction after its initialization steps.

    /// <summary>Number of entries currently represented by the component.</summary>
    public int Count => _entries.Count; // Number of entries currently represented by the component.

    /// <summary>Records the iteration of a configuration signature and compares it with its previous occurrence.</summary>
    /// <param name="signature">The identity of the observed configuration.</param>
    /// <param name="iteration">Search iteration at which this operation is invoked.</param>
    /// <returns>The repetition flag and cycle length.</returns>
    public TabuSearchRepetitionObservation Observe( // Records the iteration of a configuration signature and compares it with its previous occurrence.
        ulong signature, // The identity of the observed configuration.
        long iteration) // Search iteration at which this operation is invoked.
    { // Prepare the local state needed to produce the result of Observe.
        if (iteration < 0) // Handle a negative value for the current iteration index.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(iteration)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (_entries.TryGetValue(signature, out Entry previous)) // Use the predicate's outcome to decide whether to enter the guarded work.
        { // Use the lookup result only on the path that found a stored value.
            long cycleLength = iteration - previous.LastIteration; // Keep the cycle length local to the operation that uses it below.
            if (cycleLength <= 0) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "A repeated configuration must be observed at a strictly later iteration."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Continue into the operation only when the guard permits it.

            long visits = checked(previous.VisitCount + 1); // Keep the visits local to the operation that uses it below.
            _entries[signature] = new Entry(iteration, visits); // Store this step's value in the selected entry of _entries.

            return new TabuSearchRepetitionObservation( // Package this path's result using TabuSearchRepetitionObservation.
                isRepetition: true, // Set the is repetition input explicitly for TabuSearchRepetitionObservation.
                previousIteration: previous.LastIteration, // Supply the iteration value explicitly at this interface boundary.
                cycleLength, // Supply cycleLength as input 3 to TabuSearchRepetitionObservation.
                visitCount: visits); // Set the visit count input explicitly for TabuSearchRepetitionObservation.
        } // Finish handling the existing entry before leaving the lookup branch.

        _entries.Add(signature, new Entry(iteration, 1)); // Retain the supplied entry in the destination collection.

        return new TabuSearchRepetitionObservation( // Package this path's result using TabuSearchRepetitionObservation.
            isRepetition: false, // Set the is repetition input explicitly for TabuSearchRepetitionObservation.
            previousIteration: -1, // Supply the iteration value explicitly at this interface boundary.
            cycleLength: 0, // Set the cycle length input explicitly for TabuSearchRepetitionObservation.
            visitCount: 1); // Set the visit count input explicitly for TabuSearchRepetitionObservation.
    } // End Observe after resolving its result or failure path.

    /// <summary>Discards the stored observations and resets the memory.</summary>
    public void Clear() => _entries.Clear(); // Discards the stored observations and resets the memory.

    private readonly struct Entry // Carry the values associated with Entry in a value type.
    { // Keep the implementation and owned state for Entry within this type.
        public Entry(long lastIteration, long visitCount) // Initialize a Entry with the state supplied by its caller.
        { // Establish the initial state of Entry.
            LastIteration = lastIteration; // Set the last iteration for later work on this path.
            VisitCount = visitCount; // Set the visit count for later work on this path.
        } // Complete Entry construction after its initialization steps.

        public long LastIteration { get; } // Expose the last iteration through this member.
        public long VisitCount { get; } // Expose the visit count through this member.
    } // End the scope of the members that make up Entry.
} // End the scope of the members that make up ConfigurationRepetitionMemory.
