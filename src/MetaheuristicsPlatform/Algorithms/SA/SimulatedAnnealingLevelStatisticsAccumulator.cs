namespace MetaheuristicsPlatform.Algorithms.SA; // Keep level statistics internal to the annealing implementation.

/// <summary>
/// Allocation-free Welford accumulator used only when an adaptive statistical
/// cooling schedule requests level objective statistics.
/// </summary>
internal struct SimulatedAnnealingLevelStatisticsAccumulator // Use a value type so the optimizer can keep the accumulator as local state.
{ // Store only the running scalars required by Welford's update.
    private long _count; // Track the number of occupied objective states sampled at this level.
    private double _mean; // Maintain the running first moment without storing the sampled trajectory.
    // Unnormalized sum of squared deviations from the current running mean.
    private double _m2; // Maintain the centered second-moment numerator for the variance.

    public long Count => _count; // Expose how many samples contributed to the estimates.

    public double Mean => // Report the mean of the samples seen so far.
        _count == 0 // Distinguish an empty level from a level with an objective of zero.
            ? double.NaN // Use NaN to signal that the mean is undefined before the first sample.
            : _mean; // Return the running mean even when the window contains one observation.

    public double PopulationVariance => // Report dispersion for the observed population of level samples.
        _count < 2 // Use the exact zero-variance convention for fewer than two observations.
            ? 0.0 // Avoid unnecessary division for an empty or single-point window.
            : _m2 / _count; // Normalize the centered moment by the population count, not the sample degrees of freedom.

    // Update the first two moments online in O(1) time and storage per sample.
    public void Record(double value) // Add the occupied objective observed after a processed transition.
    { // Complete all updates for one sample before reading the next context.
        if (!double.IsFinite(value)) // Protect the moments from NaN and infinity at the input boundary.
        { // Only the invalid-objective path constructs an exception.
            throw new InvalidOperationException( // Fail the statistical cooling update before modifying the running state.
                "Statistical SA cooling requires finite objective values."); // Explain why the selected adaptation cannot continue with this objective.
        } // The sample is finite when the moment update begins.

        // Preserve the difference from the previous mean before incorporating the new sample.
        _count++; // Advance to the new sample count before using it as a denominator.

        double delta = // Capture the signed distance from the old center.
            value - // Use the objective of the occupied state after the transition.
            _mean; // Subtract the pre-update mean for the first residual.

        _mean += // Shift the sample mean toward the new observation.
            delta / // Use the old residual to determine the direction and magnitude of the shift.
            _count; // Scale the shift by the new sample count.

        // Weight the old residual by the new residual to update the centered sum of squares.
        double delta2 = // Recompute the signed distance using the shifted center.
            value - // Use the same sample as in the first residual.
            _mean; // Subtract the updated mean for the second residual.

        _m2 += // Accumulate the new contribution to the centered sum of squares.
            delta * // Retain the previous-center displacement in the update product.
            delta2; // Use the new-center displacement as the other factor.
    } // The running count, mean, and centered moment now describe the same window.

    // Each statistical cooling update sees an independent fixed-temperature window.
    public void Reset() // Discard the statistics when the optimizer starts the next temperature level.
    { // Reset all three running values together.
        _count = 0; // Clear the count so the next reading recognizes an empty window.
        _mean = 0.0; // Use zero as the internal initial value for the first mean update.
        _m2 = 0.0; // Clear the centered sum so no dispersion carries over.
    } // The next observation starts a fresh window.
} // No objective samples or buffers are retained outside these scalars.
