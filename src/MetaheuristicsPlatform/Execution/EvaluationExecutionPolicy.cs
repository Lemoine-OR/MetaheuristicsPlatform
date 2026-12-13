namespace MetaheuristicsPlatform.Execution;

/// <summary>
/// Generic Auto decision policy for candidate evaluation.
/// </summary>
public static class EvaluationExecutionPolicy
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
        if (candidateCount <= 1 ||
            processorCount <= 1 ||
            !characteristics.SupportsParallelEvaluation)
        { // Apply the case selected by the size of the inputs or current state.
            return false;
        } // Finish processing the size-dependent case.

        options.Validate();

        return options.Mode switch
        { // Choose an outcome according to the incoming mode or category.
            EvaluationExecutionMode.Sequential => false,
            EvaluationExecutionMode.Parallel => true,
            EvaluationExecutionMode.Auto =>
                ShouldAutoParallelize(
                    candidateCount, // Use the current candidate count for ShouldAutoParallelize.
                    representationDimension,
                    characteristics,
                    processorCount), // Use the current processor count for ShouldAutoParallelize.
            _ => throw new ArgumentOutOfRangeException() // Use this fallback for modes that have no more specific branch.
        };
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
        if (candidateCount <= 1 ||
            processorCount <= 1 ||
            !characteristics.SupportsParallelEvaluation)
        { // Apply the case selected by the size of the inputs or current state.
            return false;
        } // Finish processing the size-dependent case.

        // Widen before multiplication so the workload estimate survives large batches or dimensions.
        long work =
            (long)candidateCount *
            Math.Max(1, representationDimension);

        return characteristics.CostHint switch
        { // Choose an outcome according to the incoming mode or category.
            EvaluationCostHint.VeryHeavy =>
                candidateCount >= 2,

            EvaluationCostHint.Heavy =>
                candidateCount >= 2,

            EvaluationCostHint.Medium =>
                candidateCount >=
                    Math.Max(8, processorCount) &&
                work >=
                    Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                        512L, // Use this as the first value in the max comparison.
                        64L * processorCount), // Compare against this second value before choosing the max.

            EvaluationCostHint.Trivial or
            EvaluationCostHint.Light or
            EvaluationCostHint.Unknown =>
                PsoLikeCheapWorkRule(
                    candidateCount, // Use the current candidate count for PsoLikeCheapWorkRule.
                    work,
                    processorCount), // Use the current processor count for PsoLikeCheapWorkRule.

            _ => false // Use this fallback for modes that have no more specific branch.
        };
    } // End ShouldAutoParallelize after resolving its result or failure path.

    // Require both enough candidates to distribute and enough estimated work to amortize scheduling.
    private static bool PsoLikeCheapWorkRule(
        int candidateCount, // Use the caller's candidate count to scope this operation.
        long work,
        int processorCount) // Use the caller's processor count to scope this operation.
    { // Prepare the local state needed to produce the result of PsoLikeCheapWorkRule.
        int minimumCandidates =
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                16, // Use this as the first value in the max comparison.
                2 * processorCount); // Compare against this second value before choosing the max.

        long minimumWork =
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                1_024L, // Use this as the first value in the max comparison.
                160L * processorCount); // Compare against this second value before choosing the max.

        return
            candidateCount >= minimumCandidates &&
            work >= minimumWork;
    } // End PsoLikeCheapWorkRule after resolving its result or failure path.
} // End the scope of the members that make up EvaluationExecutionPolicy.