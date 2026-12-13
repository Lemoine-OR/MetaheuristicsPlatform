namespace MetaheuristicsPlatform.Evaluation.Instrumentation; // Keep the following types in the MetaheuristicsPlatform.Evaluation.Instrumentation namespace.

/// <summary>
/// Atomic point-in-time snapshot of aggregate pipeline metrics.
/// Tick values use <see cref="System.Diagnostics.Stopwatch.Frequency"/>.
/// </summary>
public readonly record struct EvaluationPipelineMetricsSnapshot( // Keep the supplied values together in the EvaluationPipelineMetricsSnapshot record.
    long EvaluationCount, // Use the caller's evaluation count to scope this operation.
    long RepairCount, // Use the caller's repair count to scope this operation.
    long ImprovementCount, // Use the caller's improvement count to scope this operation.
    long FeedbackCount, // Use the caller's feedback count to scope this operation.
    long CacheHitCount, // Use the caller's cache hit count to scope this operation.
    long CacheMissCount, // Use the caller's cache miss count to scope this operation.
    long DecodeTicks, // Receive the decode ticks through the long contract.
    long RepairTicks, // Receive the repair ticks through the long contract.
    long ImproveTicks, // Receive the improve ticks through the long contract.
    long EvaluateTicks, // Receive the evaluate ticks through the long contract.
    long FeedbackTicks, // Receive the feedback ticks through the long contract.
    long TotalTicks) // Receive the total ticks through the long contract.
{ // Keep the implementation and owned state for EvaluationPipelineMetricsSnapshot within this type.
    /// <summary>The fraction of cache lookups that found a stored evaluation.</summary>
    public double CacheHitRatio => // Expose the cache hit ratio through this member.
        CacheHitCount + CacheMissCount == 0 // Resolve the value returned as the cache hit ratio.
            ? 0.0 // Use this value when the preceding condition holds.
            : (double)CacheHitCount / // Use this alternative when the preceding condition fails.
              (CacheHitCount + CacheMissCount); // Use this denominator to scale the numerator.

    /// <summary>Accumulated duration of the recorded operations.</summary>
    public TimeSpan TotalTime => // Expose the total time through this member.
        FromStopwatchTicks(TotalTicks); // Resolve the value returned as the total time.

    /// <summary>The cumulative time spent decoding candidates.</summary>
    public TimeSpan DecodeTime => // Expose the decode time through this member.
        FromStopwatchTicks(DecodeTicks); // Resolve the value returned as the decode time.

    /// <summary>Accumulated time attributed to repair operations.</summary>
    public TimeSpan RepairTime => // Expose the repair time through this member.
        FromStopwatchTicks(RepairTicks); // Resolve the value returned as the repair time.

    /// <summary>The cumulative time spent applying candidate improvements.</summary>
    public TimeSpan ImproveTime => // Expose the improve time through this member.
        FromStopwatchTicks(ImproveTicks); // Resolve the value returned as the improve time.

    /// <summary>The cumulative time spent evaluating the objective.</summary>
    public TimeSpan EvaluateTime => // Expose the evaluate time through this member.
        FromStopwatchTicks(EvaluateTicks); // Resolve the value returned as the evaluate time.

    /// <summary>The cumulative time spent retrieving or computing evaluation feedback.</summary>
    public TimeSpan FeedbackTime => // Expose the feedback time through this member.
        FromStopwatchTicks(FeedbackTicks); // Resolve the value returned as the feedback time.

    private static TimeSpan FromStopwatchTicks(long ticks) => // Expose the result of from stopwatch ticks through the TimeSpan contract.
        TimeSpan.FromSeconds( // Produce the result of FromStopwatchTicks from this expression.
            (double)ticks / // Use this value as the numerator.
            System.Diagnostics.Stopwatch.Frequency); // Use this denominator to scale the numerator.
} // End the scope of the members that make up EvaluationPipelineMetricsSnapshot.