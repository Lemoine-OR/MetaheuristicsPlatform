using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.

namespace MetaheuristicsPlatform.SearchSpaces.Continuous;

/// <summary>
/// Standard bounded continuous optimization problem backed by a span-based objective.
/// </summary>
public sealed class ContinuousOptimizationProblem :
    ISpanContinuousOptimizationProblem
{ // Keep the implementation and owned state for ContinuousOptimizationProblem within this type.
    private readonly ContinuousObjective _objective;

    /// <summary>Creates a bounded continuous problem around a span-based objective.</summary>
    /// <param name="searchSpace">Domain and dimension of the continuous candidates.</param>
    /// <param name="sense">Whether lower or higher objective values are preferred.</param>
    /// <param name="objective">Callback invoked with the candidate coordinates.</param>
    /// <param name="supportsParallelEvaluation">Whether the objective and any shared state tolerate simultaneous evaluations.</param>
    /// <param name="evaluationCostHint">Expected relative cost of one evaluation.</param>
    /// <param name="evaluationVariabilityHint">Expected spread of evaluation durations.</param>
    /// <exception cref="ArgumentNullException">The search space or objective is null.</exception>
    public ContinuousOptimizationProblem( // Creates a bounded continuous problem around a span-based objective.
        IBoundedContinuousSearchSpace searchSpace, // Domain and dimension of the continuous candidates.
        OptimizationSense sense, // Whether lower or higher objective values are preferred.
        ContinuousObjective objective, // Callback invoked with the candidate coordinates.
        bool supportsParallelEvaluation = false, // Whether the objective and any shared state tolerate simultaneous evaluations.
        EvaluationCostHint evaluationCostHint = // Expected relative cost of one evaluation.
            EvaluationCostHint.Light,
        EvaluationVariabilityHint evaluationVariabilityHint = // Expected spread of evaluation durations.
            EvaluationVariabilityHint.Uniform)
    { // Establish the initial state of ContinuousOptimizationProblem.
        SearchSpace =
            searchSpace ??
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(searchSpace)); // Use the value computed by nameof as an input to ArgumentNullException.

        Sense = sense;

        _objective = // Update the objective value for the current search step.
            objective ??
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(objective)); // Use the value computed by nameof as an input to ArgumentNullException.

        EvaluationCharacteristics =
            new EvaluationCharacteristics(
                supportsParallelEvaluation,
                evaluationCostHint,
                evaluationVariabilityHint);
    } // Complete ContinuousOptimizationProblem construction after its initialization steps.

    /// <summary>Gets the domain and required candidate dimension.</summary>
    public IBoundedContinuousSearchSpace SearchSpace { get; } // Gets the domain and required candidate dimension.

    /// <summary>Gets the direction used to compare objective values.</summary>
    public OptimizationSense Sense { get; } // Gets the direction used to compare objective values.

    /// <summary>Gets the scheduling capabilities and hints supplied at construction.</summary>
    public EvaluationCharacteristics
        EvaluationCharacteristics { get; }

    /// <summary>Gets whether simultaneous objective evaluations were declared safe.</summary>
    public bool SupportsParallelEvaluation =>
        EvaluationCharacteristics
            .SupportsParallelEvaluation;

    /// <summary>Evaluates an array through the span overload without copying its coordinates.</summary>
    /// <param name="solution">Array containing exactly one value per search-space dimension.</param>
    /// <returns>The objective callback's result.</returns>
    /// <exception cref="ArgumentNullException">The array is null.</exception>
    /// <exception cref="ArgumentException">The array length differs from the search-space dimension.</exception>
    public double Evaluate(double[] solution) // Evaluates an array through the span overload without copying its coordinates.
    { // Keep the evaluation state and temporary results scoped to this call.
        ArgumentNullException.ThrowIfNull(solution);
        return Evaluate(solution.AsSpan());
    } // Finish this evaluation path before returning control to the caller.

    /// <summary>Evaluates a coordinate span of the configured dimension.</summary>
    /// <param name="solution">Candidate coordinates consumed by the objective callback.</param>
    /// <returns>The objective callback's result.</returns>
    /// <exception cref="ArgumentException">The span length differs from the search-space dimension.</exception>
    /// <remarks>The wrapper checks the dimension. The caller supplies coordinates that satisfy the domain's bounds.</remarks>
    public double Evaluate( // Evaluates a coordinate span of the configured dimension.
        ReadOnlySpan<double> solution) // Candidate coordinates consumed by the objective callback.
    { // Keep the evaluation state and temporary results scoped to this call.
        if (solution.Length != // Reject the invalid input or state before the remaining operation can use it.
            SearchSpace.Dimension)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                $"Expected solution dimension {SearchSpace.Dimension}, " + // Include this value in the accumulated sum.
                $"received {solution.Length}.", // Include this value in the accumulated sum.
                nameof(solution)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        // Forward the original span once its dimension matches the objective contract.
        return _objective(solution);
    } // Finish this evaluation path before returning control to the caller.
} // End the scope of the members that make up ContinuousOptimizationProblem.