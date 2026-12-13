namespace MetaheuristicsPlatform.Core; // Keep the following types in the MetaheuristicsPlatform.Core namespace.

/// <summary>
/// Immutable common state exposed to stopping criteria and callbacks.
/// </summary>
/// <param name="Iteration">Number of completed iterations.</param>
/// <param name="Evaluations">Number of objective evaluations.</param>
/// <param name="Elapsed">Elapsed wall-clock time.</param>
/// <param name="HasBestSolution">Whether a best-so-far solution exists.</param>
/// <param name="BestFitness">Best-so-far fitness when available.</param>
/// <param name="LastImprovementIteration">Iteration index of the last improvement.</param>
/// <param name="LastImprovementEvaluation">Evaluation index of the last improvement.</param>
/// <param name="ImprovementCount">Number of strict best-so-far improvements.</param>
/// <param name="AlgorithmState">Optional algorithm-specific read-only state.</param>
/// <param name="LastImprovementElapsed">Elapsed time at the last strict improvement.</param>
public readonly record struct OptimizationState( // Keep the supplied values together in the OptimizationState record.
    long Iteration, // Number of completed iterations.
    long Evaluations, // Number of objective evaluations.
    TimeSpan Elapsed, // Elapsed wall-clock time.
    bool HasBestSolution, // Whether a best-so-far solution exists.
    double BestFitness, // Best-so-far fitness when available.
    long LastImprovementIteration, // Iteration index of the last improvement.
    long LastImprovementEvaluation, // Evaluation index of the last improvement.
    long ImprovementCount, // Number of strict best-so-far improvements.
    object? AlgorithmState = null, // Optional algorithm-specific read-only state.
    TimeSpan LastImprovementElapsed = default); // Elapsed time at the last strict improvement.