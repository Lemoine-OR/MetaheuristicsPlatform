using System.Runtime.CompilerServices;

namespace MetaheuristicsPlatform.Algorithms.DE.State;

/// <summary>
/// Flat target-major DE buffers.
/// </summary>
public sealed class DePopulationBuffers
{
    private readonly double[] _population;
    private readonly double[] _trialPopulation;
    private readonly double[] _fitness;
    private readonly double[] _trialFitness;

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="populationSize">Number of candidates for which the component is configured.</param>
    /// <param name="dimension">Number of coordinates per solution or archived vector.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public DePopulationBuffers(
        int populationSize,
        int dimension)
    {
        if (populationSize <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(populationSize));
        }

        if (dimension <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(dimension));
        }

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
    }

    /// <summary>Number of candidates represented by this component.</summary>
    public int PopulationSize { get; }

    /// <summary>Number of coordinates per solution.</summary>
    public int Dimension { get; }

    public Span<double> Fitness =>
        _fitness;

    /// <summary>Objective values stored for the trial candidates.</summary>
    public Span<double> TrialFitness =>
        _trialFitness;

    public ReadOnlySpan<double> FitnessReadOnly =>
        _fitness;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double GetFitness(
        int target)
    {
        ValidateTarget(target);
        return _fitness[target];
    }

    /// <summary>Records the objective evaluation for a target.</summary>
    /// <param name="target">Index of the target whose state is updated.</param>
    /// <param name="value">Value supplied to the operation.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetFitness(
        int target,
        double value)
    {
        ValidateTarget(target);
        _fitness[target] = value;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double GetTrialFitness(
        int target)
    {
        ValidateTarget(target);
        return _trialFitness[target];
    }

    /// <summary>Records the objective evaluation for a trial target.</summary>
    /// <param name="target">Index of the target whose state is updated.</param>
    /// <param name="value">Value supplied to the operation.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetTrialFitness(
        int target,
        double value)
    {
        ValidateTarget(target);
        _trialFitness[target] = value;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Span<double> GetVector(int target)
    {
        ValidateTarget(target);

        return _population.AsSpan(
            target * Dimension,
            Dimension);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<double> GetVectorReadOnly(int target)
    {
        ValidateTarget(target);

        return _population.AsSpan(
            target * Dimension,
            Dimension);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Span<double> GetTrialVector(int target)
    {
        ValidateTarget(target);

        return _trialPopulation.AsSpan(
            target * Dimension,
            Dimension);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<double> GetTrialVectorReadOnly(int target)
    {
        ValidateTarget(target);

        return _trialPopulation.AsSpan(
            target * Dimension,
            Dimension);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ValidateTarget(int target)
    {
        if ((uint)target >=
            (uint)PopulationSize)
        {
            throw new ArgumentOutOfRangeException(
                nameof(target));
        }
    }
}