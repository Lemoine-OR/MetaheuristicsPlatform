using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.TA; // Keep the following types in the MetaheuristicsPlatform.Algorithms.TA namespace.

/// <summary>Parameters for Dueck-Scheuer Threshold Accepting.</summary>
public sealed class ThresholdAcceptingParameters : // Keep the state and operations for ThresholdAcceptingParameters together.
    IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through this implementation.
{ // Keep the implementation and owned state for ThresholdAcceptingParameters within this type.
    /// <summary>Initial maximum accepted objective degradation.</summary>
    public double InitialThreshold { get; init; } = // Expose the initial threshold through this member.
        1.0; // Expose the initial threshold through the property's declared accessors.

    /// <summary>Smallest threshold enforced by the optimizer.</summary>
    public double MinimumThreshold { get; init; } = // Expose the minimum threshold through this member.
        0.0; // Expose the minimum threshold through the property's declared accessors.

    /// <summary>Attempted transitions before advancing one threshold level.</summary>
    public int TransitionsPerThresholdLevel { get; init; } = // Expose the transitions per threshold level through this member.
        100; // Expose the transitions per threshold level through the property's declared accessors.

    /// <summary>Built-in threshold schedule.</summary>
    public ThresholdAcceptingScheduleKind ThresholdSchedule { get; init; } = // Expose the threshold schedule through this member.
        ThresholdAcceptingScheduleKind.Linear; // Expose the threshold schedule through the property's declared accessors.

    /// <summary>
    /// Optional user schedule. When supplied it overrides the built-in schedule kind.
    /// </summary>
    public IThresholdAcceptingSchedule? CustomThresholdSchedule { get; init; } // Expose the custom threshold schedule through this member.

    /// <summary>Linear decrement used by the default schedule.</summary>
    public double LinearDecrement { get; init; } = // Expose the linear decrement through this member.
        0.01; // Expose the linear decrement through the property's declared accessors.

    /// <summary>Geometric contraction factor in (0,1).</summary>
    public double GeometricAlpha { get; init; } = // Expose the geometric alpha through this member.
        0.95; // Expose the geometric alpha through the property's declared accessors.

    /// <summary>
    /// Explicit non-increasing thresholds used when ThresholdSchedule is Explicit.
    /// These values are the thresholds after successive completed levels.
    /// </summary>
    public IReadOnlyList<double>? ExplicitThresholds { get; init; } // Expose the explicit thresholds through this member.

    /// <summary>Stops the method once MinimumThreshold has been reached.</summary>
    public bool StopAtMinimumThreshold { get; init; } = // Expose the stop at minimum threshold through this member.
        true; // Expose the stop at minimum threshold through the property's declared accessors.

    /// <summary>Maximum consecutive failures of the stochastic neighborhood sampler.</summary>
    public int MaximumConsecutiveSamplingFailures { get; init; } = // Expose the maximum consecutive sampling failures through this member.
        64; // Expose the maximum consecutive sampling failures through the property's declared accessors.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (!double.IsFinite(InitialThreshold) || // Reject the invalid input or state before the remaining operation can use it.
            InitialThreshold < 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(InitialThreshold)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(MinimumThreshold) || // Reject the invalid input or state before the remaining operation can use it.
            MinimumThreshold < 0.0 || // Allow this condition as an alternative to the preceding predicate.
            MinimumThreshold > InitialThreshold) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MinimumThreshold)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (TransitionsPerThresholdLevel <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(TransitionsPerThresholdLevel)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (MaximumConsecutiveSamplingFailures <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MaximumConsecutiveSamplingFailures)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        IThresholdAcceptingSchedule schedule = // Keep the schedule local to the operation that uses it below.
            CreateThresholdSchedule(); // Use the result of CreateThresholdSchedule as the schedule for subsequent work.

        if (schedule is ExplicitThresholdSchedule && // Reject the invalid input or state before the remaining operation can use it.
            ExplicitThresholds is not null && // Require this additional condition before taking the guarded path.
            ExplicitThresholds.Count > 0 && // Require this check together with the preceding predicate.
            ExplicitThresholds[0] > InitialThreshold) // Require this additional predicate before entering the guarded branch.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(ExplicitThresholds), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                "The first explicit next threshold cannot exceed InitialThreshold."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.

    internal IThresholdAcceptingSchedule // Construct the threshold schedule consumed by the caller.
        CreateThresholdSchedule() // Expose the result of create threshold schedule through the IThresholdAcceptingSchedule contract.
    { // Prepare the inputs and configuration assembled by CreateThresholdSchedule.
        if (CustomThresholdSchedule is not null) // Use the completed condition to select whether this branch may proceed.
        { // Use the optional input only after verifying that it was supplied.
            return // Pass the resulting custom threshold schedule back to the caller.
                CustomThresholdSchedule; // Compute the value returned to the caller at this exit point.
        } // Rejoin the common path after processing the available optional input.

        return // Return the result of this expression to the caller.
            ThresholdSchedule switch // Compute the value returned to the caller at this exit point.
            { // Choose an outcome according to the incoming mode or category.
                ThresholdAcceptingScheduleKind.Linear => // Resolve the result for this explicit selection case.
                    new LinearThresholdSchedule( // Construct the LinearThresholdSchedule value consumed at this point.
                        LinearDecrement), // Supply LinearDecrement as input 1 to LinearThresholdSchedule.

                ThresholdAcceptingScheduleKind.Geometric => // Resolve the result for this explicit selection case.
                    new GeometricThresholdSchedule( // Construct the GeometricThresholdSchedule value consumed at this point.
                        GeometricAlpha), // Supply GeometricAlpha as input 1 to GeometricThresholdSchedule.

                ThresholdAcceptingScheduleKind.Explicit => // Resolve the result for this explicit selection case.
                    new ExplicitThresholdSchedule( // Construct the ExplicitThresholdSchedule value consumed at this point.
                        ExplicitThresholds ?? // Use the fallback when the preferred value is absent.
                        throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                            "ExplicitThresholds must be supplied for the Explicit schedule.")), // Supply this fixed value at argument 1 of InvalidOperationException.

                _ => // Use this fallback for modes that have no more specific branch.
                    throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                        nameof(ThresholdSchedule)) // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
            }; // Return the result of this expression to the caller.
    } // Finish construction before returning the requested component or value.
} // End the scope of the members that make up ThresholdAcceptingParameters.
