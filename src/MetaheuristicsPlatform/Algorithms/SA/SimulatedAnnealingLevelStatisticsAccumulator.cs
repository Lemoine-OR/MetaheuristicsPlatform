namespace MetaheuristicsPlatform.Algorithms.SA;

/// <summary>
/// Allocation-free Welford accumulator used only when an adaptive statistical
/// cooling schedule requests level objective statistics.
/// </summary>
internal struct SimulatedAnnealingLevelStatisticsAccumulator
{
    private long _count;
    private double _mean;
    // Unnormalized sum of squared deviations from the current running mean.
    private double _m2;

    public long Count => _count;

    public double Mean =>
        _count == 0
            ? double.NaN
            : _mean;

    public double PopulationVariance =>
        _count < 2
            ? 0.0
            : _m2 / _count;

    // Update the first two moments online in O(1) time and storage per sample.
    public void Record(double value)
    {
        if (!double.IsFinite(value))
        {
            throw new InvalidOperationException(
                "Statistical SA cooling requires finite objective values.");
        }

        // Preserve the difference from the previous mean before incorporating the new sample.
        _count++;

        double delta =
            value -
            _mean;

        _mean +=
            delta /
            _count;

        // Weight the old residual by the new residual to update the centered sum of squares.
        double delta2 =
            value -
            _mean;

        _m2 +=
            delta *
            delta2;
    }

    // Each statistical cooling update sees an independent fixed-temperature window.
    public void Reset()
    {
        _count = 0;
        _mean = 0.0;
        _m2 = 0.0;
    }
}
