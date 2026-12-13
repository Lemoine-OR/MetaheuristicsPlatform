namespace MetaheuristicsPlatform.Evaluation.Instrumentation; // Keep the following types in the MetaheuristicsPlatform.Evaluation.Instrumentation namespace.

/// <summary>
/// Power-of-two histogram of complete pipeline latency in raw Stopwatch ticks.
/// Bucket i contains values in approximately [2^i, 2^(i+1)) ticks.
/// </summary>
public sealed class EvaluationLatencyHistogramSnapshot // Keep the state and operations for EvaluationLatencyHistogramSnapshot together.
{ // Keep the implementation and owned state for EvaluationLatencyHistogramSnapshot within this type.
    internal EvaluationLatencyHistogramSnapshot(long[] buckets) // Initialize a EvaluationLatencyHistogramSnapshot with the state supplied by its caller.
    { // Establish the initial state of EvaluationLatencyHistogramSnapshot.
        Buckets = buckets; // Set the buckets for later work on this path.
    } // Complete EvaluationLatencyHistogramSnapshot construction after its initialization steps.

    /// <summary>The observation counts indexed by latency bucket.</summary>
    public IReadOnlyList<long> Buckets { get; } // The observation counts indexed by latency bucket.

    /// <summary>Total number of observations recorded by the component.</summary>
    public long TotalObservations // Total number of observations recorded by the component.
    { // Keep the property's read and write policies with its declaration.
        get // Read the value exposed by this property.
        { // Resolve the value exposed by this property.
            long total = 0; // Initialize the running sum before accumulating contributions.

            for (int i = 0; i < Buckets.Count; i++) // Process the indexed range using i to select the current entry.
            { // Process the current item selected by the i index.
                total += Buckets[i]; // Accumulate this contribution in the running sum.
            } // Finish the current indexed update before advancing i.

            return total; // Return the running sum to the caller.
        } // Finish reading the property value.
    } // Close the access contract before the next type member.

    /// <summary>Resolves the time boundary associated with a histogram bucket.</summary>
    /// <param name="bucketIndex">The zero-based index of the latency bucket.</param>
    /// <returns>The approximate upper bound for the bucket.</returns>
    public TimeSpan GetApproximateUpperBound(int bucketIndex) // Resolves the time boundary associated with a histogram bucket.
    { // Resolve the requested value from the available inputs and state.
        if ((uint)bucketIndex >= (uint)Buckets.Count) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(bucketIndex)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        double upperTicks = // Keep the upper ticks local to the operation that uses it below.
            Math.Pow( // Apply the specified exponent to the supplied base.
                2.0, // Use this fixed numeric input at argument 1 of Pow.
                bucketIndex + 1); // Pass the sum of these contributions to Pow.

        return TimeSpan.FromSeconds( // Return the result of the operation configured by the following arguments.
            upperTicks / // Use the upper ticks as the numerator.
            System.Diagnostics.Stopwatch.Frequency); // Use this denominator to scale the numerator.
    } // End the lookup after resolving the requested value or its failure path.
} // End the scope of the members that make up EvaluationLatencyHistogramSnapshot.