using MetaheuristicsPlatform.Algorithms.DE.Execution; // Bring the MetaheuristicsPlatform.Algorithms.DE.Execution contracts into scope for this file.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.
using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>
/// L-SHADE configuration using the tuned settings reported by
/// Tanabe and Fukunaga (CEC 2014).
/// </summary>
public sealed class LShadeParameters : // Keep the state and operations for LShadeParameters together.
    IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through this implementation.
{ // Keep the implementation and owned state for LShadeParameters within this type.
    /// <summary>
    /// Explicit N_init. Zero resolves to round(D * InitialPopulationSizeMultiplier).
    /// </summary>
    public int InitialPopulationSize { get; init; } // Expose the initial population size through this member.

    /// <summary>Gets the configured initial population size multiplier for the search.</summary>
    /// <remarks>The property initializer supplies <c>18.0</c>.</remarks>
    public double InitialPopulationSizeMultiplier { get; init; } = // Expose the initial population size multiplier through this member.
        18.0; // Expose the initial population size multiplier through the property's declared accessors.

    /// <summary>Configured lower bound on population size.</summary>
    public int MinimumPopulationSize { get; init; } = // Expose the minimum population size through this member.
        4; // Expose the minimum population size through the property's declared accessors.

    /// <summary>Gets the configured archive size ratio for the search.</summary>
    /// <remarks>The property initializer supplies <c>2.6</c>.</remarks>
    public double ArchiveSizeRatio { get; init; } = // Expose the archive size ratio through this member.
        2.6; // Expose the archive size ratio through the property's declared accessors.

    /// <summary>Fraction of the ranked population eligible for p-best selection.</summary>
    public double PBestFraction { get; init; } = // Expose the pbest fraction through this member.
        0.11; // Expose the pbest fraction through the property's declared accessors.

    /// <summary>Gets the configured memory size for the search.</summary>
    /// <remarks>The property initializer supplies <c>6</c>.</remarks>
    public int MemorySize { get; init; } = // Expose the memory size through this member.
        6; // Expose the memory size through the property's declared accessors.

    /// <summary>Value assigned to the adaptation memory at initialization.</summary>
    public double InitialMemoryValue { get; init; } = // Expose the initial memory value through this member.
        0.5; // Expose the initial memory value through the property's declared accessors.

    /// <summary>Gets the configured distribution scale for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.1</c>.</remarks>
    public double DistributionScale { get; init; } = // Expose the distribution scale through this member.
        0.1; // Expose the distribution scale through the property's declared accessors.

    /// <summary>
    /// Explicit MAX_NFE. Zero resolves to
    /// FunctionEvaluationsPerDimension * D.
    /// </summary>
    public long MaximumFunctionEvaluations { get; init; } // Expose the maximum function evaluations through this member.

    /// <summary>Gets the configured function evaluations per dimension for the search.</summary>
    /// <remarks>The property initializer supplies <c>10_000</c>.</remarks>
    public long FunctionEvaluationsPerDimension { get; init; } = // Expose the function evaluations per dimension through this member.
        10_000; // Expose the function evaluations per dimension through the property's declared accessors.

    /// <summary>Controls whether the search uses its external archive.</summary>
    public bool UseExternalArchive { get; init; } = // Expose the use external archive through this member.
        true; // Expose the use external archive through the property's declared accessors.

    /// <summary>Policy used to handle candidate coordinates outside the search bounds.</summary>
    public JadeBoundaryHandling BoundaryHandling { get; init; } = // Expose the boundary handling through this member.
        JadeBoundaryHandling.MidpointToTarget; // Expose the boundary handling through the property's declared accessors.

    /// <summary>Execution options for candidate generation.</summary>
    public DeExecutionOptions VariationExecution { get; init; } = // Expose the variation execution through this member.
        new(); // Start with a freshly constructed value using its default configuration.

    /// <summary>Scheduling options for candidate evaluations.</summary>
    public EvaluationExecutionOptions EvaluationExecution { get; init; } = // Expose the evaluation execution through this member.
        new(); // Start with a freshly constructed value using its default configuration.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (InitialPopulationSize < 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(InitialPopulationSize)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite( // Reject the invalid input or state before the remaining operation can use it.
                InitialPopulationSizeMultiplier) || // Supply InitialPopulationSizeMultiplier as input 1 to IsFinite.
            InitialPopulationSizeMultiplier <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(InitialPopulationSizeMultiplier)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (MinimumPopulationSize < 4) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MinimumPopulationSize), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                "current-to-pbest/1 requires at least four individuals."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(ArchiveSizeRatio) || // Reject the invalid input or state before the remaining operation can use it.
            ArchiveSizeRatio <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(ArchiveSizeRatio)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(PBestFraction) || // Reject the invalid input or state before the remaining operation can use it.
            PBestFraction <= 0.0 || // Allow this condition as an alternative to the preceding predicate.
            PBestFraction > 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(PBestFraction)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (MemorySize <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MemorySize)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (MaximumFunctionEvaluations < 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MaximumFunctionEvaluations)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (FunctionEvaluationsPerDimension <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(FunctionEvaluationsPerDimension)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        ArgumentNullException.ThrowIfNull( // Apply the ThrowIfNull guard before using the current inputs.
            VariationExecution); // Supply VariationExecution as input 1 to ThrowIfNull.

        ArgumentNullException.ThrowIfNull( // Apply the ThrowIfNull guard before using the current inputs.
            EvaluationExecution); // Supply EvaluationExecution as input 1 to ThrowIfNull.

        VariationExecution.Validate(); // Check the preconditions enforced by Validate before continuing.
        EvaluationExecution.Validate(); // Check the preconditions enforced by Validate before continuing.

        _ = // Set the  for later work on this path.
            new LShadeParameterAdaptationPolicy( // Use this value for the  update.
                MemorySize, // Use the current memory size for LShadeParameterAdaptationPolicy.
                InitialMemoryValue, // Supply InitialMemoryValue as input 2 to LShadeParameterAdaptationPolicy.
                DistributionScale); // Supply DistributionScale as input 3 to LShadeParameterAdaptationPolicy.
    } // Return normally once the applicable validation checks have passed.

    /// <summary>Resolves the initial population size for the search dimension.</summary>
    /// <param name="dimension">The number of coordinates in each candidate.</param>
    /// <returns>The initial size after applying configured defaults.</returns>
    public int ResolveInitialPopulationSize( // Resolves the initial population size for the search dimension.
        int dimension) // The number of coordinates in each candidate.
    { // Resolve the requested value from the available inputs and state.
        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(dimension)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        int resolved = // Keep the resolved local to the operation that uses it below.
            InitialPopulationSize > 0 // Resolve resolved using the condition that selects the appropriate value.
                ? InitialPopulationSize // Use this value when the preceding condition holds.
                : checked( // Use this alternative when the preceding condition fails.
                    (int)Math.Round( // Supply the final input to Round before using its outcome.
                        dimension * // Use the number of decision coordinates in the multiplicative term.
                        InitialPopulationSizeMultiplier, // Use the initial population size multiplier as a factor in the product.
                        MidpointRounding.AwayFromZero)); // Use MidpointRounding's away from zero as an input to Round.

        if (resolved < MinimumPopulationSize) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Resolved initial population is smaller than the minimum population."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        return resolved; // Pass the resulting resolved back to the caller.
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>Resolves the objective-evaluation budget for the search dimension.</summary>
    /// <param name="dimension">The number of coordinates in each candidate.</param>
    /// <returns>The evaluation budget after applying configured defaults.</returns>
    public long ResolveMaximumFunctionEvaluations( // Resolves the objective-evaluation budget for the search dimension.
        int dimension) // The number of coordinates in each candidate.
    { // Resolve the requested value from the available inputs and state.
        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(dimension)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        return MaximumFunctionEvaluations > 0 // Choose the caller-visible result according to the condition below.
            ? MaximumFunctionEvaluations // Use this value when the preceding condition holds.
            : checked( // Use this alternative when the preceding condition fails.
                FunctionEvaluationsPerDimension * // Use the function evaluations per dimension as a factor in the product.
                dimension); // Use the number of decision coordinates in the multiplicative term.
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>Resolves the capacity of the external archive for the population.</summary>
    /// <param name="populationSize">The number of candidates in the population.</param>
    /// <returns>The configured archive capacity.</returns>
    public int ResolveArchiveCapacity( // Resolves the capacity of the external archive for the population.
        int populationSize) // The number of candidates in the population.
    { // Resolve the requested value from the available inputs and state.
        if (populationSize <= 0) // Handle the case where the active population size has no positive value.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(populationSize)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        return Math.Max( // Return the result of the operation configured by the following arguments.
            1, // Use this as the first value in the max comparison.
            checked( // Compare against this second value before choosing the max.
                (int)Math.Round( // Supply the final input to Round before using its outcome.
                    populationSize * // Use the active population size in the multiplicative term.
                    ArchiveSizeRatio, // Use the archive size ratio as a factor in the product.
                    MidpointRounding.AwayFromZero))); // Use MidpointRounding's away from zero as an input to Round.
    } // End the lookup after resolving the requested value or its failure path.
} // End the scope of the members that make up LShadeParameters.
