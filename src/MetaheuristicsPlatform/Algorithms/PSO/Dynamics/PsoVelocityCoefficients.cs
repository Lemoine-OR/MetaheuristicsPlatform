namespace MetaheuristicsPlatform.Algorithms.PSO.Dynamics; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Dynamics namespace.

/// <summary>
/// Multipliers applied to previous velocity and stochastic attraction.
/// </summary>
public readonly record struct PsoVelocityCoefficients( // Keep the supplied values together in the PsoVelocityCoefficients record.
    double PreviousVelocityMultiplier, // Receive the previous velocity multiplier through the double contract.
    double AttractionMultiplier); // Receive the attraction multiplier through the double contract.