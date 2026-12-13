using MetaheuristicsPlatform.Algorithms.DE.Execution;
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.
using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>
/// L-SHADE configuration using the tuned settings reported by
/// Tanabe and Fukunaga (CEC 2014).
/// </summary>
public sealed class LShadeParameters :
    IMetaheuristicParameters
{ // Keep the implementation and owned state for LShadeParameters within this type.
    /// <summary>
    /// Explicit N_init. Zero resolves to round(D * InitialPopulationSizeMultiplier).
    /// </summary>
    public int InitialPopulationSize { get; init; }

    /// <summary>Gets the configured initial population size multiplier for the search.</summary>
    /// <remarks>The property initializer supplies <c>18.0</c>.</remarks>
    public double InitialPopulationSizeMultiplier { get; init; } =
        18.0;

    /// <summary>Configured lower bound on population size.</summary>
    public int MinimumPopulationSize { get; init; } =
        4;

    /// <summary>Gets the configured archive size ratio for the search.</summary>
    /// <remarks>The property initializer supplies <c>2.6</c>.</remarks>
    public double ArchiveSizeRatio { get; init; } =
        2.6;

    /// <summary>Fraction of the ranked population eligible for p-best selection.</summary>
    public double PBestFraction { get; init; } =
        0.11;

    /// <summary>Gets the configured memory size for the search.</summary>
    /// <remarks>The property initializer supplies <c>6</c>.</remarks>
    public int MemorySize { get; init; } =
        6;

    /// <summary>Value assigned to the adaptation memory at initialization.</summary>
    public double InitialMemoryValue { get; init; } =
        0.5;

    /// <summary>Gets the configured distribution scale for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.1</c>.</remarks>
    public double DistributionScale { get; init; } =
        0.1;

    /// <summary>
    /// Explicit MAX_NFE. Zero resolves to
    /// FunctionEvaluationsPerDimension * D.
    /// </summary>
    public long MaximumFunctionEvaluations { get; init; }

    /// <summary>Gets the configured function evaluations per dimension for the search.</summary>
    /// <remarks>The property initializer supplies <c>10_000</c>.</remarks>
    public long FunctionEvaluationsPerDimension { get; init; } =
        10_000;

    /// <summary>Controls whether the search uses its external archive.</summary>
    public bool UseExternalArchive { get; init; } =
        true;

    /// <summary>Policy used to handle candidate coordinates outside the search bounds.</summary>
    public JadeBoundaryHandling BoundaryHandling { get; init; } =
        JadeBoundaryHandling.MidpointToTarget;

    /// <summary>Execution options for candidate generation.</summary>
    public DeExecutionOptions VariationExecution { get; init; } =
        new(); // Start with a freshly constructed value using its default configuration.

    /// <summary>Scheduling options for candidate evaluations.</summary>
    public EvaluationExecutionOptions EvaluationExecution { get; init; } =
        new(); // Start with a freshly constructed value using its default configuration.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (InitialPopulationSize < 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(InitialPopulationSize));
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(
                InitialPopulationSizeMultiplier) ||
            InitialPopulationSizeMultiplier <= 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(InitialPopulationSizeMultiplier));
        } // Keep the validation failure inside the guard condition.

        if (MinimumPopulationSize < 4)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MinimumPopulationSize),
                "current-to-pbest/1 requires at least four individuals.");
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(ArchiveSizeRatio) ||
            ArchiveSizeRatio <= 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(ArchiveSizeRatio));
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(PBestFraction) ||
            PBestFraction <= 0.0 ||
            PBestFraction > 1.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(PBestFraction));
        } // Keep the validation failure inside the guard condition.

        if (MemorySize <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MemorySize));
        } // Continue into the operation only when the guard permits it.

        if (MaximumFunctionEvaluations < 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MaximumFunctionEvaluations));
        } // Continue into the operation only when the guard permits it.

        if (FunctionEvaluationsPerDimension <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(FunctionEvaluationsPerDimension));
        } // Continue into the operation only when the guard permits it.

        ArgumentNullException.ThrowIfNull(
            VariationExecution);

        ArgumentNullException.ThrowIfNull(
            EvaluationExecution);

        VariationExecution.Validate();
        EvaluationExecution.Validate();

        _ =
            new LShadeParameterAdaptationPolicy(
                MemorySize, // Use the current memory size for LShadeParameterAdaptationPolicy.
                InitialMemoryValue,
                DistributionScale);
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
                nameof(dimension));
        } // Continue into the operation only when the guard permits it.

        int resolved =
            InitialPopulationSize > 0 // Resolve resolved using the condition that selects the appropriate value.
                ? InitialPopulationSize
                : checked(
                    (int)Math.Round(
                        dimension * // Use the number of decision coordinates in the multiplicative term.
                        InitialPopulationSizeMultiplier,
                        MidpointRounding.AwayFromZero));

        if (resolved < MinimumPopulationSize)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Resolved initial population is smaller than the minimum population.");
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
                nameof(dimension));
        } // Continue into the operation only when the guard permits it.

        return MaximumFunctionEvaluations > 0 // Choose the caller-visible result according to the condition below.
            ? MaximumFunctionEvaluations
            : checked(
                FunctionEvaluationsPerDimension *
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
                nameof(populationSize));
        } // Continue into the operation only when the guard permits it.

        return Math.Max( // Return the result of the operation configured by the following arguments.
            1, // Use this as the first value in the max comparison.
            checked( // Compare against this second value before choosing the max.
                (int)Math.Round(
                    populationSize * // Use the active population size in the multiplicative term.
                    ArchiveSizeRatio,
                    MidpointRounding.AwayFromZero)));
    } // End the lookup after resolving the requested value or its failure path.
} // End the scope of the members that make up LShadeParameters.
