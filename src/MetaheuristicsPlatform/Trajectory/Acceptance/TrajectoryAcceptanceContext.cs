using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Trajectory.Acceptance; // Keep the following types in the MetaheuristicsPlatform.Trajectory.Acceptance namespace.

/// <summary>Supplies the objective values and iteration used to decide trajectory acceptance.</summary>
/// <param name="Sense">Direction used to compare objective values.</param>
/// <param name="Iteration">Iteration index recorded at the checkpoint.</param>
/// <param name="CurrentObjective">Objective of the current search state.</param>
/// <param name="CandidateObjective">Objective of the proposed candidate.</param>
/// <param name="BestObjective">Best objective observed by the run at this checkpoint.</param>
public readonly record struct TrajectoryAcceptanceContext( // Keep the supplied values together in the TrajectoryAcceptanceContext record.
    OptimizationSense Sense, // Direction used to compare objective values.
    long Iteration, // Iteration index recorded at the checkpoint.
    double CurrentObjective, // Objective of the current search state.
    double CandidateObjective, // Objective of the proposed candidate.
    double BestObjective) // Best objective observed by the run at this checkpoint.
{ // Keep the implementation and owned state for TrajectoryAcceptanceContext within this type.
    /// <summary>Classification of the candidate objective relative to the current objective.</summary>
    public TrajectoryTransitionQuality Quality => // Expose the quality through this member.
        TrajectoryObjectiveComparison.Classify( // Resolve the value returned as the quality.
            Sense, // Supply Sense as input 1 to Classify.
            CandidateObjective, // Supply CandidateObjective as input 2 to Classify.
            CurrentObjective); // Supply CurrentObjective as input 3 to Classify.
} // End the scope of the members that make up TrajectoryAcceptanceContext.