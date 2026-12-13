namespace MetaheuristicsPlatform.Algorithms.AdaptiveLargeNeighborhoodSearch;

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
public readonly record struct AdaptiveLargeNeighborhoodSearchState(
    int IterationsCompleted,
    int Segment,
    int IterationInSegment,
    double CurrentObjective,
    double BestObjective,
    double LastCandidateObjective,
    string? DestroyOperatorId,
    string? RepairOperatorId,
    double DestroyOperatorWeight,
    double RepairOperatorWeight,
    double LastReward,
    bool LastCandidateAccepted,
    bool LastCandidateNovel,
    long DestroyInvocations,
    long RepairInvocations,
    long AcceptedCandidates,
    long RejectedCandidates,
    long SegmentWeightUpdates);
