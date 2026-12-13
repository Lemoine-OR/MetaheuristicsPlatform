namespace MetaheuristicsPlatform.Algorithms.IteratedGreedy; // Keep the following types in the MetaheuristicsPlatform.Algorithms.IteratedGreedy namespace.

/// <summary>Captures observables reported at an algorithm checkpoint.</summary>
/// <param name="IterationsCompleted">Number of completed iterations.</param>
/// <param name="CurrentObjective">Objective of the current search state.</param>
/// <param name="BestObjective">Best objective observed by the run at this checkpoint.</param>
/// <param name="LastCandidateObjective">Objective of the most recently evaluated candidate.</param>
/// <param name="DestructionSize">Number of elements configured for destruction at the checkpoint.</param>
/// <param name="AcceptedCandidates">Number of candidates recorded as accepted.</param>
/// <param name="RejectedCandidates">Number of candidates recorded as rejected.</param>
/// <param name="LocalSearchInvocations">Number of local search invocations.</param>
/// <param name="AcceptedLocalSearchMoves">Number of moves reported as accepted by local search.</param>
public readonly record struct IteratedGreedyState( // Keep the supplied values together in the IteratedGreedyState record.
    int IterationsCompleted, // Number of completed iterations.
    double CurrentObjective, // Objective of the current search state.
    double BestObjective, // Best objective observed by the run at this checkpoint.
    double LastCandidateObjective, // Objective of the most recently evaluated candidate.
    int DestructionSize, // Number of elements configured for destruction at the checkpoint.
    long AcceptedCandidates, // Number of candidates recorded as accepted.
    long RejectedCandidates, // Number of candidates recorded as rejected.
    long LocalSearchInvocations, // Number of local search invocations.
    long AcceptedLocalSearchMoves); // Number of moves reported as accepted by local search.
