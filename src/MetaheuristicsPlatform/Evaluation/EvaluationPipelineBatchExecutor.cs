using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.

namespace MetaheuristicsPlatform.Evaluation; // Keep the following types in the MetaheuristicsPlatform.Evaluation namespace.

/// <summary>
/// Batch execution helper for independent candidates.
/// </summary>
public static class EvaluationPipelineBatchExecutor // Keep the state and operations for EvaluationPipelineBatchExecutor together.
{ // Keep the implementation and owned state for EvaluationPipelineBatchExecutor within this type.
    /// <summary>Evaluates a candidate batch under the selected execution policy and writes the fitness values.</summary>
    /// <typeparam name="TCandidate">Candidate or encoding supplied to the operation.</typeparam>
    /// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
    /// <param name="candidates">The batch of candidate representations to evaluate.</param>
    /// <param name="fitness">The destination for fitness values in candidate order.</param>
    /// <param name="representationDimension">The number of coordinates in a candidate representation.</param>
    /// <param name="pipeline">The evaluation pipeline used for each candidate.</param>
    /// <param name="executionOptions">The settings that govern evaluation dispatch.</param>
    /// <param name="cancellationToken">Token the operation may observe for cancellation.</param>
    public static void Evaluate<TCandidate, TSolution>( // Evaluates a candidate batch under the selected execution policy and writes the fitness values.
        TCandidate[] candidates, // The batch of candidate representations to evaluate.
        double[] fitness, // The destination for fitness values in candidate order.
        int representationDimension, // The number of coordinates in a candidate representation.
        IEvaluationPipeline<TCandidate, TSolution> pipeline, // The evaluation pipeline used for each candidate.
        EvaluationExecutionOptions executionOptions, // The settings that govern evaluation dispatch.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Keep the evaluation state and temporary results scoped to this call.
        ArgumentNullException.ThrowIfNull(candidates); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(fitness); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(pipeline); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(executionOptions); // Apply the ThrowIfNull guard before using the current inputs.

        if (candidates.Length == 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Candidate batch cannot be empty.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(candidates)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        if (fitness.Length != candidates.Length) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Fitness buffer length must equal candidate count.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(fitness)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        EvaluationExecutor.ForCandidates( // Dispatch the evaluation work using the requested execution policy.
            candidates.Length, // Use candidates's length as an input to ForCandidates.
            representationDimension, // Supply representationDimension as input 2 to ForCandidates.
            pipeline.EvaluationCharacteristics, // Use pipeline's evaluation characteristics as an input to ForCandidates.
            executionOptions, // Pass the configured execution controls to ForCandidates.
            (start, end) => // Supply a callback that the enclosing operation invokes with its current input.
            { // Keep the callback's work scoped to the current invocation.
                for (int candidateIndex = start; // Process the indexed range using candidateIndex to select the current entry.
                     candidateIndex < end; // Keep this pass within the range ending at end.
                     candidateIndex++) // Advance the candidate index before processing the next candidate.
                { // Process the current item selected by the candidateIndex index.
                    ref TCandidate candidate = // Keep the candidate local to the operation that uses it below.
                        ref candidates[candidateIndex]; // Provide the initial value for the candidate.

                    EvaluationPipelineResult<TSolution> result = // Keep the result local to the operation that uses it below.
                        pipeline.Evaluate( // Compute result from the inputs supplied in the following call.
                            ref candidate, // Supply the candidate solution to the evaluation operation.
                            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

                    fitness[candidateIndex] = // Write the indexed entry from the fitness data into its indexed slot.
                        result.Fitness; // Store the updated value for later work in this operation.
                } // Finish the current indexed update before advancing candidateIndex.
            }, // Finish supplying this expression's values before proceeding to its consumer.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // Finish this evaluation path before returning control to the caller.
} // End the scope of the members that make up EvaluationPipelineBatchExecutor.