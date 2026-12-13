using MetaheuristicsPlatform.Algorithms.Acceptance; // Bring the MetaheuristicsPlatform.Algorithms.Acceptance contracts into scope for this file.
using MetaheuristicsPlatform.Algorithms.LargeNeighborhoodSearch; // Bring the MetaheuristicsPlatform.Algorithms.LargeNeighborhoodSearch contracts into scope for this file.
using MetaheuristicsPlatform.Algorithms.TA; // Bring the MetaheuristicsPlatform.Algorithms.TA contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Trajectory.Acceptance; // Bring the MetaheuristicsPlatform.Trajectory.Acceptance contracts into scope for this file.

namespace MetaheuristicsPlatform.Algorithms.AdaptiveLargeNeighborhoodSearch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.AdaptiveLargeNeighborhoodSearch namespace.

/// <summary>
/// Adapts a trajectory acceptance policy to the LNS/ALNS acceptance contract.
/// </summary>
public sealed class TrajectoryAcceptanceLargeNeighborhoodAdapter : // Keep the state and operations for TrajectoryAcceptanceLargeNeighborhoodAdapter together.
    ILargeNeighborhoodAcceptancePolicy // Provide the ILargeNeighborhoodAcceptancePolicy contract through this implementation.
{ // Keep the implementation and owned state for TrajectoryAcceptanceLargeNeighborhoodAdapter within this type.
    private readonly ITrajectoryAcceptancePolicy _policy; // Keep the policy as state owned by this type.

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="policy">Underlying policy delegated to by the adapter.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public TrajectoryAcceptanceLargeNeighborhoodAdapter( // Initializes the component with the supplied settings.
        ITrajectoryAcceptancePolicy policy) // Underlying policy delegated to by the adapter.
    { // Establish the initial state of TrajectoryAcceptanceLargeNeighborhoodAdapter.
        _policy = // Set the policy for later work on this path.
            policy ?? // Compute the next policy from the following expression.
            throw new ArgumentNullException(nameof(policy)); // Supply the fallback when the preferred value is unavailable.
    } // Complete TrajectoryAcceptanceLargeNeighborhoodAdapter construction after its initialization steps.

    /// <summary>Decides whether to retain the proposed transition.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>True when the policy accepts the transition.</returns>
    public bool ShouldAccept( // Decides whether to retain the proposed transition.
        in LargeNeighborhoodAcceptanceContext context, // Search state used by this operation.
        IRandomSource random) // Run-owned random source available to the operation.
    { // Prepare the local state needed to produce the result of ShouldAccept.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        var trajectoryContext = // Keep the trajectory context local to the operation that uses it below.
            new TrajectoryAcceptanceContext( // Construct the value used for trajectory context before invoking its consumers.
                context.Sense, // Pass the configured optimization direction to TrajectoryAcceptanceContext.
                context.Iteration, // Read the iteration value for TrajectoryAcceptanceContext.
                context.CurrentObjective, // Read the current objective value for TrajectoryAcceptanceContext.
                context.CandidateObjective, // Read the candidate objective value for TrajectoryAcceptanceContext.
                context.BestObjective); // Pass the best recorded objective to TrajectoryAcceptanceContext.

        return // Return the result produced by ShouldAccept directly to the caller.
            _policy.ShouldAccept( // Compute the value returned to the caller at this exit point.
                in trajectoryContext, // Pass trajectoryContext by read-only reference to ShouldAccept.
                random); // Pass the caller's random stream to ShouldAccept.
    } // End ShouldAccept after resolving its result or failure path.
} // End the scope of the members that make up TrajectoryAcceptanceLargeNeighborhoodAdapter.

/// <summary>Convenience constructors for acceptance criteria studied in advanced ALNS.</summary>
public static class AdvancedAdaptiveLargeNeighborhoodAcceptance // Convenience constructors for acceptance criteria studied in advanced ALNS.
{ // Keep the implementation and owned state for AdvancedAdaptiveLargeNeighborhoodAcceptance within this type.
    /// <summary>Creates a policy that bounds deterioration relative to the incumbent.</summary>
    /// <param name="threshold">The permitted deterioration relative to the incumbent objective.</param>
    /// <returns>The threshold acceptance policy.</returns>
    public static ILargeNeighborhoodAcceptancePolicy Threshold( // Creates a policy that bounds deterioration relative to the incumbent.
        double threshold) => // The permitted deterioration relative to the incumbent objective.
        new TrajectoryAcceptanceLargeNeighborhoodAdapter( // Produce the result of Threshold from this expression.
            new ThresholdAcceptancePolicy( // Construct the value consumed as input 1 to TrajectoryAcceptanceLargeNeighborhoodAdapter.
                threshold)); // Pass the decision threshold to ThresholdAcceptancePolicy.

    /// <summary>Creates a policy that bounds deterioration relative to the record.</summary>
    /// <param name="deviation">The permitted deterioration relative to the best recorded objective.</param>
    /// <returns>The record-to-record acceptance policy.</returns>
    public static ILargeNeighborhoodAcceptancePolicy RecordToRecordTravel( // Creates a policy that bounds deterioration relative to the record.
        double deviation) => // The permitted deterioration relative to the best recorded objective.
        new TrajectoryAcceptanceLargeNeighborhoodAdapter( // Produce the result of RecordToRecordTravel from this expression.
            new RecordToRecordTravelAcceptancePolicy( // Construct the value consumed as input 1 to TrajectoryAcceptanceLargeNeighborhoodAdapter.
                deviation)); // Supply deviation as input 1 to RecordToRecordTravelAcceptancePolicy.

    /// <summary>Adapts a trajectory acceptance policy to large neighborhood search.</summary>
    /// <param name="policy">The trajectory acceptance policy to adapt.</param>
    /// <returns>The adapted policy.</returns>
    public static ILargeNeighborhoodAcceptancePolicy FromTrajectoryPolicy( // Adapts a trajectory acceptance policy to large neighborhood search.
        ITrajectoryAcceptancePolicy policy) => // The trajectory acceptance policy to adapt.
        new TrajectoryAcceptanceLargeNeighborhoodAdapter( // Produce the result of FromTrajectoryPolicy from this expression.
            policy); // Supply policy as input 1 to TrajectoryAcceptanceLargeNeighborhoodAdapter.
} // End the scope of the members that make up AdvancedAdaptiveLargeNeighborhoodAcceptance.
