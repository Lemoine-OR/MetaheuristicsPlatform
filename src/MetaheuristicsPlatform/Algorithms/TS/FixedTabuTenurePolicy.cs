using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.TS; // Keep tabu search policies and trajectory implementations in the same family.

/// <summary>Uses a constant short-term tabu tenure.</summary>
public sealed class FixedTabuTenurePolicy : ITabuTenurePolicy // Provide the ITabuTenurePolicy contract through FixedTabuTenurePolicy.
{ // Keep the implementation and owned state for FixedTabuTenurePolicy within this type.
    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="tenure">Number of iterations for which the policy registers a restriction.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public FixedTabuTenurePolicy(int tenure) // Creates the policy with the supplied configuration.
    { // Establish the initial state of FixedTabuTenurePolicy.
        if (tenure <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(tenure)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        Tenure = tenure; // Set the tenure for later work on this path.
    } // Complete FixedTabuTenurePolicy construction after its initialization steps.

    /// <summary>Duration of the tabu restriction in iterations.</summary>
    public int Tenure { get; } // Duration of the tabu restriction in iterations.

    /// <summary>Selects the tenure for a tabu registration.</summary>
    /// <param name="context">Move and trajectory information available to the policy.</param>
    /// <param name="random">Run-owned source available for randomized tenure.</param>
    /// <returns>The tenure expressed in search iterations.</returns>
    public int GetTenure( // Selects the tenure for a tabu registration.
        in TabuTenureContext context, // Move and trajectory information available to the policy.
        IRandomSource random) // Run-owned source available for randomized tenure.
    { // Resolve the requested value from the available inputs and state.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.
        return Tenure; // Pass the resulting tenure back to the caller.
    } // End the lookup after resolving the requested value or its failure path.
} // End the scope of the members that make up FixedTabuTenurePolicy.
