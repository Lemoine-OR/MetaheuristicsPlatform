namespace MetaheuristicsPlatform.Algorithms.TA; // Keep the following types in the MetaheuristicsPlatform.Algorithms.TA namespace.

/// <summary>Built-in monotone Threshold Accepting threshold schedules.</summary>
public enum ThresholdAcceptingScheduleKind // Built-in monotone Threshold Accepting threshold schedules.
{ // Group the supported values of ThresholdAcceptingScheduleKind.
    /// <summary>Updates the threshold using a linear schedule.</summary>
    Linear = 0, // Updates the threshold using a linear schedule.
    /// <summary>Updates the threshold using a geometric schedule.</summary>
    Geometric = 1, // Updates the threshold using a geometric schedule.
    /// <summary>Uses a caller-supplied sequence of thresholds.</summary>
    Explicit = 2 // Uses a caller-supplied sequence of thresholds.
} // Close the set of named values used by this enumeration.

/// <summary>Context supplied when a threshold level is completed.</summary>
public readonly record struct ThresholdAcceptingScheduleContext( // Keep the supplied values together in the ThresholdAcceptingScheduleContext record.
    long CompletedThresholdLevels, // Receive the completed threshold levels through the long contract.
    long AttemptedTransitions, // Receive the attempted transitions through the long contract.
    long AcceptedTransitions, // Receive the accepted transitions through the long contract.
    double InitialThreshold, // Receive the initial threshold through the double contract.
    double CurrentThreshold); // Receive the current threshold through the double contract.

/// <summary>Produces the threshold for the next trajectory level.</summary>
public interface IThresholdAcceptingSchedule // Produces the threshold for the next trajectory level.
{ // Keep the implementation and owned state for IThresholdAcceptingSchedule within this type.
    /// <summary>Proposes the acceptance threshold for the next search stage.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <returns>The proposed acceptance threshold.</returns>
    double GetNextThreshold( // Proposes the acceptance threshold for the next search stage.
        in ThresholdAcceptingScheduleContext context); // Search state used by this operation.
} // End the scope of the members that make up IThresholdAcceptingSchedule.

/// <summary>
/// Linear monotone threshold reduction.
/// </summary>
public sealed class LinearThresholdSchedule : // Keep the state and operations for LinearThresholdSchedule together.
    IThresholdAcceptingSchedule // Provide the IThresholdAcceptingSchedule contract through this implementation.
{ // Keep the implementation and owned state for LinearThresholdSchedule within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="decrement">Amount subtracted at each threshold update.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public LinearThresholdSchedule( // Initializes the component with the supplied settings.
        double decrement) // Amount subtracted at each threshold update.
    { // Establish the initial state of LinearThresholdSchedule.
        if (!double.IsFinite(decrement) || // Reject the invalid input or state before the remaining operation can use it.
            decrement <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(decrement)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        Decrement = // Set the decrement for later work on this path.
            decrement; // Use this value for the decrement update.
    } // Complete LinearThresholdSchedule construction after its initialization steps.

    /// <summary>The amount subtracted from the acceptance threshold per cooling step.</summary>
    public double Decrement { get; } // The amount subtracted from the acceptance threshold per cooling step.

    /// <summary>Proposes the acceptance threshold for the next search stage.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <returns>The proposed acceptance threshold.</returns>
    public double GetNextThreshold( // Proposes the acceptance threshold for the next search stage.
        in ThresholdAcceptingScheduleContext context) => // Search state used by this operation.
        Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
            0.0, // Use this as the first value in the max comparison.
            context.CurrentThreshold - // Compare against this second value before choosing the max.
            Decrement); // Subtract the decrement from the first term.
} // End the scope of the members that make up LinearThresholdSchedule.

