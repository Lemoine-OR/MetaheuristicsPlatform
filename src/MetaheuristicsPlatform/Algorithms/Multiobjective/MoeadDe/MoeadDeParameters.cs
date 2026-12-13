using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.MoeadDe; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multiobjective.MoeadDe namespace.
/// <summary>Defines the settings passed to the Moead De implementation.</summary>
public sealed class MoeadDeParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through MoeadDeParameters.
{ // Keep the implementation and owned state for MoeadDeParameters within this type.
    /// <summary>Gets the configured population size for the search.</summary>
    public int PopulationSize { get; init; } = 100; // Pass the configured population budget to the algorithm.
    /// <summary>Gets the configured generation limit.</summary>
    public int MaximumGenerations { get; init; } = 200; // Expose the generation budget independently of the stopping criterion.
    /// <summary>Configured number of entries considered in the neighborhood.</summary>
    public int NeighborhoodSize { get; init; } = 20; // Configured number of entries considered in the neighborhood.
    /// <summary>Probability of selecting parents from the local mating neighborhood.</summary>
    public double NeighborhoodMatingProbability { get; init; } = 0.9; // Probability of selecting parents from the local mating neighborhood.
    /// <summary>Scale applied to the difference vector in differential mutation.</summary>
    public double DifferentialWeight { get; init; } = 0.5; // Scale applied to the difference vector in differential mutation.
    /// <summary>Gets the configured probability of attempting crossover.</summary>
    public double CrossoverProbability { get; init; } = 1.0; // Supply the probability used by the recombination decision.
    /// <summary>Gets the configured maximum replacements for the search.</summary>
    /// <remarks>The property initializer supplies <c>2</c>.</remarks>
    public int MaximumReplacements { get; init; } = 2; // Gets the configured maximum replacements for the search.
    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (PopulationSize < 5) throw new ArgumentOutOfRangeException(nameof(PopulationSize)); // Reject the invalid input or state before the remaining operation can use it.
        if (MaximumGenerations <= 0) throw new ArgumentOutOfRangeException(nameof(MaximumGenerations)); // Reject the invalid input or state before the remaining operation can use it.
        if (NeighborhoodSize < 3 || NeighborhoodSize > PopulationSize) throw new ArgumentOutOfRangeException(nameof(NeighborhoodSize)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(NeighborhoodMatingProbability) || NeighborhoodMatingProbability < 0 || NeighborhoodMatingProbability > 1) throw new ArgumentOutOfRangeException(nameof(NeighborhoodMatingProbability)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(DifferentialWeight) || DifferentialWeight <= 0 || DifferentialWeight > 2) throw new ArgumentOutOfRangeException(nameof(DifferentialWeight)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(CrossoverProbability) || CrossoverProbability < 0 || CrossoverProbability > 1) throw new ArgumentOutOfRangeException(nameof(CrossoverProbability)); // Reject the invalid input or state before the remaining operation can use it.
        if (MaximumReplacements < 1) throw new ArgumentOutOfRangeException(nameof(MaximumReplacements)); // Reject the invalid input or state before the remaining operation can use it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up MoeadDeParameters.
