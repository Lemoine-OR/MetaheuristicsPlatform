namespace MetaheuristicsPlatform.Algorithms.SA;

/// <summary>
/// Exact temperature conversions derived from the Metropolis acceptance equation.
/// </summary>
public static class SimulatedAnnealingTemperature
{
    /// <summary>
    /// Returns T such that a worsening transition of the supplied degradation is
    /// accepted with the requested probability under exp(-delta/T).
    /// </summary>
    /// <param name="degradation">Finite, strictly positive loss to calibrate against.</param>
    /// <param name="targetAcceptanceProbability">Desired retention probability strictly between zero and one.</param>
    /// <returns>The effective temperature in the same units as the loss, subject to floating-point rounding.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Either input is nonfinite or falls outside its domain.</exception>
    public static double FromWorseningAcceptanceProbability(
        double degradation,
        double targetAcceptanceProbability)
    {
        // Calibration needs a genuine loss. A zero loss has unit acceptance at every valid temperature.
        if (!double.IsFinite(degradation) ||
            degradation <= 0.0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(degradation));
        }

        // The inverse needs a finite negative logarithm, so both probability endpoints are excluded.
        if (!double.IsFinite(
                targetAcceptanceProbability) ||
            targetAcceptanceProbability <= 0.0 ||
            targetAcceptanceProbability >= 1.0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(targetAcceptanceProbability));
        }

        // Taking natural logarithms gives log(p) = -degradation / T. Solve for T.
        return
            -degradation /
            Math.Log(
                targetAcceptanceProbability);
    }
}