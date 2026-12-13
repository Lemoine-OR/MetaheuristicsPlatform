namespace MetaheuristicsPlatform.Algorithms.GeneticAlgorithm; // Keep the following types in the MetaheuristicsPlatform.Algorithms.GeneticAlgorithm namespace.

/// <summary>
/// Algorithm-specific state exposed through the common optimization lifecycle.
/// Counters are cumulative for the current run.
/// </summary>
public readonly record struct GeneticAlgorithmState( // Keep the supplied values together in the GeneticAlgorithmState record.
    int Generation, // Receive the generation through the int contract.
    int PopulationCount, // Use the caller's population count to scope this operation.
    long OffspringEvaluated, // Receive the offspring evaluated through the long contract.
    long ParentSelections, // Receive the parent selections through the long contract.
    long CrossoverEvents, // Receive the crossover events through the long contract.
    long MutationEvents, // Receive the mutation events through the long contract.
    int EliteCount); // Use the caller's elite count to scope this operation.
