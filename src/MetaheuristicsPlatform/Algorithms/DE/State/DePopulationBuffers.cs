using System.Runtime.CompilerServices; // Bring the System.Runtime.CompilerServices contracts into scope for this file.

namespace MetaheuristicsPlatform.Algorithms.DE.State; // Keep the following types in the MetaheuristicsPlatform.Algorithms.DE.State namespace.

/// <summary>
/// Flat target-major DE buffers.
/// </summary>
public sealed class DePopulationBuffers // Keep the state and operations for DePopulationBuffers together.
{ // Keep the implementation and owned state for DePopulationBuffers within this type.
    private readonly double[] _population; // Keep the population as state owned by this type.
    private readonly double[] _trialPopulation; // Keep the trial population as state owned by this type.
    private readonly double[] _fitness; // Keep the fitness as state owned by this type.
    private readonly double[] _trialFitness; // Keep the trial fitness as state owned by this type.

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="populationSize">Number of candidates for which the component is configured.</param>
    /// <param name="dimension">Number of coordinates per solution or archived vector.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public DePopulationBuffers( // Initializes the component with the supplied settings.
        int populationSize, // Number of candidates for which the component is configured.
        int dimension) // Number of coordinates per solution or archived vector.
    { // Establish the initial state of DePopulationBuffers.
        if (populationSize <= 0) // Handle the case where the active population size has no positive value.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(populationSize)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(dimension)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        PopulationSize = populationSize; // Set the population size for later work on this path.
        Dimension = dimension; // Set the dimension for later work on this path.

        int vectorCount = // Track the vector count separately from the candidate data.
            checked( // Provide the initial value for the vector count.
                populationSize * // Use the active population size as a factor in the product.
                dimension); // Use the number of decision coordinates in the multiplicative term.

        _population = // Update the parent population for the current search step.
            GC.AllocateUninitializedArray<double>( // Use the result of AllocateUninitializedArray to refresh the population.
                vectorCount); // Use the current vector count for AllocateUninitializedArray.

        _trialPopulation = // Replace the trial population with the value returned by AllocateUninitializedArray.
            GC.AllocateUninitializedArray<double>( // Use the result of AllocateUninitializedArray to refresh the trial population.
                vectorCount); // Use the current vector count for AllocateUninitializedArray.

        _fitness = // Update the fitness data for the current search step.
            GC.AllocateUninitializedArray<double>( // Use the result of AllocateUninitializedArray to refresh the fitness.
                populationSize); // Pass the active population size to AllocateUninitializedArray.

        _trialFitness = // Update the proposed fitness for the current search step.
            GC.AllocateUninitializedArray<double>( // Use the result of AllocateUninitializedArray to refresh the trial fitness.
                populationSize); // Pass the active population size to AllocateUninitializedArray.
    } // Complete DePopulationBuffers construction after its initialization steps.

    /// <summary>Number of candidates represented by this component.</summary>
    public int PopulationSize { get; } // Number of candidates represented by this component.

    /// <summary>Number of coordinates per solution.</summary>
    public int Dimension { get; } // Number of coordinates per solution.

    /// <summary>A writable view of the fitness values for the parent generation.</summary>
    public Span<double> Fitness => // Expose the fitness through this member.
        _fitness; // Resolve the value returned as the fitness.

    /// <summary>Objective values stored for the trial candidates.</summary>
    public Span<double> TrialFitness => // Expose the trial fitness through this member.
        _trialFitness; // Resolve the value returned as the trial fitness.

    /// <summary>A read-only view of the fitness values for the parent generation.</summary>
    public ReadOnlySpan<double> FitnessReadOnly => // Expose the fitness read only through this member.
        _fitness; // Resolve the value returned as the fitness read only.

    /// <summary>Reads the parent fitness at a target index.</summary>
    /// <param name="target">The zero-based target index in the population.</param>
    /// <returns>The stored parent objective.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Reads the parent fitness at a target index.
    public double GetFitness( // Expose the result of get fitness through the double contract.
        int target) // The zero-based target index in the population.
    { // Resolve the requested value from the available inputs and state.
        ValidateTarget(target); // Check the target index before accessing its parent or trial storage.
        return _fitness[target]; // Return the indexed entry from the fitness data to the caller.
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>Records the objective evaluation for a target.</summary>
    /// <param name="target">Index of the target whose state is updated.</param>
    /// <param name="value">Value supplied to the operation.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Records the objective evaluation for a target.
    public void SetFitness( // Perform set fitness using the supplied inputs.
        int target, // Index of the target whose state is updated.
        double value) // Value supplied to the operation.
    { // Limit intermediate state for SetFitness to the current operation.
        ValidateTarget(target); // Check the target index before accessing its parent or trial storage.
        _fitness[target] = value; // Write the indexed entry from the fitness data into its indexed slot.
    } // Return control to the caller after SetFitness completes.

    /// <summary>Reads the trial fitness at a target index.</summary>
    /// <param name="target">The zero-based target index in the population.</param>
    /// <returns>The stored trial objective.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Reads the trial fitness at a target index.
    public double GetTrialFitness( // Expose the result of get trial fitness through the double contract.
        int target) // The zero-based target index in the population.
    { // Resolve the requested value from the available inputs and state.
        ValidateTarget(target); // Check the target index before accessing its parent or trial storage.
        return _trialFitness[target]; // Return the indexed entry from the proposed fitness to the caller.
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>Records the objective evaluation for a trial target.</summary>
    /// <param name="target">Index of the target whose state is updated.</param>
    /// <param name="value">Value supplied to the operation.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Records the objective evaluation for a trial target.
    public void SetTrialFitness( // Perform set trial fitness using the supplied inputs.
        int target, // Index of the target whose state is updated.
        double value) // Value supplied to the operation.
    { // Limit intermediate state for SetTrialFitness to the current operation.
        ValidateTarget(target); // Check the target index before accessing its parent or trial storage.
        _trialFitness[target] = value; // Write the indexed entry from the proposed fitness into its indexed slot.
    } // Return control to the caller after SetTrialFitness completes.

    /// <summary>Exposes the parent coordinates stored at a target index.</summary>
    /// <param name="target">The zero-based target index in the population.</param>
    /// <returns>A writable view into the parent buffer.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Exposes the parent coordinates stored at a target index.
    public Span<double> GetVector(int target) // Expose the result of get vector through the Span<double> contract.
    { // Resolve the requested value from the available inputs and state.
        ValidateTarget(target); // Check the target index before accessing its parent or trial storage.

        return _population.AsSpan( // Return the result of the operation configured by the following arguments.
            target * Dimension, // Use the target candidate index in the multiplicative term.
            Dimension); // Supply Dimension as input 2 to AsSpan.
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>Exposes the parent coordinates without granting writes.</summary>
    /// <param name="target">The zero-based target index in the population.</param>
    /// <returns>A read-only view into the parent buffer.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Exposes the parent coordinates without granting writes.
    public ReadOnlySpan<double> GetVectorReadOnly(int target) // Expose the result of get vector read only through the ReadOnlySpan<double> contract.
    { // Resolve the requested value from the available inputs and state.
        ValidateTarget(target); // Check the target index before accessing its parent or trial storage.

        return _population.AsSpan( // Return the result of the operation configured by the following arguments.
            target * Dimension, // Use the target candidate index in the multiplicative term.
            Dimension); // Supply Dimension as input 2 to AsSpan.
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>Exposes the trial coordinates stored at a target index.</summary>
    /// <param name="target">The zero-based target index in the population.</param>
    /// <returns>A writable view into the trial buffer.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Exposes the trial coordinates stored at a target index.
    public Span<double> GetTrialVector(int target) // Expose the result of get trial vector through the Span<double> contract.
    { // Resolve the requested value from the available inputs and state.
        ValidateTarget(target); // Check the target index before accessing its parent or trial storage.

        return _trialPopulation.AsSpan( // Return the result of the operation configured by the following arguments.
            target * Dimension, // Use the target candidate index in the multiplicative term.
            Dimension); // Supply Dimension as input 2 to AsSpan.
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>Exposes the trial coordinates without granting writes.</summary>
    /// <param name="target">The zero-based target index in the population.</param>
    /// <returns>A read-only view into the trial buffer.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Exposes the trial coordinates without granting writes.
    public ReadOnlySpan<double> GetTrialVectorReadOnly(int target) // Expose the result of get trial vector read only through the ReadOnlySpan<double> contract.
    { // Resolve the requested value from the available inputs and state.
        ValidateTarget(target); // Check the target index before accessing its parent or trial storage.

        return _trialPopulation.AsSpan( // Return the result of the operation configured by the following arguments.
            target * Dimension, // Use the target candidate index in the multiplicative term.
            Dimension); // Supply Dimension as input 2 to AsSpan.
    } // End the lookup after resolving the requested value or its failure path.

    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Specify the runtime implementation policy for this operation.
    private void ValidateTarget(int target) // Perform validate target using the supplied inputs.
    { // Check the preconditions handled by ValidateTarget.
        if ((uint)target >= // Reject the invalid input or state before the remaining operation can use it.
            (uint)PopulationSize) // Use this value on the right side of the range comparison.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(target)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up DePopulationBuffers.