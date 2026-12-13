namespace MetaheuristicsPlatform.Execution;

/// <summary>
/// Generic execution controls for independent candidate evaluations.
/// Reusable by PSO, GA, DE, ACO, local-search populations and future hybrids.
/// </summary>
public sealed class EvaluationExecutionOptions
{
    /// <summary>Gets the requested scheduling mode, with automatic selection by default.</summary>
    public EvaluationExecutionMode Mode { get; init; } =
        EvaluationExecutionMode.Auto;

    /// <summary>
    /// -1 delegates worker count to .NET; positive values cap concurrency.
    /// </summary>
    public int MaxDegreeOfParallelism { get; init; } = -1;

    /// <summary>
    /// Number of coarse ranges per worker for low-variability evaluation.
    /// </summary>
    public int RangesPerWorker { get; init; } = 4;

    /// <summary>Checks the worker limit and coarse-range configuration.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The worker limit is zero or below minus one, or the ranges per worker is nonpositive.</exception>
    public void Validate() // Checks the worker limit and coarse-range configuration.
    { // Check the preconditions handled by Validate.
        // ParallelOptions accepts minus one as its runtime-defined limit and positive explicit caps.
        if (MaxDegreeOfParallelism == 0 ||
            MaxDegreeOfParallelism < -1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(MaxDegreeOfParallelism));
        }

        // Coarse partitioning requires a positive range budget per available worker.
        if (RangesPerWorker <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(RangesPerWorker));
        }
    } // Return normally once the applicable validation checks have passed.
}