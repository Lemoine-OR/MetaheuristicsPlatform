namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>
/// Circular success-history memory for SHADE control parameters.
/// </summary>
/// <remarks>
/// Reference:
/// R. Tanabe, A. Fukunaga,
/// "Success-History Based Parameter Adaptation for Differential Evolution",
/// IEEE CEC 2013, 71-78.
/// DOI: 10.1109/CEC.2013.6557555.
/// </remarks>
public sealed class ShadeSuccessHistoryMemory // Keep the state and operations for ShadeSuccessHistoryMemory together.
{ // Keep the implementation and owned state for ShadeSuccessHistoryMemory within this type.
    private readonly double[] _differentialWeights; // Keep the differential weights as state owned by this type.
    private readonly double[] _crossoverProbabilities; // Keep the crossover probabilities as state owned by this type.

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="capacity">Number of entries that the storage can hold.</param>
    /// <param name="initialValue">Value stored at initialization.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public ShadeSuccessHistoryMemory( // Initializes the component with the supplied settings.
        int capacity, // Number of entries that the storage can hold.
        double initialValue = 0.5) // Value stored at initialization.
    { // Establish the initial state of ShadeSuccessHistoryMemory.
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

        Array.Fill( // Initialize the selected region with a uniform value.
            _differentialWeights, // Supply _differentialWeights as input 1 to Fill.
            initialValue); // Supply initialValue as input 2 to Fill.

        Array.Fill( // Initialize the selected region with a uniform value.
            _crossoverProbabilities, // Supply _crossoverProbabilities as input 1 to Fill.
            initialValue); // Supply initialValue as input 2 to Fill.
    } // Complete ShadeSuccessHistoryMemory construction after its initialization steps.

    /// <summary>Number of entries the storage can hold.</summary>
    public int Capacity { get; } // Number of entries the storage can hold.

    /// <summary>The circular memory slot selected for the next history update.</summary>
    public int Position { get; private set; } // The circular memory slot selected for the next history update.

    /// <summary>Differential weights stored for the current targets.</summary>
    public ReadOnlySpan<double> DifferentialWeights => // Expose the differential weights through this member.
        _differentialWeights; // Resolve the value returned as the differential weights.

    /// <summary>A read-only view of the stored crossover history.</summary>
    public ReadOnlySpan<double> CrossoverProbabilities => // Expose the crossover probabilities through this member.
        _crossoverProbabilities; // Resolve the value returned as the crossover probabilities.

    /// <summary>Reads the differential weight associated with a stored index.</summary>
    /// <param name="index">Index of the entry to read.</param>
    /// <returns>The differential weight associated with the index.</returns>
    public double GetDifferentialWeight( // Reads the differential weight associated with a stored index.
        int index) // Index of the entry to read.
    { // Resolve the requested value from the available inputs and state.
        ValidateIndex(index); // Check the preconditions enforced by ValidateIndex before continuing.

        return _differentialWeights[index]; // Return the result of this expression to the caller.
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>Reads the crossover probability associated with a stored index.</summary>
    /// <param name="index">Index of the entry to read.</param>
    /// <returns>The crossover probability associated with the index.</returns>
    public double GetCrossoverProbability( // Reads the crossover probability associated with a stored index.
        int index) // Index of the entry to read.
    { // Resolve the requested value from the available inputs and state.
        ValidateIndex(index); // Check the preconditions enforced by ValidateIndex before continuing.

        return _crossoverProbabilities[index]; // Return the result of this expression to the caller.
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>Stores the successful-parameter means in history and advances the write position.</summary>
    /// <param name="weightedArithmeticMeanCr">The weighted arithmetic mean of successful crossover probabilities.</param>
    /// <param name="weightedLehmerMeanF">The weighted Lehmer mean of successful differential weights.</param>
    public void Update( // Stores the successful-parameter means in history and advances the write position.
        double weightedArithmeticMeanCr, // The weighted arithmetic mean of successful crossover probabilities.
        double weightedLehmerMeanF) // The weighted Lehmer mean of successful differential weights.
    { // Keep the intermediate state for Update local to this update.
        if (!double.IsFinite(weightedArithmeticMeanCr) || // Reject the invalid input or state before the remaining operation can use it.
            weightedArithmeticMeanCr < 0.0 || // Allow this condition as an alternative to the preceding predicate.
            weightedArithmeticMeanCr > 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(weightedArithmeticMeanCr)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(weightedLehmerMeanF) || // Reject the invalid input or state before the remaining operation can use it.
            weightedLehmerMeanF <= 0.0 || // Allow this condition as an alternative to the preceding predicate.
            weightedLehmerMeanF > 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(weightedLehmerMeanF)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        _crossoverProbabilities[Position] = // Store this step's value in the selected entry of _crossoverProbabilities.
            weightedArithmeticMeanCr; // Store the updated value for later work in this operation.

        _differentialWeights[Position] = // Store this step's value in the selected entry of _differentialWeights.
            weightedLehmerMeanF; // Store the updated value for later work in this operation.

        Position++; // Advance the position after processing the current value.

        if (Position == Capacity) // Apply the case that requires these values to match.
        { // Keep the work that depends on this condition within the guarded path.
            Position = 0; // Set the position for later work on this path.
        } // Rejoin the enclosing operation after handling this condition.
    } // Finish the update before the next search step observes the resulting state.

    private void ValidateIndex(int index) // Check the supplied state or options before letting downstream operations use them.
    { // Check the preconditions handled by ValidateIndex.
        if ((uint)index >= // Reject the invalid input or state before the remaining operation can use it.
            (uint)Capacity) // Use this value on the right side of the range comparison.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(index)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up ShadeSuccessHistoryMemory.