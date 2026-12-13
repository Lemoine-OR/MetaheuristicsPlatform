namespace MetaheuristicsPlatform.Evaluation.Instrumentation; // Keep the following types in the MetaheuristicsPlatform.Evaluation.Instrumentation namespace.

/// <summary>
/// Raw Stopwatch-tick timings for one completed pipeline evaluation.
/// </summary>
public readonly record struct EvaluationPipelineMeasurement( // Keep the supplied values together in the EvaluationPipelineMeasurement record.
    long DecodeTicks, // Receive the decode ticks through the long contract.
    long RepairTicks, // Receive the repair ticks through the long contract.
    long ImproveTicks, // Receive the improve ticks through the long contract.
    long EvaluateTicks, // Receive the evaluate ticks through the long contract.
    long FeedbackTicks, // Receive the feedback ticks through the long contract.
    long TotalTicks, // Receive the total ticks through the long contract.
    bool WasRepaired, // Receive the was repaired through the bool contract.
    bool WasImproved, // Receive the was improved through the bool contract.
    bool FeedbackApplied); // Receive the feedback applied through the bool contract.