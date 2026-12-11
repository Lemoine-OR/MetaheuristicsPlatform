using MetaheuristicsPlatform.Execution;

namespace MetaheuristicsPlatform.Evaluation;

/// <summary>
/// Evaluates a candidate through a problem-specific decode/repair/improve/evaluate pipeline.
/// </summary>
/// <typeparam name="TCandidate">Search representation passed through the pipeline.</typeparam>
/// <typeparam name="TSolution">Decoded solution consumed by the objective.</typeparam>
public interface IEvaluationPipeline<TCandidate, TSolution> :
    IEvaluationCharacteristicsProvider
{
    /// <summary>Gets whether and how the pipeline propagates improvements back to the search representation.</summary>
    ImprovementFeedbackMode FeedbackMode { get; }

    /// <summary>Evaluates one candidate using the configured stages and feedback.</summary>
    /// <param name="candidate">Search representation. The pipeline may update it when its feedback policy writes back an improvement.</param>
    /// <param name="cancellationToken">Token supplied to the evaluation stages.</param>
    /// <returns>The evaluated solution and objective together with the pipeline outcome.</returns>
    EvaluationPipelineResult<TSolution> Evaluate(
        ref TCandidate candidate,
        CancellationToken cancellationToken = default);
}