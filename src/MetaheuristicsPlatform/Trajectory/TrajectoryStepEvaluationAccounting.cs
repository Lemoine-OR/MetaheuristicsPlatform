using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Trajectory;

/// <summary>
/// Registers an already evaluated trajectory candidate while distinguishing a probe
/// from an accepted/visited state.
/// </summary>
/// <remarks>
/// Every candidate consumes the common evaluation budget. Only an accepted visited
/// candidate may promote the best-so-far snapshot. This distinction is required by
/// classical Great Deluge because its absolute water level can reject a candidate
/// even when that candidate improves the current state.
/// </remarks>
public static class TrajectoryStepEvaluationAccounting
{ // Keep the implementation and owned state for TrajectoryStepEvaluationAccounting within this type.
    /// <summary>Registers an evaluated step and its objective with the run accounting.</summary>
    /// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
    /// <param name="context">Search state used by this operation.</param>
    /// <param name="solutionCloner">The policy for copying candidate solutions.</param>
    /// <param name="currentSolution">The incumbent solution before applying the candidate step.</param>
    /// <param name="step">The trajectory step being registered.</param>
    /// <returns>The evaluation index associated with this step.</returns>
    public static long RegisterVisitedStep<TSolution>( // Registers an evaluated step and its objective with the run accounting.
        OptimizationContext<TSolution> context, // Search state used by this operation.
        ISolutionCloner<TSolution> solutionCloner, // The policy for copying candidate solutions.
        in TSolution currentSolution, // The incumbent solution before applying the candidate step.
        in TrajectoryStepResult step) // The trajectory step being registered.
    {
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.

        long evaluationIndex =
            context.RegisterExternalProbeEvaluation(step.CandidateObjective, step);

        if (step.Accepted && context.WouldImprove(step.CandidateObjective))
        {
            TSolution snapshot = solutionCloner.Clone(currentSolution);

            context.PromoteOwnedExternalProbeSnapshot(
                snapshot,
                step.CandidateObjective,
                evaluationIndex,
                step); // Pass the size of the proposed update to PromoteOwnedExternalProbeSnapshot.
        }

        return evaluationIndex;
    }
} // End the scope of the members that make up TrajectoryStepEvaluationAccounting.