namespace MetaheuristicsPlatform.Algorithms.SA; // Group the policy contract with the optimizer that invokes it.

/// <summary>Defines the temperature update applied after a completed annealing level.</summary>
public interface ISimulatedAnnealingCoolingSchedule // Allow callers to select interchangeable temperature update laws.
{ // The contract exposes identity and the proposal for the next level.
    /// <summary>Gets the stable identifier of the cooling schedule.</summary>
    string Id { get; } // Keep experiment metadata tied to the selected cooling law.

    /// <summary>Proposes a temperature for the next level.</summary>
    /// <param name="context">Run temperatures, counters, and any collected statistics for the completed level.</param>
    /// <returns>A finite nonnegative temperature before the optimizer applies its configured floor.</returns>
    /// <remarks>Schedules that require objective moments must implement <see cref="ISimulatedAnnealingStatisticalCoolingSchedule"/>.</remarks>
    double GetNextTemperature( // Each completed level can yield a fresh temperature proposal.
        in SimulatedAnnealingCoolingContext context); // Read the completed-level state by readonly reference.
} // The optimizer retains control of applying the floor and starting the next level.
