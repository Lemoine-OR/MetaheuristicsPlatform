using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Multiobjective.NsgaII; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multiobjective.NsgaII namespace.

/// <summary>Defines the settings passed to the Nsga II implementation.</summary>
public sealed class NsgaIIParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through NsgaIIParameters.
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
        if (!double.IsFinite(CrossoverDistributionIndex) || // Reject the invalid input or state before the remaining operation can use it.
            CrossoverDistributionIndex <= 0.0) // Allow this final alternative to satisfy the branch condition.
            throw new ArgumentOutOfRangeException(nameof(CrossoverDistributionIndex)); // Stop this path and report the exception instead of returning a partial result.
        if (!double.IsFinite(MutationDistributionIndex) || // Reject the invalid input or state before the remaining operation can use it.
            MutationDistributionIndex <= 0.0) // Allow this final alternative to satisfy the branch condition.
            throw new ArgumentOutOfRangeException(nameof(MutationDistributionIndex)); // Stop this path and report the exception instead of returning a partial result.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up NsgaIIParameters.
