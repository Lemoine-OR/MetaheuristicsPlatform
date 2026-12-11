namespace MetaheuristicsPlatform.Algorithms.SA; // Keep the completed-level snapshot with the annealing policies that consume it.

/// <summary>
/// Immutable information supplied to a simulated-annealing cooling schedule.
/// </summary>
/// <remarks>
/// The original five positional members are intentionally preserved. v0.20
/// adds per-level statistics as init-only members so existing callers remain
/// source-compatible.
/// </remarks>
/// <param name="CompletedTemperatureLevels">Number of fixed-temperature levels completed so far.</param>
/// <param name="AttemptedTransitions">Total sampled transitions processed so far.</param>
/// <param name="AcceptedTransitions">Total transitions accepted so far.</param>
/// <param name="InitialTemperature">Effective temperature configured for the first level.</param>
/// <param name="CurrentTemperature">Effective temperature used during the level that just finished.</param>
public readonly record struct SimulatedAnnealingCoolingContext( // Pass temperatures and counters together as a readonly value snapshot.
    long CompletedTemperatureLevels, // Use the completed-level count as the cooling schedule's discrete time.
    long AttemptedTransitions, // Use run-wide attempts to support cumulative adaptation rules.
    long AcceptedTransitions, // Use run-wide acceptances to compute the long-run retention rate.
    double InitialTemperature, // Retain the initial temperature for schedules with a closed-form update.
    double CurrentTemperature) // Expose the effective temperature so recursive schedules can advance from it.
{ // Additional init-only members carry optional per-level statistics.
    /// <summary>Gets the fraction of all attempted transitions that were accepted, or zero when no transition was attempted.</summary>
    public double AcceptanceRatio => // Expose the cumulative acceptance rate as a derived value.
        AttemptedTransitions == 0 // Guard the empty-run denominator.
            ? 0.0 // Use zero as the empty-run acceptance convention.
            : (double)AcceptedTransitions / // Promote before division to preserve a fractional rate.
              AttemptedTransitions; // Normalize by proposals that actually entered the transition executor.

    /// <summary>
    /// Attempted transitions during the just-completed temperature level.
    /// </summary>
    public long LevelAttemptedTransitions { get; init; } // Track the size of the just-completed window separately from the whole run.

    /// <summary>
    /// Accepted transitions during the just-completed temperature level.
    /// </summary>
    public long LevelAcceptedTransitions { get; init; } // Keep the accepted count for the same window as the level attempt count.

    /// <summary>
    /// Acceptance ratio for the just-completed temperature level.
    /// </summary>
    public double LevelAcceptanceRatio => // Expose the local acceptance rate separately from the cumulative rate.
        LevelAttemptedTransitions == 0 // Guard a window with no processed transitions.
            ? 0.0 // Use zero when no proposal was processed at this level.
            : (double)LevelAcceptedTransitions / // Promote before division to preserve fractions of accepted proposals.
              LevelAttemptedTransitions; // Normalize by the matching per-level denominator.

    /// <summary>
    /// Number of objective-state samples used to estimate level statistics.
    /// Zero means that statistics were not requested by the schedule.
    /// </summary>
    public long LevelObjectiveSamples { get; init; } // Expose the sample count so adaptive laws can detect absent or sparse statistics.

    /// <summary>
    /// Empirical mean objective over the just-completed level.
    /// </summary>
    public double LevelObjectiveMean { get; init; } // Record the mean of the occupied objective states sampled during the level.

    /// <summary>
    /// Empirical population variance of objective values over the
    /// just-completed level.
    /// </summary>
    public double LevelObjectiveVariance { get; init; } // Store the variance before converting it to the units of the objective.

    /// <summary>
    /// Empirical population standard deviation of objective values over the
    /// just-completed level.
    /// </summary>
    public double LevelObjectiveStandardDeviation => // Expose the deviation without storing a second representation of dispersion.
        LevelObjectiveSamples < 2 // Require two observations before reporting a deviation.
            ? double.NaN // Represent an unavailable estimate by NaN.
            : Math.Sqrt( // Convert variance to standard deviation after clipping at zero.
                Math.Max( // Clamp a negative residual before applying the square root.
                    0.0, // Use zero as the smallest variance for the square-root calculation.
                    LevelObjectiveVariance)); // Read the supplied population variance for this level.
} // The context stores a snapshot and leaves temperature updates to the schedule.
