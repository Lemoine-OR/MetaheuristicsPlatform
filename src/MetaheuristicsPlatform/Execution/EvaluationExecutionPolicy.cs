namespace MetaheuristicsPlatform.Execution; // Keep the following types in the MetaheuristicsPlatform.Execution namespace.

/// <summary>
/// Generic Auto decision policy for candidate evaluation.
/// </summary>
public static class EvaluationExecutionPolicy // Keep the state and operations for EvaluationExecutionPolicy together.
{ // Keep the implementation and owned state for EvaluationExecutionPolicy within this type.
    /// <summary>Resolves the requested execution mode against workload and problem constraints.</summary>
    /// <param name="candidateCount">Number of independent candidate evaluations to schedule.</param>
    /// <param name="representationDimension">Dimension used to estimate work in automatic mode.</param>
    /// <param name="characteristics">Problem capability and relative cost information.</param>
    /// <param name="options">Requested mode and execution limits.</param>
    /// <param name="processorCount">Number of processors available to the policy.</param>
    /// <returns>True when the caller should schedule evaluations in parallel.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A parallel-eligible workload supplies invalid limits or an unsupported mode.</exception>
    /// <remarks>A single candidate, a single available processor, or an incompatible objective selects sequential evaluation before option validation.</remarks>
    public static bool ShouldParallelize( // Resolves the requested execution mode against workload and problem constraints.
        int candidateCount, // Number of independent candidate evaluations to schedule.
        int representationDimension, // Dimension used to estimate work in automatic mode.
        EvaluationCharacteristics characteristics, // Problem capability and relative cost information.
        EvaluationExecutionOptions options, // Requested mode and execution limits.
        int processorCount) // Number of processors available to the policy.
    { // Prepare the local state needed to produce the result of ShouldParallelize.
        if (candidateCount <= 1 || // Take this branch when any of the stated alternatives holds.
            processorCount <= 1 || // Allow this condition as an alternative to the preceding predicate.
            !characteristics.SupportsParallelEvaluation) // Allow this alternative condition to satisfy the check.
        { // Apply the case selected by the size of the inputs or current state.
            return false; // Report the negative outcome for this path.
        } // Finish processing the size-dependent case.

        options.Validate(); // Check the preconditions enforced by Validate before continuing.

        return options.Mode switch // Select the case or result associated with the current selector value.
        { // Choose an outcome according to the incoming mode or category.
            EvaluationExecutionMode.Sequential => false, // Supply the result associated with this explicit selector value.
            EvaluationExecutionMode.Parallel => true, // Supply the result associated with this explicit selector value.
            EvaluationExecutionMode.Auto => // Resolve the result for this explicit selection case.
                ShouldAutoParallelize( // Supply the final input to ShouldAutoParallelize before using its outcome.
                    candidateCount, // Use the current candidate count for ShouldAutoParallelize.
                    representationDimension, // Supply representationDimension as input 2 to ShouldAutoParallelize.
                    characteristics, // Supply characteristics as input 3 to ShouldAutoParallelize.
                    processorCount), // Use the current processor count for ShouldAutoParallelize.
            _ => throw new ArgumentOutOfRangeException() // Use this fallback for modes that have no more specific branch.
        }; // Return the result of this expression to the caller.
    } // End ShouldParallelize after resolving its result or failure path.

