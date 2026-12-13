namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive;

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
public sealed class LShadeSuccessHistoryMemory
{
    private readonly double[] _differentialWeights;
    private readonly double[] _crossoverProbabilities;
    private readonly bool[] _terminalCrossover;

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="capacity">Number of entries that the storage can hold.</param>
    /// <param name="initialValue">Value stored at initialization.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public LShadeSuccessHistoryMemory(
        int capacity,
        double initialValue = 0.5)
    { // Establish the initial state of LShadeSuccessHistoryMemory.
        if (capacity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(capacity));
        }

        if (!double.IsFinite(initialValue) ||
            initialValue <= 0.0 ||
            initialValue > 1.0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(initialValue));
        }

        Capacity = capacity;

        _differentialWeights =
            GC.AllocateUninitializedArray<double>(
                capacity);

        _crossoverProbabilities =
            GC.AllocateUninitializedArray<double>(
                capacity);

        _terminalCrossover =
            new bool[capacity];

        Array.Fill(
            _differentialWeights,
            initialValue);

        Array.Fill(
            _crossoverProbabilities,
            initialValue);
    } // Complete LShadeSuccessHistoryMemory construction after its initialization steps.

    /// <summary>Number of entries the storage can hold.</summary>
    public int Capacity { get; }

    /// <summary>The circular memory slot selected for the next history update.</summary>
    public int Position { get; private set; }

    /// <summary>Differential weights stored for the current targets.</summary>
    public ReadOnlySpan<double> DifferentialWeights =>
        _differentialWeights;

    /// <summary>Reads the differential weight associated with a stored index.</summary>
    /// <param name="index">Index of the entry to read.</param>
    /// <returns>The differential weight associated with the index.</returns>
    public double GetDifferentialWeight(
        int index)
    {
        ValidateIndex(index);

        return _differentialWeights[index];
    }

    /// <summary>Checks whether a memory slot uses terminal crossover handling.</summary>
    /// <param name="index">Index of the entry to read.</param>
    /// <returns>Whether the slot is terminal.</returns>
    public bool IsCrossoverTerminal(
        int index)
    {
        ValidateIndex(index);

        return _terminalCrossover[index];
    }

    /// <summary>Reads the crossover probability associated with a stored index.</summary>
    /// <param name="index">Index of the entry to read.</param>
    /// <returns>The crossover probability associated with the index.</returns>
    public double GetCrossoverProbability(
        int index)
    {
        ValidateIndex(index);

        return _terminalCrossover[index]
            ? 0.0
            : _crossoverProbabilities[index];
    }

    /// <summary>Marks the current crossover memory slot as terminal and advances the write position.</summary>
    public void UpdateTerminalCrossover()
    {
        _terminalCrossover[Position] =
            true;

        Advance();
    }

    /// <summary>Stores the successful-parameter means in history and advances the write position.</summary>
    /// <param name="weightedLehmerMeanCr">The weighted Lehmer mean of successful crossover probabilities.</param>
    /// <param name="weightedLehmerMeanF">The weighted Lehmer mean of successful differential weights.</param>
    public void Update(
        double weightedLehmerMeanCr,
        double weightedLehmerMeanF)
    {
        if (_terminalCrossover[Position])
        {
            Advance();
            return;
        }

        if (!double.IsFinite(weightedLehmerMeanCr) ||
            weightedLehmerMeanCr <= 0.0 ||
            weightedLehmerMeanCr > 1.0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(weightedLehmerMeanCr));
        }

        if (!double.IsFinite(weightedLehmerMeanF) ||
            weightedLehmerMeanF <= 0.0 ||
            weightedLehmerMeanF > 1.0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(weightedLehmerMeanF));
        }

        _crossoverProbabilities[Position] =
            weightedLehmerMeanCr;

        _differentialWeights[Position] =
            weightedLehmerMeanF;

        Advance();
    }

    private void Advance()
    {
        Position++;

        if (Position == Capacity)
        {
            Position = 0;
        }
    }

    private void ValidateIndex(int index)
    { // Check the preconditions handled by ValidateIndex.
        if ((uint)index >=
            (uint)Capacity)
        {
            throw new ArgumentOutOfRangeException(
                nameof(index));
        }
    } // Return normally once the applicable validation checks have passed.
}