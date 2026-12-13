namespace MetaheuristicsPlatform.Algorithms.SA;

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
public sealed class SzuHartleyFastCauchyCoolingSchedule :
    ISimulatedAnnealingCoolingSchedule
{ // Keep the implementation and owned state for SzuHartleyFastCauchyCoolingSchedule within this type.
    /// <summary>Gets the stable identifier of the cooling schedule.</summary>
    public string Id =>
        SimulatedAnnealingCoolingScheduleIds.SzuHartley1987;

    /// <summary>Computes the next temperature proposed by this cooling law.</summary>
    /// <param name="context">Temperature and transition statistics available when the cooling level ends.</param>
    /// <returns>The temperature proposed for the next annealing level.</returns>
    public double GetNextTemperature( // Computes the next temperature proposed by this cooling law.
        in SimulatedAnnealingCoolingContext context) => // Temperature and transition statistics available when the cooling level ends.
        context.InitialTemperature /
        (context.CompletedTemperatureLevels +
         1.0);
} // End the scope of the members that make up SzuHartleyFastCauchyCoolingSchedule.
