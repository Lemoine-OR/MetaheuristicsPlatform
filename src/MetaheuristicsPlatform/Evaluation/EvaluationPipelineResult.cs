namespace MetaheuristicsPlatform.Evaluation; // Keep the following types in the MetaheuristicsPlatform.Evaluation namespace.

/// <summary>
/// Allocation-free summary of one pipeline evaluation.
/// </summary>
public readonly record struct EvaluationPipelineResult<TSolution>( // Keep the supplied values together in the EvaluationPipelineResult record.
    double Fitness, // Receive the fitness through the double contract.
    TSolution Solution, // Receive the solution through the TSolution contract.
    bool WasRepaired, // Receive the was repaired through the bool contract.
    bool WasImproved, // Receive the was improved through the bool contract.
    bool FeedbackApplied); // Receive the feedback applied through the bool contract.