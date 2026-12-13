using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.GeneticAlgorithm; // Keep the following types in the MetaheuristicsPlatform.Algorithms.GeneticAlgorithm namespace.

/// <summary>
/// Parameters for the fixed-size generational Genetic Algorithm foundation.
/// </summary>
public sealed class GeneticAlgorithmParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through GeneticAlgorithmParameters.
{ // Keep the implementation and owned state for GeneticAlgorithmParameters within this type.
    /// <summary>Number of evaluated members maintained in each complete population.</summary>
    public int PopulationSize { get; init; } = 100; // Number of evaluated members maintained in each complete population.

    /// <summary>Maximum number of completed offspring generations.</summary>
    public int MaximumGenerations { get; init; } = 100; // Maximum number of completed offspring generations.

    /// <summary>
    /// Probability that one selected parent pair is passed to the configured crossover
    /// method. When crossover is skipped, independent parent clones become raw offspring.
    /// </summary>
    public double CrossoverProbability { get; init; } = 0.9; // Expose the crossover probability through this member.

    /// <summary>
    /// Probability that each raw offspring is passed once to the configured mutation
    /// method. Representation-specific per-locus probabilities belong inside that method.
    /// </summary>
    public double MutationProbability { get; init; } = 1.0; // Expose the mutation probability through this member.

    /// <summary>
    /// Number of best current members copied unchanged into the next population.
    /// Zero gives pure generational replacement without elitism.
    /// </summary>
    public int EliteCount { get; init; } = 0; // Expose the elite count through this member.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (PopulationSize < 2) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(PopulationSize)); // Stop this path and report the exception instead of returning a partial result.

        if (MaximumGenerations <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(MaximumGenerations)); // Stop this path and report the exception instead of returning a partial result.

        if (!double.IsFinite(CrossoverProbability) || // Reject the invalid input or state before the remaining operation can use it.
            CrossoverProbability < 0.0 || // Include this endpoint in the check that crossover probability stays in the unit interval.
            CrossoverProbability > 1.0) // Include this endpoint in the check that crossover probability stays in the unit interval.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(CrossoverProbability)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(MutationProbability) || // Reject the invalid input or state before the remaining operation can use it.
            MutationProbability < 0.0 || // Allow this condition as an alternative to the preceding predicate.
            MutationProbability > 1.0) // Reject mutation probabilities above the upper endpoint of the unit interval.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MutationProbability)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (EliteCount < 0 || // Reject the invalid input or state before the remaining operation can use it.
            EliteCount >= PopulationSize) // Allow this final alternative to satisfy the branch condition.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(EliteCount), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                "EliteCount must be non-negative and strictly smaller than PopulationSize."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up GeneticAlgorithmParameters.
