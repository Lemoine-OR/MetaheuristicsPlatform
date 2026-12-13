namespace MetaheuristicsPlatform.Algorithms.TA;

/// <summary>Built-in monotone Threshold Accepting threshold schedules.</summary>
public enum ThresholdAcceptingScheduleKind // Built-in monotone Threshold Accepting threshold schedules.
{
    /// <summary>Updates the threshold using a linear schedule.</summary>
    Linear = 0, // Updates the threshold using a linear schedule.
    /// <summary>Updates the threshold using a geometric schedule.</summary>
    Geometric = 1, // Updates the threshold using a geometric schedule.
    /// <summary>Uses a caller-supplied sequence of thresholds.</summary>
    Explicit = 2 // Uses a caller-supplied sequence of thresholds.
}

/// <summary>Context supplied when a threshold level is completed.</summary>
public readonly record struct ThresholdAcceptingScheduleContext(
    long CompletedThresholdLevels,
    long AttemptedTransitions,
    long AcceptedTransitions,
    double InitialThreshold,
    double CurrentThreshold);

/// <summary>Produces the threshold for the next trajectory level.</summary>
public interface IThresholdAcceptingSchedule // Produces the threshold for the next trajectory level.
{
    /// <summary>Proposes the acceptance threshold for the next search stage.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <returns>The proposed acceptance threshold.</returns>
    double GetNextThreshold( // Proposes the acceptance threshold for the next search stage.
        in ThresholdAcceptingScheduleContext context); // Search state used by this operation.
}

/// <summary>
/// Linear monotone threshold reduction.
/// </summary>
public sealed class LinearThresholdSchedule :
    IThresholdAcceptingSchedule
{
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="decrement">Amount subtracted at each threshold update.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public LinearThresholdSchedule( // Initializes the component with the supplied settings.
        double decrement) // Amount subtracted at each threshold update.
    { // Establish the initial state of LinearThresholdSchedule.
        if (!double.IsFinite(decrement) ||
            decrement <= 0.0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(decrement));
        }

        Decrement =
            decrement;
    } // Complete LinearThresholdSchedule construction after its initialization steps.

    /// <summary>The amount subtracted from the acceptance threshold per cooling step.</summary>
    public double Decrement { get; } // The amount subtracted from the acceptance threshold per cooling step.

    /// <summary>Proposes the acceptance threshold for the next search stage.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <returns>The proposed acceptance threshold.</returns>
    public double GetNextThreshold( // Proposes the acceptance threshold for the next search stage.
        in ThresholdAcceptingScheduleContext context) => // Search state used by this operation.
        Math.Max(
            0.0,
            context.CurrentThreshold -
            Decrement);
}

/// <summary>
/// Geometric monotone threshold reduction.
/// </summary>
public sealed class GeometricThresholdSchedule :
    IThresholdAcceptingSchedule
{
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="alpha">Coefficient supplied to the policy&apos;s update rule.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public GeometricThresholdSchedule( // Initializes the component with the supplied settings.
        double alpha) // Coefficient supplied to the policy's update rule.
    { // Establish the initial state of GeometricThresholdSchedule.
        if (!double.IsFinite(alpha) ||
            alpha <= 0.0 ||
            alpha >= 1.0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(alpha));
        }

        Alpha =
            alpha;
    } // Complete GeometricThresholdSchedule construction after its initialization steps.

    /// <summary>The factor that multiplies the threshold at each cooling step.</summary>
    public double Alpha { get; } // The factor that multiplies the threshold at each cooling step.

    /// <summary>Proposes the acceptance threshold for the next search stage.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <returns>The proposed acceptance threshold.</returns>
    public double GetNextThreshold( // Proposes the acceptance threshold for the next search stage.
        in ThresholdAcceptingScheduleContext context) => // Search state used by this operation.
        context.CurrentThreshold *
        Alpha;
}

/// <summary>
/// User-supplied finite non-increasing threshold sequence.
/// </summary>
/// <remarks>
/// The values represent thresholds used after successive completed levels. Once the
/// sequence is exhausted, the final value is retained. This is the direct generic
/// representation of the explicit threshold-list formulation used in classical TA.
/// </remarks>
public sealed class ExplicitThresholdSchedule :
    IThresholdAcceptingSchedule
{
    private readonly double[] _thresholds;

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="thresholds">Sequence of threshold values supplied by the caller.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public ExplicitThresholdSchedule( // Initializes the component with the supplied settings.
        IEnumerable<double> thresholds) // Sequence of threshold values supplied by the caller.
    { // Establish the initial state of ExplicitThresholdSchedule.
        ArgumentNullException.ThrowIfNull(thresholds);

        _thresholds =
            thresholds.ToArray();

        if (_thresholds.Length == 0)
        {
            throw new ArgumentException(
                "At least one explicit threshold is required.",
                nameof(thresholds));
        }

        double previous =
            double.PositiveInfinity;

        for (int i = 0;
             i < _thresholds.Length;
             i++)
        {
            double threshold =
                _thresholds[i];

            if (!double.IsFinite(threshold) ||
                threshold < 0.0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(thresholds),
                    "Explicit thresholds must be finite and non-negative.");
            }

            if (threshold > previous)
            {
                throw new ArgumentException(
                    "Explicit thresholds must be non-increasing.",
                    nameof(thresholds));
            }

            previous =
                threshold;
        }
    } // Complete ExplicitThresholdSchedule construction after its initialization steps.

    /// <summary>Proposes the acceptance threshold for the next search stage.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <returns>The proposed acceptance threshold.</returns>
    public double GetNextThreshold( // Proposes the acceptance threshold for the next search stage.
        in ThresholdAcceptingScheduleContext context) // Search state used by this operation.
    {
        long zeroBased =
            Math.Max(
                0L,
                context.CompletedThresholdLevels - 1L);

        int index =
            (int)Math.Min(
                zeroBased,
                _thresholds.Length - 1L);

        return
            _thresholds[index];
    }
}