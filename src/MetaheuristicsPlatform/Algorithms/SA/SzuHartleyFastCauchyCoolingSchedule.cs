namespace MetaheuristicsPlatform.Algorithms.SA; // Keep the following types in the MetaheuristicsPlatform.Algorithms.SA namespace.

/// <summary>
/// Inverse-linear cooling law used by Szu-Hartley fast simulated annealing.
/// </summary>
/// <remarks>
/// T_k = T_0 / (k + 1), where k is the number of completed temperature levels.
/// In the original Fast Simulated Annealing algorithm this law is coupled to a
/// Cauchy visiting distribution. This class implements only the temperature
/// law and does not claim to reproduce the full FSA algorithm.
/// DOI: 10.1016/0375-9601(87)90796-1.
/// </remarks>
public sealed class SzuHartleyFastCauchyCoolingSchedule : // Keep the state and operations for SzuHartleyFastCauchyCoolingSchedule together.
    ISimulatedAnnealingCoolingSchedule // Provide the ISimulatedAnnealingCoolingSchedule contract through this implementation.
{ // Keep the implementation and owned state for SzuHartleyFastCauchyCoolingSchedule within this type.
    /// <summary>Gets the stable identifier of the cooling schedule.</summary>
    public string Id => // Expose the id through this member.
        SimulatedAnnealingCoolingScheduleIds.SzuHartley1987; // Resolve the value returned as the id.

    /// <summary>Computes the next temperature proposed by this cooling law.</summary>
    /// <param name="context">Temperature and transition statistics available when the cooling level ends.</param>
    /// <returns>The temperature proposed for the next annealing level.</returns>
    public double GetNextTemperature( // Computes the next temperature proposed by this cooling law.
        in SimulatedAnnealingCoolingContext context) => // Temperature and transition statistics available when the cooling level ends.
        context.InitialTemperature / // Use this value as the numerator.
        (context.CompletedTemperatureLevels + // Use this denominator to scale the numerator.
         1.0); // Include this value in the accumulated sum.
} // End the scope of the members that make up SzuHartleyFastCauchyCoolingSchedule.
