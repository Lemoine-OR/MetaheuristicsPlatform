namespace MetaheuristicsPlatform.Callbacks; // Keep the following types in the MetaheuristicsPlatform.Callbacks namespace.

/// <summary>
/// One lightweight point in an optional convergence trace.
/// </summary>
public readonly record struct ConvergencePoint( // Keep the supplied values together in the ConvergencePoint record.
    OptimizationEventKind EventKind, // Receive the event kind through the OptimizationEventKind contract.
    long Iteration, // Receive the iteration through the long contract.
    long Evaluations, // Receive the evaluations through the long contract.
    TimeSpan Elapsed, // Receive the elapsed through the TimeSpan contract.
    double BestFitness, // Receive the best fitness through the double contract.
    double? CurrentFitness); // Receive the current fitness through the double? contract.