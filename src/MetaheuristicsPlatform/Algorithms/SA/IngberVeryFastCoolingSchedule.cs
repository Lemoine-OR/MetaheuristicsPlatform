namespace MetaheuristicsPlatform.Algorithms.SA; // Keep the following types in the MetaheuristicsPlatform.Algorithms.SA namespace.

/// <summary>
/// Dimension-dependent very-fast cooling law introduced by Ingber.
/// </summary>
/// <remarks>
/// T_k = T_0 exp(-c k^(1/D)).
/// The original VFSR/ASA framework also uses parameter-specific generating
/// distributions and re-annealing. This class intentionally implements only
/// the published temperature law.
/// DOI: 10.1016/0895-7177(89)90202-1.
/// </remarks>
public sealed class IngberVeryFastCoolingSchedule : // Keep the state and operations for IngberVeryFastCoolingSchedule together.
    ISimulatedAnnealingCoolingSchedule // Provide the ISimulatedAnnealingCoolingSchedule contract through this implementation.
{ // Keep the implementation and owned state for IngberVeryFastCoolingSchedule within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="dimension">Number of coordinates per solution or archived vector.</param>
    /// <param name="c">Positive coefficient controlling the rate of the very-fast temperature decrease.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public IngberVeryFastCoolingSchedule( // Initializes the component with the supplied settings.
        int dimension, // Number of coordinates per solution or archived vector.
        double c) // Positive coefficient controlling the rate of the very-fast temperature decrease.
    { // Establish the initial state of IngberVeryFastCoolingSchedule.
        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(dimension)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(c) || // Reject the invalid input or state before the remaining operation can use it.
            c <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(c)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        Dimension = dimension; // Set the dimension for later work on this path.
        C = c; // Set the c for later work on this path.
    } // Complete IngberVeryFastCoolingSchedule construction after its initialization steps.

    /// <summary>Number of coordinates per solution.</summary>
    public int Dimension { get; } // Number of coordinates per solution.

    /// <summary>The coefficient in the exponent of the very-fast cooling schedule.</summary>
    public double C { get; } // The coefficient in the exponent of the very-fast cooling schedule.

    /// <summary>Gets the stable identifier of the cooling schedule.</summary>
    public string Id => // Expose the id through this member.
        SimulatedAnnealingCoolingScheduleIds.Ingber1989; // Resolve the value returned as the id.

    /// <summary>Computes the next temperature proposed by this cooling law.</summary>
    /// <param name="context">Temperature and transition statistics available when the cooling level ends.</param>
    /// <returns>The temperature proposed for the next annealing level.</returns>
    public double GetNextTemperature( // Computes the next temperature proposed by this cooling law.
        in SimulatedAnnealingCoolingContext context) // Temperature and transition statistics available when the cooling level ends.
    { // Resolve the requested value from the available inputs and state.
        double annealingTime = // Keep the annealing time local to the operation that uses it below.
            context.CompletedTemperatureLevels; // Read the current completed temperature levels into the local annealing time.

        double exponent = // Keep the exponent local to the operation that uses it below.
            Math.Pow( // Apply the specified exponent to the supplied base.
                annealingTime, // Supply annealingTime as input 1 to Pow.
                1.0 / Dimension); // Use the normalized result as input 2 to Pow.

        return // Return the computed value without retaining local intermediate state.
            context.InitialTemperature * // Use this value as a factor in the product.
            Math.Exp( // Use this value as a factor in the product.
                -C * // Use this value as a factor in the product.
                exponent); // Use the exponent as a factor in the product.
    } // End the lookup after resolving the requested value or its failure path.
} // End the scope of the members that make up IngberVeryFastCoolingSchedule.
