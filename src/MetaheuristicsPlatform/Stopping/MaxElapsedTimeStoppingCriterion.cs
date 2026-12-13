using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Stopping; // Keep the following types in the MetaheuristicsPlatform.Stopping namespace.

/// <summary>Stops after a maximum elapsed wall-clock duration.</summary>
public sealed class MaxElapsedTimeStoppingCriterion : IStoppingCriterion // Provide the IStoppingCriterion contract through MaxElapsedTimeStoppingCriterion.
{ // Keep the implementation and owned state for MaxElapsedTimeStoppingCriterion within this type.
    /// <summary>Creates a criterion with a fixed limit for the run.</summary>
    /// <param name="maxElapsed">Positive wall-clock duration to allow.</param>
    /// <exception cref="ArgumentOutOfRangeException">The duration is zero or negative.</exception>
    public MaxElapsedTimeStoppingCriterion(TimeSpan maxElapsed) // Creates a criterion with a fixed limit for the run.
    { // Establish the initial state of MaxElapsedTimeStoppingCriterion.
        if (maxElapsed <= TimeSpan.Zero) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(maxElapsed)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        MaxElapsed = maxElapsed; // Set the max elapsed for later work on this path.
    } // Complete MaxElapsedTimeStoppingCriterion construction after its initialization steps.

    /// <summary>Gets the inclusive elapsed-time limit.</summary>
    public TimeSpan MaxElapsed { get; } // Gets the inclusive elapsed-time limit.

    /// <summary>Gets the criterion name reported in stopping decisions.</summary>
    public string Name => "MaxElapsedTime"; // Gets the criterion name reported in stopping decisions.

    /// <summary>Stops when the recorded elapsed time reaches the configured duration.</summary>
    /// <param name="state">Run state at the current stopping checkpoint.</param>
    /// <param name="sense">Optimization direction. No objective comparison is needed.</param>
    /// <returns>A stop decision when the limit is reached, otherwise a continue decision.</returns>
    public StoppingDecision Evaluate(in OptimizationState state, OptimizationSense sense) => // Stops when the recorded elapsed time reaches the configured duration.
        state.Elapsed >= MaxElapsed // Produce the result of Evaluate from this expression.
            ? StoppingDecision.Stop(Name, $"Maximum elapsed time ({MaxElapsed}) reached.") // Use this value when the preceding condition holds.
            : StoppingDecision.Continue(Name); // Use this alternative when the preceding condition fails.
} // End the scope of the members that make up MaxElapsedTimeStoppingCriterion.