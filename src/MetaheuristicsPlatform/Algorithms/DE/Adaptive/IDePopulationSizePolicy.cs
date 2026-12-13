namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive;

/// <summary>Defines how an adaptive DE run selects its target population size.</summary>
public interface IDePopulationSizePolicy
{
    /// <summary>Gets the stable identifier of the population-size policy.</summary>
    string Id { get; }

    /// <summary>Selects the target population size for the supplied run state.</summary>
    /// <param name="context">Run state available to the population-size schedule.</param>
    /// <returns>The target number of active candidates.</returns>
    int GetTargetPopulationSize(
        in DePopulationSizeContext context);
}