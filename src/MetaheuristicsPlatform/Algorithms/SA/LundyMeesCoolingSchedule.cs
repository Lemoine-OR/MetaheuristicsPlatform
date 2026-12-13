namespace MetaheuristicsPlatform.Algorithms.SA; // Keep the following types in the MetaheuristicsPlatform.Algorithms.SA namespace.

/// <summary>
/// Lundy-Mees cooling: T_next = T / (1 + beta * T).
/// </summary>
/// <remarks>
/// M. Lundy, A. Mees,
/// "Convergence of an annealing algorithm",
/// Mathematical Programming 34(1), 111-124, 1986.
/// DOI: 10.1007/BF01582166.
/// </remarks>
public sealed class LundyMeesCoolingSchedule : // Keep the state and operations for LundyMeesCoolingSchedule together.
    ISimulatedAnnealingCoolingSchedule // Provide the ISimulatedAnnealingCoolingSchedule contract through this implementation.
{ // Keep the implementation and owned state for LundyMeesCoolingSchedule within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="beta">Coefficient controlling the temperature decrement in Lundy–Mees cooling.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public LundyMeesCoolingSchedule( // Initializes the component with the supplied settings.
        double beta) // Coefficient controlling the temperature decrement in Lundy–Mees cooling.
    { // Establish the initial state of LundyMeesCoolingSchedule.
        if (!double.IsFinite(beta) || // Reject the invalid input or state before the remaining operation can use it.
            beta <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(beta)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        Beta = beta; // Set the beta for later work on this path.
    } // Complete LundyMeesCoolingSchedule construction after its initialization steps.

    /// <summary>Gets the stable identifier of the cooling schedule.</summary>
    public string Id => // Expose the id through this member.
        "lundy-mees-1986"; // Resolve the value returned as the id.

    /// <summary>The coefficient controlling the decrement in the Lundy–Mees schedule.</summary>
    public double Beta { get; } // The coefficient controlling the decrement in the Lundy–Mees schedule.

    /// <summary>Computes the next temperature proposed by this cooling law.</summary>
    /// <param name="context">Temperature and transition statistics available when the cooling level ends.</param>
    /// <returns>The temperature proposed for the next annealing level.</returns>
    public double GetNextTemperature( // Computes the next temperature proposed by this cooling law.
        in SimulatedAnnealingCoolingContext context) // Temperature and transition statistics available when the cooling level ends.
    { // Resolve the requested value from the available inputs and state.
        double temperature = // Keep the temperature local to the operation that uses it below.
            context.CurrentTemperature; // Read the current current temperature into the local temperature.

        if (!double.IsFinite(temperature) || // Reject the invalid input or state before the remaining operation can use it.
            temperature <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(context)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        return // Return the computed value without retaining local intermediate state.
            temperature / // Use the current temperature as the numerator.
            (1.0 + // Use this denominator to scale the numerator.
             Beta * // Use the beta as a factor in the product.
             temperature); // Use the current temperature in the multiplicative term.
    } // End the lookup after resolving the requested value or its failure path.
} // End the scope of the members that make up LundyMeesCoolingSchedule.