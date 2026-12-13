using MetaheuristicsPlatform.Parameters;

namespace MetaheuristicsPlatform.Algorithms.PSO.ComprehensiveLearning;

public sealed class ComprehensiveLearningPsoParameters : IMetaheuristicParameters
{
    /// <summary>Gets the configured number of particles in the swarm.</summary>
    public int SwarmSize { get; init; } = 40; // Expose the particle count used when the swarm is initialized.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 1000; // Expose the iteration budget used by the search loop.
    public double InitialInertiaWeight { get; init; } = 0.9;
    public double FinalInertiaWeight { get; init; } = 0.4;
    public double AccelerationCoefficient { get; init; } = 1.49445;
    public int RefreshingGap { get; init; } = 7;
    /// <summary>Fraction of the coordinate range used to initialize particle velocities.</summary>
    public double InitialVelocityRangeFraction { get; init; } = 0.2;

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    {
        if (SwarmSize < 3) throw new ArgumentOutOfRangeException(nameof(SwarmSize));
        if (MaximumIterations <= 0) throw new ArgumentOutOfRangeException(nameof(MaximumIterations));
        RequirePositive(InitialInertiaWeight, nameof(InitialInertiaWeight));
        RequirePositive(FinalInertiaWeight, nameof(FinalInertiaWeight));
        RequirePositive(AccelerationCoefficient, nameof(AccelerationCoefficient));
        if (RefreshingGap <= 0) throw new ArgumentOutOfRangeException(nameof(RefreshingGap));
        RequirePositive(InitialVelocityRangeFraction, nameof(InitialVelocityRangeFraction));
    }

    private static void RequirePositive(double value, string name)
    {
        if (!double.IsFinite(value) || value <= 0.0)
            throw new ArgumentOutOfRangeException(name);
    }
}
