using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Callbacks; // Keep the following types in the MetaheuristicsPlatform.Callbacks namespace.

/// <summary>
/// Immutable standardized callback payload shared by every metaheuristic.
/// </summary>
/// <typeparam name="TSolution">Solution representation.</typeparam>
public readonly record struct OptimizationEvent<TSolution>( // Keep the supplied values together in the OptimizationEvent record.
    OptimizationEventKind Kind, // Receive the kind through the OptimizationEventKind contract.
    OptimizationState State, // Receive the state through the OptimizationState contract.
    TSolution? BestSolution, // Receive the best solution through the TSolution? contract.
    double? CurrentFitness = null, // Receive the current fitness through the double? contract.
    object? AlgorithmData = null); // Receive the algorithm data through the object? contract.