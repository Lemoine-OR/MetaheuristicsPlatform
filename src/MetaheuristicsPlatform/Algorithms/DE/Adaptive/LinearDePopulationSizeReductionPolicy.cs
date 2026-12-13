namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive;

/// <summary>
/// Linear population-size reduction schedule used by the L-SHADE family.
///
/// The target size is linearly interpolated from the initial population toward
/// the minimum population according to consumed function evaluations.
/// </summary>
public sealed class LinearDePopulationSizeReductionPolicy :
    IDePopulationSizePolicy
{
    /// <summary>Gets the stable identifier of the population-size policy.</summary>
    public string Id =>
        "linear-evaluation-budget";

    /// <summary>Selects the target population size for the supplied run state.</summary>
    /// <param name="context">Run state available to the population-size schedule.</param>
    /// <returns>The target number of active candidates.</returns>
    public int GetTargetPopulationSize( // Selects the target population size for the supplied run state.
        in DePopulationSizeContext context) // Run state available to the population-size schedule.
    {
        Validate(
            in context);

        long boundedEvaluations =
            Math.Clamp(
                context.FunctionEvaluations,
                0L,
                context.MaximumFunctionEvaluations);

        double progress =
            (double)boundedEvaluations /
            context.MaximumFunctionEvaluations;

        double interpolated =
            context.InitialPopulationSize +
            (context.MinimumPopulationSize -
                context.InitialPopulationSize) *
            progress;

        int target =
            (int)Math.Round(
                interpolated,
                MidpointRounding.AwayFromZero);

        return Math.Clamp(
            target,
            context.MinimumPopulationSize,
            context.InitialPopulationSize);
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

        if (context.MaximumFunctionEvaluations <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(context));
        }
    } // Return normally once the applicable validation checks have passed.
}