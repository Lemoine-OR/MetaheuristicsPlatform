namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive;

/// <summary>Keeps the differential-evolution population budget constant.</summary>
public sealed class ConstantDePopulationSizePolicy :
    IDePopulationSizePolicy
{
    /// <summary>Gets the stable identifier of the population-size policy.</summary>
    public string Id =>
        "constant";

    /// <summary>Selects the target population size for the supplied run state.</summary>
    /// <param name="context">Run state available to the population-size schedule.</param>
    /// <returns>The target number of active candidates.</returns>
    public int GetTargetPopulationSize( // Selects the target population size for the supplied run state.
        in DePopulationSizeContext context) // Run state available to the population-size schedule.
    {
        Validate(
            in context);

        return context.InitialPopulationSize;
    }

    private static void Validate(
        in DePopulationSizeContext context)
    { // Check the preconditions handled by Validate.
        if (context.InitialPopulationSize <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(context));
        }

        if (context.MinimumPopulationSize <= 0 ||
            context.MinimumPopulationSize >
                context.InitialPopulationSize)
        {
            throw new ArgumentOutOfRangeException(
                nameof(context));
        }
    } // Return normally once the applicable validation checks have passed.
}