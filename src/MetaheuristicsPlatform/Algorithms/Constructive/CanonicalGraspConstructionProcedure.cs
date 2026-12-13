using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Constructive; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Constructive namespace.

/// <summary>
/// Canonical threshold-RCL GRASP construction with allocation-free two-pass candidate scans.
/// The first pass computes the score range; the second performs uniform reservoir sampling
/// over the restricted candidate list without materializing that list.
/// </summary>
public sealed class CanonicalGraspConstructionProcedure< // Keep the state and operations for CanonicalGraspConstructionProcedure together.
    TSolution, // Keep the implementation generic over TSolution.
    TCandidate, // Keep the implementation generic over TCandidate.
    TEnumerator> : IGraspConstructionProcedure<TSolution> // Keep the implementation generic over TEnumerator.
    where TEnumerator : struct, IGraspCandidateEnumerator<TCandidate> // Require TEnumerator to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for CanonicalGraspConstructionProcedure within this type.
    private readonly IGraspConstructionModel<TSolution, TCandidate, TEnumerator> _model; // Keep the model as state owned by this type.

    /// <summary>Creates the canonical construction engine.</summary>
    public CanonicalGraspConstructionProcedure( // Creates the canonical construction engine.
        IGraspConstructionModel<TSolution, TCandidate, TEnumerator> model) // Receive the model through the IGraspConstructionModel<TSolution, TCandidate, TEnumerator> contract.
    { // Establish the initial state of CanonicalGraspConstructionProcedure.
        _model = model ?? throw new ArgumentNullException(nameof(model)); // Set the model for later work on this path.

        if (!Enum.IsDefined(_model.GreedyScoreSense)) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(model), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                "The construction model exposes an invalid greedy-score sense."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.
    } // Complete CanonicalGraspConstructionProcedure construction after its initialization steps.

    /// <inheritdoc />
    public GraspConstructionResult<TSolution> Construct( // Expose the result of construct through the GraspConstructionResult<TSolution> contract.
        IOptimizationProblem<TSolution> problem, // Use the problem definition supplied by the caller.
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        double alpha, // Receive the alpha through the double contract.
        int maximumConstructionSteps, // Receive the maximum construction steps through the int contract.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the local state needed to produce the result of Construct.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (!double.IsFinite(alpha) || alpha < 0.0 || alpha > 1.0) // Reject the invalid input or state before the remaining operation can use it.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(alpha)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        if (maximumConstructionSteps <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(maximumConstructionSteps)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        TSolution solution = // Compute the solution representation once for the operations that follow.
            _model.CreateInitialSolution(problem, random); // Compute the solution representation using the operation and inputs below.

        int constructionSteps = 0; // Keep the construction steps local to the operation that uses it below.
        long scoreEvaluations = 0; // Keep the score evaluations local to the operation that uses it below.

        while (!_model.IsComplete(in solution, problem)) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            if (constructionSteps >= maximumConstructionSteps) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "GRASP construction exceeded MaximumConstructionSteps before reaching a complete solution."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Continue into the operation only when the guard permits it.

            TEnumerator rangeEnumerator = // Keep the range enumerator local to the operation that uses it below.
                _model.GetCandidateEnumerator(in solution, problem); // Use the result of GetCandidateEnumerator as the range enumerator for subsequent work.

            bool found = false; // Keep the found local to the operation that uses it below.
            double best = 0.0; // Initialize the best solution retained so far before accumulating contributions.
            double worst = 0.0; // Keep the worst local to the operation that uses it below.

            while (rangeEnumerator.MoveNext(out TCandidate candidate)) // Recheck the continuation condition before performing another pass.
            { // Perform one pass while the loop condition still permits progress.
                cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

                double score = // Keep the score local to the operation that uses it below.
                    _model.EvaluateGreedyScore( // Compute score from the inputs supplied in the following call.
                        in solution, // Supply the solution representation to the evaluation operation.
                        in candidate, // Supply the candidate solution to the evaluation operation.
                        problem); // Supply the problem definition to the evaluation operation.

                scoreEvaluations++; // Advance the score evaluations after processing the current value.

                if (!double.IsFinite(score)) // Reject the invalid input or state before the remaining operation can use it.
                { // Reject values that fail the numeric validity check before further arithmetic.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "GRASP greedy scores must be finite."); // Supply this fixed value at argument 1 of InvalidOperationException.
                } // Keep the validation failure inside the guard condition.

                if (!found) // Handle the case rejected by the predicate.
                { // Keep the work that depends on this condition within the guarded path.
                    found = true; // Set the found for later work on this path.
                    best = score; // Update the best solution retained so far for the current search step.
                    worst = score; // Set the worst for later work on this path.
                    continue; // Leave this entry out of the remaining work for the current pass.
                } // Rejoin the enclosing operation after handling this condition.

                if (IsBetter(score, best, _model.GreedyScoreSense)) // Use the predicate's outcome to decide whether to enter the guarded work.
                { // Enter the replacement path only for a better objective under the configured sense.
                    best = score; // Update the best solution retained so far for the current search step.
                } // Keep the improvement update within the successful comparison branch.

                if (IsBetter(worst, score, _model.GreedyScoreSense)) // Use the predicate's outcome to decide whether to enter the guarded work.
                { // Enter the replacement path only for a better objective under the configured sense.
                    worst = score; // Set the worst for later work on this path.
                } // Keep the improvement update within the successful comparison branch.
            } // Return to the condition before attempting another pass.

            if (!found) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "GRASP construction is incomplete but the candidate list is empty."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Continue into the operation only when the guard permits it.

            double threshold = // Compute the decision threshold once for the operations that follow.
                ComputeThreshold( // Compute the decision threshold using the operation and inputs below.
                    best, // Pass the best solution retained so far to ComputeThreshold.
                    worst, // Supply worst as input 2 to ComputeThreshold.
                    alpha, // Supply alpha as input 3 to ComputeThreshold.
                    _model.GreedyScoreSense); // Use _model's greedy score sense as an input to ComputeThreshold.

            TEnumerator selectionEnumerator = // Keep the selection enumerator local to the operation that uses it below.
                _model.GetCandidateEnumerator(in solution, problem); // Use the result of GetCandidateEnumerator as the selection enumerator for subsequent work.

            bool selected = false; // Keep the selected local to the operation that uses it below.
            TCandidate selectedCandidate = default!; // Keep the selected candidate local to the operation that uses it below.
            int restrictedCandidateCount = 0; // Track the restricted candidate count separately from the candidate data.

            while (selectionEnumerator.MoveNext(out TCandidate candidate)) // Recheck the continuation condition before performing another pass.
            { // Perform one pass while the loop condition still permits progress.
                cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

                double score = // Keep the score local to the operation that uses it below.
                    _model.EvaluateGreedyScore( // Compute score from the inputs supplied in the following call.
                        in solution, // Supply the solution representation to the evaluation operation.
                        in candidate, // Supply the candidate solution to the evaluation operation.
                        problem); // Supply the problem definition to the evaluation operation.

                scoreEvaluations++; // Advance the score evaluations after processing the current value.

                if (!double.IsFinite(score)) // Reject the invalid input or state before the remaining operation can use it.
                { // Reject values that fail the numeric validity check before further arithmetic.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "GRASP greedy scores must be finite."); // Supply this fixed value at argument 1 of InvalidOperationException.
                } // Keep the validation failure inside the guard condition.

                if (!Qualifies( // Handle the case rejected by the predicate.
                    score, // Supply score as input 1 to Qualifies.
                    threshold, // Pass the decision threshold to Qualifies.
                    _model.GreedyScoreSense)) // Use _model's greedy score sense as an input to Qualifies.
                { // Exclude the current entry from the rest of this iteration.
                    continue; // Leave this entry out of the remaining work for the current pass.
                } // Process only entries that survive this filter.

                restrictedCandidateCount++; // Advance the restricted candidate count before processing the next candidate.

                if (random.NextInt32(restrictedCandidateCount) == 0) // Apply the case that requires these values to match.
                { // Apply the case selected by the size of the inputs or current state.
                    selected = true; // Set the selected for later work on this path.
                    selectedCandidate = candidate; // Set the selected candidate for later work on this path.
                } // Finish processing the size-dependent case.
            } // Return to the condition before attempting another pass.

            if (!selected) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "GRASP restricted candidate list is unexpectedly empty."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Continue into the operation only when the guard permits it.

            _model.ApplyCandidate( // Apply the prepared operation through ApplyCandidate at this point.
                ref solution, // Pass the solution representation to the update or repair operation.
                in selectedCandidate, // Pass selectedCandidate by read-only reference to ApplyCandidate.
                problem); // Pass the problem definition to the update or repair operation.

            constructionSteps++; // Advance the construction steps after processing the current value.
        } // Return to the condition before attempting another pass.

        return new GraspConstructionResult<TSolution>( // Package this path's result using GraspConstructionResult<TSolution>.
            solution, // Pass the solution representation to GraspConstructionResult<TSolution>.
            constructionSteps, // Supply constructionSteps as input 2 to GraspConstructionResult<TSolution>.
            scoreEvaluations); // Supply scoreEvaluations as input 3 to GraspConstructionResult<TSolution>.
    } // End Construct after resolving its result or failure path.

    private static bool IsBetter( // Expose the result of is better through the bool contract.
        double left, // Receive the left through the double contract.
        double right, // Receive the right through the double contract.
        GraspGreedyScoreSense sense) => // Use the objective direction supplied by the caller.
        sense switch // Produce the result of IsBetter from this expression.
        { // Choose an outcome according to the incoming mode or category.
            GraspGreedyScoreSense.Minimize => left < right, // Supply the result associated with this explicit selector value.
            GraspGreedyScoreSense.Maximize => left > right, // Supply the result associated with this explicit selector value.
            _ => throw new ArgumentOutOfRangeException(nameof(sense)) // Use this fallback for modes that have no more specific branch.
        }; // Expose the result of is better through the bool contract.

    private static double ComputeThreshold( // Calculate the threshold from the supplied inputs.
        double best, // Use the best solution retained so far supplied by the caller.
        double worst, // Receive the worst through the double contract.
        double alpha, // Receive the alpha through the double contract.
        GraspGreedyScoreSense sense) => // Use the objective direction supplied by the caller.
        sense switch // Produce the result of ComputeThreshold from this expression.
        { // Choose an outcome according to the incoming mode or category.
            GraspGreedyScoreSense.Minimize => // Resolve the result for this explicit selection case.
                best + alpha * (worst - best), // Include the best solution retained so far as an additive contribution.
            GraspGreedyScoreSense.Maximize => // Resolve the result for this explicit selection case.
                best - alpha * (best - worst), // Select the case or result associated with the current selector value.
            _ => throw new ArgumentOutOfRangeException(nameof(sense)) // Use this fallback for modes that have no more specific branch.
        }; // Expose the result of compute threshold through the double contract.

    private static bool Qualifies( // Expose the result of qualifies through the bool contract.
        double score, // Receive the score through the double contract.
        double threshold, // Use the decision threshold supplied by the caller.
        GraspGreedyScoreSense sense) => // Use the objective direction supplied by the caller.
        sense switch // Produce the result of Qualifies from this expression.
        { // Choose an outcome according to the incoming mode or category.
            GraspGreedyScoreSense.Minimize => score <= threshold, // Supply the result associated with this explicit selector value.
            GraspGreedyScoreSense.Maximize => score >= threshold, // Supply the result associated with this explicit selector value.
            _ => throw new ArgumentOutOfRangeException(nameof(sense)) // Use this fallback for modes that have no more specific branch.
        }; // Expose the result of qualifies through the bool contract.
} // End the scope of the members that make up CanonicalGraspConstructionProcedure.
