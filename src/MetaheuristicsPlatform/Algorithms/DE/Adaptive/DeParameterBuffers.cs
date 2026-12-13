using System.Runtime.CompilerServices;

namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive;

/// <summary>
/// Reusable flat parameter storage for adaptive DE variants.
/// Parent parameters represent inherited state; trial parameters represent the
/// values proposed for the current generation.
/// </summary>
public sealed class DeParameterBuffers
{
    private readonly double[] _parentF;
    private readonly double[] _parentCr;
    private readonly double[] _trialF;
    private readonly double[] _trialCr;

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="capacity">Number of entries that the storage can hold.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public DeParameterBuffers(int capacity)
    { // Establish the initial state of DeParameterBuffers.
        if (capacity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(capacity));
        }

        Capacity = capacity;

        _parentF =
            GC.AllocateUninitializedArray<double>(
                capacity);

        _parentCr =
            GC.AllocateUninitializedArray<double>(
                capacity);

        _trialF =
            GC.AllocateUninitializedArray<double>(
                capacity);

        _trialCr =
            GC.AllocateUninitializedArray<double>(
                capacity);
    } // Complete DeParameterBuffers construction after its initialization steps.

    /// <summary>Number of entries the storage can hold.</summary>
    public int Capacity { get; }

    /// <summary>Differential weights stored for the parent population.</summary>
    public Span<double> ParentDifferentialWeights =>
        _parentF;

    /// <summary>Crossover probabilities stored for the parent population.</summary>
    public Span<double> ParentCrossoverProbabilities =>
        _parentCr;

    /// <summary>Differential weights assigned to trial candidates.</summary>
    public Span<double> TrialDifferentialWeights =>
        _trialF;

    /// <summary>Crossover probabilities assigned to trial candidates.</summary>
    public Span<double> TrialCrossoverProbabilities =>
        _trialCr;

    /// <summary>Reads the control parameters currently associated with a parent.</summary>
    /// <param name="target">The zero-based target index in the population.</param>
    /// <returns>The parent&apos;s differential weight and crossover probability.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DeControlParameters GetParent(int target)
    {
        ValidateTarget(target);

        return new DeControlParameters(
            _parentF[target],
            _parentCr[target]);
    }

    /// <summary>Reads the control parameters currently associated with a trial.</summary>
    /// <param name="target">The zero-based target index in the population.</param>
    /// <returns>The trial&apos;s differential weight and crossover probability.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DeControlParameters GetTrial(int target)
    {
        ValidateTarget(target);

        return new DeControlParameters(
            _trialF[target],
            _trialCr[target]);
    }

    /// <summary>Writes the control parameters associated with a parent.</summary>
    /// <param name="target">The zero-based target index in the population.</param>
    /// <param name="parameters">Settings supplied to the session.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetParent(
        int target,
        in DeControlParameters parameters)
    {
        ValidateTarget(target);

        _parentF[target] =
            parameters.DifferentialWeight;

        _parentCr[target] =
            parameters.CrossoverProbability;
    }

    /// <summary>Stores the control parameters used to generate a trial.</summary>
    /// <param name="target">The zero-based target index in the population.</param>
    /// <param name="parameters">Settings supplied to the session.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetTrial(
        int target,
        in DeControlParameters parameters)
    {
        ValidateTarget(target);

        _trialF[target] =
            parameters.DifferentialWeight;

        _trialCr[target] =
            parameters.CrossoverProbability;
    }

    /// <summary>Promotes a trial&apos;s control parameters to the parent slot.</summary>
    /// <param name="target">The zero-based target index in the population.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AcceptTrial(int target)
    {
        ValidateTarget(target);

        _parentF[target] =
            _trialF[target];

        _parentCr[target] =
            _trialCr[target];
    }

    private void ValidateTarget(int target)
    { // Check the preconditions handled by ValidateTarget.
        if ((uint)target >=
            (uint)Capacity)
        {
            throw new ArgumentOutOfRangeException(
                nameof(target));
        }
    } // Return normally once the applicable validation checks have passed.
}