namespace MetaheuristicsPlatform.Trajectory; // Share the step result with trajectory executors, policies, and statistics consumers.

/// <summary>Captures the evaluation, acceptance, and mutation outcome of one trajectory proposal.</summary>
/// <param name="Accepted">Whether the acceptance policy retained the proposed solution.</param>
/// <param name="UsedDeltaEvaluation">Whether the candidate objective came from the exact move evaluator.</param>
/// <param name="MoveApplied">Whether the move was applied during the step.</param>
/// <param name="MoveUndone">Whether the applied move was reversed during the step.</param>
/// <param name="PreviousObjective">Objective of the solution before trying the move.</param>
/// <param name="CandidateObjective">Objective evaluated for the proposed solution.</param>
/// <param name="ResultingObjective">Objective of the occupied solution when the step ends.</param>
/// <param name="Quality">Classification of the candidate objective against the previous objective.</param>
public readonly record struct TrajectoryStepResult( // Pass one immutable value describing what happened during the proposal.
    bool Accepted, // Distinguish acceptance from mutation performed during evaluation.
    bool UsedDeltaEvaluation, // Record the path used to obtain the candidate objective.
    bool MoveApplied, // Distinguish proposals that required temporary or final mutation.
    bool MoveUndone, // Expose whether an applied change had to be rolled back.
    double PreviousObjective, // Retain the objective before trying the proposal.
    double CandidateObjective, // Retain the candidate objective even if the move was rejected.
    double ResultingObjective, // Carry the objective that matches the occupied solution after the decision.
    TrajectoryTransitionQuality Quality) // Record the quality classification independently of acceptance.
{ // Derive labels from the stored classification so consumers never recompute the comparison.
    /// <summary>Gets whether the proposed objective was classified as improving.</summary>
    public bool WasImproving => // Offer a convenience check for proposals classified as improving.
        Quality == // Use the recorded quality rather than the resulting objective.
        TrajectoryTransitionQuality.Improving; // Match the improving label selected by the executor.

    /// <summary>Gets whether the proposed objective was classified as equal.</summary>
    public bool WasEqual => // Offer a convenience check for equal-objective proposals.
        Quality == // Read the classification recorded when the candidate was evaluated.
        TrajectoryTransitionQuality.Equal; // Match the explicit equal label.

    /// <summary>Gets whether the proposed objective was classified as worsening.</summary>
    public bool WasWorsening => // Offer a convenience check for proposals classified as worsening.
        Quality == // Use the stored quality even when a worsening proposal was accepted.
        TrajectoryTransitionQuality.Worsening; // Match the worsening label used by the acceptance policy.
} // The result stores values and no reference to the mutable solution.
