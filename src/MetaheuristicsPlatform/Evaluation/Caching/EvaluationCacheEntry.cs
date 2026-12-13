namespace MetaheuristicsPlatform.Evaluation.Caching; // Keep the following types in the MetaheuristicsPlatform.Evaluation.Caching namespace.

/// <summary>
/// Complete cache-owned outcome of one problem evaluation.
/// </summary>
public readonly record struct EvaluationCacheEntry<TCandidate, TSolution>( // Keep the supplied values together in the EvaluationCacheEntry record.
    double Fitness, // Receive the fitness through the double contract.
    TSolution SolutionSnapshot, // Receive the solution snapshot through the TSolution contract.
    TCandidate CandidateSnapshot, // Receive the candidate snapshot through the TCandidate contract.
    bool HasCandidateSnapshot, // Receive the has candidate snapshot through the bool contract.
    bool WasRepaired, // Receive the was repaired through the bool contract.
    bool WasImproved, // Receive the was improved through the bool contract.
    bool FeedbackApplied); // Receive the feedback applied through the bool contract.