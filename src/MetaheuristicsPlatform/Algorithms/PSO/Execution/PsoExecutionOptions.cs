namespace MetaheuristicsPlatform.Algorithms.PSO.Execution; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Execution namespace.

/// <summary>
/// Performance controls for homogeneous PSO particle-level CPU execution.
/// This controls movement/social kernels, not objective evaluation.
/// </summary>
public sealed class PsoExecutionOptions // Keep the state and operations for PsoExecutionOptions together.
{ // Keep the implementation and owned state for PsoExecutionOptions within this type.
    /// <summary>Mode selected for this component.</summary>
    public PsoExecutionMode Mode { get; init; } = // Expose the mode through this member.
        PsoExecutionMode.Auto; // Expose the mode through the property's declared accessors.

    /// <summary>Maximum concurrency requested for parallel work.</summary>
    public int MaxDegreeOfParallelism { get; init; } = // Expose the max degree of parallelism through this member.
        -1; // Expose the max degree of parallelism through the property's declared accessors.

    /// <summary>
    /// Optional explicit product threshold override for Auto.
    /// Zero uses the calibrated shape-aware CPU-scaled policy.
    /// </summary>
    public int MinimumParallelWork { get; init; } = 0; // Expose the minimum parallel work through this member.

    /// <summary>Number of coarse ranges requested for each worker.</summary>
    public int RangesPerWorker { get; init; } = 4; // Number of coarse ranges requested for each worker.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (MaxDegreeOfParallelism == 0 || // Reject the invalid input or state before the remaining operation can use it.
            MaxDegreeOfParallelism < -1) // Allow this final alternative to satisfy the branch condition.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MaxDegreeOfParallelism)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (MinimumParallelWork < 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MinimumParallelWork)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (RangesPerWorker <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(RangesPerWorker)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.

    /// <summary>Decides whether to dispatch the iteration concurrently under the execution policy.</summary>
    /// <param name="particleCount">The number of particles in the swarm.</param>
    /// <param name="dimension">The number of coordinates in each candidate.</param>
    /// <returns>Whether concurrent execution is selected.</returns>
    public bool ShouldParallelize( // Decides whether to dispatch the iteration concurrently under the execution policy.
        int particleCount, // The number of particles in the swarm.
        int dimension) // The number of coordinates in each candidate.
    { // Prepare the local state needed to produce the result of ShouldParallelize.
        Validate(); // Check the preconditions enforced by Validate before continuing.

        if (particleCount <= 1 || // Take this branch when any of the stated alternatives holds.
            Environment.ProcessorCount <= 1) // Allow this final alternative to satisfy the branch condition.
        { // Apply the case selected by the size of the inputs or current state.
            return false; // Report the negative outcome for this path.
        } // Finish processing the size-dependent case.

        return Mode switch // Select the case or result associated with the current selector value.
        { // Choose an outcome according to the incoming mode or category.
            PsoExecutionMode.Sequential => false, // Supply the result associated with this explicit selector value.
            PsoExecutionMode.Parallel => true, // Supply the result associated with this explicit selector value.
            PsoExecutionMode.Auto => // Resolve the result for this explicit selection case.
                MinimumParallelWork > 0 // Supply this fixed value in the condition or expression above.
                    ? (long)particleCount * dimension >= // Use this value when the preceding condition holds.
                        MinimumParallelWork // Use the minimum parallel work on the right side of the range comparison.
                    : PsoAutoExecutionPolicy.ShouldParallelize( // Use this alternative when the preceding condition fails.
                        particleCount, // Pass the number of particles in the swarm to ShouldParallelize.
                        dimension, // Pass the number of decision coordinates to ShouldParallelize.
                        Environment.ProcessorCount), // Use Environment's processor count as an input to ShouldParallelize.
            _ => throw new ArgumentOutOfRangeException() // Use this fallback for modes that have no more specific branch.
        }; // Return the result of this expression to the caller.
    } // End ShouldParallelize after resolving its result or failure path.
} // End the scope of the members that make up PsoExecutionOptions.
