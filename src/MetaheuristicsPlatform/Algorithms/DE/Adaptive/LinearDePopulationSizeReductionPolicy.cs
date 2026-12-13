namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>
/// Linear population-size reduction schedule used by the L-SHADE family.
///
/// The target size is linearly interpolated from the initial population toward
/// the minimum population according to consumed function evaluations.
/// </summary>
public sealed class LinearDePopulationSizeReductionPolicy :
    IDePopulationSizePolicy
{ // Keep the implementation and owned state for LinearDePopulationSizeReductionPolicy within this type.
    /// <summary>Gets the stable identifier of the population-size policy.</summary>
    public string Id =>
        "linear-evaluation-budget";

    /// <summary>Selects the target population size for the supplied run state.</summary>
    /// <param name="context">Run state available to the population-size schedule.</param>
    /// <returns>The target number of active candidates.</returns>
    public int GetTargetPopulationSize( // Selects the target population size for the supplied run state.
        in DePopulationSizeContext context) // Run state available to the population-size schedule.
    { // Resolve the requested value from the available inputs and state.
        Validate(
            in context); // Pass the context carrying run state and services to Validate.

        long boundedEvaluations =
            Math.Clamp( // Project the value into the lower and upper limits supplied below.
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
            target, // Pass the target candidate index to Clamp.
            context.MinimumPopulationSize,
            context.InitialPopulationSize);
    } // End the lookup after resolving the requested value or its failure path.

    private static void Validate(
        in DePopulationSizeContext context)
    { // Check the preconditions handled by Validate.
        if (context.InitialPopulationSize <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(context));
        } // Continue into the operation only when the guard permits it.

        if (context.MinimumPopulationSize <= 0 ||
            context.MinimumPopulationSize >
                context.InitialPopulationSize)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(context));
        } // Continue into the operation only when the guard permits it.

        if (context.MaximumFunctionEvaluations <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(context));
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up LinearDePopulationSizeReductionPolicy.