using MetaheuristicsPlatform.Random;

namespace MetaheuristicsPlatform.Algorithms.TS;

/// <summary>Uses a constant short-term tabu tenure.</summary>
public sealed class FixedTabuTenurePolicy : ITabuTenurePolicy
{
    public FixedTabuTenurePolicy(int tenure)
    {
        if (tenure <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tenure));
        }

        Tenure = tenure;
    }

    public int Tenure { get; }

    /// <summary>Selects the tenure for a tabu registration.</summary>
    /// <param name="context">Move and trajectory information available to the policy.</param>
    /// <param name="random">Run-owned source available for randomized tenure.</param>
    /// <returns>The tenure expressed in search iterations.</returns>
    public int GetTenure(
        in TabuTenureContext context,
        IRandomSource random)
    {
        ArgumentNullException.ThrowIfNull(random);
        return Tenure;
    }
}
