using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.

namespace MetaheuristicsPlatform.Evaluation; // Keep the following types in the MetaheuristicsPlatform.Evaluation namespace.

/// <summary>
/// Evaluates a candidate through a problem-specific decode/repair/improve/evaluate pipeline.
/// </summary>
/// <typeparam name="TCandidate">Search representation passed through the pipeline.</typeparam>
/// <typeparam name="TSolution">Decoded solution consumed by the objective.</typeparam>
public interface IEvaluationPipeline<TCandidate, TSolution> : // Define the contract that implementations of IEvaluationPipeline must supply.
    IEvaluationCharacteristicsProvider // Provide the IEvaluationCharacteristicsProvider contract through this implementation.
{ // Keep the implementation and owned state for IEvaluationPipeline within this type.
    /// <summary>Gets whether and how the pipeline propagates improvements back to the search representation.</summary>
    ImprovementFeedbackMode FeedbackMode { get; } // Gets whether and how the pipeline propagates improvements back to the search representation.

    /// <summary>Evaluates one candidate using the configured stages and feedback.</summary>
    /// <param name="candidate">Search representation. The pipeline may update it when its feedback policy writes back an improvement.</param>
    /// <param name="cancellationToken">Token supplied to the evaluation stages.</param>
    /// <returns>The evaluated solution and objective together with the pipeline outcome.</returns>
    EvaluationPipelineResult<TSolution> Evaluate( // Evaluates one candidate using the configured stages and feedback.
        ref TCandidate candidate, // Search representation. The pipeline may update it when its feedback policy writes back an improvement.
        CancellationToken cancellationToken = default); // Token supplied to the evaluation stages.
} // End the scope of the members that make up IEvaluationPipeline.