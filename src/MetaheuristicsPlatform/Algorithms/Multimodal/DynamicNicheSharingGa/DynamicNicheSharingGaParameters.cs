using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Multimodal.DynamicNicheSharingGa;

/// <summary>Defines the settings passed to the Dynamic Niche Sharing Ga implementation.</summary>
public sealed class DynamicNicheSharingGaParameters : IMetaheuristicParameters
{ // Keep the implementation and owned state for DynamicNicheSharingGaParameters within this type.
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
    /// <summary>Gets the configured sharing alpha for the search.</summary>
    /// <remarks>The property initializer supplies <c>1.0</c>.</remarks>
    public double SharingAlpha { get; init; } = 1.0; // Gets the configured sharing alpha for the search.
    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (PopulationSize < 4)
            throw new ArgumentOutOfRangeException(nameof(PopulationSize));
        if (MaximumGenerations <= 0)
            throw new ArgumentOutOfRangeException(nameof(MaximumGenerations));
        if (!double.IsFinite(CrossoverProbability) ||
            CrossoverProbability < 0.0 ||
            CrossoverProbability > 1.0)
            throw new ArgumentOutOfRangeException(nameof(CrossoverProbability));
        if (!double.IsFinite(MutationProbability) ||
            MutationProbability > 1.0)
            throw new ArgumentOutOfRangeException(nameof(MutationProbability));
        if (!double.IsFinite(DistributionIndex) ||
            DistributionIndex <= 0.0)
            throw new ArgumentOutOfRangeException(nameof(DistributionIndex));
        if (!double.IsFinite(NicheRadius) || NicheRadius <= 0.0)
            throw new ArgumentOutOfRangeException(nameof(NicheRadius));
        if (MaximumOptima <= 0)
            throw new ArgumentOutOfRangeException(nameof(MaximumOptima));
        if (!double.IsFinite(SharingAlpha) || SharingAlpha <= 0.0)
            throw new ArgumentOutOfRangeException(nameof(SharingAlpha));
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up DynamicNicheSharingGaParameters.
