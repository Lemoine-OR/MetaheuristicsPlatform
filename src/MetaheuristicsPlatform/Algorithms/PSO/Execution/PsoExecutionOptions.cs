namespace MetaheuristicsPlatform.Algorithms.PSO.Execution;

/// <summary>
/// Performance controls for homogeneous PSO particle-level CPU execution.
/// This controls movement/social kernels, not objective evaluation.
/// </summary>
public sealed class PsoExecutionOptions
{ // Keep the implementation and owned state for PsoExecutionOptions within this type.
    /// <summary>Mode selected for this component.</summary>
    public PsoExecutionMode Mode { get; init; } =
        PsoExecutionMode.Auto;

    /// <summary>Maximum concurrency requested for parallel work.</summary>
    public int MaxDegreeOfParallelism { get; init; } =
        -1;

    /// <summary>
    /// Optional explicit product threshold override for Auto.
    /// Zero uses the calibrated shape-aware CPU-scaled policy.
    /// </summary>
    public int MinimumParallelWork { get; init; } = 0;

    /// <summary>Number of coarse ranges requested for each worker.</summary>
    public int RangesPerWorker { get; init; } = 4; // Number of coarse ranges requested for each worker.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (MaxDegreeOfParallelism == 0 ||
            MaxDegreeOfParallelism < -1)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MaxDegreeOfParallelism));
        } // Continue into the operation only when the guard permits it.

        if (MinimumParallelWork < 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MinimumParallelWork));
        } // Continue into the operation only when the guard permits it.

        if (RangesPerWorker <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(RangesPerWorker));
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
        Validate();

        if (particleCount <= 1 ||
            Environment.ProcessorCount <= 1)
        { // Apply the case selected by the size of the inputs or current state.
            return false;
        } // Finish processing the size-dependent case.

        return Mode switch
        { // Choose an outcome according to the incoming mode or category.
            PsoExecutionMode.Sequential => false,
            PsoExecutionMode.Parallel => true,
            PsoExecutionMode.Auto =>
                MinimumParallelWork > 0
                    ? (long)particleCount * dimension >=
                        MinimumParallelWork
                    : PsoAutoExecutionPolicy.ShouldParallelize(
                        particleCount, // Pass the number of particles in the swarm to ShouldParallelize.
                        dimension, // Pass the number of decision coordinates to ShouldParallelize.
                        Environment.ProcessorCount),
            _ => throw new ArgumentOutOfRangeException() // Use this fallback for modes that have no more specific branch.
        };
    } // End ShouldParallelize after resolving its result or failure path.
} // End the scope of the members that make up PsoExecutionOptions.
