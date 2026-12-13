using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.GeneticAlgorithm;

/// <summary>
/// Parameters for the fixed-size generational Genetic Algorithm foundation.
/// </summary>
public sealed class GeneticAlgorithmParameters : IMetaheuristicParameters
{ // Keep the implementation and owned state for GeneticAlgorithmParameters within this type.
    /// <summary>Number of evaluated members maintained in each complete population.</summary>
    public int PopulationSize { get; init; } = 100; // Number of evaluated members maintained in each complete population.

    /// <summary>Maximum number of completed offspring generations.</summary>
    public int MaximumGenerations { get; init; } = 100; // Maximum number of completed offspring generations.

    /// <summary>
    /// Probability that one selected parent pair is passed to the configured crossover
    /// method. When crossover is skipped, independent parent clones become raw offspring.
    /// </summary>
    public double CrossoverProbability { get; init; } = 0.9;

    /// <summary>
    /// Probability that each raw offspring is passed once to the configured mutation
    /// method. Representation-specific per-locus probabilities belong inside that method.
    /// </summary>
    public double MutationProbability { get; init; } = 1.0;

    /// <summary>
    /// Number of best current members copied unchanged into the next population.
    /// Zero gives pure generational replacement without elitism.
    /// </summary>
    public int EliteCount { get; init; } = 0;

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (PopulationSize < 2)
            throw new ArgumentOutOfRangeException(nameof(PopulationSize));

        if (MaximumGenerations <= 0)
            throw new ArgumentOutOfRangeException(nameof(MaximumGenerations));

        if (!double.IsFinite(CrossoverProbability) ||
            CrossoverProbability < 0.0 ||
            CrossoverProbability > 1.0)
        {
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(CrossoverProbability));
        }

        if (!double.IsFinite(MutationProbability) ||
            MutationProbability < 0.0 ||
            MutationProbability > 1.0)
        {
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MutationProbability));
        }

        if (EliteCount < 0 ||
            EliteCount >= PopulationSize)
        {
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(EliteCount),
                "EliteCount must be non-negative and strictly smaller than PopulationSize.");
        }
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up GeneticAlgorithmParameters.
