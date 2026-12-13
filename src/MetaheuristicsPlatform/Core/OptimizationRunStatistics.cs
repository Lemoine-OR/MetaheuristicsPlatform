namespace MetaheuristicsPlatform.Core; // Keep the following types in the MetaheuristicsPlatform.Core namespace.

/// <summary>
/// Common statistics produced by every optimization run.
/// </summary>
public readonly record struct OptimizationRunStatistics(
    long Iterations, // Receive the iterations through the long contract.
    long Evaluations, // Receive the evaluations through the long contract.
    long Improvements, // Receive the improvements through the long contract.
    TimeSpan Elapsed, // Receive the elapsed through the TimeSpan contract.
    long LastImprovementIteration, // Receive the last improvement iteration through the long contract.
    long LastImprovementEvaluation, // Receive the last improvement evaluation through the long contract.
    TimeSpan LastImprovementElapsed = default) // Receive the last improvement elapsed through the TimeSpan contract.
{ // Keep the implementation and owned state for OptimizationRunStatistics within this type.
    /// <summary>Gets objective evaluations per elapsed second.</summary>
    public double EvaluationsPerSecond =>
        Elapsed.TotalSeconds > 0.0 ? Evaluations / Elapsed.TotalSeconds : 0.0;

    /// <summary>Gets completed iterations per elapsed second.</summary>
    public double IterationsPerSecond =>
        Elapsed.TotalSeconds > 0.0 ? Iterations / Elapsed.TotalSeconds : 0.0;
} // End the scope of the members that make up OptimizationRunStatistics.