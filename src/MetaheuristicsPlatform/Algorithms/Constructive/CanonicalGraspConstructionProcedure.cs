using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Constructive;

/// <summary>
/// Canonical threshold-RCL GRASP construction with allocation-free two-pass candidate scans.
/// The first pass computes the score range; the second performs uniform reservoir sampling
/// over the restricted candidate list without materializing that list.
/// </summary>
public sealed class CanonicalGraspConstructionProcedure<
    TSolution,
    TCandidate,
    TEnumerator> : IGraspConstructionProcedure<TSolution>
    where TEnumerator : struct, IGraspCandidateEnumerator<TCandidate>
{ // Keep the implementation and owned state for CanonicalGraspConstructionProcedure within this type.
    private readonly IGraspConstructionModel<TSolution, TCandidate, TEnumerator> _model;

    /// <summary>Creates the canonical construction engine.</summary>
    public CanonicalGraspConstructionProcedure( // Creates the canonical construction engine.
        IGraspConstructionModel<TSolution, TCandidate, TEnumerator> model)
    { // Establish the initial state of CanonicalGraspConstructionProcedure.
        _model = model ?? throw new ArgumentNullException(nameof(model));

        if (!Enum.IsDefined(_model.GreedyScoreSense))
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(model),
                "The construction model exposes an invalid greedy-score sense.");
        } // Continue into the operation only when the guard permits it.
    } // Complete CanonicalGraspConstructionProcedure construction after its initialization steps.

    /// <inheritdoc />
    public GraspConstructionResult<TSolution> Construct(
        IOptimizationProblem<TSolution> problem, // Use the problem definition supplied by the caller.
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        double alpha,
        int maximumConstructionSteps,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the local state needed to produce the result of Construct.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (!double.IsFinite(alpha) || alpha < 0.0 || alpha > 1.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(alpha));
        } // Keep the validation failure inside the guard condition.

        if (maximumConstructionSteps <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(maximumConstructionSteps));
        } // Continue into the operation only when the guard permits it.

        TSolution solution = // Compute the solution representation once for the operations that follow.
            _model.CreateInitialSolution(problem, random); // Compute the solution representation using the operation and inputs below.

        int constructionSteps = 0;
        long scoreEvaluations = 0;

        while (!_model.IsComplete(in solution, problem))
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            if (constructionSteps >= maximumConstructionSteps)
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "GRASP construction exceeded MaximumConstructionSteps before reaching a complete solution.");
            } // Continue into the operation only when the guard permits it.

            TEnumerator rangeEnumerator =
                _model.GetCandidateEnumerator(in solution, problem);

            bool found = false;
            double best = 0.0; // Initialize the best solution retained so far before accumulating contributions.
            double worst = 0.0;

            while (rangeEnumerator.MoveNext(out TCandidate candidate))
            { // Perform one pass while the loop condition still permits progress.
                cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

                double score =
                    _model.EvaluateGreedyScore( // Compute score from the inputs supplied in the following call.
                        in solution, // Supply the solution representation to the evaluation operation.
                        in candidate, // Supply the candidate solution to the evaluation operation.
                        problem); // Supply the problem definition to the evaluation operation.

                scoreEvaluations++;

                if (!double.IsFinite(score))
                { // Reject values that fail the numeric validity check before further arithmetic.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "GRASP greedy scores must be finite.");
                } // Keep the validation failure inside the guard condition.

                if (!found)
                {
                    found = true;
                    best = score; // Update the best solution retained so far for the current search step.
                    worst = score;
                    continue; // Leave this entry out of the remaining work for the current pass.
                }

                if (IsBetter(score, best, _model.GreedyScoreSense))
                { // Enter the replacement path only for a better objective under the configured sense.
                    best = score; // Update the best solution retained so far for the current search step.
                } // Keep the improvement update within the successful comparison branch.

                if (IsBetter(worst, score, _model.GreedyScoreSense))
                { // Enter the replacement path only for a better objective under the configured sense.
                    worst = score;
                } // Keep the improvement update within the successful comparison branch.
            } // Return to the condition before attempting another pass.

            if (!found)
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "GRASP construction is incomplete but the candidate list is empty.");
            } // Continue into the operation only when the guard permits it.

            double threshold = // Compute the decision threshold once for the operations that follow.
                ComputeThreshold( // Compute the decision threshold using the operation and inputs below.
                    best, // Pass the best solution retained so far to ComputeThreshold.
                    worst,
                    alpha,
                    _model.GreedyScoreSense);

            TEnumerator selectionEnumerator =
                _model.GetCandidateEnumerator(in solution, problem);

            bool selected = false;
            TCandidate selectedCandidate = default!;
            int restrictedCandidateCount = 0; // Track the restricted candidate count separately from the candidate data.

            while (selectionEnumerator.MoveNext(out TCandidate candidate))
            { // Perform one pass while the loop condition still permits progress.
                cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

                double score =
                    _model.EvaluateGreedyScore( // Compute score from the inputs supplied in the following call.
                        in solution, // Supply the solution representation to the evaluation operation.
                        in candidate, // Supply the candidate solution to the evaluation operation.
                        problem); // Supply the problem definition to the evaluation operation.

                scoreEvaluations++;

                if (!double.IsFinite(score))
                { // Reject values that fail the numeric validity check before further arithmetic.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "GRASP greedy scores must be finite.");
                } // Keep the validation failure inside the guard condition.

                if (!Qualifies(
                    score,
                    threshold, // Pass the decision threshold to Qualifies.
                    _model.GreedyScoreSense))
                {
                    continue; // Leave this entry out of the remaining work for the current pass.
                }

                restrictedCandidateCount++; // Advance the restricted candidate count before processing the next candidate.

                if (random.NextInt32(restrictedCandidateCount) == 0)
                { // Apply the case selected by the size of the inputs or current state.
                    selected = true;
                    selectedCandidate = candidate;
                } // Finish processing the size-dependent case.
            } // Return to the condition before attempting another pass.

            if (!selected)
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "GRASP restricted candidate list is unexpectedly empty.");
            } // Continue into the operation only when the guard permits it.

            _model.ApplyCandidate(
                ref solution, // Pass the solution representation to the update or repair operation.
                in selectedCandidate, // Pass selectedCandidate by read-only reference to ApplyCandidate.
                problem); // Pass the problem definition to the update or repair operation.

            constructionSteps++;
        } // Return to the condition before attempting another pass.

        return new GraspConstructionResult<TSolution>( // Package this path's result using GraspConstructionResult<TSolution>.
            solution, // Pass the solution representation to GraspConstructionResult<TSolution>.
            constructionSteps,
            scoreEvaluations);
    } // End Construct after resolving its result or failure path.

    private static bool IsBetter(
        double left,
        double right,
        GraspGreedyScoreSense sense) => // Use the objective direction supplied by the caller.
        sense switch
        { // Choose an outcome according to the incoming mode or category.
            GraspGreedyScoreSense.Minimize => left < right,
            GraspGreedyScoreSense.Maximize => left > right,
            _ => throw new ArgumentOutOfRangeException(nameof(sense)) // Use this fallback for modes that have no more specific branch.
        };

    private static double ComputeThreshold(
        double best, // Use the best solution retained so far supplied by the caller.
        double worst,
        double alpha,
        GraspGreedyScoreSense sense) => // Use the objective direction supplied by the caller.
        sense switch
        { // Choose an outcome according to the incoming mode or category.
            GraspGreedyScoreSense.Minimize =>
                best + alpha * (worst - best), // Include the best solution retained so far as an additive contribution.
            GraspGreedyScoreSense.Maximize =>
                best - alpha * (best - worst),
            _ => throw new ArgumentOutOfRangeException(nameof(sense)) // Use this fallback for modes that have no more specific branch.
        };

    private static bool Qualifies(
        double score,
        double threshold, // Use the decision threshold supplied by the caller.
        GraspGreedyScoreSense sense) => // Use the objective direction supplied by the caller.
        sense switch
        { // Choose an outcome according to the incoming mode or category.
            GraspGreedyScoreSense.Minimize => score <= threshold,
            GraspGreedyScoreSense.Maximize => score >= threshold,
            _ => throw new ArgumentOutOfRangeException(nameof(sense)) // Use this fallback for modes that have no more specific branch.
        };
} // End the scope of the members that make up CanonicalGraspConstructionProcedure.
