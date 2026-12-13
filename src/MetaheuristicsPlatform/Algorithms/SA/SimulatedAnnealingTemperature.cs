namespace MetaheuristicsPlatform.Algorithms.SA; // Keep probability calibration beside the acceptance rule that defines it.

/// <summary>
/// Exact temperature conversions derived from the Metropolis acceptance equation.
/// </summary>
public static class SimulatedAnnealingTemperature // Expose a stateless numerical helper to callers choosing a starting temperature.
{ // All state for the inverse comes from the two input scalars.
    /// <summary>
    /// Returns T such that a worsening transition of the supplied degradation is
    /// accepted with the requested probability under exp(-delta/T).
    /// </summary>
    /// <param name="degradation">Finite, strictly positive loss to calibrate against.</param>
    /// <param name="targetAcceptanceProbability">Desired retention probability strictly between zero and one.</param>
    /// <returns>The effective temperature in the same units as the loss, subject to floating-point rounding.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Either input is nonfinite or falls outside its domain.</exception>
    public static double FromWorseningAcceptanceProbability( // Solve for one effective temperature under the Metropolis expression.
        double degradation, // Supply a positive objective loss in the same units as the result.
        double targetAcceptanceProbability) // Supply the desired retention probability for that particular loss.
    { // Check both domains before evaluating a logarithm.
        // Calibration needs a genuine loss. A zero loss has unit acceptance at every valid temperature.
        if (!double.IsFinite(degradation) || // Exclude nonfinite losses before forming the numerator.
            degradation <= 0.0) // Exclude zero because it cannot identify a temperature from a target below one.
        { // This branch handles inputs outside the positive finite domain.
            throw new ArgumentOutOfRangeException( // Signal an invalid calibration request to the caller.
                nameof(degradation)); // Attribute the failure to the loss rather than the target.
        } // The numerator now represents a finite positive loss before negation.

        // The inverse needs a finite negative logarithm, so both probability endpoints are excluded.
        if (!double.IsFinite( // Exclude nonfinite probabilities before taking their logarithm.
                targetAcceptanceProbability) || // Apply the test to the same target used in the inverse.
            targetAcceptanceProbability <= 0.0 || // Zero and negative targets cannot produce a finite real negative logarithm.
            targetAcceptanceProbability >= 1.0) // One makes the denominator zero and larger targets would change its sign.
        { // This branch handles values outside the open probability interval.
            throw new ArgumentOutOfRangeException( // Reject a target that cannot specify a positive finite logarithmic denominator magnitude.
                nameof(targetAcceptanceProbability)); // Name the target argument that must be adjusted.
        } // The target now has a strictly negative finite natural logarithm.

        // Taking natural logarithms gives log(p) = -degradation / T. Solve for T.
        return // Return the inverse directly without iterating or allocating.
            -degradation / // Negate the positive loss so division by the negative logarithm yields a positive temperature in exact arithmetic.
            Math.Log( // Use the natural logarithm because the forward rule uses the natural exponential.
                targetAcceptanceProbability); // Evaluate at the caller's target for the specified worsening move.
    } // No state is updated during calibration.
} // The helper does not own the policy or its random stream.
