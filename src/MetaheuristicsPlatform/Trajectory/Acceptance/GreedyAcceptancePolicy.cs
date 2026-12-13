using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Trajectory.Acceptance; // Keep the following types in the MetaheuristicsPlatform.Trajectory.Acceptance namespace.

/// <summary>
/// Accepts improving moves and, optionally, equal-objective moves.
/// </summary>
public sealed class GreedyAcceptancePolicy : // Keep the state and operations for GreedyAcceptancePolicy together.
    ITrajectoryAcceptancePolicy // Provide the ITrajectoryAcceptancePolicy contract through this implementation.
{ // Keep the implementation and owned state for GreedyAcceptancePolicy within this type.
    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="acceptEqual">Whether objective ties are accepted by the greedy policy.</param>
    public GreedyAcceptancePolicy( // Creates the policy with the supplied configuration.
        bool acceptEqual = false) // Whether objective ties are accepted by the greedy policy.
    { // Establish the initial state of GreedyAcceptancePolicy.
        AcceptEqual = acceptEqual; // Set the accept equal for later work on this path.
    } // Complete GreedyAcceptancePolicy construction after its initialization steps.

    /// <summary>Whether greedy acceptance admits candidates with an equal objective.</summary>
    public bool AcceptEqual { get; } // Whether greedy acceptance admits candidates with an equal objective.

    /// <summary>Decides whether to retain the proposed transition.</summary>
    /// <param name="context">Current, candidate, and best objectives together with the trajectory decision context.</param>
    /// <param name="random">Run-owned random source available for stochastic acceptance.</param>
    /// <returns>True when the policy accepts the transition.</returns>
    public bool ShouldAccept( // Decides whether to retain the proposed transition.
        in TrajectoryAcceptanceContext context, // Current, candidate, and best objectives together with the trajectory decision context.
        IRandomSource random) // Run-owned random source available for stochastic acceptance.
    { // Prepare the local state needed to produce the result of ShouldAccept.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        return context.Quality switch // Select the case or result associated with the current selector value.
        { // Choose an outcome according to the incoming mode or category.
            TrajectoryTransitionQuality.Improving => // Resolve the result for this explicit selection case.
                true, // Select the case or result associated with the current selector value.

            TrajectoryTransitionQuality.Equal => // Resolve the result for this explicit selection case.
                AcceptEqual, // Select the case or result associated with the current selector value.

            TrajectoryTransitionQuality.Worsening => // Resolve the result for this explicit selection case.
                false, // Select the case or result associated with the current selector value.

            _ => // Use this fallback for modes that have no more specific branch.
                throw new ArgumentOutOfRangeException() // Construct the ArgumentOutOfRangeException value consumed at this point.
        }; // Return the result of this expression to the caller.
    } // End ShouldAccept after resolving its result or failure path.
} // End the scope of the members that make up GreedyAcceptancePolicy.