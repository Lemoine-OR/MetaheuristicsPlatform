namespace MetaheuristicsPlatform.Algorithms.PSO.Dynamics;

/// <summary>
/// Multipliers applied to previous velocity and stochastic attraction.
/// </summary>
public readonly record struct PsoVelocityCoefficients(
    double PreviousVelocityMultiplier, // Receive the previous velocity multiplier through the double contract.
    double AttractionMultiplier); // Receive the attraction multiplier through the double contract.