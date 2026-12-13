namespace MetaheuristicsPlatform.Algorithms.SA;

/// <summary>
/// Statistical cooling decrement associated with Aarts and van Laarhoven.
/// </summary>
/// <remarks>
/// T_(k+1) = T_k / (1 + T_k ln(1+delta)/(3 sigma_k)),
/// where sigma_k is the empirical standard deviation of objective values at
/// the current temperature level.
/// </remarks>
public sealed class AartsVanLaarhovenStatisticalCoolingSchedule :
    ISimulatedAnnealingStatisticalCoolingSchedule
{ // Keep the implementation and owned state for AartsVanLaarhovenStatisticalCoolingSchedule within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="delta">Parameter controlling the magnitude of the statistical temperature update.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public AartsVanLaarhovenStatisticalCoolingSchedule( // Initializes the component with the supplied settings.
        double delta = 0.1) // Parameter controlling the magnitude of the statistical temperature update.
    { // Establish the initial state of AartsVanLaarhovenStatisticalCoolingSchedule.
        if (!double.IsFinite(delta) ||
            delta <= 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(delta));
        } // Keep the validation failure inside the guard condition.

        Delta = delta;
    } // Complete AartsVanLaarhovenStatisticalCoolingSchedule construction after its initialization steps.

    /// <summary>The statistical-distance parameter controlling the cooling step.</summary>
    public double Delta { get; } // The statistical-distance parameter controlling the cooling step.

    /// <summary>Gets the stable identifier of the cooling schedule.</summary>
    public string Id =>
        SimulatedAnnealingCoolingScheduleIds.AartsVanLaarhoven1985;

    /// <summary>Computes the next temperature proposed by this cooling law.</summary>
    /// <param name="context">Temperature and transition statistics available when the cooling level ends.</param>
    /// <returns>The temperature proposed for the next annealing level.</returns>
    public double GetNextTemperature( // Computes the next temperature proposed by this cooling law.
        in SimulatedAnnealingCoolingContext context) // Temperature and transition statistics available when the cooling level ends.
    { // Resolve the requested value from the available inputs and state.
        double sigma =
            RequireStandardDeviation( // Compute sigma from the inputs supplied in the following call.
                in context); // Pass the context carrying run state and services to RequireStandardDeviation.

        if (sigma == 0.0)
        {
            return 0.0;
        }

        double denominator =
            1.0 +
            context.CurrentTemperature *
            Math.Log(
                1.0 +
                Delta) /
            (3.0 *
             sigma);

        return
            context.CurrentTemperature /
            denominator;
    } // End the lookup after resolving the requested value or its failure path.

    private static double RequireStandardDeviation(
        in SimulatedAnnealingCoolingContext context) // Use the context carrying run state and services supplied by the caller.
    { // Prepare the local state needed to produce the result of RequireStandardDeviation.
        if (context.LevelObjectiveSamples < 2)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Aarts-van Laarhoven cooling requires at least two objective samples in the completed temperature level.");
        } // Continue into the operation only when the guard permits it.

        double variance =
            context.LevelObjectiveVariance;

        if (!double.IsFinite(variance) ||
            variance < 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Aarts-van Laarhoven cooling requires a finite non-negative level objective variance.");
        } // Keep the validation failure inside the guard condition.

        return
            Math.Sqrt( // Take the square root of the expression assembled below.
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    0.0, // Use this as the first value in the max comparison.
                    variance)); // Compare against this second value before choosing the max.
    } // End RequireStandardDeviation after resolving its result or failure path.
} // End the scope of the members that make up AartsVanLaarhovenStatisticalCoolingSchedule.
