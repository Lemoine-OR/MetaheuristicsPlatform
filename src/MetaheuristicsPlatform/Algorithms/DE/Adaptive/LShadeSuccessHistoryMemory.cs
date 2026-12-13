namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>
/// SHADE 1.1 historical memory used by L-SHADE.
/// </summary>
/// <remarks>
/// M_CR supports the terminal value described by Tanabe and Fukunaga.
/// A terminal CR memory slot always generates CR = 0 and remains terminal.
///
/// Reference:
/// R. Tanabe, A. S. Fukunaga,
/// IEEE CEC 2014, 1658-1665.
/// DOI: 10.1109/CEC.2014.6900380.
/// </remarks>
public sealed class LShadeSuccessHistoryMemory // Keep the state and operations for LShadeSuccessHistoryMemory together.
{ // Keep the implementation and owned state for LShadeSuccessHistoryMemory within this type.
    private readonly double[] _differentialWeights; // Keep the differential weights as state owned by this type.
    private readonly double[] _crossoverProbabilities; // Keep the crossover probabilities as state owned by this type.
    private readonly bool[] _terminalCrossover; // Keep the terminal crossover as state owned by this type.

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="capacity">Number of entries that the storage can hold.</param>
    /// <param name="initialValue">Value stored at initialization.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public LShadeSuccessHistoryMemory( // Initializes the component with the supplied settings.
        int capacity, // Number of entries that the storage can hold.
        double initialValue = 0.5) // Value stored at initialization.
    { // Establish the initial state of LShadeSuccessHistoryMemory.
        if (capacity <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(capacity)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(initialValue) || // Reject the invalid input or state before the remaining operation can use it.
            initialValue <= 0.0 || // Allow this condition as an alternative to the preceding predicate.
            initialValue > 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(initialValue)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        Capacity = capacity; // Set the capacity for later work on this path.

        _differentialWeights = // Replace the differential weights with the value returned by AllocateUninitializedArray.
            GC.AllocateUninitializedArray<double>( // Use the result of AllocateUninitializedArray to refresh the differential weights.
                capacity); // Supply capacity as input 1 to AllocateUninitializedArray.

        _crossoverProbabilities = // Replace the crossover probabilities with the value returned by AllocateUninitializedArray.
            GC.AllocateUninitializedArray<double>( // Use the result of AllocateUninitializedArray to refresh the crossover probabilities.
                capacity); // Supply capacity as input 1 to AllocateUninitializedArray.

        _terminalCrossover = // Set the terminal crossover for later work on this path.
            new bool[capacity]; // Use this value for the terminal crossover update.

        Array.Fill( // Initialize the selected region with a uniform value.
            _differentialWeights, // Supply _differentialWeights as input 1 to Fill.
            initialValue); // Supply initialValue as input 2 to Fill.

        Array.Fill( // Initialize the selected region with a uniform value.
            _crossoverProbabilities, // Supply _crossoverProbabilities as input 1 to Fill.
            initialValue); // Supply initialValue as input 2 to Fill.
    } // Complete LShadeSuccessHistoryMemory construction after its initialization steps.

    /// <summary>Number of entries the storage can hold.</summary>
    public int Capacity { get; } // Number of entries the storage can hold.

    /// <summary>The circular memory slot selected for the next history update.</summary>
    public int Position { get; private set; } // The circular memory slot selected for the next history update.

    /// <summary>Differential weights stored for the current targets.</summary>
    public ReadOnlySpan<double> DifferentialWeights => // Expose the differential weights through this member.
        _differentialWeights; // Resolve the value returned as the differential weights.

    /// <summary>Reads the differential weight associated with a stored index.</summary>
    /// <param name="index">Index of the entry to read.</param>
    /// <returns>The differential weight associated with the index.</returns>
    public double GetDifferentialWeight( // Reads the differential weight associated with a stored index.
        int index) // Index of the entry to read.
    { // Resolve the requested value from the available inputs and state.
        ValidateIndex(index); // Check the preconditions enforced by ValidateIndex before continuing.

        return _differentialWeights[index]; // Return the result of this expression to the caller.
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>Checks whether a memory slot uses terminal crossover handling.</summary>
    /// <param name="index">Index of the entry to read.</param>
    /// <returns>Whether the slot is terminal.</returns>
    public bool IsCrossoverTerminal( // Checks whether a memory slot uses terminal crossover handling.
        int index) // Index of the entry to read.
    { // Prepare the local state needed to produce the result of IsCrossoverTerminal.
        ValidateIndex(index); // Check the preconditions enforced by ValidateIndex before continuing.

        return _terminalCrossover[index]; // Return the result of this expression to the caller.
    } // End IsCrossoverTerminal after resolving its result or failure path.

    /// <summary>Reads the crossover probability associated with a stored index.</summary>
    /// <param name="index">Index of the entry to read.</param>
    /// <returns>The crossover probability associated with the index.</returns>
    public double GetCrossoverProbability( // Reads the crossover probability associated with a stored index.
        int index) // Index of the entry to read.
    { // Resolve the requested value from the available inputs and state.
        ValidateIndex(index); // Check the preconditions enforced by ValidateIndex before continuing.

        return _terminalCrossover[index] // Choose the caller-visible result according to the condition below.
            ? 0.0 // Use this value when the preceding condition holds.
            : _crossoverProbabilities[index]; // Use this alternative when the preceding condition fails.
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>Marks the current crossover memory slot as terminal and advances the write position.</summary>
    public void UpdateTerminalCrossover() // Marks the current crossover memory slot as terminal and advances the write position.
    { // Keep the intermediate state for UpdateTerminalCrossover local to this update.
        _terminalCrossover[Position] = // Store this step's value in the selected entry of _terminalCrossover.
            true; // Store the updated value for later work in this operation.

        Advance(); // Perform the advance operation before continuing with this path.
    } // Finish the update before the next search step observes the resulting state.

    /// <summary>Stores the successful-parameter means in history and advances the write position.</summary>
    /// <param name="weightedLehmerMeanCr">The weighted Lehmer mean of successful crossover probabilities.</param>
    /// <param name="weightedLehmerMeanF">The weighted Lehmer mean of successful differential weights.</param>
    public void Update( // Stores the successful-parameter means in history and advances the write position.
        double weightedLehmerMeanCr, // The weighted Lehmer mean of successful crossover probabilities.
        double weightedLehmerMeanF) // The weighted Lehmer mean of successful differential weights.
    { // Keep the intermediate state for Update local to this update.
        if (_terminalCrossover[Position]) // Use the completed condition to select whether this branch may proceed.
        { // Keep the work that depends on this condition within the guarded path.
            Advance(); // Perform the advance operation before continuing with this path.
            return; // Exit this path before performing the remaining work of the operation.
        } // Rejoin the enclosing operation after handling this condition.

        if (!double.IsFinite(weightedLehmerMeanCr) || // Reject the invalid input or state before the remaining operation can use it.
            weightedLehmerMeanCr <= 0.0 || // Allow this condition as an alternative to the preceding predicate.
            weightedLehmerMeanCr > 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(weightedLehmerMeanCr)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(weightedLehmerMeanF) || // Reject the invalid input or state before the remaining operation can use it.
            weightedLehmerMeanF <= 0.0 || // Allow this condition as an alternative to the preceding predicate.
            weightedLehmerMeanF > 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(weightedLehmerMeanF)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        _crossoverProbabilities[Position] = // Store this step's value in the selected entry of _crossoverProbabilities.
            weightedLehmerMeanCr; // Store the updated value for later work in this operation.

        _differentialWeights[Position] = // Store this step's value in the selected entry of _differentialWeights.
            weightedLehmerMeanF; // Store the updated value for later work in this operation.

        Advance(); // Perform the advance operation before continuing with this path.
    } // Finish the update before the next search step observes the resulting state.

    private void Advance() // Perform advance using the supplied inputs.
    { // Limit intermediate state for Advance to the current operation.
        Position++; // Advance the position after processing the current value.

        if (Position == Capacity) // Apply the case that requires these values to match.
        { // Keep the work that depends on this condition within the guarded path.
            Position = 0; // Set the position for later work on this path.
        } // Rejoin the enclosing operation after handling this condition.
    } // Return control to the caller after Advance completes.

    private void ValidateIndex(int index) // Check the supplied state or options before letting downstream operations use them.
    { // Check the preconditions handled by ValidateIndex.
        if ((uint)index >= // Reject the invalid input or state before the remaining operation can use it.
            (uint)Capacity) // Use this value on the right side of the range comparison.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(index)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up LShadeSuccessHistoryMemory.