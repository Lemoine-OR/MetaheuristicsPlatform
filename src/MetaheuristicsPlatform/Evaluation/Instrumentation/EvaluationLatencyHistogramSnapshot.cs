namespace MetaheuristicsPlatform.Evaluation.Instrumentation;

/// <summary>
/// Power-of-two histogram of complete pipeline latency in raw Stopwatch ticks.
/// Bucket i contains values in approximately [2^i, 2^(i+1)) ticks.
/// </summary>
public sealed class EvaluationLatencyHistogramSnapshot
{
    internal EvaluationLatencyHistogramSnapshot(long[] buckets)
    { // Establish the initial state of EvaluationLatencyHistogramSnapshot.
        Buckets = buckets;
    } // Complete EvaluationLatencyHistogramSnapshot construction after its initialization steps.

    /// <summary>The observation counts indexed by latency bucket.</summary>
    public IReadOnlyList<long> Buckets { get; } // The observation counts indexed by latency bucket.

    /// <summary>Total number of observations recorded by the component.</summary>
    public long TotalObservations // Total number of observations recorded by the component.
    {
        get
        {
            long total = 0;

            for (int i = 0; i < Buckets.Count; i++)
            {
                total += Buckets[i];
            }

            return total;
        }
    }

    /// <summary>Resolves the time boundary associated with a histogram bucket.</summary>
    /// <param name="bucketIndex">The zero-based index of the latency bucket.</param>
    /// <returns>The approximate upper bound for the bucket.</returns>
    public TimeSpan GetApproximateUpperBound(int bucketIndex) // Resolves the time boundary associated with a histogram bucket.
    {
        if ((uint)bucketIndex >= (uint)Buckets.Count)
        {
            throw new ArgumentOutOfRangeException(
                nameof(bucketIndex));
        }

        double upperTicks =
            Math.Pow(
                2.0,
                bucketIndex + 1);

        return TimeSpan.FromSeconds(
            upperTicks /
            System.Diagnostics.Stopwatch.Frequency);
    }
}