/// <summary>
/// Geometric monotone threshold reduction.
/// </summary>
public sealed class GeometricThresholdSchedule : // Keep the state and operations for GeometricThresholdSchedule together.
    IThresholdAcceptingSchedule // Provide the IThresholdAcceptingSchedule contract through this implementation.
{ // Keep the implementation and owned state for GeometricThresholdSchedule within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="alpha">Coefficient supplied to the policy&apos;s update rule.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public GeometricThresholdSchedule( // Initializes the component with the supplied settings.
        double alpha) // Coefficient supplied to the policy's update rule.
    { // Establish the initial state of GeometricThresholdSchedule.
        if (!double.IsFinite(alpha) || // Reject the invalid input or state before the remaining operation can use it.
            alpha <= 0.0 || // Allow this condition as an alternative to the preceding predicate.
            alpha >= 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(alpha)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        Alpha = // Set the alpha for later work on this path.
            alpha; // Use this value for the alpha update.
    } // Complete GeometricThresholdSchedule construction after its initialization steps.

    /// <summary>The factor that multiplies the threshold at each cooling step.</summary>
    public double Alpha { get; } // The factor that multiplies the threshold at each cooling step.

    /// <summary>Proposes the acceptance threshold for the next search stage.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <returns>The proposed acceptance threshold.</returns>
    public double GetNextThreshold( // Proposes the acceptance threshold for the next search stage.
        in ThresholdAcceptingScheduleContext context) => // Search state used by this operation.
        context.CurrentThreshold * // Use this value as a factor in the product.
        Alpha; // Use the alpha as a factor in the product.
} // End the scope of the members that make up GeometricThresholdSchedule.

/// <summary>
/// User-supplied finite non-increasing threshold sequence.
/// </summary>
/// <remarks>
/// The values represent thresholds used after successive completed levels. Once the
/// sequence is exhausted, the final value is retained. This is the direct generic
/// representation of the explicit threshold-list formulation used in classical TA.
/// </remarks>
public sealed class ExplicitThresholdSchedule : // Keep the state and operations for ExplicitThresholdSchedule together.
    IThresholdAcceptingSchedule // Provide the IThresholdAcceptingSchedule contract through this implementation.
{ // Keep the implementation and owned state for ExplicitThresholdSchedule within this type.
    private readonly double[] _thresholds; // Keep the thresholds as state owned by this type.

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="thresholds">Sequence of threshold values supplied by the caller.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public ExplicitThresholdSchedule( // Initializes the component with the supplied settings.
        IEnumerable<double> thresholds) // Sequence of threshold values supplied by the caller.
    { // Establish the initial state of ExplicitThresholdSchedule.
        ArgumentNullException.ThrowIfNull(thresholds); // Apply the ThrowIfNull guard before using the current inputs.

        _thresholds = // Replace the thresholds with the value returned by ToArray.
            thresholds.ToArray(); // Materialize the current sequence as an array for subsequent use.

        if (_thresholds.Length == 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "At least one explicit threshold is required.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(thresholds)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        double previous = // Keep the previous local to the operation that uses it below.
            double.PositiveInfinity; // Read the current positive infinity into the local previous.

        for (int i = 0; // Process the indexed range using i to select the current entry.
             i < _thresholds.Length; // Keep this pass within the range ending at _thresholds.Length.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            double threshold = // Read the decision threshold from the relevant indexed position.
                _thresholds[i]; // Provide the initial value for the threshold.

            if (!double.IsFinite(threshold) || // Reject the invalid input or state before the remaining operation can use it.
                threshold < 0.0) // Allow this final alternative to satisfy the branch condition.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(thresholds), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                    "Explicit thresholds must be finite and non-negative."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
            } // Keep the validation failure inside the guard condition.

            if (threshold > previous) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "Explicit thresholds must be non-increasing.", // Supply this fixed value at argument 1 of ArgumentException.
                    nameof(thresholds)); // Use the value computed by nameof as an input to ArgumentException.
            } // Continue into the operation only when the guard permits it.

            previous = // Set the previous for later work on this path.
                threshold; // Use this value for the previous update.
        } // Finish the current indexed update before advancing i.
    } // Complete ExplicitThresholdSchedule construction after its initialization steps.

    /// <summary>Proposes the acceptance threshold for the next search stage.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <returns>The proposed acceptance threshold.</returns>
    public double GetNextThreshold( // Proposes the acceptance threshold for the next search stage.
        in ThresholdAcceptingScheduleContext context) // Search state used by this operation.
    { // Resolve the requested value from the available inputs and state.
        long zeroBased = // Keep the zero based local to the operation that uses it below.
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                0L, // Use this as the first value in the max comparison.
                context.CompletedThresholdLevels - 1L); // Compare against this second value before choosing the max.

        int index = // Keep the index local to the operation that uses it below.
            (int)Math.Min( // Provide the initial value for the index.
                zeroBased, // Use this as the first value in the min comparison.
                _thresholds.Length - 1L); // Compare against this second value before choosing the min.

        return // Return the result of this expression to the caller.
            _thresholds[index]; // Compute the value returned to the caller at this exit point.
    } // End the lookup after resolving the requested value or its failure path.
} // End the scope of the members that make up ExplicitThresholdSchedule.