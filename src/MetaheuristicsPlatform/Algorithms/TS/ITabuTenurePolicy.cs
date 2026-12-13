using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.TS;

/// <summary>
/// Chooses how many future iterations a registered attribute remains tabu.
/// </summary>
public interface ITabuTenurePolicy
{
    /// <summary>Selects the tenure for a tabu registration.</summary>
    /// <param name="context">Move and trajectory information available to the policy.</param>
    /// <param name="random">Run-owned source available for randomized tenure.</param>
    /// <returns>The tenure expressed in search iterations.</returns>
    int GetTenure( // Selects the tenure for a tabu registration.
        in TabuTenureContext context, // Move and trajectory information available to the policy.
        IRandomSource random); // Run-owned source available for randomized tenure.
}
