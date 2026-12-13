using MetaheuristicsPlatform.Execution;

namespace MetaheuristicsPlatform.Evaluation;

/// <summary>
/// Batch execution helper for independent candidates.
/// </summary>
public static class EvaluationPipelineBatchExecutor
{
    /// <summary>Evaluates a candidate batch under the selected execution policy and writes the fitness values.</summary>
    /// <typeparam name="TCandidate">Candidate or encoding supplied to the operation.</typeparam>
    /// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
    /// <param name="candidates">The batch of candidate representations to evaluate.</param>
    /// <param name="fitness">The destination for fitness values in candidate order.</param>
    /// <param name="representationDimension">The number of coordinates in a candidate representation.</param>
    /// <param name="pipeline">The evaluation pipeline used for each candidate.</param>
    /// <param name="executionOptions">The settings that govern evaluation dispatch.</param>
    /// <param name="cancellationToken">Token the operation may observe for cancellation.</param>
    public static void Evaluate<TCandidate, TSolution>(
        TCandidate[] candidates,
        double[] fitness,
        int representationDimension,
        IEvaluationPipeline<TCandidate, TSolution> pipeline,
        EvaluationExecutionOptions executionOptions,
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    {
        ArgumentNullException.ThrowIfNull(candidates);
        ArgumentNullException.ThrowIfNull(fitness);
        ArgumentNullException.ThrowIfNull(pipeline);
        ArgumentNullException.ThrowIfNull(executionOptions);

        if (candidates.Length == 0)
        {
            throw new ArgumentException(
                "Candidate batch cannot be empty.",
                nameof(candidates));
        }

        if (fitness.Length != candidates.Length)
        {
            throw new ArgumentException(
                "Fitness buffer length must equal candidate count.",
                nameof(fitness));
        }

        EvaluationExecutor.ForCandidates(
            candidates.Length,
            representationDimension,
            pipeline.EvaluationCharacteristics,
            executionOptions,
            (start, end) =>
            {
                for (int candidateIndex = start;
                     candidateIndex < end;
                     candidateIndex++)
                {
                    ref TCandidate candidate =
                        ref candidates[candidateIndex];

                    EvaluationPipelineResult<TSolution> result =
                        pipeline.Evaluate(
                            ref candidate,
                            cancellationToken);

                    fitness[candidateIndex] =
                        result.Fitness;
                }
            },
            cancellationToken);
    }
}