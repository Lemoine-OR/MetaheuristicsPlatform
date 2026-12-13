namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>Captures observables reported at an algorithm checkpoint.</summary>
/// <param name="InitialPopulationSize">Population size at initialization.</param>
/// <param name="ActivePopulationSize">Number of active candidates at the checkpoint.</param>
/// <param name="MinimumPopulationSize">Lower population-size bound used by the schedule.</param>
/// <param name="Dimension">Number of coordinates in the candidate representation.</param>
/// <param name="SuccessfulTrials">Number of trials classified as successful.</param>
/// <param name="ArchiveCount">Current number of entries retained in the archive.</param>
/// <param name="ArchiveLimit">Configured limit on archive entries at the checkpoint.</param>
/// <param name="MemoryPosition">Current index in the adaptation memory.</param>
/// <param name="FunctionEvaluations">Number of objective evaluations recorded so far.</param>
/// <param name="MaximumFunctionEvaluations">Objective-evaluation budget supplied to the schedule.</param>
public readonly record struct LShadeIterationState( // Keep the supplied values together in the LShadeIterationState record.
    int InitialPopulationSize, // Population size at initialization.
    int ActivePopulationSize, // Number of active candidates at the checkpoint.
    int MinimumPopulationSize, // Lower population-size bound used by the schedule.
    int Dimension, // Number of coordinates in the candidate representation.
    int SuccessfulTrials, // Number of trials classified as successful.
    int ArchiveCount, // Current number of entries retained in the archive.
    int ArchiveLimit, // Configured limit on archive entries at the checkpoint.
    int MemoryPosition, // Current index in the adaptation memory.
    long FunctionEvaluations, // Number of objective evaluations recorded so far.
    long MaximumFunctionEvaluations) // Objective-evaluation budget supplied to the schedule.
{ // Keep the implementation and owned state for LShadeIterationState within this type.
    /// <summary>Fraction of the evaluation budget consumed, clamped to the unit interval.</summary>
    public double EvaluationProgress => // Expose the evaluation progress through this member.
        MaximumFunctionEvaluations <= 0 // Resolve the value returned as the evaluation progress.
            ? 0.0 // Use this value when the preceding condition holds.
            : Math.Clamp( // Use this alternative when the preceding condition fails.
                (double)FunctionEvaluations / // Project this proposed value into the permitted interval.
                MaximumFunctionEvaluations, // Use this denominator to scale the numerator.
                0.0, // Supply the smallest value admitted by the projection.
                1.0); // Supply the largest value admitted by the projection.
} // End the scope of the members that make up LShadeIterationState.