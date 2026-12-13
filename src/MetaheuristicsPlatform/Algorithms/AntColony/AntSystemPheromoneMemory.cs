namespace MetaheuristicsPlatform.Algorithms.AntColony; // Keep the following types in the MetaheuristicsPlatform.Algorithms.AntColony namespace.

/// <summary>
/// Sparse lazy pheromone memory shared by Ant System descendants.
/// Optional lower/upper bounds make the same storage usable by MMAS.
/// </summary>
internal sealed class AntSystemPheromoneMemory<TKey> // Keep the state and operations for AntSystemPheromoneMemory together.
    where TKey : notnull // Require TKey to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for AntSystemPheromoneMemory within this type.
    private readonly Dictionary<TKey, Entry> _entries; // Keep the entries as state owned by this type.
    private readonly double _initialPheromone; // Keep the initial pheromone as state owned by this type.
    private readonly double _retention; // Keep the retention as state owned by this type.
    private readonly double _minimum; // Keep the minimum as state owned by this type.
    private readonly double _maximum; // Keep the maximum as state owned by this type.

    private int _evaporationRounds; // Keep the evaporation rounds as state owned by this type.

    public AntSystemPheromoneMemory( // Initialize a AntSystemPheromoneMemory with the state supplied by its caller.
        double initialPheromone, // Receive the initial pheromone through the double contract.
        double evaporationRate, // Receive the evaporation rate through the double contract.
        IEqualityComparer<TKey>? comparer = null, // Receive the comparer through the IEqualityComparer<TKey>? contract.
        double minimum = double.Epsilon, // Receive the minimum through the double contract.
        double maximum = double.PositiveInfinity) // Receive the maximum through the double contract.
    { // Establish the initial state of AntSystemPheromoneMemory.
        if (!double.IsFinite(initialPheromone) || // Reject the invalid input or state before the remaining operation can use it.
            initialPheromone <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(initialPheromone)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(evaporationRate) || // Reject the invalid input or state before the remaining operation can use it.
            evaporationRate < 0.0 || // Allow this condition as an alternative to the preceding predicate.
            evaporationRate >= 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(evaporationRate)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(minimum) || // Reject the invalid input or state before the remaining operation can use it.
            minimum <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(minimum)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        if (double.IsNaN(maximum) || // Reject the invalid input or state before the remaining operation can use it.
            maximum < minimum) // Allow this final alternative to satisfy the branch condition.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(maximum)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        _initialPheromone = Clamp(initialPheromone, minimum, maximum); // Replace the initial pheromone with the value returned by Clamp.
        _retention = 1.0 - evaporationRate; // Set the retention for later work on this path.
        _minimum = minimum; // Set the minimum for later work on this path.
        _maximum = maximum; // Set the maximum for later work on this path.
        _entries = new Dictionary<TKey, Entry>(comparer); // Set the entries for later work on this path.
    } // Complete AntSystemPheromoneMemory construction after its initialization steps.

    public int Count => _entries.Count; // Expose the count through this member.

    public int EvaporationRounds => _evaporationRounds; // Expose the evaporation rounds through this member.

    public double Get(TKey key) // Expose the result of get through the double contract.
    { // Resolve the requested value from the available inputs and state.
        if (_entries.TryGetValue(key, out Entry entry)) // Use the predicate's outcome to decide whether to enter the guarded work.
        { // Use the lookup result only on the path that found a stored value.
            entry = Materialize(entry); // Replace the entry with the value returned by Materialize.
            _entries[key] = entry; // Store this step's value in the selected entry of _entries.
            return entry.Value; // Expose the resulting value to the caller.
        } // Finish handling the existing entry before leaving the lookup branch.

        double value = // Keep the value local to the operation that uses it below.
            Bound(Decay(_initialPheromone, _evaporationRounds)); // Use the result of Bound as the value for subsequent work.

        _entries.Add( // Retain the supplied entry in the destination collection.
            key, // Supply key as input 1 to Add.
            new Entry(value, _evaporationRounds)); // Construct the value consumed as input 2 to Add.

        return value; // Pass the resulting value back to the caller.
    } // End the lookup after resolving the requested value or its failure path.

    public void Evaporate() => // Perform evaporate using the supplied inputs.
        _evaporationRounds++; // Produce the result of Evaporate from this expression.

    public void Deposit(TKey key, double amount) // Perform deposit using the supplied inputs.
    { // Limit intermediate state for Deposit to the current operation.
        if (!double.IsFinite(amount) || amount < 0.0) // Reject the invalid input or state before the remaining operation can use it.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(amount)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        double current = Get(key); // Compute the incumbent solution once for the operations that follow.
        Set(key, current + amount); // Perform the set operation before continuing with this path.
    } // Return control to the caller after Deposit completes.

    public void Set(TKey key, double value) // Perform set using the supplied inputs.
    { // Limit intermediate state for Set to the current operation.
        if (!double.IsFinite(value) || value <= 0.0) // Reject the invalid input or state before the remaining operation can use it.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Pheromone update produced a non-finite or non-positive value."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.

        _entries[key] = // Store this step's value in the selected entry of _entries.
            new Entry( // Construct the Entry value consumed at this point.
                Bound(value), // Use the value computed by Bound as an input to Entry.
                _evaporationRounds); // Supply _evaporationRounds as input 2 to Entry.
    } // Return control to the caller after Set completes.

    public void Reset() // Perform reset using the supplied inputs.
    { // Remove prior operation state before it can affect subsequent work.
        _entries.Clear(); // Discard the previous contents before this storage is reused.
        _evaporationRounds = 0; // Set the evaporation rounds for later work on this path.
    } // Complete the reset before another operation uses this state.

    private Entry Materialize(Entry entry) // Expose the result of materialize through the Entry contract.
    { // Prepare the local state needed to produce the result of Materialize.
        int rounds = // Keep the rounds local to the operation that uses it below.
            _evaporationRounds - // Use the evaporation rounds as the starting value of the difference.
            entry.LastEvaporationRound; // Subtract this value from the first term.

        if (rounds <= 0) // Enter this case when the value reaches the lower side of the comparison boundary.
        { // Resolve this case immediately instead of running the rest of the operation.
            return entry; // Pass the resulting entry back to the caller.
        } // Continue into the remaining work only when this early-return condition does not hold.

        return new Entry( // Package this path's result using Entry.
            Bound(Decay(entry.Value, rounds)), // Use the value computed by Bound as an input to Entry.
            _evaporationRounds); // Supply _evaporationRounds as input 2 to Entry.
    } // End Materialize after resolving its result or failure path.

    private double Decay(double value, int rounds) // Expose the result of decay through the double contract.
    { // Prepare the local state needed to produce the result of Decay.
        if (rounds <= 0) // Enter this case when the value reaches the lower side of the comparison boundary.
        { // Resolve this case immediately instead of running the rest of the operation.
            return value; // Pass the resulting value back to the caller.
        } // Continue into the remaining work only when this early-return condition does not hold.

        return value * // Return the computed value without retaining local intermediate state.
            Math.Pow(_retention, rounds); // Use this value as a factor in the product.
    } // End Decay after resolving its result or failure path.

    private double Bound(double value) => // Expose the result of bound through the double contract.
        Clamp( // Produce the result of Bound from this expression.
            Math.Max(double.Epsilon, value), // Project this proposed value into the permitted interval.
            _minimum, // Supply the smallest value admitted by the projection.
            _maximum); // Supply the largest value admitted by the projection.

    private static double Clamp( // Expose the result of clamp through the double contract.
        double value, // Receive the value through the double contract.
        double minimum, // Receive the minimum through the double contract.
        double maximum) => // Receive the maximum through the double contract.
        Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
            maximum, // Use this as the first value in the min comparison.
            Math.Max(minimum, value)); // Compare against this second value before choosing the min.

    private readonly record struct Entry( // Keep the supplied values together in the Entry record.
        double Value, // Receive the value through the double contract.
        int LastEvaporationRound); // Receive the last evaporation round through the int contract.
} // End the scope of the members that make up AntSystemPheromoneMemory.
