namespace MetaheuristicsPlatform.Trajectory; // Keep counters shared by local search engines with the trajectory contracts.

/// <summary>
/// Allocation-free trajectory counters.
/// </summary>
public struct TrajectoryStatisticsAccumulator // Store aggregate data in a value type so a run needs no separate statistics allocation.
{ // Keep all counters together with the method that updates them.
    /// <summary>Gets the number of step results recorded.</summary>
    public long Attempts { get; private set; } // Count step results that reached the accumulator.

    /// <summary>Gets the number of proposals retained by the acceptance policy.</summary>
    public long Accepted { get; private set; } // Count accepted proposals separately from physical solution changes.

    /// <summary>Gets the difference between recorded attempts and acceptances.</summary>
    public long Rejected => // Derive rejections from the existing counts.
        Attempts - Accepted; // Each recorded proposal contributes once to attempts and at most once to acceptances.

    /// <summary>Gets the number of proposals classified as improving.</summary>
    public long Improving { get; private set; } // Count improving proposals regardless of the recorded decision.

    /// <summary>Gets the number of proposals classified as equal.</summary>
    public long Equal { get; private set; } // Count equal proposals regardless of the recorded decision.

    /// <summary>Gets the number of proposals classified as worsening.</summary>
    public long Worsening { get; private set; } // Count worsening proposals even when accepted by a stochastic policy.

    /// <summary>Gets the number of proposals evaluated by the exact delta path.</summary>
    public long DeltaEvaluations { get; private set; } // Attribute a recorded evaluation to the exact delta path.

    /// <summary>Gets the number of proposals recorded without the delta-evaluation flag.</summary>
    public long FullEvaluations { get; private set; } // Attribute a result without the delta flag to full evaluation.

    /// <summary>Gets the number of step results reporting a move application.</summary>
    public long AppliedMoves { get; private set; } // Count proposals whose move operator actually applied the change.

    /// <summary>Gets the number of step results reporting an undo.</summary>
    public long UndoneMoves { get; private set; } // Count results whose operator reported a rollback.

    /// <summary>Gets the fraction of recorded proposals accepted, or zero when no proposal has been recorded.</summary>
    public double AcceptanceRatio => // Derive the acceptance ratio from the cumulative counters.
        Attempts == 0 // Avoid division before any result is recorded.
            ? 0.0 // Use zero as the empty-run convention.
            : (double)Accepted / // Promote accepted moves to floating point to preserve a fractional ratio.
              Attempts; // Use all recorded proposals as the denominator.

    /// <summary>Updates the trajectory counters from one completed proposal.</summary>
    /// <param name="result">The evaluation and mutation outcome returned by the trajectory executor.</param>
    /// <exception cref="ArgumentOutOfRangeException">The result contains an unsupported objective quality.</exception>
    /// <remarks>An unsupported quality may leave the attempt and acceptance counters incremented.</remarks>
    public void Record( // Process one completed step at a time.
        in TrajectoryStepResult result) // Read the immutable result by readonly reference.
    { // Update the orthogonal counters from the result's recorded flags.
        Attempts++; // Count the proposal once, independent of how it was evaluated.

        if (result.Accepted) // Check the actual decision rather than inferring it from objective quality.
        { // Only retained proposals contribute to the accepted count.
            Accepted++; // Advance the accepted count for this result.
        } // The attempted count already includes this proposal in either case.

        switch (result.Quality) // Use the quality recorded before any rollback.
        { // Assign each supported result to one objective-quality category.
            case TrajectoryTransitionQuality.Improving: // Handle proposals that improve the objective under the active sense.
                Improving++; // Attribute the attempt to the improving bucket.
                break; // Keep this attempt in a single bucket.

            case TrajectoryTransitionQuality.Equal: // Handle proposals that match the previous objective.
                Equal++; // Attribute the attempt to the equal bucket.
                break; // Finish classification without changing the acceptance count.

            case TrajectoryTransitionQuality.Worsening: // Handle proposals classified as an objective loss.
                Worsening++; // Attribute the attempt to the worsening bucket.
                break; // Finish recording the quality of this proposal.

            default: // Treat undefined enum values as malformed results.
                throw new ArgumentOutOfRangeException(); // Fail before counting evaluation and mutation flags for this result.
        } // Quality accounting is complete for supported labels.

        if (result.UsedDeltaEvaluation) // Check how the executor obtained the candidate objective.
        { // Record the exact-delta path when the flag is true.
            DeltaEvaluations++; // Count this proposal as a delta evaluation.
        } // The result contributes only to the delta bucket on this path.
        else // A result without the delta flag takes the alternate bucket.
        { // Record the full-evaluation path separately.
            FullEvaluations++; // Count this proposal as a full evaluation.
        } // Evaluation accounting is complete regardless of the decision.

        if (result.MoveApplied) // A move can have been applied even if it was later rejected.
        { // Count application based on the executor's explicit report.
            AppliedMoves++; // Include the physical application in its own counter.
        } // Leave the count alone for rejected proposals evaluated without mutation.

        if (result.MoveUndone) // Check whether the executor restored the pre-move solution.
        { // Separate rollback from application because one step may report both.
            UndoneMoves++; // Count the reported undo once.
        } // A retained move requires no rollback in the normal executor path.
    } // All counter updates for this recorded result are complete.
} // The accumulator retains counters and no individual step results.
