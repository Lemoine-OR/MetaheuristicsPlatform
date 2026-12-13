using System.Runtime.CompilerServices; // Bring the System.Runtime.CompilerServices contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Trajectory; // Bring the MetaheuristicsPlatform.Trajectory contracts into scope for this file.
using MetaheuristicsPlatform.Trajectory.Acceptance; // Bring the MetaheuristicsPlatform.Trajectory.Acceptance contracts into scope for this file.

namespace MetaheuristicsPlatform.Algorithms.Acceptance; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Acceptance namespace.

/// <summary>Classical Dueck (1993) best-record deviation acceptance.</summary>
public sealed class RecordToRecordTravelAcceptancePolicy : ITrajectoryAcceptancePolicy // Provide the ITrajectoryAcceptancePolicy contract through RecordToRecordTravelAcceptancePolicy.
{ // Keep the implementation and owned state for RecordToRecordTravelAcceptancePolicy within this type.
    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="deviation">Permitted objective deviation from the current record.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public RecordToRecordTravelAcceptancePolicy(double deviation) // Creates the policy with the supplied configuration.
    { // Establish the initial state of RecordToRecordTravelAcceptancePolicy.
        if (!double.IsFinite(deviation) || deviation < 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(deviation)); // Stop this path and report the exception instead of returning a partial result.

        Deviation = deviation; // Set the deviation for later work on this path.
    } // Complete RecordToRecordTravelAcceptancePolicy construction after its initialization steps.

    /// <summary>The allowed deterioration from the best recorded objective.</summary>
    public double Deviation { get; } // The allowed deterioration from the best recorded objective.

    /// <summary>Decides whether to retain the proposed transition.</summary>
    /// <param name="context">Current, candidate, and best objectives together with the trajectory decision context.</param>
    /// <param name="random">Run-owned random source available for stochastic acceptance.</param>
    /// <returns>True when the policy accepts the transition.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Decides whether to retain the proposed transition.
    public bool ShouldAccept( // Expose the decision that determines whether a proposed update can replace the current state.
        in TrajectoryAcceptanceContext context, // Current, candidate, and best objectives together with the trajectory decision context.
        IRandomSource random) // Run-owned random source available for stochastic acceptance.
    { // Prepare the local state needed to produce the result of ShouldAccept.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        double d = TrajectoryObjectiveComparison.ComputeDegradation( // Keep the d local to the operation that uses it below.
            context.Sense, // Pass the configured optimization direction to ComputeDegradation.
            context.BestObjective, // Pass the best recorded objective to ComputeDegradation.
            context.CandidateObjective); // Use context's candidate objective as an input to ComputeDegradation.

        return d <= Deviation; // Use the comparison outcome as the method's result.
    } // End ShouldAccept after resolving its result or failure path.
} // End the scope of the members that make up RecordToRecordTravelAcceptancePolicy.