    /// <summary>Uses the objective-cost hint and a workload estimate to choose automatic scheduling.</summary>
    /// <param name="candidateCount">Number of independent candidate evaluations.</param>
    /// <param name="representationDimension">Dimension of the candidate representation. The workload estimate uses at least one.</param>
    /// <param name="characteristics">Parallel capability and relative evaluation cost declared by the problem.</param>
    /// <param name="processorCount">Number of processors available to the policy.</param>
    /// <returns>True when the workload passes the threshold for its cost bucket.</returns>
    /// <remarks>Heavy evaluations need only two eligible candidates. Medium and inexpensive work must amortize scheduling overhead across a larger batch.</remarks>
    public static bool ShouldAutoParallelize( // Uses the objective-cost hint and a workload estimate to choose automatic scheduling.
        int candidateCount, // Number of independent candidate evaluations.
        int representationDimension, // Dimension of the candidate representation. The workload estimate uses at least one.
        EvaluationCharacteristics characteristics, // Parallel capability and relative evaluation cost declared by the problem.
        int processorCount) // Number of processors available to the policy.
    { // Prepare the local state needed to produce the result of ShouldAutoParallelize.
        if (candidateCount <= 1 || // Take this branch when any of the stated alternatives holds.
            processorCount <= 1 || // Allow this condition as an alternative to the preceding predicate.
            !characteristics.SupportsParallelEvaluation) // Allow this alternative condition to satisfy the check.
        { // Apply the case selected by the size of the inputs or current state.
            return false; // Report the negative outcome for this path.
        } // Finish processing the size-dependent case.

        // Widen before multiplication so the workload estimate survives large batches or dimensions.
        long work = // Keep the work local to the operation that uses it below.
            (long)candidateCount * // Use this value as a factor in the product.
            Math.Max(1, representationDimension); // Use this value as a factor in the product.

        return characteristics.CostHint switch // Select the case or result associated with the current selector value.
        { // Choose an outcome according to the incoming mode or category.
            EvaluationCostHint.VeryHeavy => // Resolve the result for this explicit selection case.
                candidateCount >= 2, // Select the case or result associated with the current selector value.

            EvaluationCostHint.Heavy => // Resolve the result for this explicit selection case.
                candidateCount >= 2, // Select the case or result associated with the current selector value.

            EvaluationCostHint.Medium => // Resolve the result for this explicit selection case.
                candidateCount >= // Use the candidate count on the left side of the range comparison.
                    Math.Max(8, processorCount) && // Use this value on the right side of the range comparison.
                work >= // Use the work on the left side of the range comparison.
                    Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                        512L, // Use this as the first value in the max comparison.
                        64L * processorCount), // Compare against this second value before choosing the max.

            EvaluationCostHint.Trivial or // Accept this pattern as one of the eligible alternatives.
            EvaluationCostHint.Light or // Accept this pattern as one of the eligible alternatives.
            EvaluationCostHint.Unknown => // Resolve the result for this explicit selection case.
                PsoLikeCheapWorkRule( // Supply the final input to PsoLikeCheapWorkRule before using its outcome.
                    candidateCount, // Use the current candidate count for PsoLikeCheapWorkRule.
                    work, // Supply work as input 2 to PsoLikeCheapWorkRule.
                    processorCount), // Use the current processor count for PsoLikeCheapWorkRule.

            _ => false // Use this fallback for modes that have no more specific branch.
        }; // Return the result of this expression to the caller.
    } // End ShouldAutoParallelize after resolving its result or failure path.

    // Require both enough candidates to distribute and enough estimated work to amortize scheduling.
    private static bool PsoLikeCheapWorkRule( // Expose the result of pso like cheap work rule through the bool contract.
        int candidateCount, // Use the caller's candidate count to scope this operation.
        long work, // Receive the work through the long contract.
        int processorCount) // Use the caller's processor count to scope this operation.
    { // Prepare the local state needed to produce the result of PsoLikeCheapWorkRule.
        int minimumCandidates = // Keep the minimum candidates local to the operation that uses it below.
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                16, // Use this as the first value in the max comparison.
                2 * processorCount); // Compare against this second value before choosing the max.

        long minimumWork = // Keep the minimum work local to the operation that uses it below.
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                1_024L, // Use this as the first value in the max comparison.
                160L * processorCount); // Compare against this second value before choosing the max.

        return // Return the result of this expression to the caller.
            candidateCount >= minimumCandidates && // Compute the value returned to the caller at this exit point.
            work >= minimumWork; // Return the result of this expression to the caller.
    } // End PsoLikeCheapWorkRule after resolving its result or failure path.
} // End the scope of the members that make up EvaluationExecutionPolicy.