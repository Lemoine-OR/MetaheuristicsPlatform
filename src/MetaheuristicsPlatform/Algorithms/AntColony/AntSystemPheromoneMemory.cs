namespace MetaheuristicsPlatform.Algorithms.AntColony;

/// <summary>
/// Sparse lazy pheromone memory shared by Ant System descendants.
/// Optional lower/upper bounds make the same storage usable by MMAS.
/// </summary>
internal sealed class AntSystemPheromoneMemory<TKey>
    where TKey : notnull
{ // Keep the implementation and owned state for AntSystemPheromoneMemory within this type.
    private readonly Dictionary<TKey, Entry> _entries;
    private readonly double _initialPheromone;
    private readonly double _retention;
    private readonly double _minimum;
    private readonly double _maximum;

    private int _evaporationRounds;

    public AntSystemPheromoneMemory(
        double initialPheromone,
        double evaporationRate,
        IEqualityComparer<TKey>? comparer = null,
        double minimum = double.Epsilon,
        double maximum = double.PositiveInfinity)
    { // Establish the initial state of AntSystemPheromoneMemory.
        if (!double.IsFinite(initialPheromone) ||
            initialPheromone <= 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(initialPheromone));
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(evaporationRate) ||
            evaporationRate < 0.0 ||
            evaporationRate >= 1.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(evaporationRate));
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(minimum) ||
            minimum <= 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(minimum));
        } // Keep the validation failure inside the guard condition.

        if (double.IsNaN(maximum) ||
            maximum < minimum)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(maximum));
        } // Continue into the operation only when the guard permits it.

        _initialPheromone = Clamp(initialPheromone, minimum, maximum);
        _retention = 1.0 - evaporationRate;
        _minimum = minimum;
        _maximum = maximum;
        _entries = new Dictionary<TKey, Entry>(comparer);
    } // Complete AntSystemPheromoneMemory construction after its initialization steps.

    public int Count => _entries.Count;

    public int EvaporationRounds => _evaporationRounds;

    public double Get(TKey key)
    { // Resolve the requested value from the available inputs and state.
        if (_entries.TryGetValue(key, out Entry entry))
        { // Use the lookup result only on the path that found a stored value.
            entry = Materialize(entry);
            _entries[key] = entry; // Store this step's value in the selected entry of _entries.
            return entry.Value;
        } // Finish handling the existing entry before leaving the lookup branch.

        double value =
            Bound(Decay(_initialPheromone, _evaporationRounds));

        _entries.Add(
            key,
            new Entry(value, _evaporationRounds));

        return value; // Pass the resulting value back to the caller.
    } // End the lookup after resolving the requested value or its failure path.

    public void Evaporate() =>
        _evaporationRounds++;

    public void Deposit(TKey key, double amount)
    { // Limit intermediate state for Deposit to the current operation.
        if (!double.IsFinite(amount) || amount < 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(amount));
        } // Keep the validation failure inside the guard condition.

        double current = Get(key); // Compute the incumbent solution once for the operations that follow.
        Set(key, current + amount);
    } // Return control to the caller after Deposit completes.

    public void Set(TKey key, double value)
    { // Limit intermediate state for Set to the current operation.
        if (!double.IsFinite(value) || value <= 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Pheromone update produced a non-finite or non-positive value.");
        } // Keep the validation failure inside the guard condition.

        _entries[key] = // Store this step's value in the selected entry of _entries.
            new Entry(
                Bound(value),
                _evaporationRounds);
    } // Return control to the caller after Set completes.

    public void Reset()
    { // Remove prior operation state before it can affect subsequent work.
        _entries.Clear();
        _evaporationRounds = 0;
    } // Complete the reset before another operation uses this state.

    private Entry Materialize(Entry entry)
    { // Prepare the local state needed to produce the result of Materialize.
        int rounds =
            _evaporationRounds -
            entry.LastEvaporationRound;

        if (rounds <= 0)
        {
            return entry; // Pass the resulting entry back to the caller.
        }

        return new Entry( // Package this path's result using Entry.
            Bound(Decay(entry.Value, rounds)),
            _evaporationRounds);
    } // End Materialize after resolving its result or failure path.

    private double Decay(double value, int rounds)
    { // Prepare the local state needed to produce the result of Decay.
        if (rounds <= 0)
        {
            return value; // Pass the resulting value back to the caller.
        }

        return value *
            Math.Pow(_retention, rounds);
    } // End Decay after resolving its result or failure path.

    private double Bound(double value) =>
        Clamp(
            Math.Max(double.Epsilon, value), // Project this proposed value into the permitted interval.
            _minimum, // Supply the smallest value admitted by the projection.
            _maximum); // Supply the largest value admitted by the projection.

    private static double Clamp(
        double value,
        double minimum,
        double maximum) =>
        Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
            maximum, // Use this as the first value in the min comparison.
            Math.Max(minimum, value)); // Compare against this second value before choosing the min.

    private readonly record struct Entry(
        double Value,
        int LastEvaporationRound);
} // End the scope of the members that make up AntSystemPheromoneMemory.
