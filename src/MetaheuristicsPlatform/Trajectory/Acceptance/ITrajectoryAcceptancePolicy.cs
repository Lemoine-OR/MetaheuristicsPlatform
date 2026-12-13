using MetaheuristicsPlatform.Random; // Use the shared random-source contract for acceptance draws.

namespace MetaheuristicsPlatform.Trajectory.Acceptance; // Keep policy decisions separate from trajectory execution.

/// <summary>
/// Decides whether a candidate transition is accepted.
/// </summary>
/// <remarks>
/// Policies may be stateful. The generic contract deliberately does not prescribe
/// temperature, tabu tenure, aspiration, or another algorithm-specific control state.
/// </remarks>
public interface ITrajectoryAcceptancePolicy // Allow the executor to delegate acceptance without depending on an algorithm-specific policy.
{ // The interface carries the decision contract only.
    /// <summary>Decides whether to retain the proposed transition.</summary>
    /// <param name="context">Current, candidate, and best objectives together with the trajectory decision context.</param>
    /// <param name="random">Run-owned random source available for stochastic acceptance.</param>
    /// <returns>True when the policy accepts the transition.</returns>
    bool ShouldAccept( // Ask the policy whether to retain the proposed state.
        in TrajectoryAcceptanceContext context, // Provide the objective and transition context through a readonly reference.
        IRandomSource random); // Pass the run's source so a stochastic policy draws from the correct stream.
} // Temperature, tenure, and other control state belong to the implementation.
