namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>
/// Linear population-size reduction schedule used by the L-SHADE family.
///
/// The target size is linearly interpolated from the initial population toward
/// the minimum population according to consumed function evaluations.
/// </summary>
public sealed class LinearDePopulationSizeReductionPolicy : // Keep the state and operations for LinearDePopulationSizeReductionPolicy together.
    IDePopulationSizePolicy // Provide the IDePopulationSizePolicy contract through this implementation.
{ // Keep the implementation and owned state for LinearDePopulationSizeReductionPolicy within this type.
    /// <summary>Gets the stable identifier of the population-size policy.</summary>
    public string Id => // Expose the id through this member.
        "linear-evaluation-budget"; // Resolve the value returned as the id.

    /// <summary>Selects the target population size for the supplied run state.</summary>
    /// <param name="context">Run state available to the population-size schedule.</param>
    /// <returns>The target number of active candidates.</returns>
    public int GetTargetPopulationSize( // Selects the target population size for the supplied run state.
        in DePopulationSizeContext context) // Run state available to the population-size schedule.
    { // Resolve the requested value from the available inputs and state.
        Validate( // Check the preconditions enforced by Validate before continuing.
            in context); // Pass the context carrying run state and services to Validate.

        long boundedEvaluations = // Keep the bounded evaluations local to the operation that uses it below.
            Math.Clamp( // Project the value into the lower and upper limits supplied below.
                context.FunctionEvaluations, // Project this proposed value into the permitted interval.
                0L, // Supply the smallest value admitted by the projection.
                context.MaximumFunctionEvaluations); // Supply the largest value admitted by the projection.

        double progress = // Keep the progress local to the operation that uses it below.
            (double)boundedEvaluations / // Use this value as the numerator.
            context.MaximumFunctionEvaluations; // Use this denominator to scale the numerator.

        double interpolated = // Keep the interpolated local to the operation that uses it below.
            context.InitialPopulationSize + // Include this value in the accumulated sum.
            (context.MinimumPopulationSize - // Use this value as a factor in the product.
                context.InitialPopulationSize) * // Subtract this value from the first term.
            progress; // Use the progress as a factor in the product.

        int target = // Keep the target local to the operation that uses it below.
            (int)Math.Round( // Provide the initial value for the target.
                interpolated, // Supply interpolated as input 1 to Round.
                MidpointRounding.AwayFromZero); // Use MidpointRounding's away from zero as an input to Round.

        return Math.Clamp( // Return the result of the operation configured by the following arguments.
            target, // Pass the target candidate index to Clamp.
            context.MinimumPopulationSize, // Supply the smallest value admitted by the projection.
            context.InitialPopulationSize); // Supply the largest value admitted by the projection.
    } // End the lookup after resolving the requested value or its failure path.

    private static void Validate( // Check the supplied state or options before letting downstream operations use them.
        in DePopulationSizeContext context) // Use the context carrying run state and services supplied by the caller.
    { // Check the preconditions handled by Validate.
        if (context.InitialPopulationSize <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(context)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (context.MinimumPopulationSize <= 0 || // Reject the invalid input or state before the remaining operation can use it.
            context.MinimumPopulationSize > // Use this value on the left side of the range comparison.
                context.InitialPopulationSize) // Use this value on the right side of the range comparison.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(context)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (context.MaximumFunctionEvaluations <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(context)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up LinearDePopulationSizeReductionPolicy.