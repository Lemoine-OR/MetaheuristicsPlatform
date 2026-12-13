using MetaheuristicsPlatform.Parameters;

namespace MetaheuristicsPlatform.Algorithms.PSO.Standard2007;

/// <summary>Defines the settings passed to the Standard Pso2007 implementation.</summary>
public sealed class StandardPso2007Parameters : IMetaheuristicParameters
{
    /// <summary>Configured number of particles in the swarm.</summary>
    public int? SwarmSize { get; init; }
    /// <summary>Gets the configured expected informer count for the search.</summary>
    /// <remarks>The property initializer supplies <c>3</c>.</remarks>
    public int ExpectedInformerCount { get; init; } = 3;
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 1000; // Expose the iteration budget used by the search loop.
    /// <summary>Multiplier applied to the particle's previous velocity.</summary>
    public double InertiaWeight { get; init; } = 1.0 / (2.0 * Math.Log(2.0));
    public double AccelerationCoefficient { get; init; } = 0.5 + Math.Log(2.0);

    public int ResolveSwarmSize(int dimension) =>
        SwarmSize ?? (10 + (int)Math.Floor(2.0 * Math.Sqrt(dimension)));

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    {
        if (SwarmSize.HasValue && SwarmSize.Value <= 1)
            throw new ArgumentOutOfRangeException(nameof(SwarmSize));
        if (ExpectedInformerCount <= 0)
            throw new ArgumentOutOfRangeException(nameof(ExpectedInformerCount));
        if (MaximumIterations <= 0)
            throw new ArgumentOutOfRangeException(nameof(MaximumIterations));
        RequirePositive(InertiaWeight, nameof(InertiaWeight));
        RequirePositive(AccelerationCoefficient, nameof(AccelerationCoefficient));
    }

    private static void RequirePositive(double value, string name)
    {
        if (!double.IsFinite(value) || value <= 0.0)
            throw new ArgumentOutOfRangeException(name);
    }
}
