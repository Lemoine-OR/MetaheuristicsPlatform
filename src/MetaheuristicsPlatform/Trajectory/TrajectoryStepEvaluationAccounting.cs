using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Trajectory; // Keep the following types in the MetaheuristicsPlatform.Trajectory namespace.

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
public static class TrajectoryStepEvaluationAccounting // Keep the state and operations for TrajectoryStepEvaluationAccounting together.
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
    { // Prepare the local state needed to produce the result of RegisterVisitedStep.
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.

        long evaluationIndex = // Record the evaluation index for later lookup or update.
            context.RegisterExternalProbeEvaluation(step.CandidateObjective, step); // Use the result of RegisterExternalProbeEvaluation as the evaluation index for subsequent work.

        if (step.Accepted && context.WouldImprove(step.CandidateObjective)) // Require all the stated predicates before taking this branch.
        { // Keep the work that depends on this condition within the guarded path.
            TSolution snapshot = solutionCloner.Clone(currentSolution); // Keep the snapshot local to the operation that uses it below.

            context.PromoteOwnedExternalProbeSnapshot( // Perform the promote owned external probe snapshot operation before continuing with this path.
                snapshot, // Supply snapshot as input 1 to PromoteOwnedExternalProbeSnapshot.
                step.CandidateObjective, // Use step's candidate objective as an input to PromoteOwnedExternalProbeSnapshot.
                evaluationIndex, // Use the current evaluation index for PromoteOwnedExternalProbeSnapshot.
                step); // Pass the size of the proposed update to PromoteOwnedExternalProbeSnapshot.
        } // Rejoin the enclosing operation after handling this condition.

        return evaluationIndex; // Pass the resulting evaluation index back to the caller.
    } // End RegisterVisitedStep after resolving its result or failure path.
} // End the scope of the members that make up TrajectoryStepEvaluationAccounting.