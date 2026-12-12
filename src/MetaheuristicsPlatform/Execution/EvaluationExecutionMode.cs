namespace MetaheuristicsPlatform.Execution; // Keep this catalog contract with its consumers.

/// <summary>Execution mode for generic candidate evaluation workloads.</summary>
public enum EvaluationExecutionMode // Select a policy for scheduling independent evaluations.
{ // Keep the serialized values explicit for callers.
    /// <summary>Uses the evaluation policy to select sequential or parallel execution.</summary>
    Auto = 0, // Evaluate the workload before choosing a scheduling strategy.
    /// <summary>Runs evaluations sequentially.</summary>
    Sequential = 1, // Force the single-range path for a valid eligible workload.
    /// <summary>Requests parallel execution when the workload and problem permit it.</summary>
    Parallel = 2 // The capability and single-candidate guards still apply.
} // The values above describe the supported choices.
