using MetaheuristicsPlatform.Random;

namespace MetaheuristicsPlatform.Trajectory.Acceptance;

/// <summary>
/// Accepts improving moves and, optionally, equal-objective moves.
/// </summary>
public sealed class GreedyAcceptancePolicy :
    ITrajectoryAcceptancePolicy
{
    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="acceptEqual">Whether objective ties are accepted by the greedy policy.</param>
    public GreedyAcceptancePolicy(
        bool acceptEqual = false)
    {
        AcceptEqual = acceptEqual;
    }

    /// <summary>Whether greedy acceptance admits candidates with an equal objective.</summary>
    public bool AcceptEqual { get; }

    /// <summary>Decides whether to retain the proposed transition.</summary>
    /// <param name="context">Current, candidate, and best objectives together with the trajectory decision context.</param>
    /// <param name="random">Run-owned random source available for stochastic acceptance.</param>
    /// <returns>True when the policy accepts the transition.</returns>
    public bool ShouldAccept(
        in TrajectoryAcceptanceContext context,
        IRandomSource random)
    {
        ArgumentNullException.ThrowIfNull(random);

        return context.Quality switch
        {
            TrajectoryTransitionQuality.Improving =>
                true,

            TrajectoryTransitionQuality.Equal =>
                AcceptEqual,

            TrajectoryTransitionQuality.Worsening =>
                false,

            _ =>
                throw new ArgumentOutOfRangeException()
        };
    }
}