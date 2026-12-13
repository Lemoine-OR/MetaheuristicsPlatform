namespace MetaheuristicsPlatform.Algorithms.SA; // Keep checkpoint state beside the optimizer that publishes it.

/// <summary>Captures the trajectory state exposed at simulated-annealing checkpoints.</summary>
/// <param name="CurrentObjective">Objective of the solution currently occupied, or NaN before initial evaluation.</param>
/// <param name="BestObjective">Best objective tracked by the optimization context.</param>
/// <param name="Temperature">Effective temperature at this checkpoint.</param>
/// <param name="TemperatureLevel">Zero-based index of the active level, equal to the number of completed levels.</param>
/// <param name="TransitionsInCurrentLevel">Processed transitions since the current level began.</param>
/// <param name="AttemptedTransitions">Total processed move proposals, excluding unsuccessful neighborhood samples.</param>
/// <param name="AcceptedTransitions">Total proposals that the acceptance policy retained.</param>
/// <param name="ImprovingTransitions">Total proposals classified as improving relative to the occupied point.</param>
/// <param name="EqualTransitions">Total proposals classified as equal to the occupied point.</param>
/// <param name="WorseningTransitions">Total proposals classified as worsening relative to the occupied point.</param>
/// <param name="DeltaEvaluations">Processed proposals evaluated using the exact delta path.</param>
/// <param name="FullEvaluations">Processed proposals evaluated using the full objective path.</param>
/// <param name="ConsecutiveSamplingFailures">Successive neighborhood samples that supplied no move.</param>
public readonly record struct SimulatedAnnealingState( // Represent each checkpoint as a readonly value that can be passed to observers.
    double CurrentObjective, // Track the objective of the point from which the next proposal is drawn.
    double BestObjective, // Keep the best encountered objective separate from the current point.
    double Temperature, // Expose the effective temperature used by the active level.
    long TemperatureLevel, // Count completed levels from the initial level at index zero.
    int TransitionsInCurrentLevel, // Report progress within the active level after any resets.
    long AttemptedTransitions, // Track move proposals that reached the transition executor.
    long AcceptedTransitions, // Count moves retained by the acceptance policy.
    long ImprovingTransitions, // Count proposals whose objective improves on the occupied state.
    long EqualTransitions, // Count proposals whose objective equals the occupied state's objective.
    long WorseningTransitions, // Count proposals whose objective degrades relative to the occupied state.
    long DeltaEvaluations, // Count proposals whose objective came from the exact delta evaluator.
    long FullEvaluations, // Count proposals evaluated through the problem objective.
    int ConsecutiveSamplingFailures) // Track failures since the most recent successfully sampled move.
{ // Keep derived checkpoint metrics alongside their source counters.
    /// <summary>Gets the fraction of processed proposals accepted so far, or zero before the first attempt.</summary>
    public double AcceptanceRatio => // Report the run-wide acceptance proportion.
        AttemptedTransitions == 0 // Avoid a zero denominator before the first proposal.
            ? 0.0 // Use zero for the empty-trajectory convention.
            : (double)AcceptedTransitions / // Perform floating-point division to preserve fractional rates.
              AttemptedTransitions; // Use processed proposals as the denominator, excluding sampling failures.
} // The value snapshot carries no mutable search state.
