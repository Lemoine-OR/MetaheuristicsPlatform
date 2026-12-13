using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Constraints.HomomorphousMappingEa; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Constraints.HomomorphousMappingEa namespace.

/// <summary>Defines the settings passed to the Homomorphous Mapping Ea implementation.</summary>
public sealed class HomomorphousMappingEaParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through HomomorphousMappingEaParameters.
{ // Keep the implementation and owned state for HomomorphousMappingEaParameters within this type.
    /// <summary>Gets the configured population size for the search.</summary>
    public int PopulationSize { get; init; } = 60; // Pass the configured population budget to the algorithm.
    /// <summary>Gets the configured generation limit.</summary>
    public int MaximumGenerations { get; init; } = 150; // Expose the generation budget independently of the stopping criterion.
    /// <summary>Gets the configured probability of attempting crossover.</summary>
    public double CrossoverProbability { get; init; } = 0.9; // Supply the probability used by the recombination decision.
    /// <summary>Gets the configured probability of attempting mutation.</summary>
    public double MutationProbability { get; init; } = -1.0; // Supply the probability used by the mutation decision.
    /// <summary>Distribution index controlling the spread of simulated-binary or polynomial variation.</summary>
    public double DistributionIndex { get; init; } = 20.0; // Distribution index controlling the spread of simulated-binary or polynomial variation.
    /// <summary>Limit on attempts to generate reference points.</summary>
    public int MaximumReferenceAttempts { get; init; } = 5000; // Limit on attempts to generate reference points.
    /// <summary>Number of steps configured for the bisection procedure.</summary>
    public int BisectionSteps { get; init; } = 30; // Number of steps configured for the bisection procedure.
    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (PopulationSize < 4) throw new ArgumentOutOfRangeException(nameof(PopulationSize)); // Reject the invalid input or state before the remaining operation can use it.
        if (MaximumGenerations <= 0) throw new ArgumentOutOfRangeException(nameof(MaximumGenerations)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(CrossoverProbability) || CrossoverProbability < 0.0 || CrossoverProbability > 1.0) throw new ArgumentOutOfRangeException(nameof(CrossoverProbability)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(MutationProbability) || MutationProbability > 1.0) throw new ArgumentOutOfRangeException(nameof(MutationProbability)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(DistributionIndex) || DistributionIndex <= 0.0) throw new ArgumentOutOfRangeException(nameof(DistributionIndex)); // Reject the invalid input or state before the remaining operation can use it.
        if (MaximumReferenceAttempts <= 0) throw new ArgumentOutOfRangeException(nameof(MaximumReferenceAttempts)); // Reject the invalid input or state before the remaining operation can use it.
        if (BisectionSteps <= 0) throw new ArgumentOutOfRangeException(nameof(BisectionSteps)); // Reject the invalid input or state before the remaining operation can use it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up HomomorphousMappingEaParameters.
