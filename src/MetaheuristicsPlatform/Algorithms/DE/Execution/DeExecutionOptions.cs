namespace MetaheuristicsPlatform.Algorithms.DE.Execution; // Keep the following types in the MetaheuristicsPlatform.Algorithms.DE.Execution namespace.

/// <summary>
/// Execution policy for homogeneous DE variation/selection kernels.
/// Objective evaluation uses the generic EvaluationExecutionOptions separately.
/// </summary>
public sealed class DeExecutionOptions // Keep the state and operations for DeExecutionOptions together.
{ // Keep the implementation and owned state for DeExecutionOptions within this type.
    /// <summary>Mode selected for this component.</summary>
    public DeExecutionMode Mode { get; init; } = // Expose the mode through this member.
        DeExecutionMode.Auto; // Expose the mode through the property's declared accessors.

    /// <summary>Maximum concurrency requested for parallel work.</summary>
    public int MaxDegreeOfParallelism { get; init; } = // Expose the max degree of parallelism through this member.
        -1; // Expose the max degree of parallelism through the property's declared accessors.

    /// <summary>Number of coarse ranges requested for each worker.</summary>
    public int RangesPerWorker { get; init; } = // Expose the ranges per worker through this member.
        4; // Expose the ranges per worker through the property's declared accessors.

    /// <summary>
    /// Optional explicit scalar work override.
    /// Zero selects the calibrated DE-specific shape-aware Auto policy.
    /// A positive value makes Auto parallelize when
    /// populationSize * dimension reaches this value.
    /// </summary>
    public int MinimumParallelWork { get; init; } = // Expose the minimum parallel work through this member.
        0; // Expose the minimum parallel work through the property's declared accessors.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (MaxDegreeOfParallelism == 0 || // Reject the invalid input or state before the remaining operation can use it.
            MaxDegreeOfParallelism < -1) // Allow this final alternative to satisfy the branch condition.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MaxDegreeOfParallelism)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (RangesPerWorker <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(RangesPerWorker)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (MinimumParallelWork < 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MinimumParallelWork)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.

    /// <summary>Decides whether to dispatch the iteration concurrently under the execution policy.</summary>
    /// <param name="populationSize">The number of candidates in the population.</param>
    /// <param name="dimension">The number of coordinates in each candidate.</param>
    /// <returns>Whether concurrent execution is selected.</returns>
    public bool ShouldParallelize( // Decides whether to dispatch the iteration concurrently under the execution policy.
        int populationSize, // The number of candidates in the population.
        int dimension) // The number of coordinates in each candidate.
    { // Prepare the local state needed to produce the result of ShouldParallelize.
        Validate(); // Check the preconditions enforced by Validate before continuing.

        if (populationSize <= 1 || // Take this branch when any of the stated alternatives holds.
            dimension <= 0 || // Allow this condition as an alternative to the preceding predicate.
            Environment.ProcessorCount <= 1) // Allow this final alternative to satisfy the branch condition.
        { // Apply the case selected by the size of the inputs or current state.
            return false; // Report the negative outcome for this path.
        } // Finish processing the size-dependent case.

        return Mode switch // Select the case or result associated with the current selector value.
        { // Choose an outcome according to the incoming mode or category.
            DeExecutionMode.Sequential => // Resolve the result for this explicit selection case.
                false, // Select the case or result associated with the current selector value.

            DeExecutionMode.Parallel => // Resolve the result for this explicit selection case.
                true, // Select the case or result associated with the current selector value.

            DeExecutionMode.Auto => // Resolve the result for this explicit selection case.
                MinimumParallelWork > 0 // Supply this fixed value in the condition or expression above.
                    ? (long)populationSize * // Use this value when the preceding condition holds.
                        dimension >= // Use the number of decision coordinates in the multiplicative term.
                        MinimumParallelWork // Use the minimum parallel work on the right side of the range comparison.
                    : DeAutoExecutionPolicy.ShouldParallelize( // Use this alternative when the preceding condition fails.
                        populationSize, // Pass the active population size to ShouldParallelize.
                        dimension, // Pass the number of decision coordinates to ShouldParallelize.
                        Environment.ProcessorCount), // Use Environment's processor count as an input to ShouldParallelize.

            _ => // Use this fallback for modes that have no more specific branch.
                throw new ArgumentOutOfRangeException() // Construct the ArgumentOutOfRangeException value consumed at this point.
        }; // Return the result of this expression to the caller.
    } // End ShouldParallelize after resolving its result or failure path.
} // End the scope of the members that make up DeExecutionOptions.
