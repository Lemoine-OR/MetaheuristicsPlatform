namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>Defines how an adaptive DE run selects its target population size.</summary>
public interface IDePopulationSizePolicy // Defines how an adaptive DE run selects its target population size.
{ // Keep the implementation and owned state for IDePopulationSizePolicy within this type.
    /// <summary>Gets the stable identifier of the population-size policy.</summary>
    string Id { get; } // Gets the stable identifier of the population-size policy.

    /// <summary>Selects the target population size for the supplied run state.</summary>
    /// <param name="context">Run state available to the population-size schedule.</param>
    /// <returns>The target number of active candidates.</returns>
    int GetTargetPopulationSize( // Selects the target population size for the supplied run state.
        in DePopulationSizeContext context); // Run state available to the population-size schedule.
} // End the scope of the members that make up IDePopulationSizePolicy.