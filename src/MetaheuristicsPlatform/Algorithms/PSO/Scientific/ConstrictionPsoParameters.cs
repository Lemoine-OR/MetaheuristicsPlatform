using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.PSO.Scientific; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Scientific namespace.

/// <summary>Defines the settings passed to the Constriction Pso implementation.</summary>
public sealed class ConstrictionPsoParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through ConstrictionPsoParameters.
{ // Keep the implementation and owned state for ConstrictionPsoParameters within this type.
    /// <summary>Gets the configured number of particles in the swarm.</summary>
    public int SwarmSize { get; init; } = 40; // Expose the particle count used when the swarm is initialized.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 1000; // Expose the iteration budget used by the search loop.
    /// <summary>Coefficient weighting attraction toward a particle's own best position.</summary>
    public double CognitiveCoefficient { get; init; } = 2.05; // Coefficient weighting attraction toward a particle's own best position.
    /// <summary>Coefficient weighting attraction toward the social guide.</summary>
    public double SocialCoefficient { get; init; } = 2.05; // Coefficient weighting attraction toward the social guide.
    /// <summary>Gets the configured kappa for the search.</summary>
    /// <remarks>The property initializer supplies <c>1.0</c>.</remarks>
    public double Kappa { get; init; } = 1.0; // Gets the configured kappa for the search.
    /// <summary>Fraction of the coordinate range used to initialize particle velocities.</summary>
    public double InitialVelocityRangeFraction { get; init; } = 0.5; // Fraction of the coordinate range used to initialize particle velocities.
    /// <summary>The sum of the cognitive and social acceleration coefficients.</summary>
    public double Phi => CognitiveCoefficient + SocialCoefficient; // The sum of the cognitive and social acceleration coefficients.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (SwarmSize <= 0) throw new ArgumentOutOfRangeException(nameof(SwarmSize)); // Reject the invalid input or state before the remaining operation can use it.
        if (MaximumIterations <= 0) throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Reject the invalid input or state before the remaining operation can use it.
        RequirePositive(CognitiveCoefficient, nameof(CognitiveCoefficient)); // Enforce the constraint checked by RequirePositive before using the value below.
        RequirePositive(SocialCoefficient, nameof(SocialCoefficient)); // Enforce the constraint checked by RequirePositive before using the value below.
        RequirePositive(Kappa, nameof(Kappa)); // Enforce the constraint checked by RequirePositive before using the value below.
        if (!(Phi > 4.0)) throw new ArgumentOutOfRangeException(nameof(Phi)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(InitialVelocityRangeFraction) || InitialVelocityRangeFraction < 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(InitialVelocityRangeFraction)); // Stop this path and report the exception instead of returning a partial result.
    } // Return normally once the applicable validation checks have passed.

    private static void RequirePositive(double value, string name) // Perform require positive using the supplied inputs.
    { // Limit intermediate state for RequirePositive to the current operation.
        if (!double.IsFinite(value) || value <= 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(name); // Stop this path and report the exception instead of returning a partial result.
    } // Return control to the caller after RequirePositive completes.
} // End the scope of the members that make up ConstrictionPsoParameters.
