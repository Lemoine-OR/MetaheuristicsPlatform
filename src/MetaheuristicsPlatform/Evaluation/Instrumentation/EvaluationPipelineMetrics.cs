namespace MetaheuristicsPlatform.Evaluation.Instrumentation; // Keep the following types in the MetaheuristicsPlatform.Evaluation.Instrumentation namespace.

/// <summary>
/// Lock-free aggregate metrics sink for evaluation pipelines.
/// </summary>
public sealed class EvaluationPipelineMetrics : // Keep the state and operations for EvaluationPipelineMetrics together.
    IEvaluationPipelineMetricsSink // Provide the IEvaluationPipelineMetricsSink contract through this implementation.
{ // Keep the implementation and owned state for EvaluationPipelineMetrics within this type.
    private const int HistogramBucketCount = 64; // Keep the histogram bucket count as state owned by this type.

    private long _evaluationCount; // Keep the evaluation count as state owned by this type.
    private long _repairCount; // Keep the repair count as state owned by this type.
    private long _improvementCount; // Keep the improvement count as state owned by this type.
    private long _feedbackCount; // Keep the feedback count as state owned by this type.
    private long _cacheHitCount; // Keep the cache hit count as state owned by this type.
    private long _cacheMissCount; // Keep the cache miss count as state owned by this type.

    private long _decodeTicks; // Keep the decode ticks as state owned by this type.
    private long _repairTicks; // Keep the repair ticks as state owned by this type.
    private long _improveTicks; // Keep the improve ticks as state owned by this type.
    private long _evaluateTicks; // Keep the evaluate ticks as state owned by this type.
    private long _feedbackTicks; // Keep the feedback ticks as state owned by this type.
    private long _totalTicks; // Keep the total ticks as state owned by this type.

    private readonly long[] _totalLatencyBuckets = // Keep the total latency buckets as state owned by this type.
        new long[HistogramBucketCount]; // Reserve the ordered storage for total latency buckets before its entries are used.

    /// <summary>Records measurements associated with a completed evaluation.</summary>
    /// <param name="measurement">Measurements captured for one evaluation.</param>
    public void RecordEvaluation( // Records measurements associated with a completed evaluation.
        in EvaluationPipelineMeasurement measurement) // Measurements captured for one evaluation.
    { // Limit intermediate state for RecordEvaluation to the current operation.
        Interlocked.Increment( // Account for this event atomically across concurrent workers.
            ref _evaluationCount); // Allow Increment to update _evaluationCount in the caller's storage.

        if (measurement.WasRepaired) // Use the completed condition to select whether this branch may proceed.
        { // Keep the work that depends on this condition within the guarded path.
            Interlocked.Increment( // Account for this event atomically across concurrent workers.
                ref _repairCount); // Allow Increment to update _repairCount in the caller's storage.
        } // Rejoin the enclosing operation after handling this condition.

        if (measurement.WasImproved) // Use the completed condition to select whether this branch may proceed.
        { // Keep the work that depends on this condition within the guarded path.
            Interlocked.Increment( // Account for this event atomically across concurrent workers.
                ref _improvementCount); // Allow Increment to update _improvementCount in the caller's storage.
        } // Rejoin the enclosing operation after handling this condition.

        if (measurement.FeedbackApplied) // Use the completed condition to select whether this branch may proceed.
        { // Keep the work that depends on this condition within the guarded path.
            Interlocked.Increment( // Account for this event atomically across concurrent workers.
                ref _feedbackCount); // Allow Increment to update _feedbackCount in the caller's storage.
        } // Rejoin the enclosing operation after handling this condition.

        Interlocked.Add( // Retain the supplied entry in the destination collection.
            ref _decodeTicks, // Allow Add to update _decodeTicks in the caller's storage.
            measurement.DecodeTicks); // Use measurement's decode ticks as an input to Add.

        Interlocked.Add( // Retain the supplied entry in the destination collection.
            ref _repairTicks, // Allow Add to update _repairTicks in the caller's storage.
            measurement.RepairTicks); // Use measurement's repair ticks as an input to Add.

        Interlocked.Add( // Retain the supplied entry in the destination collection.
            ref _improveTicks, // Allow Add to update _improveTicks in the caller's storage.
            measurement.ImproveTicks); // Use measurement's improve ticks as an input to Add.

        Interlocked.Add( // Retain the supplied entry in the destination collection.
            ref _evaluateTicks, // Allow Add to update _evaluateTicks in the caller's storage.
            measurement.EvaluateTicks); // Use measurement's evaluate ticks as an input to Add.

        Interlocked.Add( // Retain the supplied entry in the destination collection.
            ref _feedbackTicks, // Allow Add to update _feedbackTicks in the caller's storage.
            measurement.FeedbackTicks); // Use measurement's feedback ticks as an input to Add.

        Interlocked.Add( // Retain the supplied entry in the destination collection.
            ref _totalTicks, // Allow Add to update _totalTicks in the caller's storage.
            measurement.TotalTicks); // Use measurement's total ticks as an input to Add.

        int bucket = // Keep the bucket local to the operation that uses it below.
            GetHistogramBucket( // Compute bucket from the inputs supplied in the following call.
                measurement.TotalTicks); // Use measurement's total ticks as an input to GetHistogramBucket.

        Interlocked.Increment( // Account for this event atomically across concurrent workers.
            ref _totalLatencyBuckets[bucket]); // Pass the selected entry from _totalLatencyBuckets to Increment.
    } // Return control to the caller after RecordEvaluation completes.

    /// <summary>Records a request that reused an evaluation cache entry.</summary>
    public void RecordCacheHit() => // Records a request that reused an evaluation cache entry.
        Interlocked.Increment( // Account for this event atomically across concurrent workers.
            ref _cacheHitCount); // Allow Increment to update _cacheHitCount in the caller's storage.

    /// <summary>Records a request that required new cached evaluation work.</summary>
    public void RecordCacheMiss() => // Records a request that required new cached evaluation work.
        Interlocked.Increment( // Account for this event atomically across concurrent workers.
            ref _cacheMissCount); // Allow Increment to update _cacheMissCount in the caller's storage.

    /// <summary>Collects the current evaluation counters and elapsed times.</summary>
    /// <returns>The current instrumentation snapshot.</returns>
    public EvaluationPipelineMetricsSnapshot Snapshot() => // Collects the current evaluation counters and elapsed times.
        new( // Assemble the target-typed result using the ordered inputs below.
            Interlocked.Read( // Use the value computed by Read as argument 1.
                ref _evaluationCount), // Allow Read to update _evaluationCount in the caller's storage.
            Interlocked.Read( // Use the value computed by Read as argument 2.
                ref _repairCount), // Allow Read to update _repairCount in the caller's storage.
            Interlocked.Read( // Use the value computed by Read as argument 3.
                ref _improvementCount), // Allow Read to update _improvementCount in the caller's storage.
            Interlocked.Read( // Use the value computed by Read as argument 4.
                ref _feedbackCount), // Allow Read to update _feedbackCount in the caller's storage.
            Interlocked.Read( // Use the value computed by Read as argument 5.
                ref _cacheHitCount), // Allow Read to update _cacheHitCount in the caller's storage.
            Interlocked.Read( // Use the value computed by Read as argument 6.
                ref _cacheMissCount), // Allow Read to update _cacheMissCount in the caller's storage.
            Interlocked.Read( // Use the value computed by Read as argument 7.
                ref _decodeTicks), // Allow Read to update _decodeTicks in the caller's storage.
            Interlocked.Read( // Use the value computed by Read as argument 8.
                ref _repairTicks), // Allow Read to update _repairTicks in the caller's storage.
            Interlocked.Read( // Use the value computed by Read as argument 9.
                ref _improveTicks), // Allow Read to update _improveTicks in the caller's storage.
            Interlocked.Read( // Use the value computed by Read as argument 10.
                ref _evaluateTicks), // Allow Read to update _evaluateTicks in the caller's storage.
            Interlocked.Read( // Use the value computed by Read as argument 11.
                ref _feedbackTicks), // Allow Read to update _feedbackTicks in the caller's storage.
            Interlocked.Read( // Use the value computed by Read as argument 12.
                ref _totalTicks)); // Allow Read to update _totalTicks in the caller's storage.

    /// <summary>Copies the accumulated total evaluation latency distribution.</summary>
    /// <returns>A snapshot of the latency histogram.</returns>
    public EvaluationLatencyHistogramSnapshot // Copies the accumulated total evaluation latency distribution.
        GetTotalLatencyHistogram() // Expose the result of get total latency histogram through the EvaluationLatencyHistogramSnapshot contract.
    { // Resolve the requested value from the available inputs and state.
        long[] copy = // Keep the copy local to the operation that uses it below.
            new long[HistogramBucketCount]; // Reserve the ordered storage for copy before its entries are used.

        for (int i = 0; // Process the indexed range using i to select the current entry.
             i < copy.Length; // Keep this pass within the range ending at copy.Length.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            copy[i] = // Store this step's value in the selected entry of copy.
                Interlocked.Read( // Use the result of Read to refresh the selected buffer entry.
                    ref _totalLatencyBuckets[i]); // Pass the selected entry from _totalLatencyBuckets to Read.
        } // Finish the current indexed update before advancing i.

        return new EvaluationLatencyHistogramSnapshot( // Package this path's result using EvaluationLatencyHistogramSnapshot.
            copy); // Supply copy as input 1 to EvaluationLatencyHistogramSnapshot.
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>Clears the accumulated instrumentation counters and timing data.</summary>
    public void Reset() // Clears the accumulated instrumentation counters and timing data.
    { // Remove prior operation state before it can affect subsequent work.
        Interlocked.Exchange( // Replace the shared value atomically so concurrent workers cannot observe a partial update.
            ref _evaluationCount, // Allow Exchange to update _evaluationCount in the caller's storage.
            0); // Use this fixed numeric input at argument 2 of Exchange.

        Interlocked.Exchange( // Replace the shared value atomically so concurrent workers cannot observe a partial update.
            ref _repairCount, // Allow Exchange to update _repairCount in the caller's storage.
            0); // Use this fixed numeric input at argument 2 of Exchange.

        Interlocked.Exchange( // Replace the shared value atomically so concurrent workers cannot observe a partial update.
            ref _improvementCount, // Allow Exchange to update _improvementCount in the caller's storage.
            0); // Use this fixed numeric input at argument 2 of Exchange.

        Interlocked.Exchange( // Replace the shared value atomically so concurrent workers cannot observe a partial update.
            ref _feedbackCount, // Allow Exchange to update _feedbackCount in the caller's storage.
            0); // Use this fixed numeric input at argument 2 of Exchange.

        Interlocked.Exchange( // Replace the shared value atomically so concurrent workers cannot observe a partial update.
            ref _cacheHitCount, // Allow Exchange to update _cacheHitCount in the caller's storage.
            0); // Use this fixed numeric input at argument 2 of Exchange.

        Interlocked.Exchange( // Replace the shared value atomically so concurrent workers cannot observe a partial update.
            ref _cacheMissCount, // Allow Exchange to update _cacheMissCount in the caller's storage.
            0); // Use this fixed numeric input at argument 2 of Exchange.

        Interlocked.Exchange( // Replace the shared value atomically so concurrent workers cannot observe a partial update.
            ref _decodeTicks, // Allow Exchange to update _decodeTicks in the caller's storage.
            0); // Use this fixed numeric input at argument 2 of Exchange.

        Interlocked.Exchange( // Replace the shared value atomically so concurrent workers cannot observe a partial update.
            ref _repairTicks, // Allow Exchange to update _repairTicks in the caller's storage.
            0); // Use this fixed numeric input at argument 2 of Exchange.

        Interlocked.Exchange( // Replace the shared value atomically so concurrent workers cannot observe a partial update.
            ref _improveTicks, // Allow Exchange to update _improveTicks in the caller's storage.
            0); // Use this fixed numeric input at argument 2 of Exchange.

        Interlocked.Exchange( // Replace the shared value atomically so concurrent workers cannot observe a partial update.
            ref _evaluateTicks, // Allow Exchange to update _evaluateTicks in the caller's storage.
            0); // Use this fixed numeric input at argument 2 of Exchange.

        Interlocked.Exchange( // Replace the shared value atomically so concurrent workers cannot observe a partial update.
            ref _feedbackTicks, // Allow Exchange to update _feedbackTicks in the caller's storage.
            0); // Use this fixed numeric input at argument 2 of Exchange.

        Interlocked.Exchange( // Replace the shared value atomically so concurrent workers cannot observe a partial update.
            ref _totalTicks, // Allow Exchange to update _totalTicks in the caller's storage.
            0); // Use this fixed numeric input at argument 2 of Exchange.

        for (int i = 0; // Process the indexed range using i to select the current entry.
             i < _totalLatencyBuckets.Length; // Keep this pass within the range ending at _totalLatencyBuckets.Length.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            Interlocked.Exchange( // Replace the shared value atomically so concurrent workers cannot observe a partial update.
                ref _totalLatencyBuckets[i], // Pass the selected entry from _totalLatencyBuckets to Exchange.
                0); // Use this fixed numeric input at argument 2 of Exchange.
        } // Finish the current indexed update before advancing i.
    } // Complete the reset before another operation uses this state.

    private static int GetHistogramBucket( // Expose the result of get histogram bucket through the int contract.
        long ticks) // Receive the ticks through the long contract.
    { // Resolve the requested value from the available inputs and state.
        ulong value = // Keep the value local to the operation that uses it below.
            (ulong)Math.Max( // Provide the initial value for the value.
                1L, // Use this as the first value in the max comparison.
                ticks); // Compare against this second value before choosing the max.

        int bucket = // Keep the bucket local to the operation that uses it below.
            System.Numerics.BitOperations.Log2( // Compute bucket from the inputs supplied in the following call.
                value); // Supply value as input 1 to Log2.

        return Math.Min( // Return the result of the operation configured by the following arguments.
            HistogramBucketCount - 1, // Use this as the first value in the min comparison.
            bucket); // Compare against this second value before choosing the min.
    } // End the lookup after resolving the requested value or its failure path.
} // End the scope of the members that make up EvaluationPipelineMetrics.