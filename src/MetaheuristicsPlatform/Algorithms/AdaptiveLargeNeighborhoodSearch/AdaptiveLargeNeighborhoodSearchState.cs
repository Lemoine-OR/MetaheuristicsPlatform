namespace MetaheuristicsPlatform.Algorithms.AdaptiveLargeNeighborhoodSearch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.AdaptiveLargeNeighborhoodSearch namespace.

/// <summary>Captures observables reported at an algorithm checkpoint.</summary>
/// <param name="IterationsCompleted">Number of completed iterations.</param>
/// <param name="Segment">Current adaptation segment index.</param>
/// <param name="IterationInSegment">Position of the current iteration within its adaptation segment.</param>
/// <param name="CurrentObjective">Objective of the current search state.</param>
/// <param name="BestObjective">Best objective observed by the run at this checkpoint.</param>
/// <param name="LastCandidateObjective">Objective of the most recently evaluated candidate.</param>
/// <param name="DestroyOperatorId">Identifier of the destroy operator used for the last proposal, when available.</param>
/// <param name="RepairOperatorId">Identifier of the repair operator used for the last proposal, when available.</param>
/// <param name="DestroyOperatorWeight">Recorded selection weight of the last destroy operator.</param>
/// <param name="RepairOperatorWeight">Recorded selection weight of the last repair operator.</param>
/// <param name="LastReward">Reward recorded for the most recent proposal.</param>
/// <param name="LastCandidateAccepted">Whether the most recently evaluated candidate was accepted.</param>
/// <param name="LastCandidateNovel">Whether the most recent candidate was counted as novel.</param>
/// <param name="DestroyInvocations">Number of destroy operations invoked.</param>
/// <param name="RepairInvocations">Number of repair operations invoked.</param>
/// <param name="AcceptedCandidates">Number of candidates recorded as accepted.</param>
/// <param name="RejectedCandidates">Number of candidates recorded as rejected.</param>
/// <param name="SegmentWeightUpdates">Number of segment-level weight updates.</param>
public readonly record struct AdaptiveLargeNeighborhoodSearchState( // Keep the supplied values together in the AdaptiveLargeNeighborhoodSearchState record.
    int IterationsCompleted, // Number of completed iterations.
    int Segment, // Current adaptation segment index.
    int IterationInSegment, // Position of the current iteration within its adaptation segment.
    double CurrentObjective, // Objective of the current search state.
    double BestObjective, // Best objective observed by the run at this checkpoint.
    double LastCandidateObjective, // Objective of the most recently evaluated candidate.
    string? DestroyOperatorId, // Identifier of the destroy operator used for the last proposal, when available.
    string? RepairOperatorId, // Identifier of the repair operator used for the last proposal, when available.
    double DestroyOperatorWeight, // Recorded selection weight of the last destroy operator.
    double RepairOperatorWeight, // Recorded selection weight of the last repair operator.
    double LastReward, // Reward recorded for the most recent proposal.
    bool LastCandidateAccepted, // Whether the most recently evaluated candidate was accepted.
    bool LastCandidateNovel, // Whether the most recent candidate was counted as novel.
    long DestroyInvocations, // Number of destroy operations invoked.
    long RepairInvocations, // Number of repair operations invoked.
    long AcceptedCandidates, // Number of candidates recorded as accepted.
    long RejectedCandidates, // Number of candidates recorded as rejected.
    long SegmentWeightUpdates); // Number of segment-level weight updates.
