using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Stopping; // Keep the following types in the MetaheuristicsPlatform.Stopping namespace.

/// <summary>Stops after a maximum number of completed iterations.</summary>
public sealed class MaxIterationsStoppingCriterion : IStoppingCriterion // Provide the IStoppingCriterion contract through MaxIterationsStoppingCriterion.
{ // Keep the implementation and owned state for MaxIterationsStoppingCriterion within this type.
    /// <summary>Creates a criterion with a fixed limit for the run.</summary>
    /// <param name="maxIterations">Positive number of completed iterations to allow.</param>
    /// <exception cref="ArgumentOutOfRangeException">The iteration limit is zero or negative.</exception>
    public MaxIterationsStoppingCriterion(long maxIterations) // Creates a criterion with a fixed limit for the run.
    { // Establish the initial state of MaxIterationsStoppingCriterion.
        if (maxIterations <= 0) // Handle the case where the iteration limit has no positive value.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(maxIterations)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        MaxIterations = maxIterations; // Set the max iterations for later work on this path.
    } // Complete MaxIterationsStoppingCriterion construction after its initialization steps.

    /// <summary>Gets the inclusive iteration limit.</summary>
    public long MaxIterations { get; } // Gets the inclusive iteration limit.

    /// <summary>Gets the criterion name reported in stopping decisions.</summary>
    public string Name => "MaxIterations"; // Gets the criterion name reported in stopping decisions.

    /// <summary>Stops when the completed iteration count reaches the limit.</summary>
    /// <param name="state">Run state at the current stopping checkpoint.</param>
    /// <param name="sense">Optimization direction. No objective comparison is needed.</param>
    /// <returns>A stop decision when the limit is reached, otherwise a continue decision.</returns>
    public StoppingDecision Evaluate(in OptimizationState state, OptimizationSense sense) => // Stops when the completed iteration count reaches the limit.
        state.Iteration >= MaxIterations // Produce the result of Evaluate from this expression.
            ? StoppingDecision.Stop(Name, $"Maximum number of iterations ({MaxIterations}) reached.") // Use this value when the preceding condition holds.
            : StoppingDecision.Continue(Name); // Use this alternative when the preceding condition fails.
} // End the scope of the members that make up MaxIterationsStoppingCriterion.