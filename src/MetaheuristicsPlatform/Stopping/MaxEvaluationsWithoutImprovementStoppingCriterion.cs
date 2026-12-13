using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Stopping; // Keep the following types in the MetaheuristicsPlatform.Stopping namespace.

/// <summary>Stops after a maximum number of objective evaluations without strict best-so-far improvement.</summary>
public sealed class MaxEvaluationsWithoutImprovementStoppingCriterion : IStoppingCriterion // Provide the IStoppingCriterion contract through MaxEvaluationsWithoutImprovementStoppingCriterion.
{ // Keep the implementation and owned state for MaxEvaluationsWithoutImprovementStoppingCriterion within this type.
    /// <summary>Creates a criterion with a fixed limit for the run.</summary>
    /// <param name="maxEvaluationsWithoutImprovement">Positive number of evaluations to allow since the last strict improvement.</param>
    /// <exception cref="ArgumentOutOfRangeException">The evaluation allowance is zero or negative.</exception>
    public MaxEvaluationsWithoutImprovementStoppingCriterion(long maxEvaluationsWithoutImprovement) // Creates a criterion with a fixed limit for the run.
    { // Establish the initial state of MaxEvaluationsWithoutImprovementStoppingCriterion.
        if (maxEvaluationsWithoutImprovement <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(maxEvaluationsWithoutImprovement)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        MaxEvaluationsWithoutImprovement = maxEvaluationsWithoutImprovement; // Set the max evaluations without improvement for later work on this path.
    } // Complete MaxEvaluationsWithoutImprovementStoppingCriterion construction after its initialization steps.

    /// <summary>Gets the inclusive evaluation allowance since the last strict improvement.</summary>
    public long MaxEvaluationsWithoutImprovement { get; } // Gets the inclusive evaluation allowance since the last strict improvement.

    /// <summary>Gets the criterion name reported in stopping decisions.</summary>
    public string Name => "MaxEvaluationsWithoutImprovement"; // Gets the criterion name reported in stopping decisions.

    /// <summary>Stops when a best solution exists and the evaluation count since its last strict improvement reaches the limit.</summary>
    /// <param name="state">Run state at the current stopping checkpoint.</param>
    /// <param name="sense">Optimization direction. The state already records strict improvement using the current objective sense.</param>
    /// <returns>A stop decision when the limit is reached, otherwise a continue decision.</returns>
    public StoppingDecision Evaluate(in OptimizationState state, OptimizationSense sense) // Stops when a best solution exists and the evaluation count since its last strict improvement reaches the limit.
    { // Keep the evaluation state and temporary results scoped to this call.
        if (!state.HasBestSolution) // Handle the case rejected by the predicate.
        { // Resolve this case immediately instead of running the rest of the operation.
            return StoppingDecision.Continue(Name); // Return the result produced by Continue directly to the caller.
        } // Continue into the remaining work only when this early-return condition does not hold.

        long stagnantEvaluations = state.Evaluations - state.LastImprovementEvaluation; // Keep the stagnant evaluations local to the operation that uses it below.
        return stagnantEvaluations >= MaxEvaluationsWithoutImprovement // Choose the caller-visible result according to the condition below.
            ? StoppingDecision.Stop( // Use this value when the preceding condition holds.
                Name, // Supply Name as input 1 to Stop.
                $"No strict improvement for {stagnantEvaluations} objective evaluations.") // Supply the final input to Stop before using its outcome.
            : StoppingDecision.Continue(Name); // Use this alternative when the preceding condition fails.
    } // Finish this evaluation path before returning control to the caller.
} // End the scope of the members that make up MaxEvaluationsWithoutImprovementStoppingCriterion.