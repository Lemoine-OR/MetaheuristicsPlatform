namespace MetaheuristicsPlatform.Algorithms.SA;

/// <summary>
/// Adaptive decrement proposed by Triki, Collette and Siarry.
/// </summary>
/// <remarks>
/// T_(k+1) = T_k (1 - T_k Delta / Var_k).
/// Delta is an explicit target decrement scale and Var_k is the empirical
/// objective variance at the current temperature. If the finite-sample
/// estimate would make the physical temperature non-positive, the law is
/// saturated at zero and the optimizer subsequently applies its configured
/// minimum-temperature floor.
/// DOI: 10.1016/j.ejor.2004.03.035.
/// </remarks>
public sealed class TrikiAdaptiveCoolingSchedule :
    ISimulatedAnnealingStatisticalCoolingSchedule
{ // Keep the implementation and owned state for TrikiAdaptiveCoolingSchedule within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="targetMeanObjectiveDecrease">Target mean objective decrease used by the adaptive cooling law.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public TrikiAdaptiveCoolingSchedule( // Initializes the component with the supplied settings.
        double targetMeanObjectiveDecrease) // Target mean objective decrease used by the adaptive cooling law.
    { // Establish the initial state of TrikiAdaptiveCoolingSchedule.
        if (!double.IsFinite(
                targetMeanObjectiveDecrease) ||
            targetMeanObjectiveDecrease <= 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(targetMeanObjectiveDecrease));
        } // Keep the validation failure inside the guard condition.

        TargetMeanObjectiveDecrease =
            targetMeanObjectiveDecrease;
    } // Complete TrikiAdaptiveCoolingSchedule construction after its initialization steps.

    /// <summary>Target mean objective decrease used by the cooling law.</summary>
    public double TargetMeanObjectiveDecrease { get; } // Target mean objective decrease used by the cooling law.

    /// <summary>Gets the stable identifier of the cooling schedule.</summary>
    public string Id =>
        SimulatedAnnealingCoolingScheduleIds.TrikiEtAl2005;

    /// <summary>Computes the next temperature proposed by this cooling law.</summary>
    /// <param name="context">Temperature and transition statistics available when the cooling level ends.</param>
    /// <returns>The temperature proposed for the next annealing level.</returns>
    public double GetNextTemperature( // Computes the next temperature proposed by this cooling law.
        in SimulatedAnnealingCoolingContext context) // Temperature and transition statistics available when the cooling level ends.
    { // Resolve the requested value from the available inputs and state.
        if (context.LevelObjectiveSamples < 2)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Triki cooling requires at least two objective samples in the completed temperature level.");
        } // Continue into the operation only when the guard permits it.

        double variance =
            context.LevelObjectiveVariance;

        if (!double.IsFinite(variance) ||
            variance < 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Triki cooling requires a finite non-negative level objective variance.");
        } // Keep the validation failure inside the guard condition.

        if (variance == 0.0)
        {
            return 0.0;
        }

        double factor =
            1.0 -
            context.CurrentTemperature *
            TargetMeanObjectiveDecrease /
            variance;

        if (factor <= 0.0)
        {
            return 0.0;
        }

        return
            context.CurrentTemperature *
            factor;
    } // End the lookup after resolving the requested value or its failure path.
} // End the scope of the members that make up TrikiAdaptiveCoolingSchedule.
