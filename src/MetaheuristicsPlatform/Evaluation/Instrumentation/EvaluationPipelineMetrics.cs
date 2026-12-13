namespace MetaheuristicsPlatform.Evaluation.Instrumentation;

/// <summary>
/// Lock-free aggregate metrics sink for evaluation pipelines.
/// </summary>
public sealed class EvaluationPipelineMetrics :
    IEvaluationPipelineMetricsSink
{ // Keep the implementation and owned state for EvaluationPipelineMetrics within this type.
    private const int HistogramBucketCount = 64;

    private long _evaluationCount;
    private long _repairCount;
    private long _improvementCount;
    private long _feedbackCount;
    private long _cacheHitCount;
    private long _cacheMissCount;

    private long _decodeTicks;
    private long _repairTicks;
    private long _improveTicks;
    private long _evaluateTicks;
    private long _feedbackTicks;
    private long _totalTicks;

    private readonly long[] _totalLatencyBuckets =
        new long[HistogramBucketCount];

    /// <summary>Records measurements associated with a completed evaluation.</summary>
    /// <param name="measurement">Measurements captured for one evaluation.</param>
    public void RecordEvaluation( // Records measurements associated with a completed evaluation.
        in EvaluationPipelineMeasurement measurement) // Measurements captured for one evaluation.
    { // Limit intermediate state for RecordEvaluation to the current operation.
        Interlocked.Increment(
            ref _evaluationCount);

        if (measurement.WasRepaired)
        {
            Interlocked.Increment(
                ref _repairCount);
        }

        if (measurement.WasImproved)
        {
            Interlocked.Increment(
                ref _improvementCount);
        }

        if (measurement.FeedbackApplied)
        {
            Interlocked.Increment(
                ref _feedbackCount);
        }

        Interlocked.Add(
            ref _decodeTicks,
            measurement.DecodeTicks);

        Interlocked.Add(
            ref _repairTicks,
            measurement.RepairTicks);

        Interlocked.Add(
            ref _improveTicks,
            measurement.ImproveTicks);

        Interlocked.Add(
            ref _evaluateTicks,
            measurement.EvaluateTicks);

        Interlocked.Add(
            ref _feedbackTicks,
            measurement.FeedbackTicks);

        Interlocked.Add(
            ref _totalTicks,
            measurement.TotalTicks);

        int bucket =
            GetHistogramBucket(
                measurement.TotalTicks);

        Interlocked.Increment(
            ref _totalLatencyBuckets[bucket]);
    } // Return control to the caller after RecordEvaluation completes.

    /// <summary>Records a request that reused an evaluation cache entry.</summary>
    public void RecordCacheHit() => // Records a request that reused an evaluation cache entry.
        Interlocked.Increment(
            ref _cacheHitCount);

    /// <summary>Records a request that required new cached evaluation work.</summary>
    public void RecordCacheMiss() => // Records a request that required new cached evaluation work.
        Interlocked.Increment(
            ref _cacheMissCount);

    /// <summary>Collects the current evaluation counters and elapsed times.</summary>
    /// <returns>The current instrumentation snapshot.</returns>
    public EvaluationPipelineMetricsSnapshot Snapshot() => // Collects the current evaluation counters and elapsed times.
        new(
            Interlocked.Read(
                ref _evaluationCount),
            Interlocked.Read(
                ref _repairCount),
            Interlocked.Read(
                ref _improvementCount),
            Interlocked.Read(
                ref _feedbackCount),
            Interlocked.Read(
                ref _cacheHitCount),
            Interlocked.Read(
                ref _cacheMissCount),
            Interlocked.Read(
                ref _decodeTicks),
            Interlocked.Read(
                ref _repairTicks),
            Interlocked.Read(
                ref _improveTicks),
            Interlocked.Read(
                ref _evaluateTicks),
            Interlocked.Read(
                ref _feedbackTicks),
            Interlocked.Read(
                ref _totalTicks));

    /// <summary>Copies the accumulated total evaluation latency distribution.</summary>
    /// <returns>A snapshot of the latency histogram.</returns>
    public EvaluationLatencyHistogramSnapshot // Copies the accumulated total evaluation latency distribution.
        GetTotalLatencyHistogram()
    { // Resolve the requested value from the available inputs and state.
        long[] copy =
            new long[HistogramBucketCount];

        for (int i = 0;
             i < copy.Length;
             i++)
        { // Process the current item selected by the i index.
            copy[i] =
                Interlocked.Read(
                    ref _totalLatencyBuckets[i]);
        } // Finish the current indexed update before advancing i.

        return new EvaluationLatencyHistogramSnapshot( // Package this path's result using EvaluationLatencyHistogramSnapshot.
            copy);
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>Clears the accumulated instrumentation counters and timing data.</summary>
    public void Reset() // Clears the accumulated instrumentation counters and timing data.
    { // Remove prior operation state before it can affect subsequent work.
        Interlocked.Exchange(
            ref _evaluationCount,
            0);

        Interlocked.Exchange(
            ref _repairCount,
            0);

        Interlocked.Exchange(
            ref _improvementCount,
            0);

        Interlocked.Exchange(
            ref _feedbackCount,
            0);

        Interlocked.Exchange(
            ref _cacheHitCount,
            0);

        Interlocked.Exchange(
            ref _cacheMissCount,
            0);

        Interlocked.Exchange(
            ref _decodeTicks,
            0);

        Interlocked.Exchange(
            ref _repairTicks,
            0);

        Interlocked.Exchange(
            ref _improveTicks,
            0);

        Interlocked.Exchange(
            ref _evaluateTicks,
            0);

        Interlocked.Exchange(
            ref _feedbackTicks,
            0);

        Interlocked.Exchange(
            ref _totalTicks,
            0);

        for (int i = 0;
             i < _totalLatencyBuckets.Length;
             i++)
        { // Process the current item selected by the i index.
            Interlocked.Exchange(
                ref _totalLatencyBuckets[i],
                0);
        } // Finish the current indexed update before advancing i.
    } // Complete the reset before another operation uses this state.

    private static int GetHistogramBucket(
        long ticks)
    { // Resolve the requested value from the available inputs and state.
        ulong value =
            (ulong)Math.Max(
                1L,
                ticks);

        int bucket =
            System.Numerics.BitOperations.Log2(
                value);

        return Math.Min(
            HistogramBucketCount - 1,
            bucket);
    } // End the lookup after resolving the requested value or its failure path.
} // End the scope of the members that make up EvaluationPipelineMetrics.