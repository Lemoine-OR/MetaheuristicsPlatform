namespace MetaheuristicsPlatform.Algorithms.DE.Execution;

/// <summary>
/// Execution policy for homogeneous DE variation/selection kernels.
/// Objective evaluation uses the generic EvaluationExecutionOptions separately.
/// </summary>
public sealed class DeExecutionOptions
{ // Keep the implementation and owned state for DeExecutionOptions within this type.
    /// <summary>Mode selected for this component.</summary>
    public DeExecutionMode Mode { get; init; } =
        DeExecutionMode.Auto;

    /// <summary>Maximum concurrency requested for parallel work.</summary>
    public int MaxDegreeOfParallelism { get; init; } =
        -1;

    /// <summary>Number of coarse ranges requested for each worker.</summary>
    public int RangesPerWorker { get; init; } =
        4;

    /// <summary>
    /// Optional explicit scalar work override.
    /// Zero selects the calibrated DE-specific shape-aware Auto policy.
    /// A positive value makes Auto parallelize when
    /// populationSize * dimension reaches this value.
    /// </summary>
    public int MinimumParallelWork { get; init; } =
        0;

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (MaxDegreeOfParallelism == 0 ||
            MaxDegreeOfParallelism < -1)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MaxDegreeOfParallelism));
        } // Continue into the operation only when the guard permits it.

        if (RangesPerWorker <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(RangesPerWorker));
        } // Continue into the operation only when the guard permits it.

        if (MinimumParallelWork < 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MinimumParallelWork));
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.

    /// <summary>Decides whether to dispatch the iteration concurrently under the execution policy.</summary>
    /// <param name="populationSize">The number of candidates in the population.</param>
    /// <param name="dimension">The number of coordinates in each candidate.</param>
    /// <returns>Whether concurrent execution is selected.</returns>
    public bool ShouldParallelize( // Decides whether to dispatch the iteration concurrently under the execution policy.
        int populationSize, // The number of candidates in the population.
        int dimension) // The number of coordinates in each candidate.
    {
        Validate();

        if (populationSize <= 1 ||
            dimension <= 0 ||
            Environment.ProcessorCount <= 1)
        {
            return false;
        }

        return Mode switch
        {
            DeExecutionMode.Sequential =>
                false,

            DeExecutionMode.Parallel =>
                true,

            DeExecutionMode.Auto =>
                MinimumParallelWork > 0
                    ? (long)populationSize *
                        dimension >=
                        MinimumParallelWork
                    : DeAutoExecutionPolicy.ShouldParallelize(
                        populationSize,
                        dimension,
                        Environment.ProcessorCount),

            _ =>
                throw new ArgumentOutOfRangeException()
        };
    }
} // End the scope of the members that make up DeExecutionOptions.
