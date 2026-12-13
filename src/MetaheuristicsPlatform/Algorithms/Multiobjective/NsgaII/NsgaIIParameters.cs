using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Multiobjective.NsgaII;

/// <summary>Defines the settings passed to the Nsga II implementation.</summary>
public sealed class NsgaIIParameters : IMetaheuristicParameters
{ // Keep the implementation and owned state for NsgaIIParameters within this type.
    /// <summary>Gets the configured population size for the search.</summary>
    public int PopulationSize { get; init; } = 80; // Pass the configured population budget to the algorithm.
    /// <summary>Gets the configured generation limit.</summary>
    public int MaximumGenerations { get; init; } = 200; // Expose the generation budget independently of the stopping criterion.
    /// <summary>Gets the configured probability of attempting crossover.</summary>
    public double CrossoverProbability { get; init; } = 0.9; // Supply the probability used by the recombination decision.
    /// <summary>Gets the configured probability of attempting mutation.</summary>
    public double MutationProbability { get; init; } = -1.0; // Supply the probability used by the mutation decision.
    /// <summary>Distribution index controlling the spread of simulated-binary crossover.</summary>
    public double CrossoverDistributionIndex { get; init; } = 20.0; // Distribution index controlling the spread of simulated-binary crossover.
    /// <summary>Distribution index controlling the spread of polynomial mutation.</summary>
    public double MutationDistributionIndex { get; init; } = 20.0; // Distribution index controlling the spread of polynomial mutation.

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
        if (!double.IsFinite(CrossoverDistributionIndex) ||
            CrossoverDistributionIndex <= 0.0)
            throw new ArgumentOutOfRangeException(nameof(CrossoverDistributionIndex));
        if (!double.IsFinite(MutationDistributionIndex) ||
            MutationDistributionIndex <= 0.0)
            throw new ArgumentOutOfRangeException(nameof(MutationDistributionIndex));
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up NsgaIIParameters.
