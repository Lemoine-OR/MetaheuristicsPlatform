namespace MetaheuristicsPlatform.Algorithms.Acceptance; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Acceptance namespace.

/// <summary>Captures observables reported at an algorithm checkpoint.</summary>
/// <param name="CurrentObjective">Objective of the current search state.</param>
/// <param name="BestObjective">Best objective observed by the run at this checkpoint.</param>
/// <param name="HistoryReference">Objective retrieved from the current slot of the acceptance history.</param>
/// <param name="HistoryLength">Number of objective slots maintained by the acceptance history.</param>
/// <param name="HistoryIndex">Current slot index in the acceptance history.</param>
/// <param name="AttemptedTransitions">Number of processed proposals recorded so far.</param>
/// <param name="AcceptedTransitions">Number of recorded proposals accepted by the policy.</param>
/// <param name="ImprovingTransitions">Number of proposals classified as improving.</param>
/// <param name="EqualTransitions">Number of proposals classified as equal.</param>
/// <param name="WorseningTransitions">Number of proposals classified as worsening.</param>
/// <param name="DeltaEvaluations">Number of evaluations attributed to the delta path.</param>
/// <param name="FullEvaluations">Number of evaluations attributed to the full evaluation path.</param>
/// <param name="ConsecutiveSamplingFailures">Number of successive neighborhood samples that supplied no move.</param>
public readonly record struct LateAcceptanceState( // Keep the supplied values together in the LateAcceptanceState record.
    double CurrentObjective, // Objective of the current search state.
    double BestObjective, // Best objective observed by the run at this checkpoint.
    double HistoryReference, // Objective retrieved from the current slot of the acceptance history.
    int HistoryLength, // Number of objective slots maintained by the acceptance history.
    int HistoryIndex, // Current slot index in the acceptance history.
    long AttemptedTransitions, // Number of processed proposals recorded so far.
    long AcceptedTransitions, // Number of recorded proposals accepted by the policy.
    long ImprovingTransitions, // Number of proposals classified as improving.
    long EqualTransitions, // Number of proposals classified as equal.
    long WorseningTransitions, // Number of proposals classified as worsening.
    long DeltaEvaluations, // Number of evaluations attributed to the delta path.
    long FullEvaluations, // Number of evaluations attributed to the full evaluation path.
    int ConsecutiveSamplingFailures); // Number of successive neighborhood samples that supplied no move.
