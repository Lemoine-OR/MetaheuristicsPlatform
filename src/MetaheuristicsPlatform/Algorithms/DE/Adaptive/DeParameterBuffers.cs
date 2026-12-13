using System.Runtime.CompilerServices; // Bring the System.Runtime.CompilerServices contracts into scope for this file.

namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>
/// Reusable flat parameter storage for adaptive DE variants.
/// Parent parameters represent inherited state; trial parameters represent the
/// values proposed for the current generation.
/// </summary>
public sealed class DeParameterBuffers // Keep the state and operations for DeParameterBuffers together.
{ // Keep the implementation and owned state for DeParameterBuffers within this type.
    private readonly double[] _parentF; // Keep the parent f as state owned by this type.
    private readonly double[] _parentCr; // Keep the parent cr as state owned by this type.
    private readonly double[] _trialF; // Keep the trial f as state owned by this type.
    private readonly double[] _trialCr; // Keep the trial cr as state owned by this type.

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="capacity">Number of entries that the storage can hold.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public DeParameterBuffers(int capacity) // Initializes the component with the supplied settings.
    { // Establish the initial state of DeParameterBuffers.
        if (capacity <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(capacity)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        Capacity = capacity; // Set the capacity for later work on this path.

        _parentF = // Replace the parent f with the value returned by AllocateUninitializedArray.
            GC.AllocateUninitializedArray<double>( // Use the result of AllocateUninitializedArray to refresh the parent f.
                capacity); // Supply capacity as input 1 to AllocateUninitializedArray.

        _parentCr = // Replace the parent cr with the value returned by AllocateUninitializedArray.
            GC.AllocateUninitializedArray<double>( // Use the result of AllocateUninitializedArray to refresh the parent cr.
                capacity); // Supply capacity as input 1 to AllocateUninitializedArray.

        _trialF = // Replace the trial f with the value returned by AllocateUninitializedArray.
            GC.AllocateUninitializedArray<double>( // Use the result of AllocateUninitializedArray to refresh the trial f.
                capacity); // Supply capacity as input 1 to AllocateUninitializedArray.

        _trialCr = // Replace the trial cr with the value returned by AllocateUninitializedArray.
            GC.AllocateUninitializedArray<double>( // Use the result of AllocateUninitializedArray to refresh the trial cr.
                capacity); // Supply capacity as input 1 to AllocateUninitializedArray.
    } // Complete DeParameterBuffers construction after its initialization steps.

    /// <summary>Number of entries the storage can hold.</summary>
    public int Capacity { get; } // Number of entries the storage can hold.

    /// <summary>Differential weights stored for the parent population.</summary>
    public Span<double> ParentDifferentialWeights => // Expose the parent differential weights through this member.
        _parentF; // Resolve the value returned as the parent differential weights.

    /// <summary>Crossover probabilities stored for the parent population.</summary>
    public Span<double> ParentCrossoverProbabilities => // Expose the parent crossover probabilities through this member.
        _parentCr; // Resolve the value returned as the parent crossover probabilities.

    /// <summary>Differential weights assigned to trial candidates.</summary>
    public Span<double> TrialDifferentialWeights => // Expose the trial differential weights through this member.
        _trialF; // Resolve the value returned as the trial differential weights.

    /// <summary>Crossover probabilities assigned to trial candidates.</summary>
    public Span<double> TrialCrossoverProbabilities => // Expose the trial crossover probabilities through this member.
        _trialCr; // Resolve the value returned as the trial crossover probabilities.

    /// <summary>Reads the control parameters currently associated with a parent.</summary>
    /// <param name="target">The zero-based target index in the population.</param>
    /// <returns>The parent&apos;s differential weight and crossover probability.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Reads the control parameters currently associated with a parent.
    public DeControlParameters GetParent(int target) // Expose the result of get parent through the DeControlParameters contract.
    { // Resolve the requested value from the available inputs and state.
        ValidateTarget(target); // Check the target index before accessing its parent or trial storage.

        return new DeControlParameters( // Package this path's result using DeControlParameters.
            _parentF[target], // Read the selected entry for input 1 to DeControlParameters.
            _parentCr[target]); // Read the selected entry for input 2 to DeControlParameters.
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>Reads the control parameters currently associated with a trial.</summary>
    /// <param name="target">The zero-based target index in the population.</param>
    /// <returns>The trial&apos;s differential weight and crossover probability.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Reads the control parameters currently associated with a trial.
    public DeControlParameters GetTrial(int target) // Expose the result of get trial through the DeControlParameters contract.
    { // Resolve the requested value from the available inputs and state.
        ValidateTarget(target); // Check the target index before accessing its parent or trial storage.

        return new DeControlParameters( // Package this path's result using DeControlParameters.
            _trialF[target], // Read the selected entry for input 1 to DeControlParameters.
            _trialCr[target]); // Read the selected entry for input 2 to DeControlParameters.
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>Writes the control parameters associated with a parent.</summary>
    /// <param name="target">The zero-based target index in the population.</param>
    /// <param name="parameters">Settings supplied to the session.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Writes the control parameters associated with a parent.
    public void SetParent( // Perform set parent using the supplied inputs.
        int target, // The zero-based target index in the population.
        in DeControlParameters parameters) // Settings supplied to the session.
    { // Limit intermediate state for SetParent to the current operation.
        ValidateTarget(target); // Check the target index before accessing its parent or trial storage.

        _parentF[target] = // Store this step's value in the selected entry of _parentF.
            parameters.DifferentialWeight; // Store the updated value for later work in this operation.

        _parentCr[target] = // Store this step's value in the selected entry of _parentCr.
            parameters.CrossoverProbability; // Store the updated value for later work in this operation.
    } // Return control to the caller after SetParent completes.

    /// <summary>Stores the control parameters used to generate a trial.</summary>
    /// <param name="target">The zero-based target index in the population.</param>
    /// <param name="parameters">Settings supplied to the session.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Stores the control parameters used to generate a trial.
    public void SetTrial( // Perform set trial using the supplied inputs.
        int target, // The zero-based target index in the population.
        in DeControlParameters parameters) // Settings supplied to the session.
    { // Limit intermediate state for SetTrial to the current operation.
        ValidateTarget(target); // Check the target index before accessing its parent or trial storage.

        _trialF[target] = // Store this step's value in the selected entry of _trialF.
            parameters.DifferentialWeight; // Store the updated value for later work in this operation.

        _trialCr[target] = // Store this step's value in the selected entry of _trialCr.
            parameters.CrossoverProbability; // Store the updated value for later work in this operation.
    } // Return control to the caller after SetTrial completes.

    /// <summary>Promotes a trial&apos;s control parameters to the parent slot.</summary>
    /// <param name="target">The zero-based target index in the population.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Promotes a trial's control parameters to the parent slot.
    public void AcceptTrial(int target) // Perform accept trial using the supplied inputs.
    { // Limit intermediate state for AcceptTrial to the current operation.
        ValidateTarget(target); // Check the target index before accessing its parent or trial storage.

        _parentF[target] = // Store this step's value in the selected entry of _parentF.
            _trialF[target]; // Read the selected indexed value into the selected buffer entry.

        _parentCr[target] = // Store this step's value in the selected entry of _parentCr.
            _trialCr[target]; // Read the selected indexed value into the selected buffer entry.
    } // Return control to the caller after AcceptTrial completes.

    private void ValidateTarget(int target) // Check the supplied state or options before letting downstream operations use them.
    { // Check the preconditions handled by ValidateTarget.
        if ((uint)target >= // Reject the invalid input or state before the remaining operation can use it.
            (uint)Capacity) // Use this value on the right side of the range comparison.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(target)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up DeParameterBuffers.