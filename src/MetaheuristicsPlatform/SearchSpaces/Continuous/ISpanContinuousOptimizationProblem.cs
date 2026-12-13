using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.

namespace MetaheuristicsPlatform.SearchSpaces.Continuous; // Keep the following types in the MetaheuristicsPlatform.SearchSpaces.Continuous namespace.

/// <summary>
/// High-performance bounded continuous problem supporting allocation-free span evaluation.
/// </summary>
public interface ISpanContinuousOptimizationProblem :
    IOptimizationProblem<double[]>,
    IEvaluationCharacteristicsProvider
{ // Keep the implementation and owned state for ISpanContinuousOptimizationProblem within this type.
    /// <summary>Gets the configured bounds and dimension of the problem.</summary>
    IBoundedContinuousSearchSpace SearchSpace { get; } // Gets the configured bounds and dimension of the problem.

    /// <summary>
    /// Compatibility convenience property.
    /// </summary>
    bool SupportsParallelEvaluation { get; }

    /// <summary>Evaluates a candidate from caller-owned coordinates.</summary>
    /// <param name="solution">Coordinates with the dimension required by the search space.</param>
    /// <returns>The objective value in the problem’s configured optimization sense.</returns>
    double Evaluate(ReadOnlySpan<double> solution); // Evaluates a candidate from caller-owned coordinates.
} // End the scope of the members that make up ISpanContinuousOptimizationProblem.