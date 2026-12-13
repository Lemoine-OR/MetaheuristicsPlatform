namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>
/// Differential Evolution control parameters for one target/trial.
/// </summary>
public readonly record struct DeControlParameters(
    double DifferentialWeight,
    double CrossoverProbability)
{ // Keep the implementation and owned state for DeControlParameters within this type.
    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (!double.IsFinite(DifferentialWeight) ||
            DifferentialWeight <= 0.0 ||
            DifferentialWeight > 2.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(DifferentialWeight));
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(CrossoverProbability) ||
            CrossoverProbability < 0.0 ||
            CrossoverProbability > 1.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(CrossoverProbability));
        } // Keep the validation failure inside the guard condition.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up DeControlParameters.
