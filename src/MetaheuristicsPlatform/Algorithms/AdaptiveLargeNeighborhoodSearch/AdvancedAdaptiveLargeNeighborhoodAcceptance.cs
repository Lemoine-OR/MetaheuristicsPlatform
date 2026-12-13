using MetaheuristicsPlatform.Algorithms.Acceptance;
using MetaheuristicsPlatform.Algorithms.LargeNeighborhoodSearch;
using MetaheuristicsPlatform.Algorithms.TA;
using MetaheuristicsPlatform.Random;
using MetaheuristicsPlatform.Trajectory.Acceptance;

namespace MetaheuristicsPlatform.Algorithms.AdaptiveLargeNeighborhoodSearch;

/// <summary>
/// Adapts a trajectory acceptance policy to the LNS/ALNS acceptance contract.
/// </summary>
public sealed class TrajectoryAcceptanceLargeNeighborhoodAdapter :
    ILargeNeighborhoodAcceptancePolicy
{
    private readonly ITrajectoryAcceptancePolicy _policy;

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="policy">Underlying policy delegated to by the adapter.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public TrajectoryAcceptanceLargeNeighborhoodAdapter(
        ITrajectoryAcceptancePolicy policy)
    {
        _policy =
            policy ??
            throw new ArgumentNullException(nameof(policy));
    }

    /// <summary>Decides whether to retain the proposed transition.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>True when the policy accepts the transition.</returns>
    public bool ShouldAccept(
        in LargeNeighborhoodAcceptanceContext context,
        IRandomSource random)
    {
        ArgumentNullException.ThrowIfNull(random);

        var trajectoryContext =
            new TrajectoryAcceptanceContext(
                context.Sense,
                context.Iteration,
                context.CurrentObjective,
                context.CandidateObjective,
                context.BestObjective);

        return
            _policy.ShouldAccept(
                in trajectoryContext,
                random);
    }
}

/// <summary>Convenience constructors for acceptance criteria studied in advanced ALNS.</summary>
public static class AdvancedAdaptiveLargeNeighborhoodAcceptance
{
    public static ILargeNeighborhoodAcceptancePolicy Threshold(
        double threshold) =>
        new TrajectoryAcceptanceLargeNeighborhoodAdapter(
            new ThresholdAcceptancePolicy(
                threshold));

    public static ILargeNeighborhoodAcceptancePolicy RecordToRecordTravel(
        double deviation) =>
        new TrajectoryAcceptanceLargeNeighborhoodAdapter(
            new RecordToRecordTravelAcceptancePolicy(
                deviation));

    public static ILargeNeighborhoodAcceptancePolicy FromTrajectoryPolicy(
        ITrajectoryAcceptancePolicy policy) =>
        new TrajectoryAcceptanceLargeNeighborhoodAdapter(
            policy);
}
