namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive;

/// <summary>
/// Differential Evolution control parameters for one target/trial.
/// </summary>
public readonly record struct DeControlParameters(
    double DifferentialWeight,
    double CrossoverProbability)
{
    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (!double.IsFinite(DifferentialWeight) ||
            DifferentialWeight <= 0.0 ||
            DifferentialWeight > 2.0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(DifferentialWeight));
        }

        if (!double.IsFinite(CrossoverProbability) ||
            CrossoverProbability < 0.0 ||
            CrossoverProbability > 1.0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(CrossoverProbability));
        }
    } // Return normally once the applicable validation checks have passed.
}
