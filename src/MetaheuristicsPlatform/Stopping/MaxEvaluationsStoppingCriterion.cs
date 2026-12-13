using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Stopping; // Keep the following types in the MetaheuristicsPlatform.Stopping namespace.

/// <summary>Stops after a maximum number of objective evaluations.</summary>
public sealed class MaxEvaluationsStoppingCriterion : IStoppingCriterion // Provide the IStoppingCriterion contract through MaxEvaluationsStoppingCriterion.
{ // Keep the implementation and owned state for MaxEvaluationsStoppingCriterion within this type.
    /// <summary>Creates a criterion with a fixed limit for the run.</summary>
    /// <param name="maxEvaluations">Positive number of objective evaluations to allow.</param>
    /// <exception cref="ArgumentOutOfRangeException">The evaluation limit is zero or negative.</exception>
    public MaxEvaluationsStoppingCriterion(long maxEvaluations) // Creates a criterion with a fixed limit for the run.
    { // Establish the initial state of MaxEvaluationsStoppingCriterion.
        if (maxEvaluations <= 0) // Handle the case where the evaluation limit has no positive value.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(maxEvaluations)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        MaxEvaluations = maxEvaluations; // Set the max evaluations for later work on this path.
    } // Complete MaxEvaluationsStoppingCriterion construction after its initialization steps.

    /// <summary>Gets the inclusive evaluation limit.</summary>
    public long MaxEvaluations { get; } // Gets the inclusive evaluation limit.

    /// <summary>Gets the criterion name reported in stopping decisions.</summary>
    public string Name => "MaxEvaluations"; // Gets the criterion name reported in stopping decisions.

    /// <summary>Stops when the recorded evaluation count reaches the limit.</summary>
    /// <param name="state">Run state at the current stopping checkpoint.</param>
    /// <param name="sense">Optimization direction. No objective comparison is needed.</param>
    /// <returns>A stop decision when the limit is reached, otherwise a continue decision.</returns>
    public StoppingDecision Evaluate(in OptimizationState state, OptimizationSense sense) => // Stops when the recorded evaluation count reaches the limit.
        EvaluateEvaluations(state.Evaluations); // Produce the result of Evaluate from this expression.

    internal StoppingDecision EvaluateEvaluations(long evaluations) => // Expose the result of evaluate evaluations through the StoppingDecision contract.
        evaluations >= MaxEvaluations // Produce the result of EvaluateEvaluations from this expression.
            ? StoppingDecision.Stop(Name, $"Maximum number of evaluations ({MaxEvaluations}) reached.") // Use this value when the preceding condition holds.
            : StoppingDecision.Continue(Name); // Use this alternative when the preceding condition fails.
} // End the scope of the members that make up MaxEvaluationsStoppingCriterion.