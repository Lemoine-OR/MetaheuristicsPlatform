using System.Runtime.CompilerServices; // Bring the System.Runtime.CompilerServices contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Trajectory; // Bring the MetaheuristicsPlatform.Trajectory contracts into scope for this file.
using MetaheuristicsPlatform.Trajectory.Acceptance; // Bring the MetaheuristicsPlatform.Trajectory.Acceptance contracts into scope for this file.

namespace MetaheuristicsPlatform.Algorithms.TA; // Keep the following types in the MetaheuristicsPlatform.Algorithms.TA namespace.

/// <summary>
/// Deterministic Dueck-Scheuer threshold-acceptance rule.
/// </summary>
/// <remarks>
/// A non-worsening transition is always accepted. A worsening transition is accepted
/// exactly when its sense-aware objective degradation is no larger than the active
/// threshold. No acceptance random draw and no exponential evaluation are required.
/// </remarks>
public sealed class ThresholdAcceptancePolicy : // Keep the state and operations for ThresholdAcceptancePolicy together.
    ITrajectoryAcceptancePolicy // Provide the ITrajectoryAcceptancePolicy contract through this implementation.
{ // Keep the implementation and owned state for ThresholdAcceptancePolicy within this type.
    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="threshold">Acceptance threshold used when the policy starts.</param>
    public ThresholdAcceptancePolicy( // Creates the policy with the supplied configuration.
        double threshold) // Acceptance threshold used when the policy starts.
    { // Establish the initial state of ThresholdAcceptancePolicy.
        // Set the deterioration limit used for the next acceptance check.
        SetThreshold(
            threshold); // Pass the decision threshold to SetThreshold.
    } // Complete ThresholdAcceptancePolicy construction after its initialization steps.

    /// <summary>Current non-negative acceptance threshold.</summary>
    public double Threshold { get; private set; } // Current non-negative acceptance threshold.

    /// <summary>Updates the active non-negative threshold.</summary>
    public void SetThreshold( // Updates the active non-negative threshold.
        double threshold) // Use the decision threshold supplied by the caller.
    { // Limit intermediate state for SetThreshold to the current operation.
        if (!double.IsFinite(threshold) || // Reject the invalid input or state before the remaining operation can use it.
            threshold < 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(threshold)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        Threshold = // Set the threshold for later work on this path.
            threshold; // Use this value for the threshold update.
    } // Return control to the caller after SetThreshold completes.

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Specify the runtime implementation policy for this operation.
    public bool ShouldAccept( // Expose the decision that determines whether a proposed update can replace the current state.
        in TrajectoryAcceptanceContext context, // Use the context carrying run state and services supplied by the caller.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Prepare the local state needed to produce the result of ShouldAccept.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (context.Quality != // Handle the case where the compared values differ.
            TrajectoryTransitionQuality.Worsening) // Compare the preceding value against this reference.
        { // Resolve this case immediately instead of running the rest of the operation.
            return true; // Report the affirmative outcome for this path.
        } // Continue into the remaining work only when this early-return condition does not hold.

        double degradation = // Keep the degradation local to the operation that uses it below.
            TrajectoryObjectiveComparison.ComputeDegradation( // Compute degradation from the inputs supplied in the following call.
                context.Sense, // Pass the configured optimization direction to ComputeDegradation.
                context.CurrentObjective, // Use context's current objective as an input to ComputeDegradation.
                context.CandidateObjective); // Use context's candidate objective as an input to ComputeDegradation.

        return // Use the comparison outcome as the method's result.
            degradation <= // Use the degradation on the left side of the range comparison.
            Threshold; // Use the threshold on the right side of the range comparison.
    } // End ShouldAccept after resolving its result or failure path.
} // End the scope of the members that make up ThresholdAcceptancePolicy.