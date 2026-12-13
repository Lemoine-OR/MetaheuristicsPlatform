using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Knea; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multiobjective.Knea namespace.
/// <summary>Defines the settings passed to the Knea implementation.</summary>
public sealed class KneaParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through KneaParameters.
{ // Keep the implementation and owned state for KneaParameters within this type.
    /// <summary>Gets the configured population size for the search.</summary>
    public int PopulationSize { get; init; } = 100; // Pass the configured population budget to the algorithm.
    /// <summary>Gets the configured generation limit.</summary>
    public int MaximumGenerations { get; init; } = 200; // Expose the generation budget independently of the stopping criterion.
    /// <summary>Gets the configured knee neighbors for the search.</summary>
    /// <remarks>The property initializer supplies <c>5</c>.</remarks>
    public int KneeNeighbors { get; init; } = 5; // Gets the configured knee neighbors for the search.
    /// <summary>Gets the configured knee preference for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.5</c>.</remarks>
    public double KneePreference { get; init; } = 0.5; // Gets the configured knee preference for the search.
    /// <summary>Gets the configured probability of attempting crossover.</summary>
    public double CrossoverProbability { get; init; } = 1.0; // Supply the probability used by the recombination decision.
    /// <summary>Gets the configured probability of attempting mutation.</summary>
    public double MutationProbability { get; init; } = -1.0; // Supply the probability used by the mutation decision.
    /// <summary>Distribution index controlling the spread of simulated-binary or polynomial variation.</summary>
    public double DistributionIndex { get; init; } = 20.0; // Distribution index controlling the spread of simulated-binary or polynomial variation.
    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (PopulationSize < 4) throw new ArgumentOutOfRangeException(nameof(PopulationSize)); // Reject the invalid input or state before the remaining operation can use it.
        if (MaximumGenerations <= 0) throw new ArgumentOutOfRangeException(nameof(MaximumGenerations)); // Reject the invalid input or state before the remaining operation can use it.
        if (KneeNeighbors < 2) throw new ArgumentOutOfRangeException(nameof(KneeNeighbors)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(KneePreference) || KneePreference < 0 || KneePreference > 1) throw new ArgumentOutOfRangeException(nameof(KneePreference)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(CrossoverProbability) || CrossoverProbability < 0 || CrossoverProbability > 1) throw new ArgumentOutOfRangeException(nameof(CrossoverProbability)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(MutationProbability) || MutationProbability > 1) throw new ArgumentOutOfRangeException(nameof(MutationProbability)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(DistributionIndex) || DistributionIndex <= 0) throw new ArgumentOutOfRangeException(nameof(DistributionIndex)); // Reject the invalid input or state before the remaining operation can use it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up KneaParameters.
