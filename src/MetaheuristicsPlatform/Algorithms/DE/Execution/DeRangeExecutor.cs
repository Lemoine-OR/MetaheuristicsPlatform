namespace MetaheuristicsPlatform.Algorithms.DE.Execution; // Keep the following types in the MetaheuristicsPlatform.Algorithms.DE.Execution namespace.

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
                nameof(populationSize)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(dimension)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        ArgumentNullException.ThrowIfNull(options); // Require explicit execution settings for this operation.
        ArgumentNullException.ThrowIfNull(action); // Apply the ThrowIfNull guard before using the current inputs.

        if (!options.ShouldParallelize( // Handle the case rejected by the predicate.
                populationSize, // Pass the active population size to ShouldParallelize.
                dimension)) // Pass the number of decision coordinates to ShouldParallelize.
        { // Keep the work that depends on this condition within the guarded path.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
            action(0, populationSize); // Perform the action operation before continuing with this path.
            return; // Exit this path before performing the remaining work of the operation.
        } // Rejoin the enclosing operation after handling this condition.

        int processors = // Keep the processors local to the operation that uses it below.
            options.MaxDegreeOfParallelism > 0 // Resolve processors using the condition that selects the appropriate value.
                ? Math.Min( // Use this value when the preceding condition holds.
                    options.MaxDegreeOfParallelism, // Use this as the first value in the min comparison.
                    populationSize) // Pass the active population size to Min.
                : Math.Min( // Use this alternative when the preceding condition fails.
                    Environment.ProcessorCount, // Use this as the first value in the min comparison.
                    populationSize); // Pass the active population size to Min.

        int requestedRanges = // Keep the requested ranges local to the operation that uses it below.
            Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                populationSize, // Pass the active population size to Min.
                checked( // Compare against this second value before choosing the min.
                    processors * // Use the processors as a factor in the product.
                    options.RangesPerWorker)); // Use this value as a factor in the product.

        int rangeSize = // Keep the range size local to the operation that uses it below.
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                1, // Use this as the first value in the max comparison.
                (populationSize + // Compare against this second value before choosing the max.
                    requestedRanges - 1) / // Include the requested ranges in the accumulated sum.
                requestedRanges); // Use this denominator to scale the numerator.

        int rangeCount = // Track the range count separately from the candidate data.
            (populationSize + // Use this value as the numerator.
                rangeSize - 1) / // Include the range size in the accumulated sum.
            rangeSize; // Use this denominator to scale the numerator.

        var parallelOptions = // Keep the parallel options local to the operation that uses it below.
            new ParallelOptions // Construct the value used for parallel options before invoking its consumers.
            { // Supply the configuration values before the constructed object is used.
                CancellationToken = // Set the constructed object's cancellation token before using it.
                    cancellationToken, // Use this value for the cancellation token update.
                MaxDegreeOfParallelism = // Set the constructed object's max degree of parallelism before using it.
                    options.MaxDegreeOfParallelism // Use this value for the max degree of parallelism update.
            }; // Complete the initialized value before exposing it to subsequent work.

        Parallel.For( // Perform the for operation before continuing with this path.
            0, // Use this fixed numeric input at argument 1 of For.
            rangeCount, // Use the current range count for For.
            parallelOptions, // Supply parallelOptions as input 3 to For.
            rangeIndex => // Use the caller's range index to scope this operation.
            { // Keep the callback's work scoped to the current invocation.
                int start = // Keep the start local to the operation that uses it below.
                    rangeIndex * // Use the range index as a factor in the product.
                    rangeSize; // Use the range size as a factor in the product.

                int end = // Keep the end local to the operation that uses it below.
                    Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                        populationSize, // Pass the active population size to Min.
                        start + rangeSize); // Compare against this second value before choosing the min.

                action(start, end); // Perform the action operation before continuing with this path.
            }); // Finish supplying the callback before returning from the enclosing call.
    } // Return control to the caller after ForTargets completes.
} // End the scope of the members that make up DeRangeExecutor.