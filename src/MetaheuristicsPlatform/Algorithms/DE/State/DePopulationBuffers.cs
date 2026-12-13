using System.Runtime.CompilerServices;

namespace MetaheuristicsPlatform.Algorithms.DE.State;

/// <summary>
/// Flat target-major DE buffers.
/// </summary>
public sealed class DePopulationBuffers
{ // Keep the implementation and owned state for DePopulationBuffers within this type.
    private readonly double[] _population;
    private readonly double[] _trialPopulation;
    private readonly double[] _fitness;
    private readonly double[] _trialFitness;

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="populationSize">Number of candidates for which the component is configured.</param>
    /// <param name="dimension">Number of coordinates per solution or archived vector.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public DePopulationBuffers( // Initializes the component with the supplied settings.
        int populationSize, // Number of candidates for which the component is configured.
        int dimension) // Number of coordinates per solution or archived vector.
    { // Establish the initial state of DePopulationBuffers.
        if (populationSize <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(populationSize));
        } // Continue into the operation only when the guard permits it.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(dimension));
        } // Continue into the operation only when the guard permits it.

        PopulationSize = populationSize;
        Dimension = dimension;

        int vectorCount =
            checked(
                populationSize *
                dimension);

        _population =
            GC.AllocateUninitializedArray<double>(
                vectorCount);

        _trialPopulation =
            GC.AllocateUninitializedArray<double>(
                vectorCount);

        _fitness =
            GC.AllocateUninitializedArray<double>(
                populationSize);

        _trialFitness =
            GC.AllocateUninitializedArray<double>(
                populationSize);
    } // Complete DePopulationBuffers construction after its initialization steps.

    /// <summary>Number of candidates represented by this component.</summary>
    public int PopulationSize { get; } // Number of candidates represented by this component.

    /// <summary>Number of coordinates per solution.</summary>
    public int Dimension { get; } // Number of coordinates per solution.

    /// <summary>A writable view of the fitness values for the parent generation.</summary>
    public Span<double> Fitness =>
        _fitness;

    /// <summary>Objective values stored for the trial candidates.</summary>
    public Span<double> TrialFitness =>
        _trialFitness;

    /// <summary>A read-only view of the fitness values for the parent generation.</summary>
    public ReadOnlySpan<double> FitnessReadOnly =>
        _fitness;

    /// <summary>Reads the parent fitness at a target index.</summary>
    /// <param name="target">The zero-based target index in the population.</param>
    /// <returns>The stored parent objective.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Reads the parent fitness at a target index.
    public double GetFitness(
        int target) // The zero-based target index in the population.
    {
        ValidateTarget(target);
        return _fitness[target];
    }

    /// <summary>Records the objective evaluation for a target.</summary>
    /// <param name="target">Index of the target whose state is updated.</param>
    /// <param name="value">Value supplied to the operation.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Records the objective evaluation for a target.
    public void SetFitness(
        int target, // Index of the target whose state is updated.
        double value) // Value supplied to the operation.
    {
        ValidateTarget(target);
        _fitness[target] = value;
    }

    /// <summary>Reads the trial fitness at a target index.</summary>
    /// <param name="target">The zero-based target index in the population.</param>
    /// <returns>The stored trial objective.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Reads the trial fitness at a target index.
    public double GetTrialFitness(
        int target) // The zero-based target index in the population.
    {
        ValidateTarget(target);
        return _trialFitness[target];
    }

    /// <summary>Records the objective evaluation for a trial target.</summary>
    /// <param name="target">Index of the target whose state is updated.</param>
    /// <param name="value">Value supplied to the operation.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Records the objective evaluation for a trial target.
    public void SetTrialFitness(
        int target, // Index of the target whose state is updated.
        double value) // Value supplied to the operation.
    {
        ValidateTarget(target);
        _trialFitness[target] = value;
    }

    /// <summary>Exposes the parent coordinates stored at a target index.</summary>
    /// <param name="target">The zero-based target index in the population.</param>
    /// <returns>A writable view into the parent buffer.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Exposes the parent coordinates stored at a target index.
    public Span<double> GetVector(int target)
    {
        ValidateTarget(target);

        return _population.AsSpan(
            target * Dimension,
            Dimension);
    }

    /// <summary>Exposes the parent coordinates without granting writes.</summary>
    /// <param name="target">The zero-based target index in the population.</param>
    /// <returns>A read-only view into the parent buffer.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Exposes the parent coordinates without granting writes.
    public ReadOnlySpan<double> GetVectorReadOnly(int target)
    {
        ValidateTarget(target);

        return _population.AsSpan(
            target * Dimension,
            Dimension);
    }

    /// <summary>Exposes the trial coordinates stored at a target index.</summary>
    /// <param name="target">The zero-based target index in the population.</param>
    /// <returns>A writable view into the trial buffer.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Exposes the trial coordinates stored at a target index.
    public Span<double> GetTrialVector(int target)
    {
        ValidateTarget(target);

        return _trialPopulation.AsSpan(
            target * Dimension,
            Dimension);
    }

    /// <summary>Exposes the trial coordinates without granting writes.</summary>
    /// <param name="target">The zero-based target index in the population.</param>
    /// <returns>A read-only view into the trial buffer.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Exposes the trial coordinates without granting writes.
    public ReadOnlySpan<double> GetTrialVectorReadOnly(int target)
    {
        ValidateTarget(target);

        return _trialPopulation.AsSpan(
            target * Dimension,
            Dimension);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ValidateTarget(int target)
    { // Check the preconditions handled by ValidateTarget.
        if ((uint)target >=
            (uint)PopulationSize)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(target));
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up DePopulationBuffers.