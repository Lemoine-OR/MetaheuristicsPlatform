using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Multimodal.AdaptiveRestrictedTournamentGa; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multimodal.AdaptiveRestrictedTournamentGa namespace.

/// <summary>Defines the settings passed to the Adaptive Restricted Tournament Ga implementation.</summary>
public sealed class AdaptiveRestrictedTournamentGaParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through AdaptiveRestrictedTournamentGaParameters.
{ // Keep the implementation and owned state for AdaptiveRestrictedTournamentGaParameters within this type.
    /// <summary>Gets the configured population size for the search.</summary>
    public int PopulationSize { get; init; } = 80; // Pass the configured population budget to the algorithm.
    /// <summary>Gets the configured generation limit.</summary>
    public int MaximumGenerations { get; init; } = 160; // Expose the generation budget independently of the stopping criterion.
    /// <summary>Gets the configured probability of attempting crossover.</summary>
    public double CrossoverProbability { get; init; } = 0.9; // Supply the probability used by the recombination decision.
    /// <summary>Gets the configured probability of attempting mutation.</summary>
    public double MutationProbability { get; init; } = -1.0; // Supply the probability used by the mutation decision.
    /// <summary>Distribution index controlling the spread of simulated-binary or polynomial variation.</summary>
    public double DistributionIndex { get; init; } = 20.0; // Distribution index controlling the spread of simulated-binary or polynomial variation.
    /// <summary>Gets the configured radius used by the niching policy.</summary>
    public double NicheRadius { get; init; } = 0.1; // Pass the configured distance threshold to niching decisions.
    /// <summary>Configured upper bound on the number of optima retained.</summary>
    public int MaximumOptima { get; init; } = 20; // Configured upper bound on the number of optima retained.
    /// <summary>Gets the configured minimum tournament window for the search.</summary>
    /// <remarks>The property initializer supplies <c>3</c>.</remarks>
    public int MinimumTournamentWindow { get; init; } = 3; // Gets the configured minimum tournament window for the search.
    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (PopulationSize < 4) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(PopulationSize)); // Stop this path and report the exception instead of returning a partial result.
        if (MaximumGenerations <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(MaximumGenerations)); // Stop this path and report the exception instead of returning a partial result.
        if (!double.IsFinite(CrossoverProbability) || // Reject the invalid input or state before the remaining operation can use it.
            CrossoverProbability < 0.0 || // Include this endpoint in the check that crossover probability stays in the unit interval.
            CrossoverProbability > 1.0) // Include this endpoint in the check that crossover probability stays in the unit interval.
            throw new ArgumentOutOfRangeException(nameof(CrossoverProbability)); // Stop this path and report the exception instead of returning a partial result.
        if (!double.IsFinite(MutationProbability) || // Reject the invalid input or state before the remaining operation can use it.
            MutationProbability > 1.0) // Reject mutation probabilities above the upper endpoint of the unit interval.
            throw new ArgumentOutOfRangeException(nameof(MutationProbability)); // Stop this path and report the exception instead of returning a partial result.
        if (!double.IsFinite(DistributionIndex) || // Reject the invalid input or state before the remaining operation can use it.
            DistributionIndex <= 0.0) // Reject a nonpositive distribution index before using it in variation.
            throw new ArgumentOutOfRangeException(nameof(DistributionIndex)); // Stop this path and report the exception instead of returning a partial result.
        if (!double.IsFinite(NicheRadius) || NicheRadius <= 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(NicheRadius)); // Stop this path and report the exception instead of returning a partial result.
        if (MaximumOptima <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(MaximumOptima)); // Stop this path and report the exception instead of returning a partial result.
        if (MinimumTournamentWindow < 2) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(MinimumTournamentWindow)); // Stop this path and report the exception instead of returning a partial result.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up AdaptiveRestrictedTournamentGaParameters.
