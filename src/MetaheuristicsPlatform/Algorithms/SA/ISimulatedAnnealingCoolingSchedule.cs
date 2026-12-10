namespace MetaheuristicsPlatform.Algorithms.SA;

/// <summary>Defines the temperature update applied after a completed annealing level.</summary>
public interface ISimulatedAnnealingCoolingSchedule
{
    /// <summary>Gets the stable identifier of the cooling schedule.</summary>
    string Id { get; }

    /// <summary>Proposes a temperature for the next level.</summary>
    /// <param name="context">Run temperatures, counters, and any collected statistics for the completed level.</param>
    /// <returns>A finite nonnegative temperature before the optimizer applies its configured floor.</returns>
    /// <remarks>Schedules that require objective moments must implement <see cref="ISimulatedAnnealingStatisticalCoolingSchedule"/>.</remarks>
    double GetNextTemperature(
        in SimulatedAnnealingCoolingContext context);
}