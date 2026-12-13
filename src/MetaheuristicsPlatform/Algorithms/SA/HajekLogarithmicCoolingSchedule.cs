namespace MetaheuristicsPlatform.Algorithms.SA; // Keep the following types in the MetaheuristicsPlatform.Algorithms.SA namespace.

/// <summary>
/// Normalized logarithmic cooling law in the Hajek/Geman-Geman family.
/// </summary>
/// <remarks>
/// With k equal to the number of completed temperature levels,
/// T_k = T_0 ln(2) / ln(k + 2).
/// This is the shifted normalization of c / ln(1+t) that preserves T_0 at
/// artificial time t=1. Hajek's convergence result requires the constant c
/// to be at least the critical depth of the deepest non-global local minimum
/// under the theorem's communication assumptions.
/// DOI: 10.1287/moor.13.2.311.
/// </remarks>
public sealed class HajekLogarithmicCoolingSchedule : // Keep the state and operations for HajekLogarithmicCoolingSchedule together.
    ISimulatedAnnealingCoolingSchedule // Provide the ISimulatedAnnealingCoolingSchedule contract through this implementation.
{ // Keep the implementation and owned state for HajekLogarithmicCoolingSchedule within this type.
    /// <summary>Gets the stable identifier of the cooling schedule.</summary>
    public string Id => // Expose the id through this member.
        SimulatedAnnealingCoolingScheduleIds.Hajek1988; // Resolve the value returned as the id.

    /// <summary>Computes the next temperature proposed by this cooling law.</summary>
    /// <param name="context">Temperature and transition statistics available when the cooling level ends.</param>
    /// <returns>The temperature proposed for the next annealing level.</returns>
    public double GetNextTemperature( // Computes the next temperature proposed by this cooling law.
        in SimulatedAnnealingCoolingContext context) // Temperature and transition statistics available when the cooling level ends.
    { // Resolve the requested value from the available inputs and state.
        double denominator = // Keep the denominator local to the operation that uses it below.
            Math.Log( // Compute denominator from the inputs supplied in the following call.
                context.CompletedTemperatureLevels + // Include this value in the accumulated sum.
                2.0); // Include this value in the accumulated sum.

        return // Return the computed value without retaining local intermediate state.
            context.InitialTemperature * // Use this value as a factor in the product.
            Math.Log(2.0) / // Use this value as a factor in the product.
            denominator; // Use this denominator to scale the numerator.
    } // End the lookup after resolving the requested value or its failure path.
} // End the scope of the members that make up HajekLogarithmicCoolingSchedule.
