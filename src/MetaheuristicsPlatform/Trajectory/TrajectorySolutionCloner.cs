namespace MetaheuristicsPlatform.Trajectory; // Keep the following types in the MetaheuristicsPlatform.Trajectory namespace.

/// <summary>
/// Clone/snapshot delegate used by the non-reversible fallback executor.
/// </summary>
public delegate TSolution TrajectorySolutionCloner<TSolution>( // Declare the input and result contract for TrajectorySolutionCloner callbacks.
    in TSolution solution); // Inspect the current solution without replacing the caller's value.