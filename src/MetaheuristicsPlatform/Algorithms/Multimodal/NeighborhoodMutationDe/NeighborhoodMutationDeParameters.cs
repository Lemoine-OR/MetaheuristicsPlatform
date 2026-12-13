using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Multimodal.NeighborhoodMutationDe; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multimodal.NeighborhoodMutationDe namespace.

/// <summary>Defines the settings passed to the Neighborhood Mutation De implementation.</summary>
public sealed class NeighborhoodMutationDeParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through NeighborhoodMutationDeParameters.
{ // Keep the implementation and owned state for NeighborhoodMutationDeParameters within this type.
    /// <summary>Gets the configured population size for the search.</summary>
    public int PopulationSize { get; init; } = 80; // Pass the configured population budget to the algorithm.
    /// <summary>Gets the configured generation limit.</summary>
    public int MaximumGenerations { get; init; } = 180; // Expose the generation budget independently of the stopping criterion.
    /// <summary>Scale applied to the difference vector in differential mutation.</summary>
    public double DifferentialWeight { get; init; } = 0.5; // Scale applied to the difference vector in differential mutation.
    /// <summary>Gets the configured probability of attempting crossover.</summary>
    public double CrossoverProbability { get; init; } = 0.9; // Supply the probability used by the recombination decision.
    /// <summary>Gets the configured radius used by the niching policy.</summary>
    public double NicheRadius { get; init; } = 0.1; // Pass the configured distance threshold to niching decisions.
    /// <summary>Configured upper bound on the number of optima retained.</summary>
    public int MaximumOptima { get; init; } = 20; // Configured upper bound on the number of optima retained.
    /// <summary>Configured number of entries considered in the neighborhood.</summary>
    public int NeighborhoodSize { get; init; } = 8; // Configured number of entries considered in the neighborhood.
    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (PopulationSize < 4) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(PopulationSize)); // Stop this path and report the exception instead of returning a partial result.
        if (MaximumGenerations <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(MaximumGenerations)); // Stop this path and report the exception instead of returning a partial result.
        if (!double.IsFinite(DifferentialWeight) || DifferentialWeight <= 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(DifferentialWeight)); // Stop this path and report the exception instead of returning a partial result.
        if (!double.IsFinite(CrossoverProbability) || // Reject the invalid input or state before the remaining operation can use it.
            CrossoverProbability < 0.0 || // Include this endpoint in the check that crossover probability stays in the unit interval.
            CrossoverProbability > 1.0) // Include this endpoint in the check that crossover probability stays in the unit interval.
            throw new ArgumentOutOfRangeException(nameof(CrossoverProbability)); // Stop this path and report the exception instead of returning a partial result.
        if (!double.IsFinite(NicheRadius) || NicheRadius <= 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(NicheRadius)); // Stop this path and report the exception instead of returning a partial result.
        if (MaximumOptima <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(MaximumOptima)); // Stop this path and report the exception instead of returning a partial result.
        if (NeighborhoodSize < 3) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(NeighborhoodSize)); // Stop this path and report the exception instead of returning a partial result.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up NeighborhoodMutationDeParameters.
