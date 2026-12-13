namespace MetaheuristicsPlatform.Evaluation.Instrumentation;

/// <summary>
/// Atomic point-in-time snapshot of aggregate pipeline metrics.
/// Tick values use <see cref="System.Diagnostics.Stopwatch.Frequency"/>.
/// </summary>
public readonly record struct EvaluationPipelineMetricsSnapshot(
    long EvaluationCount,
    long RepairCount,
    long ImprovementCount,
    long FeedbackCount,
    long CacheHitCount,
    long CacheMissCount,
    long DecodeTicks,
    long RepairTicks,
    long ImproveTicks,
    long EvaluateTicks,
    long FeedbackTicks,
    long TotalTicks)
{ // Keep the implementation and owned state for EvaluationPipelineMetricsSnapshot within this type.
    /// <summary>The fraction of cache lookups that found a stored evaluation.</summary>
    public double CacheHitRatio =>
        CacheHitCount + CacheMissCount == 0
            ? 0.0
            : (double)CacheHitCount /
              (CacheHitCount + CacheMissCount);

    /// <summary>Accumulated duration of the recorded operations.</summary>
    public TimeSpan TotalTime =>
        FromStopwatchTicks(TotalTicks);

    /// <summary>The cumulative time spent decoding candidates.</summary>
    public TimeSpan DecodeTime =>
        FromStopwatchTicks(DecodeTicks);

    /// <summary>Accumulated time attributed to repair operations.</summary>
    public TimeSpan RepairTime =>
        FromStopwatchTicks(RepairTicks);

    /// <summary>The cumulative time spent applying candidate improvements.</summary>
    public TimeSpan ImproveTime =>
        FromStopwatchTicks(ImproveTicks);

    /// <summary>The cumulative time spent evaluating the objective.</summary>
    public TimeSpan EvaluateTime =>
        FromStopwatchTicks(EvaluateTicks);

    /// <summary>The cumulative time spent retrieving or computing evaluation feedback.</summary>
    public TimeSpan FeedbackTime =>
        FromStopwatchTicks(FeedbackTicks);

    private static TimeSpan FromStopwatchTicks(long ticks) =>
        TimeSpan.FromSeconds(
            (double)ticks /
            System.Diagnostics.Stopwatch.Frequency);
} // End the scope of the members that make up EvaluationPipelineMetricsSnapshot.