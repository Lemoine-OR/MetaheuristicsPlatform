using MetaheuristicsPlatform.Core;
using MetaheuristicsPlatform.Execution;

namespace MetaheuristicsPlatform.Evaluation;

/// <summary>
/// Adapts a non-Lamarckian evaluation pipeline to the standard optimization-problem API.
/// </summary>
public sealed class EvaluationPipelineProblemAdapter<TCandidate, TSolution> :
    IOptimizationProblem<TCandidate>,
    IEvaluationCharacteristicsProvider
{
    private readonly IEvaluationPipeline<TCandidate, TSolution> _pipeline;

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="sense">Direction in which objective values are compared.</param>
    /// <param name="pipeline">Pipeline used to evaluate a candidate.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public EvaluationPipelineProblemAdapter(
        OptimizationSense sense,
        IEvaluationPipeline<TCandidate, TSolution> pipeline)
    {
        _pipeline =
            pipeline ??
            throw new ArgumentNullException(
                nameof(pipeline));

        if (pipeline.FeedbackMode ==
            ImprovementFeedbackMode.Lamarckian)
        {
            throw new ArgumentException(
                "The standard IOptimizationProblem<T> API cannot expose Lamarckian " +
                "candidate replacement. Use the evaluation pipeline directly or an " +
                "algorithm that consumes IEvaluationPipeline.",
                nameof(pipeline));
        }

        Sense = sense;
    }

    /// <summary>Gets the optimization sense.</summary>
    public OptimizationSense Sense { get; }

    /// <summary>Gets the concurrency capability, expected cost, and timing variability of candidate evaluation.</summary>
    /// <remarks>Declare parallel support only when concurrent evaluations against this problem instance are safe.</remarks>
    public EvaluationCharacteristics
        EvaluationCharacteristics =>
        _pipeline.EvaluationCharacteristics;

    /// <summary>Evaluates the supplied solution using the configured objective or evaluator.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <returns>The result of evaluating the solution.</returns>
    public double Evaluate(TCandidate solution)
    {
        TCandidate candidate = solution;

        return _pipeline
            .Evaluate(
                ref candidate)
            .Fitness;
    }
}