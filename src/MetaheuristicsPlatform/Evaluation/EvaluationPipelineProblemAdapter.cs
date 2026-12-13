using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.

namespace MetaheuristicsPlatform.Evaluation;

/// <summary>
/// Adapts a non-Lamarckian evaluation pipeline to the standard optimization-problem API.
/// </summary>
public sealed class EvaluationPipelineProblemAdapter<TCandidate, TSolution> :
    IOptimizationProblem<TCandidate>,
    IEvaluationCharacteristicsProvider
{ // Keep the implementation and owned state for EvaluationPipelineProblemAdapter within this type.
    private readonly IEvaluationPipeline<TCandidate, TSolution> _pipeline;

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="sense">Direction in which objective values are compared.</param>
    /// <param name="pipeline">Pipeline used to evaluate a candidate.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public EvaluationPipelineProblemAdapter( // Initializes the component with the supplied settings.
        OptimizationSense sense, // Direction in which objective values are compared.
        IEvaluationPipeline<TCandidate, TSolution> pipeline) // Pipeline used to evaluate a candidate.
    { // Establish the initial state of EvaluationPipelineProblemAdapter.
        _pipeline =
            pipeline ??
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(pipeline));

        if (pipeline.FeedbackMode ==
            ImprovementFeedbackMode.Lamarckian)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "The standard IOptimizationProblem<T> API cannot expose Lamarckian " +
                "candidate replacement. Use the evaluation pipeline directly or an " +
                "algorithm that consumes IEvaluationPipeline.",
                nameof(pipeline));
        } // Continue into the operation only when the guard permits it.

        Sense = sense;
    } // Complete EvaluationPipelineProblemAdapter construction after its initialization steps.

    /// <summary>Gets the optimization sense.</summary>
    public OptimizationSense Sense { get; } // Gets the optimization sense.

    /// <summary>Gets the concurrency capability, expected cost, and timing variability of candidate evaluation.</summary>
    /// <remarks>Declare parallel support only when concurrent evaluations against this problem instance are safe.</remarks>
    public EvaluationCharacteristics
        EvaluationCharacteristics =>
        _pipeline.EvaluationCharacteristics;

    /// <summary>Evaluates the supplied solution using the configured objective or evaluator.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <returns>The result of evaluating the solution.</returns>
    public double Evaluate(TCandidate solution) // Evaluates the supplied solution using the configured objective or evaluator.
    { // Keep the evaluation state and temporary results scoped to this call.
        TCandidate candidate = solution;

        return _pipeline
            .Evaluate(
                ref candidate) // Supply the candidate solution to the evaluation operation.
            .Fitness;
    } // Finish this evaluation path before returning control to the caller.
} // End the scope of the members that make up EvaluationPipelineProblemAdapter.