using MetaheuristicsPlatform.Algorithms.DE.Execution; // Bring the MetaheuristicsPlatform.Algorithms.DE.Execution contracts into scope for this file.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.
using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.DE; // Keep the following types in the MetaheuristicsPlatform.Algorithms.DE namespace.

/// <summary>
/// Fixed-parameter classical Differential Evolution configuration.
/// </summary>
public sealed class DifferentialEvolutionParameters : // Keep the state and operations for DifferentialEvolutionParameters together.
    IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through this implementation.
{ // Keep the implementation and owned state for DifferentialEvolutionParameters within this type.
    /// <summary>Gets the configured population size for the search.</summary>
    public int PopulationSize { get; init; } = // Pass the configured population budget to the algorithm.
        50; // Expose the population size through the property's declared accessors.

    /// <summary>Differential weight F.</summary>
    public double DifferentialWeight { get; init; } = // Expose the differential weight through this member.
        0.5; // Expose the differential weight through the property's declared accessors.

    /// <summary>Crossover probability CR.</summary>
    public double CrossoverProbability { get; init; } = // Expose the crossover probability through this member.
        0.9; // Expose the crossover probability through the property's declared accessors.

    /// <summary>Gets the configured mutation strategy for the search.</summary>
    /// <remarks>The property initializer supplies <c>DeMutationStrategy.Rand1</c>.</remarks>
    public DeMutationStrategy MutationStrategy { get; init; } = // Expose the mutation strategy through this member.
        DeMutationStrategy.Rand1; // Expose the mutation strategy through the property's declared accessors.

    /// <summary>Gets the configured crossover strategy for the search.</summary>
    /// <remarks>The property initializer supplies <c>DeCrossoverStrategy.Binomial</c>.</remarks>
    public DeCrossoverStrategy CrossoverStrategy { get; init; } = // Expose the crossover strategy through this member.
        DeCrossoverStrategy.Binomial; // Expose the crossover strategy through the property's declared accessors.

    /// <summary>Policy used to handle candidate coordinates outside the search bounds.</summary>
    public DeBoundaryHandling BoundaryHandling { get; init; } = // Expose the boundary handling through this member.
        DeBoundaryHandling.Clamp; // Expose the boundary handling through the property's declared accessors.

    /// <summary>Execution options for candidate generation.</summary>
    public DeExecutionOptions VariationExecution { get; init; } = // Expose the variation execution through this member.
        new(); // Start with a freshly constructed value using its default configuration.

    /// <summary>Scheduling options for candidate evaluations.</summary>
    public EvaluationExecutionOptions EvaluationExecution { get; init; } = // Expose the evaluation execution through this member.
        new(); // Start with a freshly constructed value using its default configuration.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (PopulationSize <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(PopulationSize)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(DifferentialWeight) || // Reject the invalid input or state before the remaining operation can use it.
            DifferentialWeight <= 0.0 || // Allow this condition as an alternative to the preceding predicate.
            DifferentialWeight > 2.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(DifferentialWeight), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                "F must be finite and in (0, 2]."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(CrossoverProbability) || // Reject the invalid input or state before the remaining operation can use it.
            CrossoverProbability < 0.0 || // Include this endpoint in the check that crossover probability stays in the unit interval.
            CrossoverProbability > 1.0) // Include this endpoint in the check that crossover probability stays in the unit interval.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(CrossoverProbability), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                "CR must be finite and in [0, 1]."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        int minimum = // Keep the minimum local to the operation that uses it below.
            MinimumPopulationSizeFor( // Compute minimum from the inputs supplied in the following call.
                MutationStrategy); // Supply MutationStrategy as input 1 to MinimumPopulationSizeFor.

        if (PopulationSize < minimum) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(PopulationSize), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                $"Mutation strategy {MutationStrategy} requires at least {minimum} individuals."); // Report the diagnostic that identifies why this path cannot proceed.
        } // Continue into the operation only when the guard permits it.

        ArgumentNullException.ThrowIfNull( // Apply the ThrowIfNull guard before using the current inputs.
            VariationExecution); // Supply VariationExecution as input 1 to ThrowIfNull.

        ArgumentNullException.ThrowIfNull( // Apply the ThrowIfNull guard before using the current inputs.
            EvaluationExecution); // Supply EvaluationExecution as input 1 to ThrowIfNull.

        VariationExecution.Validate(); // Check the preconditions enforced by Validate before continuing.
        EvaluationExecution.Validate(); // Check the preconditions enforced by Validate before continuing.
    } // Return normally once the applicable validation checks have passed.

    /// <summary>Identifies the population required to supply a target and the strategy&apos;s distinct donors.</summary>
    /// <param name="strategy">The donor strategy for differential mutation.</param>
    /// <returns>The minimum feasible population size.</returns>
    public static int MinimumPopulationSizeFor( // Identifies the population required to supply a target and the strategy's distinct donors.
        DeMutationStrategy strategy) => // The donor strategy for differential mutation.
        strategy switch // Produce the result of MinimumPopulationSizeFor from this expression.
        { // Choose an outcome according to the incoming mode or category.
            DeMutationStrategy.Rand1 => 4, // Supply the result associated with this explicit selector value.
            DeMutationStrategy.Best1 => 4, // Supply the result associated with this explicit selector value.
            DeMutationStrategy.CurrentToBest1 => 4, // Supply the result associated with this explicit selector value.
            DeMutationStrategy.Rand2 => 6, // Supply the result associated with this explicit selector value.
            _ => throw new ArgumentOutOfRangeException( // Use this fallback for modes that have no more specific branch.
                nameof(strategy)) // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        }; // Expose the result of minimum population size for through the int contract.
} // End the scope of the members that make up DifferentialEvolutionParameters.
