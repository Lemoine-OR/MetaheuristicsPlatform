namespace MetaheuristicsPlatform.Algorithms.Acceptance; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Acceptance namespace.

/// <summary>Captures observables reported at an algorithm checkpoint.</summary>
/// <param name="CurrentObjective">Objective of the current search state.</param>
/// <param name="BestObjective">Best objective observed by the run at this checkpoint.</param>
/// <param name="WaterLevel">Acceptance level currently used by Great Deluge.</param>
/// <param name="RainSpeed">Configured rate at which the acceptance level changes.</param>
/// <param name="AttemptedTransitions">Number of processed proposals recorded so far.</param>
/// <param name="AcceptedTransitions">Number of recorded proposals accepted by the policy.</param>
/// <param name="ImprovingTransitions">Number of proposals classified as improving.</param>
/// <param name="EqualTransitions">Number of proposals classified as equal.</param>
/// <param name="WorseningTransitions">Number of proposals classified as worsening.</param>
/// <param name="DeltaEvaluations">Number of evaluations attributed to the delta path.</param>
/// <param name="FullEvaluations">Number of evaluations attributed to the full evaluation path.</param>
/// <param name="ConsecutiveSamplingFailures">Number of successive neighborhood samples that supplied no move.</param>
public readonly record struct GreatDelugeState( // Keep the supplied values together in the GreatDelugeState record.
    double CurrentObjective, // Objective of the current search state.
    double BestObjective, // Best objective observed by the run at this checkpoint.
    double WaterLevel, // Acceptance level currently used by Great Deluge.
    double RainSpeed, // Configured rate at which the acceptance level changes.
    long AttemptedTransitions, // Number of processed proposals recorded so far.
    long AcceptedTransitions, // Number of recorded proposals accepted by the policy.
    long ImprovingTransitions, // Number of proposals classified as improving.
    long EqualTransitions, // Number of proposals classified as equal.
    long WorseningTransitions, // Number of proposals classified as worsening.
    long DeltaEvaluations, // Number of evaluations attributed to the delta path.
    long FullEvaluations, // Number of evaluations attributed to the full evaluation path.
    int ConsecutiveSamplingFailures); // Number of successive neighborhood samples that supplied no move.