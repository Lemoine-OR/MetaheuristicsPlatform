using MetaheuristicsPlatform.Algorithms.Acceptance;
using MetaheuristicsPlatform.Algorithms.LargeNeighborhoodSearch;
using MetaheuristicsPlatform.Algorithms.TA;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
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
    { // Establish the initial state of TrajectoryAcceptanceLargeNeighborhoodAdapter.
        _policy =
            policy ??
            throw new ArgumentNullException(nameof(policy));
    } // Complete TrajectoryAcceptanceLargeNeighborhoodAdapter construction after its initialization steps.

    /// <summary>Decides whether to retain the proposed transition.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>True when the policy accepts the transition.</returns>
    public bool ShouldAccept(
        in LargeNeighborhoodAcceptanceContext context,
        IRandomSource random)
    {
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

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
    /// <summary>Creates a policy that bounds deterioration relative to the incumbent.</summary>
    /// <param name="threshold">The permitted deterioration relative to the incumbent objective.</param>
    /// <returns>The threshold acceptance policy.</returns>
    public static ILargeNeighborhoodAcceptancePolicy Threshold(
        double threshold) =>
        new TrajectoryAcceptanceLargeNeighborhoodAdapter(
            new ThresholdAcceptancePolicy(
                threshold));

    /// <summary>Creates a policy that bounds deterioration relative to the record.</summary>
    /// <param name="deviation">The permitted deterioration relative to the best recorded objective.</param>
    /// <returns>The record-to-record acceptance policy.</returns>
    public static ILargeNeighborhoodAcceptancePolicy RecordToRecordTravel(
        double deviation) =>
        new TrajectoryAcceptanceLargeNeighborhoodAdapter(
            new RecordToRecordTravelAcceptancePolicy(
                deviation));

    /// <summary>Adapts a trajectory acceptance policy to large neighborhood search.</summary>
    /// <param name="policy">The trajectory acceptance policy to adapt.</param>
    /// <returns>The adapted policy.</returns>
    public static ILargeNeighborhoodAcceptancePolicy FromTrajectoryPolicy(
        ITrajectoryAcceptancePolicy policy) =>
        new TrajectoryAcceptanceLargeNeighborhoodAdapter(
            policy);
}
