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
    { // Limit intermediate state for ForTargets to the current operation.
        if (populationSize <= 0) // Handle the case where the active population size has no positive value.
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
                populationSize, // Pass the active population size to ShouldParallelize.
                dimension)) // Pass the number of decision coordinates to ShouldParallelize.
        {
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
            action(0, populationSize);
            return; // Exit this path before performing the remaining work of the operation.
        }

        int processors =
            options.MaxDegreeOfParallelism > 0 // Resolve processors using the condition that selects the appropriate value.
                ? Math.Min(
                    options.MaxDegreeOfParallelism, // Use this as the first value in the min comparison.
                    populationSize) // Pass the active population size to Min.
                : Math.Min(
                    Environment.ProcessorCount, // Use this as the first value in the min comparison.
                    populationSize); // Pass the active population size to Min.

        int requestedRanges =
            Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                populationSize, // Pass the active population size to Min.
                checked( // Compare against this second value before choosing the min.
                    processors *
                    options.RangesPerWorker));

        int rangeSize =
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                1, // Use this as the first value in the max comparison.
                (populationSize + // Compare against this second value before choosing the max.
                    requestedRanges - 1) /
                requestedRanges);

        int rangeCount = // Track the range count separately from the candidate data.
            (populationSize +
                rangeSize - 1) /
            rangeSize;

        var parallelOptions =
            new ParallelOptions // Construct the value used for parallel options before invoking its consumers.
            { // Supply the configuration values before the constructed object is used.
                CancellationToken = // Set the constructed object's cancellation token before using it.
                    cancellationToken,
                MaxDegreeOfParallelism = // Set the constructed object's max degree of parallelism before using it.
                    options.MaxDegreeOfParallelism
            }; // Complete the initialized value before exposing it to subsequent work.

        Parallel.For(
            0,
            rangeCount, // Use the current range count for For.
            parallelOptions,
            rangeIndex => // Use the caller's range index to scope this operation.
            { // Keep the callback's work scoped to the current invocation.
                int start =
                    rangeIndex *
                    rangeSize;

                int end =
                    Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                        populationSize, // Pass the active population size to Min.
                        start + rangeSize); // Compare against this second value before choosing the min.

                action(start, end);
            });
    } // Return control to the caller after ForTargets completes.
} // End the scope of the members that make up DeRangeExecutor.