using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Trajectory.Acceptance;

/// <summary>Supplies the objective values and iteration used to decide trajectory acceptance.</summary>
/// <param name="Sense">Direction used to compare objective values.</param>
/// <param name="Iteration">Iteration index recorded at the checkpoint.</param>
/// <param name="CurrentObjective">Objective of the current search state.</param>
/// <param name="CandidateObjective">Objective of the proposed candidate.</param>
/// <param name="BestObjective">Best objective observed by the run at this checkpoint.</param>
public readonly record struct TrajectoryAcceptanceContext(
    OptimizationSense Sense,
    long Iteration,
    double CurrentObjective,
    double CandidateObjective,
    double BestObjective)
{
    /// <summary>Classification of the candidate objective relative to the current objective.</summary>
    public TrajectoryTransitionQuality Quality =>
        TrajectoryObjectiveComparison.Classify(
            Sense,
            CandidateObjective,
            CurrentObjective);
}