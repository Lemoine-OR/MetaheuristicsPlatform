using MetaheuristicsPlatform.Parameters;

namespace MetaheuristicsPlatform.Algorithms.TS;

public enum TabuTenurePolicyKind
{
    Fixed = 0,
    UniformRandom = 1
}

public enum TabuAspirationCriterionKind
{
    BestSoFar = 0,
    None = 1
}

/// <summary>
/// Parameters for the generic short-term-memory Tabu Search engine.
/// </summary>
public sealed class TabuSearchParameters : IMetaheuristicParameters
{
    /// <summary>Gets the configured tenure policy kind for the search.</summary>
    /// <remarks>The property initializer supplies <c>TabuTenurePolicyKind.Fixed</c>.</remarks>
    public TabuTenurePolicyKind TenurePolicyKind { get; init; } =
        TabuTenurePolicyKind.Fixed;

    /// <summary>Gets the configured fixed tabu tenure for the search.</summary>
    /// <remarks>The property initializer supplies <c>7</c>.</remarks>
    public int FixedTabuTenure { get; init; } = 7;

    /// <summary>Gets the configured random tenure minimum for the search.</summary>
    /// <remarks>The property initializer supplies <c>5</c>.</remarks>
    public int RandomTenureMinimum { get; init; } = 5;

    /// <summary>Gets the configured random tenure maximum for the search.</summary>
    /// <remarks>The property initializer supplies <c>10</c>.</remarks>
    public int RandomTenureMaximum { get; init; } = 10;

    public ITabuTenurePolicy? CustomTenurePolicy { get; init; }

    /// <summary>Selects the default aspiration policy when a custom one is absent.</summary>
    public TabuAspirationCriterionKind AspirationCriterionKind { get; init; } =
        TabuAspirationCriterionKind.BestSoFar;

    /// <summary>Optional aspiration policy supplied by the caller.</summary>
    public ITabuAspirationCriterion? CustomAspirationCriterion { get; init; }

    /// <summary>Initial storage capacity requested for the search memory.</summary>
    public int MemoryInitialCapacity { get; init; } = 128;

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    {
        if (FixedTabuTenure <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(FixedTabuTenure));
        }

        if (RandomTenureMinimum <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(RandomTenureMinimum));
        }

        if (RandomTenureMaximum < RandomTenureMinimum ||
            RandomTenureMaximum == int.MaxValue)
        {
            throw new ArgumentOutOfRangeException(nameof(RandomTenureMaximum));
        }

        if (MemoryInitialCapacity < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(MemoryInitialCapacity));
        }

        if (!Enum.IsDefined(TenurePolicyKind))
        {
            throw new ArgumentOutOfRangeException(nameof(TenurePolicyKind));
        }

        if (!Enum.IsDefined(AspirationCriterionKind))
        {
            throw new ArgumentOutOfRangeException(nameof(AspirationCriterionKind));
        }
    }

    public ITabuTenurePolicy CreateTenurePolicy() =>
        CustomTenurePolicy ??
        (TenurePolicyKind switch
        {
            TabuTenurePolicyKind.Fixed =>
                new FixedTabuTenurePolicy(FixedTabuTenure),
            TabuTenurePolicyKind.UniformRandom =>
                new UniformRandomTabuTenurePolicy(
                    RandomTenureMinimum,
                    RandomTenureMaximum),
            _ => throw new ArgumentOutOfRangeException(nameof(TenurePolicyKind))
        });

    public ITabuAspirationCriterion CreateAspirationCriterion() =>
        CustomAspirationCriterion ??
        (AspirationCriterionKind switch
        {
            TabuAspirationCriterionKind.BestSoFar =>
                new BestSoFarAspirationCriterion(),
            TabuAspirationCriterionKind.None =>
                new NoTabuAspirationCriterion(),
            _ => throw new ArgumentOutOfRangeException(nameof(AspirationCriterionKind))
        });
}
