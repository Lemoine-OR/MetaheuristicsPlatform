namespace MetaheuristicsPlatform.Algorithms.PSO.Dynamics; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Dynamics namespace.

/// <summary>
/// Clerc-Kennedy constriction factor.
/// </summary>
public static class PsoConstrictionFactor // Keep the state and operations for PsoConstrictionFactor together.
{ // Keep the implementation and owned state for PsoConstrictionFactor within this type.
    /// <summary>
    /// Computes chi = 2*kappa / |2 - phi - sqrt(phi^2 - 4*phi)|.
    /// The convergence analysis requires phi &gt; 4 and 0 &lt; kappa &lt;= 1.
    /// </summary>
    public static double Compute( // Calculate the  from the supplied inputs.
        double phi, // Receive the phi through the double contract.
        double kappa = 1.0) // Receive the kappa through the double contract.
    { // Perform this calculation using local intermediate values.
        if (!double.IsFinite(phi) || // Reject the invalid input or state before the remaining operation can use it.
            phi <= 4.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(phi), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                "phi must be finite and strictly greater than 4."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(kappa) || // Reject the invalid input or state before the remaining operation can use it.
            kappa <= 0.0 || // Allow this condition as an alternative to the preceding predicate.
            kappa > 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(kappa)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        double discriminant = // Keep the discriminant local to the operation that uses it below.
            Math.Sqrt( // Take the square root of the expression assembled below.
                (phi * phi) - // Use this value as the starting value of the difference.
                (4.0 * phi)); // Subtract this value from the first term.

        return // Return the computed value without retaining local intermediate state.
            (2.0 * kappa) / // Use this value as the numerator.
            Math.Abs( // Use the magnitude so the sign does not affect this quantity.
                2.0 - // Use this value as the starting value of the difference.
                phi - // Subtract the phi from the first term.
                discriminant); // Subtract the discriminant from the first term.
    } // Complete the calculation before returning to the surrounding algorithm.
} // End the scope of the members that make up PsoConstrictionFactor.