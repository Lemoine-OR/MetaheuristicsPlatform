namespace MetaheuristicsPlatform.Algorithms.DE.Execution;

/// <summary>Dispatches independent differential-evolution target ranges.</summary>
public static class DeRangeExecutor // Dispatches independent differential-evolution target ranges.
{ // Keep the implementation and owned state for DeRangeExecutor within this type.
    /// <summary>Runs the generation operation for each target using the selected execution policy.</summary>
    /// <param name="populationSize">The number of candidates in the population.</param>
    /// <param name="dimension">The number of coordinates in each candidate.</param>
    /// <param name="options">The execution options that govern range dispatch.</param>
    /// <param name="action">The operation to invoke for each index in the range.</param>
    /// <param name="cancellationToken">Token the operation may observe for cancellation.</param>
    public static void ForTargets( // Runs the generation operation for each target using the selected execution policy.
        int populationSize, // The number of candidates in the population.
        int dimension, // The number of coordinates in each candidate.
        DeExecutionOptions options, // The execution options that govern range dispatch.
        DeRangeAction action, // The operation to invoke for each index in the range.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    {
        if (populationSize <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(populationSize));
        } // Continue into the operation only when the guard permits it.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(dimension));
        } // Continue into the operation only when the guard permits it.

        ArgumentNullException.ThrowIfNull(options); // Require explicit execution settings for this operation.
        ArgumentNullException.ThrowIfNull(action);

        if (!options.ShouldParallelize(
                populationSize,
                dimension))
        {
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
            action(0, populationSize);
            return;
        }

        int processors =
            options.MaxDegreeOfParallelism > 0
                ? Math.Min(
                    options.MaxDegreeOfParallelism,
                    populationSize)
                : Math.Min(
                    Environment.ProcessorCount,
                    populationSize);

        int requestedRanges =
            Math.Min(
                populationSize,
                checked(
                    processors *
                    options.RangesPerWorker));

        int rangeSize =
            Math.Max(
                1,
                (populationSize +
                    requestedRanges - 1) /
                requestedRanges);

        int rangeCount =
            (populationSize +
                rangeSize - 1) /
            rangeSize;

        var parallelOptions =
            new ParallelOptions
            { // Supply the configuration values before the constructed object is used.
                CancellationToken =
                    cancellationToken,
                MaxDegreeOfParallelism =
                    options.MaxDegreeOfParallelism
            };

        Parallel.For(
            0,
            rangeCount,
            parallelOptions,
            rangeIndex =>
            {
                int start =
                    rangeIndex *
                    rangeSize;

                int end =
                    Math.Min(
                        populationSize,
                        start + rangeSize);

                action(start, end);
            });
    }
} // End the scope of the members that make up DeRangeExecutor.