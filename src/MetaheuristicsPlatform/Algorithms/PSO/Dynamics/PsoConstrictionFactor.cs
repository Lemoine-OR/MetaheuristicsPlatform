namespace MetaheuristicsPlatform.Algorithms.PSO.Dynamics;

/// <summary>
/// Clerc-Kennedy constriction factor.
/// </summary>
public static class PsoConstrictionFactor
{ // Keep the implementation and owned state for PsoConstrictionFactor within this type.
    /// <summary>
    /// Computes chi = 2*kappa / |2 - phi - sqrt(phi^2 - 4*phi)|.
    /// The convergence analysis requires phi &gt; 4 and 0 &lt; kappa &lt;= 1.
    /// </summary>
    public static double Compute(
        double phi,
        double kappa = 1.0)
    { // Perform this calculation using local intermediate values.
        if (!double.IsFinite(phi) ||
            phi <= 4.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(phi),
                "phi must be finite and strictly greater than 4.");
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(kappa) ||
            kappa <= 0.0 ||
            kappa > 1.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(kappa));
        } // Keep the validation failure inside the guard condition.

        double discriminant =
            Math.Sqrt( // Take the square root of the expression assembled below.
                (phi * phi) -
                (4.0 * phi));

        return
            (2.0 * kappa) /
            Math.Abs(
                2.0 -
                phi -
                discriminant);
    } // Complete the calculation before returning to the surrounding algorithm.
} // End the scope of the members that make up PsoConstrictionFactor.