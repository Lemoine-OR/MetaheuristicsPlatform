using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.TS; // Keep tabu search policies and trajectory implementations in the same family.

/// <summary>
/// Draws the tabu tenure uniformly from an inclusive integer interval.
/// </summary>
/// <remarks>
/// Randomly varying tenure is a practical dynamic-memory policy. It is not presented as
/// the reactive tenure adaptation of Battiti and Tecchiolli (1994), which requires cycle
/// detection and is intentionally outside this v0.21 foundation.
/// </remarks>
public sealed class UniformRandomTabuTenurePolicy : ITabuTenurePolicy // Provide the ITabuTenurePolicy contract through UniformRandomTabuTenurePolicy.
{ // Keep the implementation and owned state for UniformRandomTabuTenurePolicy within this type.
    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="minimumTenure">Lower bound on the tabu tenure.</param>
    /// <param name="maximumTenure">Upper bound on the tabu tenure.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public UniformRandomTabuTenurePolicy( // Creates the policy with the supplied configuration.
        int minimumTenure, // Lower bound on the tabu tenure.
        int maximumTenure) // Upper bound on the tabu tenure.
    { // Establish the initial state of UniformRandomTabuTenurePolicy.
        if (minimumTenure <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(minimumTenure)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (maximumTenure < minimumTenure || // Reject the invalid input or state before the remaining operation can use it.
            maximumTenure == int.MaxValue) // Allow this final alternative to satisfy the branch condition.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(maximumTenure)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        MinimumTenure = minimumTenure; // Set the minimum tenure for later work on this path.
        MaximumTenure = maximumTenure; // Set the maximum tenure for later work on this path.
    } // Complete UniformRandomTabuTenurePolicy construction after its initialization steps.

    /// <summary>Lower bound on the tabu tenure.</summary>
    public int MinimumTenure { get; } // Lower bound on the tabu tenure.
    /// <summary>Upper bound on the tabu tenure.</summary>
    public int MaximumTenure { get; } // Upper bound on the tabu tenure.

    /// <summary>Selects the tenure for a tabu registration.</summary>
    /// <param name="context">Move and trajectory information available to the policy.</param>
    /// <param name="random">Run-owned source available for randomized tenure.</param>
    /// <returns>The tenure expressed in search iterations.</returns>
    public int GetTenure( // Selects the tenure for a tabu registration.
        in TabuTenureContext context, // Move and trajectory information available to the policy.
        IRandomSource random) // Run-owned source available for randomized tenure.
    { // Resolve the requested value from the available inputs and state.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        return random.NextInt32( // Return the result of the operation configured by the following arguments.
            MinimumTenure, // Set the inclusive lower endpoint of the integer draw.
            MaximumTenure + 1); // Set the exclusive upper endpoint of the integer draw.
    } // End the lookup after resolving the requested value or its failure path.
} // End the scope of the members that make up UniformRandomTabuTenurePolicy.
