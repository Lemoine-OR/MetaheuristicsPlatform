namespace MetaheuristicsPlatform.Execution; // Keep the following types in the MetaheuristicsPlatform.Execution namespace.

/// <summary>
/// Generic execution controls for independent candidate evaluations.
/// Reusable by PSO, GA, DE, ACO, local-search populations and future hybrids.
/// </summary>
public sealed class EvaluationExecutionOptions // Keep the state and operations for EvaluationExecutionOptions together.
{ // Keep the implementation and owned state for EvaluationExecutionOptions within this type.
    /// <summary>Gets the requested scheduling mode, with automatic selection by default.</summary>
    public EvaluationExecutionMode Mode { get; init; } = // Expose the mode through this member.
        EvaluationExecutionMode.Auto; // Expose the mode through the property's declared accessors.

    /// <summary>
    /// -1 delegates worker count to .NET; positive values cap concurrency.
    /// </summary>
    public int MaxDegreeOfParallelism { get; init; } = -1; // Expose the max degree of parallelism through this member.

    /// <summary>
    /// Number of coarse ranges per worker for low-variability evaluation.
    /// </summary>
    public int RangesPerWorker { get; init; } = 4; // Expose the ranges per worker through this member.

    /// <summary>Checks the worker limit and coarse-range configuration.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The worker limit is zero or below minus one, or the ranges per worker is nonpositive.</exception>
    public void Validate() // Checks the worker limit and coarse-range configuration.
    { // Check the preconditions handled by Validate.
        // ParallelOptions accepts minus one as its runtime-defined limit and positive explicit caps.
        if (MaxDegreeOfParallelism == 0 || // Reject the invalid input or state before the remaining operation can use it.
            MaxDegreeOfParallelism < -1) // Allow this final alternative to satisfy the branch condition.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MaxDegreeOfParallelism)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        // Coarse partitioning requires a positive range budget per available worker.
        if (RangesPerWorker <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(RangesPerWorker)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up EvaluationExecutionOptions.