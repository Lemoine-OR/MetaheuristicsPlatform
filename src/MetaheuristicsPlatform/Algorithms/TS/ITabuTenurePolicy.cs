using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.TS; // Keep tabu search policies and trajectory implementations in the same family.

/// <summary>
/// Chooses how many future iterations a registered attribute remains tabu.
/// </summary>
public interface ITabuTenurePolicy // Define the contract that implementations of ITabuTenurePolicy must supply.
{ // Keep the implementation and owned state for ITabuTenurePolicy within this type.
    /// <summary>Selects the tenure for a tabu registration.</summary>
    /// <param name="context">Move and trajectory information available to the policy.</param>
    /// <param name="random">Run-owned source available for randomized tenure.</param>
    /// <returns>The tenure expressed in search iterations.</returns>
    int GetTenure( // Selects the tenure for a tabu registration.
        in TabuTenureContext context, // Move and trajectory information available to the policy.
        IRandomSource random); // Run-owned source available for randomized tenure.
} // End the scope of the members that make up ITabuTenurePolicy.
