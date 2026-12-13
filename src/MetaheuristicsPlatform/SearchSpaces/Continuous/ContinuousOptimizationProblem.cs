using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.

namespace MetaheuristicsPlatform.SearchSpaces.Continuous; // Keep the following types in the MetaheuristicsPlatform.SearchSpaces.Continuous namespace.

/// <summary>
/// Standard bounded continuous optimization problem backed by a span-based objective.
/// </summary>
public sealed class ContinuousOptimizationProblem : // Keep the state and operations for ContinuousOptimizationProblem together.
    ISpanContinuousOptimizationProblem // Provide the ISpanContinuousOptimizationProblem contract through this implementation.
{ // Keep the implementation and owned state for ContinuousOptimizationProblem within this type.
    private readonly ContinuousObjective _objective; // Keep the objective as state owned by this type.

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
            EvaluationCostHint.Light, // Initialize a ContinuousOptimizationProblem with the state supplied by its caller.
        EvaluationVariabilityHint evaluationVariabilityHint = // Expected spread of evaluation durations.
            EvaluationVariabilityHint.Uniform) // Initialize a ContinuousOptimizationProblem with the state supplied by its caller.
    { // Establish the initial state of ContinuousOptimizationProblem.
        SearchSpace = // Set the search space for later work on this path.
            searchSpace ?? // Compute the next search space from the following expression.
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(searchSpace)); // Use the value computed by nameof as an input to ArgumentNullException.

        Sense = sense; // Set the sense for later work on this path.

        _objective = // Update the objective value for the current search step.
            objective ?? // Compute the next objective from the following expression.
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(objective)); // Use the value computed by nameof as an input to ArgumentNullException.

        EvaluationCharacteristics = // Set the evaluation characteristics for later work on this path.
            new EvaluationCharacteristics( // Use this value for the evaluation characteristics update.
                supportsParallelEvaluation, // Supply supportsParallelEvaluation as input 1 to EvaluationCharacteristics.
                evaluationCostHint, // Supply evaluationCostHint as input 2 to EvaluationCharacteristics.
                evaluationVariabilityHint); // Supply evaluationVariabilityHint as input 3 to EvaluationCharacteristics.
    } // Complete ContinuousOptimizationProblem construction after its initialization steps.

    /// <summary>Gets the domain and required candidate dimension.</summary>
    public IBoundedContinuousSearchSpace SearchSpace { get; } // Gets the domain and required candidate dimension.

    /// <summary>Gets the direction used to compare objective values.</summary>
    public OptimizationSense Sense { get; } // Gets the direction used to compare objective values.

    /// <summary>Gets the scheduling capabilities and hints supplied at construction.</summary>
    public EvaluationCharacteristics // Expose the evaluation characteristics through this member.
        EvaluationCharacteristics { get; } // Expose the evaluation characteristics through the declared property accessors.

    /// <summary>Gets whether simultaneous objective evaluations were declared safe.</summary>
    public bool SupportsParallelEvaluation => // Expose the supports parallel evaluation through this member.
        EvaluationCharacteristics // Resolve the value returned as the supports parallel evaluation.
            .SupportsParallelEvaluation; // Read or invoke the supports parallel evaluation member on the value produced above.

    /// <summary>Evaluates an array through the span overload without copying its coordinates.</summary>
    /// <param name="solution">Array containing exactly one value per search-space dimension.</param>
    /// <returns>The objective callback's result.</returns>
    /// <exception cref="ArgumentNullException">The array is null.</exception>
    /// <exception cref="ArgumentException">The array length differs from the search-space dimension.</exception>
    public double Evaluate(double[] solution) // Evaluates an array through the span overload without copying its coordinates.
    { // Keep the evaluation state and temporary results scoped to this call.
        ArgumentNullException.ThrowIfNull(solution); // Apply the ThrowIfNull guard before using the current inputs.
        return Evaluate(solution.AsSpan()); // Return the result produced by Evaluate directly to the caller.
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
            SearchSpace.Dimension) // Compare the preceding value against this reference.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                $"Expected solution dimension {SearchSpace.Dimension}, " + // Include this value in the accumulated sum.
                $"received {solution.Length}.", // Include this value in the accumulated sum.
                nameof(solution)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        // Forward the original span once its dimension matches the objective contract.
        return _objective(solution); // Return the result produced by _objective directly to the caller.
    } // Finish this evaluation path before returning control to the caller.
} // End the scope of the members that make up ContinuousOptimizationProblem.