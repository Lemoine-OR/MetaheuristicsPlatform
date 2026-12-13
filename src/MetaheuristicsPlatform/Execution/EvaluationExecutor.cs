namespace MetaheuristicsPlatform.Execution; // Keep the following types in the MetaheuristicsPlatform.Execution namespace.

/// <summary>
/// Executes independent candidate evaluation work.
/// Uses coarse ranges for homogeneous work and fine-grained scheduling for
/// expensive/high-variability evaluation.
/// </summary>
public static class EvaluationExecutor // Keep the state and operations for EvaluationExecutor together.
{ // Keep the implementation and owned state for EvaluationExecutor within this type.
    /// <summary>Invokes an action over disjoint half-open ranges covering the candidate batch.</summary>
    /// <param name="candidateCount">Positive number of candidate indices to visit.</param>
    /// <param name="representationDimension">Positive dimension used by the automatic policy.</param>
    /// <param name="characteristics">Parallel capability and workload characteristics of the evaluation.</param>
    /// <param name="options">Scheduling mode, worker limit, and coarse-range budget.</param>
    /// <param name="action">Callback for a range of candidate indices. It must support simultaneous calls when evaluated in parallel.</param>
    /// <param name="cancellationToken">Token checked before sequential dispatch or passed to the parallel loop.</param>
    /// <exception cref="ArgumentNullException">Options or the range action is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The count or dimension is nonpositive, or the policy rejects options for a parallel-eligible workload.</exception>
    /// <exception cref="OperationCanceledException">Cancellation is observed by the executor.</exception>
    /// <exception cref="OverflowException">The checked product of available workers and ranges per worker exceeds the supported range.</exception>
    /// <remarks>Sequential dispatch invokes one callback for the entire batch. Parallel dispatch may invoke callbacks in an unspecified order. Exceptions thrown in parallel callbacks can be aggregated by the runtime.</remarks>
    public static void ForCandidates( // Invokes an action over disjoint half-open ranges covering the candidate batch.
        int candidateCount, // Positive number of candidate indices to visit.
        int representationDimension, // Positive dimension used by the automatic policy.
        EvaluationCharacteristics characteristics, // Parallel capability and workload characteristics of the evaluation.
        EvaluationExecutionOptions options, // Scheduling mode, worker limit, and coarse-range budget.
        CandidateRangeAction action, // Callback for a range of candidate indices. It must support simultaneous calls when evaluated in parallel.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Limit intermediate state for ForCandidates to the current operation.
        if (candidateCount <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(candidateCount)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (representationDimension <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(representationDimension)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        ArgumentNullException.ThrowIfNull(options); // Require explicit execution settings for this operation.
        ArgumentNullException.ThrowIfNull(action); // Apply the ThrowIfNull guard before using the current inputs.

        int processors = // Keep the processors local to the operation that uses it below.
            Environment.ProcessorCount; // Read the current processor count into the local processors.

        bool parallel = // Keep the parallel local to the operation that uses it below.
            EvaluationExecutionPolicy.ShouldParallelize( // Compute parallel from the inputs supplied in the following call.
                candidateCount, // Use the current candidate count for ShouldParallelize.
                representationDimension, // Supply representationDimension as input 2 to ShouldParallelize.
                characteristics, // Supply characteristics as input 3 to ShouldParallelize.
                options, // Pass the configured execution controls to ShouldParallelize.
                processors); // Supply processors as input 5 to ShouldParallelize.

        if (!parallel) // Handle the case rejected by the predicate.
        { // Keep the work that depends on this condition within the guarded path.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
            action(0, candidateCount); // Perform the action operation before continuing with this path.
            return; // Exit this path before performing the remaining work of the operation.
        } // Rejoin the enclosing operation after handling this condition.

        var parallelOptions = // Keep the parallel options local to the operation that uses it below.
            new ParallelOptions // Construct the value used for parallel options before invoking its consumers.
            { // Supply the configuration values before the constructed object is used.
                CancellationToken = // Set the constructed object's cancellation token before using it.
                    cancellationToken, // Use this value for the cancellation token update.
                MaxDegreeOfParallelism = // Set the constructed object's max degree of parallelism before using it.
                    options.MaxDegreeOfParallelism // Use this value for the max degree of parallelism update.
            }; // Complete the initialized value before exposing it to subsequent work.

        bool fineGrained = // Keep the fine grained local to the operation that uses it below.
            characteristics.VariabilityHint == // Provide the initial value for the fine grained.
                EvaluationVariabilityHint.High || // Compare the preceding value against this reference.
            characteristics.CostHint is // Allow this alternative condition to satisfy the check.
                EvaluationCostHint.Heavy or // Accept this pattern as one of the eligible alternatives.
                EvaluationCostHint.VeryHeavy; // Finish establishing the local fine grained before using it below.

        if (fineGrained) // Use the fine grained flag to select this path.
        { // Keep the work that depends on this condition within the guarded path.
            // Heavy/heterogeneous work: scheduling overhead is dominated by
            // evaluation cost; one-candidate work items improve load balance.
            Parallel.For( // Perform the for operation before continuing with this path.
                0, // Use this fixed numeric input at argument 1 of For.
                candidateCount, // Use the current candidate count for For.
                parallelOptions, // Supply parallelOptions as input 3 to For.
                candidate => // Use the candidate solution supplied by the caller.
                    action( // Supply the final input to action before using its outcome.
                        candidate, // Pass the candidate solution to action.
                        candidate + 1)); // Include the candidate solution as an additive contribution.

            return; // Exit this path before performing the remaining work of the operation.
        } // Rejoin the enclosing operation after handling this condition.

        // Bound the coarse partitioning budget by the number of candidates that can be active.
        int maxWorkers = // Keep the max workers local to the operation that uses it below.
            options.MaxDegreeOfParallelism > 0 // Resolve max workers using the condition that selects the appropriate value.
                ? Math.Min( // Use this value when the preceding condition holds.
                    options.MaxDegreeOfParallelism, // Use this as the first value in the min comparison.
                    candidateCount) // Compare against this second value before choosing the min.
                : Math.Min( // Use this alternative when the preceding condition fails.
                    processors, // Use this as the first value in the min comparison.
                    candidateCount); // Compare against this second value before choosing the min.

        int requestedRangeCount = // Track the requested range count separately from the candidate data.
            Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                candidateCount, // Use this as the first value in the min comparison.
                checked( // Compare against this second value before choosing the min.
                    maxWorkers * // Use the max workers as a factor in the product.
                    options.RangesPerWorker)); // Use this value as a factor in the product.

        // Use ceiling division for contiguous ranges and clip the last range at the batch boundary.
        int rangeSize = // Keep the range size local to the operation that uses it below.
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                1, // Use this as the first value in the max comparison.
                (candidateCount + // Compare against this second value before choosing the max.
                    requestedRangeCount - 1) / // Include the requested range count in the accumulated sum.
                requestedRangeCount); // Use this denominator to scale the numerator.

        int actualRangeCount = // Track the actual range count separately from the candidate data.
            (candidateCount + // Use this value as the numerator.
                rangeSize - 1) / // Include the range size in the accumulated sum.
            rangeSize; // Use this denominator to scale the numerator.

        Parallel.For( // Perform the for operation before continuing with this path.
            0, // Use this fixed numeric input at argument 1 of For.
            actualRangeCount, // Use the current actual range count for For.
            parallelOptions, // Supply parallelOptions as input 3 to For.
            rangeIndex => // Use the caller's range index to scope this operation.
            { // Keep the callback's work scoped to the current invocation.
                int start = // Keep the start local to the operation that uses it below.
                    rangeIndex * // Use the range index as a factor in the product.
                    rangeSize; // Use the range size as a factor in the product.

                int end = // Keep the end local to the operation that uses it below.
                    Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                        candidateCount, // Use this as the first value in the min comparison.
                        start + rangeSize); // Compare against this second value before choosing the min.

                action(start, end); // Perform the action operation before continuing with this path.
            }); // Finish supplying the callback before returning from the enclosing call.
    } // Return control to the caller after ForCandidates completes.
} // End the scope of the members that make up EvaluationExecutor.