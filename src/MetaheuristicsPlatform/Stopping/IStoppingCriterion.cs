using MetaheuristicsPlatform.Core; // Read the common optimization state at each stopping checkpoint.

namespace MetaheuristicsPlatform.Stopping; // Group the contract with the platform's stopping policies.

/// <summary>
/// Common contract for generic and algorithm-specific stopping criteria.
/// </summary>
public interface IStoppingCriterion // Let different algorithms share one way to ask whether a run should end.
{ // Expose a name suitable for returning in the run's completion reason.
    /// <summary>Gets a stable criterion name.</summary>
    string Name { get; } // Identify the criterion in decisions and diagnostics.

    /// <summary>Evaluates the criterion against the common optimization state.</summary>
    /// <param name="state">Common state snapshot at the current checkpoint.</param>
    /// <param name="sense">Optimization direction used for objective-based limits.</param>
    /// <returns>The decision to continue or terminate, together with the criterion name.</returns>
    StoppingDecision Evaluate(in OptimizationState state, OptimizationSense sense); // Evaluate a checkpoint using both its state and objective direction.
} // Keep termination policy outside the search engine's update logic.
