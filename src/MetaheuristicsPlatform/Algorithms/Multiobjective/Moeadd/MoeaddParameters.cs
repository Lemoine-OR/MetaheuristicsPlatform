using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Moeadd;
/// <summary>Defines the settings passed to the Moeadd implementation.</summary>
public sealed class MoeaddParameters : IMetaheuristicParameters
{ // Keep the implementation and owned state for MoeaddParameters within this type.
    /// <summary>Gets the configured population size for the search.</summary>
    public int PopulationSize { get; init; } = 100; // Pass the configured population budget to the algorithm.
    /// <summary>Gets the configured generation limit.</summary>
    public int MaximumGenerations { get; init; } = 200; // Expose the generation budget independently of the stopping criterion.
    /// <summary>Number of divisions used to construct the reference directions.</summary>
    public int ReferenceDivisions { get; init; } = 12; // Number of divisions used to construct the reference directions.
    /// <summary>Penalty weight used by penalty-based boundary intersection.</summary>
    public double PbiTheta { get; init; } = 5.0; // Penalty weight used by penalty-based boundary intersection.
    /// <summary>Gets the configured probability of attempting crossover.</summary>
    public double CrossoverProbability { get; init; } = 1.0; // Supply the probability used by the recombination decision.
    /// <summary>Gets the configured probability of attempting mutation.</summary>
    public double MutationProbability { get; init; } = -1.0; // Supply the probability used by the mutation decision.
    /// <summary>Distribution index controlling the spread of simulated-binary or polynomial variation.</summary>
    public double DistributionIndex { get; init; } = 20.0; // Distribution index controlling the spread of simulated-binary or polynomial variation.
    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (PopulationSize < 4) throw new ArgumentOutOfRangeException(nameof(PopulationSize));
        if (MaximumGenerations <= 0) throw new ArgumentOutOfRangeException(nameof(MaximumGenerations));
        if (ReferenceDivisions < 1) throw new ArgumentOutOfRangeException(nameof(ReferenceDivisions));
        if (!double.IsFinite(PbiTheta) || PbiTheta <= 0) throw new ArgumentOutOfRangeException(nameof(PbiTheta));
        if (!double.IsFinite(CrossoverProbability) || CrossoverProbability < 0 || CrossoverProbability > 1) throw new ArgumentOutOfRangeException(nameof(CrossoverProbability));
        if (!double.IsFinite(MutationProbability) || MutationProbability > 1) throw new ArgumentOutOfRangeException(nameof(MutationProbability));
        if (!double.IsFinite(DistributionIndex) || DistributionIndex <= 0) throw new ArgumentOutOfRangeException(nameof(DistributionIndex));
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up MoeaddParameters.
