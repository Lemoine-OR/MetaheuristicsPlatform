using MetaheuristicsPlatform.Evaluation.Instrumentation; // Bring the MetaheuristicsPlatform.Evaluation.Instrumentation contracts into scope for this file.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.

namespace MetaheuristicsPlatform.Evaluation; // Keep the following types in the MetaheuristicsPlatform.Evaluation namespace.

/// <summary>
/// Generic composable candidate evaluation pipeline.
/// </summary>
public sealed class EvaluationPipeline<TCandidate, TSolution> : // Keep the state and operations for EvaluationPipeline together.
    IEvaluationPipeline<TCandidate, TSolution> // Provide the IEvaluationPipeline<TCandidate, TSolution> contract through this implementation.
{ // Keep the implementation and owned state for EvaluationPipeline within this type.
    private readonly ISolutionDecoder<TCandidate, TSolution> _decoder; // Keep the decoder as state owned by this type.
    private readonly ISolutionEvaluator<TSolution> _evaluator; // Keep the evaluator as state owned by this type.
    private readonly ISolutionRepair<TSolution>? _repair; // Keep the repair as state owned by this type.
    private readonly ISolutionImprover<TSolution>? _improver; // Keep the improver as state owned by this type.
    private readonly ILamarckianFeedback<TCandidate, TSolution>? _feedback; // Keep the feedback as state owned by this type.
    private readonly IEvaluationPipelineMetricsSink? _metricsSink; // Keep the metrics sink as state owned by this type.

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="decoder">Component that maps an encoded candidate to its problem solution.</param>
    /// <param name="evaluator">Component that computes the problem objective.</param>
    /// <param name="evaluationCharacteristics">Scheduling and concurrency properties of the evaluation.</param>
    /// <param name="repair">Operator that repairs or reconstructs a candidate.</param>
    /// <param name="improver">Optional local improvement stage of the evaluation pipeline.</param>
    /// <param name="feedbackMode">Controls whether an improved solution is written back to the candidate.</param>
    /// <param name="feedback">Operator used to project improvements into the candidate representation.</param>
    /// <param name="metricsSink">Optional receiver of evaluation measurements.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public EvaluationPipeline( // Initializes the component with the supplied settings.
        ISolutionDecoder<TCandidate, TSolution> decoder, // Component that maps an encoded candidate to its problem solution.
        ISolutionEvaluator<TSolution> evaluator, // Component that computes the problem objective.
        EvaluationCharacteristics evaluationCharacteristics, // Scheduling and concurrency properties of the evaluation.
        ISolutionRepair<TSolution>? repair = null, // Operator that repairs or reconstructs a candidate.
        ISolutionImprover<TSolution>? improver = null, // Optional local improvement stage of the evaluation pipeline.
        ImprovementFeedbackMode feedbackMode = // Controls whether an improved solution is written back to the candidate.
            ImprovementFeedbackMode.None, // Initialize a EvaluationPipeline with the state supplied by its caller.
        ILamarckianFeedback<TCandidate, TSolution>? feedback = null, // Operator used to project improvements into the candidate representation.
        IEvaluationPipelineMetricsSink? metricsSink = null) // Optional receiver of evaluation measurements.
    { // Establish the initial state of EvaluationPipeline.
        _decoder = // Set the decoder for later work on this path.
            decoder ?? // Compute the next decoder from the following expression.
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(decoder)); // Use the value computed by nameof as an input to ArgumentNullException.

        _evaluator = // Set the evaluator for later work on this path.
            evaluator ?? // Compute the next evaluator from the following expression.
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(evaluator)); // Use the value computed by nameof as an input to ArgumentNullException.

        _repair = repair; // Set the repair for later work on this path.
        _improver = improver; // Set the improver for later work on this path.
        _feedback = feedback; // Set the feedback for later work on this path.
        _metricsSink = metricsSink; // Set the metrics sink for later work on this path.

        if (feedbackMode != ImprovementFeedbackMode.None && // Reject the invalid input or state before the remaining operation can use it.
            improver is null) // Require this additional condition before taking the guarded path.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Baldwinian or Lamarckian feedback requires an improvement stage.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(improver)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        if (feedbackMode == ImprovementFeedbackMode.Lamarckian && // Reject the invalid input or state before the remaining operation can use it.
            feedback is null) // Require this additional condition before taking the guarded path.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Lamarckian feedback requires an ILamarckianFeedback implementation.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(feedback)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        FeedbackMode = feedbackMode; // Set the feedback mode for later work on this path.
        EvaluationCharacteristics = evaluationCharacteristics; // Set the evaluation characteristics for later work on this path.
    } // Complete EvaluationPipeline construction after its initialization steps.

    /// <summary>Gets whether and how the pipeline propagates improvements back to the search representation.</summary>
    public ImprovementFeedbackMode FeedbackMode { get; } // Gets whether and how the pipeline propagates improvements back to the search representation.

    /// <summary>Gets the concurrency capability, expected cost, and timing variability of candidate evaluation.</summary>
    /// <remarks>Declare parallel support only when concurrent evaluations against this problem instance are safe.</remarks>
    public EvaluationCharacteristics // Expose the evaluation characteristics through this member.
        EvaluationCharacteristics { get; } // Expose the evaluation characteristics through the declared property accessors.

    /// <summary>Whether evaluation metrics collection is active.</summary>
    public bool InstrumentationEnabled => // Expose the instrumentation enabled through this member.
        _metricsSink is not null; // Resolve the value returned as the instrumentation enabled.

    /// <summary>Evaluates one candidate using the configured stages and feedback.</summary>
    /// <param name="candidate">Search representation. The pipeline may update it when its feedback policy writes back an improvement.</param>
    /// <param name="cancellationToken">Token supplied to the evaluation stages.</param>
    /// <returns>The evaluated solution and objective together with the pipeline outcome.</returns>
    public EvaluationPipelineResult<TSolution> Evaluate( // Evaluates one candidate using the configured stages and feedback.
        ref TCandidate candidate, // Search representation. The pipeline may update it when its feedback policy writes back an improvement.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Keep the evaluation state and temporary results scoped to this call.
        if (_metricsSink is null) // Use the completed condition to select whether this branch may proceed.
        { // Handle the path where no optional value is available.
            return EvaluateUninstrumented( // Return the result of the operation configured by the following arguments.
                ref candidate, // Supply the candidate solution to the evaluation operation.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
        } // Keep the missing-value handling separate from the common path.

        return EvaluateInstrumented( // Return the result of the operation configured by the following arguments.
            ref candidate, // Supply the candidate solution to the evaluation operation.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // Finish this evaluation path before returning control to the caller.

    private EvaluationPipelineResult<TSolution> // Complete the type arguments selected for EvaluationPipelineResult.
        EvaluateUninstrumented( // Expose the result of evaluate uninstrumented through the EvaluationPipelineResult<TSolution> contract.
            ref TCandidate candidate, // Allow this operation to update the candidate solution in the caller.
            CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Keep the evaluation state and temporary results scoped to this call.
        cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

        TSolution solution = // Compute the solution representation once for the operations that follow.
            _decoder.Decode( // Compute the solution representation using the operation and inputs below.
                candidate, // Pass the candidate solution to Decode.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        bool repaired = false; // Keep the repaired local to the operation that uses it below.

        if (_repair is not null) // Use the completed condition to select whether this branch may proceed.
        { // Use the optional input only after verifying that it was supplied.
            repaired = // Replace the repaired with the value returned by Repair.
                _repair.Repair( // Use the result of Repair to refresh the repaired.
                    ref solution, // Pass the solution representation to the update or repair operation.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
        } // Rejoin the common path after processing the available optional input.

        bool improved = false; // Keep the improved local to the operation that uses it below.

        if (FeedbackMode != // Handle the case where the compared values differ.
            ImprovementFeedbackMode.None) // Compare the preceding value against this reference.
        { // Keep the work that depends on this condition within the guarded path.
            improved = // Replace the improved with the value returned by Improve.
                _improver!.Improve( // Use the result of Improve to refresh the improved.
                    ref solution, // Pass the solution representation to Improve.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
        } // Rejoin the enclosing operation after handling this condition.

        double fitness = // Compute the fitness data once for the operations that follow.
            _evaluator.Evaluate( // Compute the fitness data using the operation and inputs below.
                solution, // Supply the solution representation to the evaluation operation.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        bool feedbackApplied = false; // Keep the feedback applied local to the operation that uses it below.

        if (FeedbackMode == // Apply the case that requires these values to match.
            ImprovementFeedbackMode.Lamarckian) // Compare the preceding value against this reference.
        { // Keep the work that depends on this condition within the guarded path.
            _feedback!.Apply( // Apply the prepared operation through Apply at this point.
                solution, // Pass the solution representation to the update or repair operation.
                ref candidate, // Pass the candidate solution to the update or repair operation.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            feedbackApplied = true; // Set the feedback applied for later work on this path.
        } // Rejoin the enclosing operation after handling this condition.

        return new EvaluationPipelineResult<TSolution>( // Package this path's result using EvaluationPipelineResult<TSolution>.
            fitness, // Pass the fitness data to EvaluationPipelineResult<TSolution>.
            solution, // Pass the solution representation to EvaluationPipelineResult<TSolution>.
            repaired, // Supply repaired as input 3 to EvaluationPipelineResult<TSolution>.
            improved, // Supply improved as input 4 to EvaluationPipelineResult<TSolution>.
            feedbackApplied); // Supply feedbackApplied as input 5 to EvaluationPipelineResult<TSolution>.
    } // Finish this evaluation path before returning control to the caller.

    private EvaluationPipelineResult<TSolution> // Complete the type arguments selected for EvaluationPipelineResult.
        EvaluateInstrumented( // Expose the result of evaluate instrumented through the EvaluationPipelineResult<TSolution> contract.
            ref TCandidate candidate, // Allow this operation to update the candidate solution in the caller.
            CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Keep the evaluation state and temporary results scoped to this call.
        cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

        long totalStart = // Keep the total start local to the operation that uses it below.
            System.Diagnostics.Stopwatch.GetTimestamp(); // Use the result of GetTimestamp as the total start for subsequent work.

        long stageStart = // Keep the stage start local to the operation that uses it below.
            System.Diagnostics.Stopwatch.GetTimestamp(); // Use the result of GetTimestamp as the stage start for subsequent work.

        TSolution solution = // Compute the solution representation once for the operations that follow.
            _decoder.Decode( // Compute the solution representation using the operation and inputs below.
                candidate, // Pass the candidate solution to Decode.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        long decodeTicks = // Keep the decode ticks local to the operation that uses it below.
            System.Diagnostics.Stopwatch.GetTimestamp() - // Use this value as the starting value of the difference.
            stageStart; // Subtract the stage start from the first term.

        bool repaired = false; // Keep the repaired local to the operation that uses it below.
        long repairTicks = 0; // Keep the repair ticks local to the operation that uses it below.

        if (_repair is not null) // Use the completed condition to select whether this branch may proceed.
        { // Use the optional input only after verifying that it was supplied.
            stageStart = // Replace the stage start with the value returned by GetTimestamp.
                System.Diagnostics.Stopwatch.GetTimestamp(); // Use the result of GetTimestamp to refresh the stage start.

            repaired = // Replace the repaired with the value returned by Repair.
                _repair.Repair( // Use the result of Repair to refresh the repaired.
                    ref solution, // Pass the solution representation to the update or repair operation.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            repairTicks = // Set the repair ticks for later work on this path.
                System.Diagnostics.Stopwatch.GetTimestamp() - // Use this value as the starting value of the difference.
                stageStart; // Subtract the stage start from the first term.
        } // Rejoin the common path after processing the available optional input.

        bool improved = false; // Keep the improved local to the operation that uses it below.
        long improveTicks = 0; // Keep the improve ticks local to the operation that uses it below.

        if (FeedbackMode != // Handle the case where the compared values differ.
            ImprovementFeedbackMode.None) // Compare the preceding value against this reference.
        { // Keep the work that depends on this condition within the guarded path.
            stageStart = // Replace the stage start with the value returned by GetTimestamp.
                System.Diagnostics.Stopwatch.GetTimestamp(); // Use the result of GetTimestamp to refresh the stage start.

            improved = // Replace the improved with the value returned by Improve.
                _improver!.Improve( // Use the result of Improve to refresh the improved.
                    ref solution, // Pass the solution representation to Improve.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            improveTicks = // Set the improve ticks for later work on this path.
                System.Diagnostics.Stopwatch.GetTimestamp() - // Use this value as the starting value of the difference.
                stageStart; // Subtract the stage start from the first term.
        } // Rejoin the enclosing operation after handling this condition.

        stageStart = // Replace the stage start with the value returned by GetTimestamp.
            System.Diagnostics.Stopwatch.GetTimestamp(); // Use the result of GetTimestamp to refresh the stage start.

        double fitness = // Compute the fitness data once for the operations that follow.
            _evaluator.Evaluate( // Compute the fitness data using the operation and inputs below.
                solution, // Supply the solution representation to the evaluation operation.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        long evaluateTicks = // Keep the evaluate ticks local to the operation that uses it below.
            System.Diagnostics.Stopwatch.GetTimestamp() - // Use this value as the starting value of the difference.
            stageStart; // Subtract the stage start from the first term.

        bool feedbackApplied = false; // Keep the feedback applied local to the operation that uses it below.
        long feedbackTicks = 0; // Keep the feedback ticks local to the operation that uses it below.

        if (FeedbackMode == // Apply the case that requires these values to match.
            ImprovementFeedbackMode.Lamarckian) // Compare the preceding value against this reference.
        { // Keep the work that depends on this condition within the guarded path.
            stageStart = // Replace the stage start with the value returned by GetTimestamp.
                System.Diagnostics.Stopwatch.GetTimestamp(); // Use the result of GetTimestamp to refresh the stage start.

            _feedback!.Apply( // Apply the prepared operation through Apply at this point.
                solution, // Pass the solution representation to the update or repair operation.
                ref candidate, // Pass the candidate solution to the update or repair operation.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            feedbackTicks = // Set the feedback ticks for later work on this path.
                System.Diagnostics.Stopwatch.GetTimestamp() - // Use this value as the starting value of the difference.
                stageStart; // Subtract the stage start from the first term.

            feedbackApplied = true; // Set the feedback applied for later work on this path.
        } // Rejoin the enclosing operation after handling this condition.

        long totalTicks = // Keep the total ticks local to the operation that uses it below.
            System.Diagnostics.Stopwatch.GetTimestamp() - // Use this value as the starting value of the difference.
            totalStart; // Subtract the total start from the first term.

        var measurement = // Keep the measurement local to the operation that uses it below.
            new EvaluationPipelineMeasurement( // Construct the value used for measurement before invoking its consumers.
                decodeTicks, // Supply decodeTicks as input 1 to EvaluationPipelineMeasurement.
                repairTicks, // Supply repairTicks as input 2 to EvaluationPipelineMeasurement.
                improveTicks, // Supply improveTicks as input 3 to EvaluationPipelineMeasurement.
                evaluateTicks, // Supply evaluateTicks as input 4 to EvaluationPipelineMeasurement.
                feedbackTicks, // Supply feedbackTicks as input 5 to EvaluationPipelineMeasurement.
                totalTicks, // Supply totalTicks as input 6 to EvaluationPipelineMeasurement.
                repaired, // Supply repaired as input 7 to EvaluationPipelineMeasurement.
                improved, // Supply improved as input 8 to EvaluationPipelineMeasurement.
                feedbackApplied); // Supply feedbackApplied as input 9 to EvaluationPipelineMeasurement.

        _metricsSink!.RecordEvaluation( // Run RecordEvaluation at this point so subsequent work observes the recorded state.
            in measurement); // Pass measurement by read-only reference to RecordEvaluation.

        return new EvaluationPipelineResult<TSolution>( // Package this path's result using EvaluationPipelineResult<TSolution>.
            fitness, // Pass the fitness data to EvaluationPipelineResult<TSolution>.
            solution, // Pass the solution representation to EvaluationPipelineResult<TSolution>.
            repaired, // Supply repaired as input 3 to EvaluationPipelineResult<TSolution>.
            improved, // Supply improved as input 4 to EvaluationPipelineResult<TSolution>.
            feedbackApplied); // Supply feedbackApplied as input 5 to EvaluationPipelineResult<TSolution>.
    } // Finish this evaluation path before returning control to the caller.
} // End the scope of the members that make up EvaluationPipeline.