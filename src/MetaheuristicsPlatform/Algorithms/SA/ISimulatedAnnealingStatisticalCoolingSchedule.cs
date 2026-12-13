namespace MetaheuristicsPlatform.Algorithms.SA; // Group the marker with the schedules understood by the optimizer.

/// <summary>
/// Marker for cooling schedules that require objective statistics measured
/// over the just-completed fixed-temperature level.
/// </summary>
public interface ISimulatedAnnealingStatisticalCoolingSchedule : // Opt a schedule into collecting objective moments at fixed temperature.
    ISimulatedAnnealingCoolingSchedule // Reuse the standard completed-level update call.
{ // There are no additional methods because the context carries the moments.
} // The optimizer checks the marker before accumulating objective samples.
