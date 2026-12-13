using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Stopping;

/// <summary>Stops after a maximum number of completed iterations without strict best-so-far improvement.</summary>
public sealed class MaxIterationsWithoutImprovementStoppingCriterion : IStoppingCriterion
{ // Keep the implementation and owned state for MaxIterationsWithoutImprovementStoppingCriterion within this type.
    /// <summary>Creates a criterion with a fixed limit for the run.</summary>
    /// <param name="maxIterationsWithoutImprovement">Positive number of completed iterations to allow since the last strict improvement.</param>
    /// <exception cref="ArgumentOutOfRangeException">The iteration allowance is zero or negative.</exception>
    public MaxIterationsWithoutImprovementStoppingCriterion(long maxIterationsWithoutImprovement) // Creates a criterion with a fixed limit for the run.
    { // Establish the initial state of MaxIterationsWithoutImprovementStoppingCriterion.
        if (maxIterationsWithoutImprovement <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(maxIterationsWithoutImprovement));
        } // Continue into the operation only when the guard permits it.

        MaxIterationsWithoutImprovement = maxIterationsWithoutImprovement;
    } // Complete MaxIterationsWithoutImprovementStoppingCriterion construction after its initialization steps.

    /// <summary>Gets the inclusive iteration allowance since the last strict improvement.</summary>
    public long MaxIterationsWithoutImprovement { get; } // Gets the inclusive iteration allowance since the last strict improvement.

    /// <summary>Gets the criterion name reported in stopping decisions.</summary>
    public string Name => "MaxIterationsWithoutImprovement"; // Gets the criterion name reported in stopping decisions.

    /// <summary>Stops when a best solution exists and the iteration count since its last strict improvement reaches the limit.</summary>
    /// <param name="state">Run state at the current stopping checkpoint.</param>
    /// <param name="sense">Optimization direction. The state already records strict improvement using the current objective sense.</param>
    /// <returns>A stop decision when the limit is reached, otherwise a continue decision.</returns>
    public StoppingDecision Evaluate(in OptimizationState state, OptimizationSense sense) // Stops when a best solution exists and the iteration count since its last strict improvement reaches the limit.
    { // Keep the evaluation state and temporary results scoped to this call.
        if (!state.HasBestSolution)
        {
            return StoppingDecision.Continue(Name);
        }

        long stagnantIterations = state.Iteration - state.LastImprovementIteration;
        return stagnantIterations >= MaxIterationsWithoutImprovement // Choose the caller-visible result according to the condition below.
            ? StoppingDecision.Stop(
                Name,
                $"No strict improvement for {stagnantIterations} completed iterations.")
            : StoppingDecision.Continue(Name);
    } // Finish this evaluation path before returning control to the caller.
} // End the scope of the members that make up MaxIterationsWithoutImprovementStoppingCriterion.