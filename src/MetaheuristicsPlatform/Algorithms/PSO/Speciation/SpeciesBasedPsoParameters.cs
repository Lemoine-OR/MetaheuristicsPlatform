using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.PSO.Speciation; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Speciation namespace.

/// <summary>Defines the settings passed to the Species Based Pso implementation.</summary>
public sealed class SpeciesBasedPsoParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through SpeciesBasedPsoParameters.
{ // Keep the implementation and owned state for SpeciesBasedPsoParameters within this type.
    /// <summary>Gets the configured number of particles in the swarm.</summary>
    public int SwarmSize { get; init; } = 50; // Expose the particle count used when the swarm is initialized.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 1000; // Expose the iteration budget used by the search loop.
    /// <summary>Gets the configured species radius fraction for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.1</c>.</remarks>
    public double SpeciesRadiusFraction { get; init; } = 0.1; // Gets the configured species radius fraction for the search.
    /// <summary>Multiplier applied to the particle's previous velocity.</summary>
    public double InertiaWeight { get; init; } = 0.729844; // Multiplier applied to the particle's previous velocity.
    /// <summary>Coefficient weighting attraction toward a particle's own best position.</summary>
    public double CognitiveCoefficient { get; init; } = 1.49618; // Coefficient weighting attraction toward a particle's own best position.
    /// <summary>Coefficient weighting attraction toward the social guide.</summary>
    public double SocialCoefficient { get; init; } = 1.49618; // Coefficient weighting attraction toward the social guide.
    /// <summary>Fraction of the coordinate range used to initialize particle velocities.</summary>
    public double InitialVelocityRangeFraction { get; init; } = 0.5; // Fraction of the coordinate range used to initialize particle velocities.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (SwarmSize <= 1) throw new ArgumentOutOfRangeException(nameof(SwarmSize)); // Reject the invalid input or state before the remaining operation can use it.
        if (MaximumIterations <= 0) throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(SpeciesRadiusFraction) || // Reject the invalid input or state before the remaining operation can use it.
            SpeciesRadiusFraction <= 0.0 || // Allow this condition as an alternative to the preceding predicate.
            SpeciesRadiusFraction > 1.0) // Allow this final alternative to satisfy the branch condition.
            throw new ArgumentOutOfRangeException(nameof(SpeciesRadiusFraction)); // Stop this path and report the exception instead of returning a partial result.

        RequireFiniteNonNegative(InertiaWeight, nameof(InertiaWeight)); // Enforce the constraint checked by RequireFiniteNonNegative before using the value below.
        RequireFiniteNonNegative(CognitiveCoefficient, nameof(CognitiveCoefficient)); // Enforce the constraint checked by RequireFiniteNonNegative before using the value below.
        RequireFiniteNonNegative(SocialCoefficient, nameof(SocialCoefficient)); // Enforce the constraint checked by RequireFiniteNonNegative before using the value below.
        RequireFiniteNonNegative(InitialVelocityRangeFraction, nameof(InitialVelocityRangeFraction)); // Enforce the constraint checked by RequireFiniteNonNegative before using the value below.
    } // Return normally once the applicable validation checks have passed.

    private static void RequireFiniteNonNegative(double value, string name) // Perform require finite non negative using the supplied inputs.
    { // Limit intermediate state for RequireFiniteNonNegative to the current operation.
        if (!double.IsFinite(value) || value < 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(name); // Stop this path and report the exception instead of returning a partial result.
    } // Return control to the caller after RequireFiniteNonNegative completes.
} // End the scope of the members that make up SpeciesBasedPsoParameters.
