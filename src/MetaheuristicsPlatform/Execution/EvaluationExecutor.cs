namespace MetaheuristicsPlatform.Execution;

/// <summary>
/// Executes independent candidate evaluation work.
/// Uses coarse ranges for homogeneous work and fine-grained scheduling for
/// expensive/high-variability evaluation.
/// </summary>
public static class EvaluationExecutor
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
        if (candidateCount <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(candidateCount));
        } // Continue into the operation only when the guard permits it.

        if (representationDimension <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(representationDimension));
        } // Continue into the operation only when the guard permits it.

        ArgumentNullException.ThrowIfNull(options); // Require explicit execution settings for this operation.
        ArgumentNullException.ThrowIfNull(action);

        int processors =
            Environment.ProcessorCount;

        bool parallel =
            EvaluationExecutionPolicy.ShouldParallelize(
                candidateCount,
                representationDimension,
                characteristics,
                options, // Pass the configured execution controls to ShouldParallelize.
                processors);

        if (!parallel)
        {
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
            action(0, candidateCount);
            return;
        }

        var parallelOptions =
            new ParallelOptions
            { // Supply the configuration values before the constructed object is used.
                CancellationToken =
                    cancellationToken,
                MaxDegreeOfParallelism =
                    options.MaxDegreeOfParallelism
            };

        bool fineGrained =
            characteristics.VariabilityHint ==
                EvaluationVariabilityHint.High ||
            characteristics.CostHint is
                EvaluationCostHint.Heavy or
                EvaluationCostHint.VeryHeavy;

        if (fineGrained)
        {
            // Heavy/heterogeneous work: scheduling overhead is dominated by
            // evaluation cost; one-candidate work items improve load balance.
            Parallel.For(
                0,
                candidateCount,
                parallelOptions,
                candidate =>
                    action(
                        candidate, // Pass the candidate solution to action.
                        candidate + 1)); // Include the candidate solution as an additive contribution.

            return;
        }

        // Bound the coarse partitioning budget by the number of candidates that can be active.
        int maxWorkers =
            options.MaxDegreeOfParallelism > 0
                ? Math.Min(
                    options.MaxDegreeOfParallelism,
                    candidateCount)
                : Math.Min(
                    processors,
                    candidateCount);

        int requestedRangeCount = // Track the requested range count separately from the candidate data.
            Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                candidateCount,
                checked(
                    maxWorkers *
                    options.RangesPerWorker));

        // Use ceiling division for contiguous ranges and clip the last range at the batch boundary.
        int rangeSize =
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                1,
                (candidateCount +
                    requestedRangeCount - 1) /
                requestedRangeCount);

        int actualRangeCount = // Track the actual range count separately from the candidate data.
            (candidateCount +
                rangeSize - 1) /
            rangeSize;

        Parallel.For(
            0,
            actualRangeCount,
            parallelOptions,
            rangeIndex =>
            { // Keep the callback's work scoped to the current invocation.
                int start =
                    rangeIndex *
                    rangeSize;

                int end =
                    Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                        candidateCount,
                        start + rangeSize);

                action(start, end);
            });
    } // Return control to the caller after ForCandidates completes.
} // End the scope of the members that make up EvaluationExecutor.