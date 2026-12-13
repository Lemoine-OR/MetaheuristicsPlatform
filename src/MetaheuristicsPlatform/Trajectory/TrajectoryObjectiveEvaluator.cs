namespace MetaheuristicsPlatform.Trajectory; // Keep the following types in the MetaheuristicsPlatform.Trajectory namespace.

/// <summary>
/// Allocation-free-friendly objective delegate for trajectory algorithms.
/// </summary>
public delegate double TrajectoryObjectiveEvaluator<TSolution>( // Declare the input and result contract for TrajectoryObjectiveEvaluator callbacks.
    in TSolution solution); // Inspect the current solution without replacing the caller's value.