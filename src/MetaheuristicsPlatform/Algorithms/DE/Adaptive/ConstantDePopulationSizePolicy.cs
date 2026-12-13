namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>Keeps the differential-evolution population budget constant.</summary>
public sealed class ConstantDePopulationSizePolicy : // Keep the state and operations for ConstantDePopulationSizePolicy together.
    IDePopulationSizePolicy // Provide the IDePopulationSizePolicy contract through this implementation.
{ // Keep the implementation and owned state for ConstantDePopulationSizePolicy within this type.
    /// <summary>Gets the stable identifier of the population-size policy.</summary>
    public string Id => // Expose the id through this member.
        "constant"; // Resolve the value returned as the id.

    /// <summary>Selects the target population size for the supplied run state.</summary>
    /// <param name="context">Run state available to the population-size schedule.</param>
    /// <returns>The target number of active candidates.</returns>
    public int GetTargetPopulationSize( // Selects the target population size for the supplied run state.
        in DePopulationSizeContext context) // Run state available to the population-size schedule.
    { // Resolve the requested value from the available inputs and state.
        Validate( // Check the preconditions enforced by Validate before continuing.
            in context); // Pass the context carrying run state and services to Validate.

        return context.InitialPopulationSize; // Expose the resulting initial population size to the caller.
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
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up ConstantDePopulationSizePolicy.