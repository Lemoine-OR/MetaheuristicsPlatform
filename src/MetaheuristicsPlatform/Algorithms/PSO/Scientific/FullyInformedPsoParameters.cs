using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.PSO.Scientific;

/// <summary>Defines the settings passed to the Fully Informed Pso implementation.</summary>
public sealed class FullyInformedPsoParameters : IMetaheuristicParameters
{ // Keep the implementation and owned state for FullyInformedPsoParameters within this type.
    /// <summary>Gets the configured number of particles in the swarm.</summary>
    public int SwarmSize { get; init; } = 40; // Expose the particle count used when the swarm is initialized.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 1000; // Expose the iteration budget used by the search loop.
    /// <summary>Gets the configured total acceleration coefficient for the search.</summary>
    /// <remarks>The property initializer supplies <c>4.10</c>.</remarks>
    public double TotalAccelerationCoefficient { get; init; } = 4.10; // Gets the configured total acceleration coefficient for the search.
    /// <summary>Gets the configured kappa for the search.</summary>
    /// <remarks>The property initializer supplies <c>1.0</c>.</remarks>
    public double Kappa { get; init; } = 1.0; // Gets the configured kappa for the search.
    /// <summary>Fraction of the coordinate range used to initialize particle velocities.</summary>
    public double InitialVelocityRangeFraction { get; init; } = 0.5; // Fraction of the coordinate range used to initialize particle velocities.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (SwarmSize <= 1) throw new ArgumentOutOfRangeException(nameof(SwarmSize));
        if (MaximumIterations <= 0) throw new ArgumentOutOfRangeException(nameof(MaximumIterations));
        if (!double.IsFinite(TotalAccelerationCoefficient) || TotalAccelerationCoefficient <= 4.0)
            throw new ArgumentOutOfRangeException(nameof(TotalAccelerationCoefficient));
        if (!double.IsFinite(Kappa) || Kappa <= 0.0)
            throw new ArgumentOutOfRangeException(nameof(Kappa));
        if (!double.IsFinite(InitialVelocityRangeFraction) || InitialVelocityRangeFraction < 0.0)
            throw new ArgumentOutOfRangeException(nameof(InitialVelocityRangeFraction));
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up FullyInformedPsoParameters.
