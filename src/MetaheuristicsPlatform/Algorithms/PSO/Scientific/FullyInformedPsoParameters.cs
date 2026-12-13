using MetaheuristicsPlatform.Parameters;

namespace MetaheuristicsPlatform.Algorithms.PSO.Scientific;

public sealed class FullyInformedPsoParameters : IMetaheuristicParameters
{
    /// <summary>Gets the configured number of particles in the swarm.</summary>
    public int SwarmSize { get; init; } = 40; // Expose the particle count used when the swarm is initialized.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 1000; // Expose the iteration budget used by the search loop.
    public double TotalAccelerationCoefficient { get; init; } = 4.10;
    public double Kappa { get; init; } = 1.0;
    /// <summary>Fraction of the coordinate range used to initialize particle velocities.</summary>
    public double InitialVelocityRangeFraction { get; init; } = 0.5;

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    {
        if (SwarmSize <= 1) throw new ArgumentOutOfRangeException(nameof(SwarmSize));
        if (MaximumIterations <= 0) throw new ArgumentOutOfRangeException(nameof(MaximumIterations));
        if (!double.IsFinite(TotalAccelerationCoefficient) || TotalAccelerationCoefficient <= 4.0)
            throw new ArgumentOutOfRangeException(nameof(TotalAccelerationCoefficient));
        if (!double.IsFinite(Kappa) || Kappa <= 0.0)
            throw new ArgumentOutOfRangeException(nameof(Kappa));
        if (!double.IsFinite(InitialVelocityRangeFraction) || InitialVelocityRangeFraction < 0.0)
            throw new ArgumentOutOfRangeException(nameof(InitialVelocityRangeFraction));
    }
}
