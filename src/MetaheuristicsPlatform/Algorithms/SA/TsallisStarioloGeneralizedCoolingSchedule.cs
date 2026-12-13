namespace MetaheuristicsPlatform.Algorithms.SA; // Keep the following types in the MetaheuristicsPlatform.Algorithms.SA namespace.

/// <summary>
/// Visiting-temperature cooling law from Tsallis-Stariolo generalized
/// simulated annealing.
/// </summary>
/// <remarks>
/// For artificial time t >= 1:
/// T_q(t) = T_q(1) (2^(q-1)-1) / ((1+t)^(q-1)-1).
/// The q -> 1 limit is logarithmic cooling and q = 2 is the Szu-Hartley
/// inverse-linear law. The full GSA algorithm also changes visiting and
/// acceptance distributions; this class implements only Eq. (14)'s
/// temperature law.
/// DOI: 10.1016/S0378-4371(96)00271-3.
/// </remarks>
public sealed class TsallisStarioloGeneralizedCoolingSchedule : // Keep the state and operations for TsallisStarioloGeneralizedCoolingSchedule together.
    ISimulatedAnnealingCoolingSchedule // Provide the ISimulatedAnnealingCoolingSchedule contract through this implementation.
{ // Keep the implementation and owned state for TsallisStarioloGeneralizedCoolingSchedule within this type.
    private const double LogarithmicLimitTolerance = // Keep the logarithmic limit tolerance as state owned by this type.
        1e-10; // Provide the initial value for the logarithmic limit tolerance.

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="visitingQ">Generalized visiting coefficient used to compute temperature.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public TsallisStarioloGeneralizedCoolingSchedule( // Initializes the component with the supplied settings.
        double visitingQ) // Generalized visiting coefficient used to compute temperature.
    { // Establish the initial state of TsallisStarioloGeneralizedCoolingSchedule.
        if (!double.IsFinite(visitingQ) || // Reject the invalid input or state before the remaining operation can use it.
            visitingQ < 1.0 || // Allow this condition as an alternative to the preceding predicate.
            visitingQ >= 3.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(visitingQ), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                "The implemented Tsallis-Stariolo visiting-q range is 1 <= q < 3."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        VisitingQ = // Set the visiting q for later work on this path.
            visitingQ; // Use this value for the visiting q update.
    } // Complete TsallisStarioloGeneralizedCoolingSchedule construction after its initialization steps.

    /// <summary>Generalized visiting coefficient used by the cooling law.</summary>
    public double VisitingQ { get; } // Generalized visiting coefficient used by the cooling law.

    /// <summary>Gets the stable identifier of the cooling schedule.</summary>
    public string Id => // Expose the id through this member.
        SimulatedAnnealingCoolingScheduleIds.TsallisStariolo1996; // Resolve the value returned as the id.

    /// <summary>Computes the next temperature proposed by this cooling law.</summary>
    /// <param name="context">Temperature and transition statistics available when the cooling level ends.</param>
    /// <returns>The temperature proposed for the next annealing level.</returns>
    public double GetNextTemperature( // Computes the next temperature proposed by this cooling law.
        in SimulatedAnnealingCoolingContext context) // Temperature and transition statistics available when the cooling level ends.
    { // Resolve the requested value from the available inputs and state.
        double artificialTime = // Keep the artificial time local to the operation that uses it below.
            context.CompletedTemperatureLevels + // Include this value in the accumulated sum.
            1.0; // Include this value in the accumulated sum.

        double qMinusOne = // Keep the q minus one local to the operation that uses it below.
            VisitingQ - // Use the visiting q as the starting value of the difference.
            1.0; // Subtract this value from the first term.

        if (Math.Abs(qMinusOne) <= // Enter this case when the value reaches the lower side of the comparison boundary.
            LogarithmicLimitTolerance) // Use the logarithmic limit tolerance on the right side of the range comparison.
        { // Resolve this case immediately instead of running the rest of the operation.
            return // Return the computed value without retaining local intermediate state.
                context.InitialTemperature * // Use this value as a factor in the product.
                Math.Log(2.0) / // Use this value as a factor in the product.
                Math.Log( // Use this denominator to scale the numerator.
                    1.0 + // Include this value in the accumulated sum.
                    artificialTime); // Include the artificial time in the accumulated sum.
        } // Continue into the remaining work only when this early-return condition does not hold.

        double numerator = // Keep the numerator local to the operation that uses it below.
            Math.Pow( // Apply the specified exponent to the supplied base.
                2.0, // Use this fixed numeric input at argument 1 of Pow.
                qMinusOne) - // Supply qMinusOne as input 2 to Pow.
            1.0; // Subtract this value from the first term.

        double denominator = // Keep the denominator local to the operation that uses it below.
            Math.Pow( // Apply the specified exponent to the supplied base.
                1.0 + // Include this value in the accumulated sum.
                artificialTime, // Include the artificial time in the accumulated sum.
                qMinusOne) - // Supply qMinusOne as input 2 to Pow.
            1.0; // Subtract this value from the first term.

        return // Return the computed value without retaining local intermediate state.
            context.InitialTemperature * // Use this value as a factor in the product.
            numerator / // Use the numerator as a factor in the product.
            denominator; // Use this denominator to scale the numerator.
    } // End the lookup after resolving the requested value or its failure path.
} // End the scope of the members that make up TsallisStarioloGeneralizedCoolingSchedule.
