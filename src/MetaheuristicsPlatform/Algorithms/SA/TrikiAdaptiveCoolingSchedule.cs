namespace MetaheuristicsPlatform.Algorithms.SA; // Keep the following types in the MetaheuristicsPlatform.Algorithms.SA namespace.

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
public sealed class TrikiAdaptiveCoolingSchedule : // Keep the state and operations for TrikiAdaptiveCoolingSchedule together.
    ISimulatedAnnealingStatisticalCoolingSchedule // Provide the ISimulatedAnnealingStatisticalCoolingSchedule contract through this implementation.
{ // Keep the implementation and owned state for TrikiAdaptiveCoolingSchedule within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="targetMeanObjectiveDecrease">Target mean objective decrease used by the adaptive cooling law.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public TrikiAdaptiveCoolingSchedule( // Initializes the component with the supplied settings.
        double targetMeanObjectiveDecrease) // Target mean objective decrease used by the adaptive cooling law.
    { // Establish the initial state of TrikiAdaptiveCoolingSchedule.
        if (!double.IsFinite( // Reject the invalid input or state before the remaining operation can use it.
                targetMeanObjectiveDecrease) || // Supply targetMeanObjectiveDecrease as input 1 to IsFinite.
            targetMeanObjectiveDecrease <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(targetMeanObjectiveDecrease)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        TargetMeanObjectiveDecrease = // Set the target mean objective decrease for later work on this path.
            targetMeanObjectiveDecrease; // Use this value for the target mean objective decrease update.
    } // Complete TrikiAdaptiveCoolingSchedule construction after its initialization steps.

    /// <summary>Target mean objective decrease used by the cooling law.</summary>
    public double TargetMeanObjectiveDecrease { get; } // Target mean objective decrease used by the cooling law.

    /// <summary>Gets the stable identifier of the cooling schedule.</summary>
    public string Id => // Expose the id through this member.
        SimulatedAnnealingCoolingScheduleIds.TrikiEtAl2005; // Resolve the value returned as the id.

    /// <summary>Computes the next temperature proposed by this cooling law.</summary>
    /// <param name="context">Temperature and transition statistics available when the cooling level ends.</param>
    /// <returns>The temperature proposed for the next annealing level.</returns>
    public double GetNextTemperature( // Computes the next temperature proposed by this cooling law.
        in SimulatedAnnealingCoolingContext context) // Temperature and transition statistics available when the cooling level ends.
    { // Resolve the requested value from the available inputs and state.
        if (context.LevelObjectiveSamples < 2) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Triki cooling requires at least two objective samples in the completed temperature level."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        double variance = // Keep the variance local to the operation that uses it below.
            context.LevelObjectiveVariance; // Read the current level objective variance into the local variance.

        if (!double.IsFinite(variance) || // Reject the invalid input or state before the remaining operation can use it.
            variance < 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Triki cooling requires a finite non-negative level objective variance."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.

        if (variance == 0.0) // Apply the case that requires these values to match.
        { // Resolve this case immediately instead of running the rest of the operation.
            return 0.0; // Report the fixed numeric outcome for this case.
        } // Continue into the remaining work only when this early-return condition does not hold.

        double factor = // Keep the factor local to the operation that uses it below.
            1.0 - // Use this value as the starting value of the difference.
            context.CurrentTemperature * // Use this value as a factor in the product.
            TargetMeanObjectiveDecrease / // Use the target mean objective decrease as a factor in the product.
            variance; // Use this denominator to scale the numerator.

        if (factor <= 0.0) // Enter this case when the value reaches the lower side of the comparison boundary.
        { // Resolve this case immediately instead of running the rest of the operation.
            return 0.0; // Report the fixed numeric outcome for this case.
        } // Continue into the remaining work only when this early-return condition does not hold.

        return // Return the computed value without retaining local intermediate state.
            context.CurrentTemperature * // Use this value as a factor in the product.
            factor; // Use the factor as a factor in the product.
    } // End the lookup after resolving the requested value or its failure path.
} // End the scope of the members that make up TrikiAdaptiveCoolingSchedule.
