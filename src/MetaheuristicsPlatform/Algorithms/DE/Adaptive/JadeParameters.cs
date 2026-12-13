using MetaheuristicsPlatform.Algorithms.DE.Execution; // Bring the MetaheuristicsPlatform.Algorithms.DE.Execution contracts into scope for this file.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.
using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>
/// Canonical JADE configuration.
/// </summary>
public sealed class JadeParameters : // Keep the state and operations for JadeParameters together.
    IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through this implementation.
{ // Keep the implementation and owned state for JadeParameters within this type.
    /// <summary>Gets the configured population size for the search.</summary>
    public int PopulationSize { get; init; } = // Pass the configured population budget to the algorithm.
        100; // Expose the population size through the property's declared accessors.

    /// <summary>
    /// Fraction p of the population eligible for random p-best selection.
    /// </summary>
    public double PBestFraction { get; init; } = // Expose the pbest fraction through this member.
        0.05; // Expose the pbest fraction through the property's declared accessors.

    /// <summary>c in the JADE mean-parameter updates.</summary>
    public double AdaptationRate { get; init; } = // Expose the adaptation rate through this member.
        0.1; // Expose the adaptation rate through the property's declared accessors.

    /// <summary>Gets the configured initial mean differential weight for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.5</c>.</remarks>
    public double InitialMeanDifferentialWeight { get; init; } = // Expose the initial mean differential weight through this member.
        0.5; // Expose the initial mean differential weight through the property's declared accessors.

    /// <summary>Gets the configured initial mean crossover probability for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.5</c>.</remarks>
    public double InitialMeanCrossoverProbability { get; init; } = // Expose the initial mean crossover probability through this member.
        0.5; // Expose the initial mean crossover probability through the property's declared accessors.

    /// <summary>Gets the configured distribution scale for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.1</c>.</remarks>
    public double DistributionScale { get; init; } = // Expose the distribution scale through this member.
        0.1; // Expose the distribution scale through the property's declared accessors.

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
        if (PopulationSize < 4) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(PopulationSize)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(PBestFraction) || // Reject the invalid input or state before the remaining operation can use it.
            PBestFraction <= 0.0 || // Allow this condition as an alternative to the preceding predicate.
            PBestFraction > 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(PBestFraction)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (PopulationSize * PBestFraction < 1.0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(PBestFraction), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                "p must identify at least one p-best candidate."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        ArgumentNullException.ThrowIfNull( // Apply the ThrowIfNull guard before using the current inputs.
            VariationExecution); // Supply VariationExecution as input 1 to ThrowIfNull.

        ArgumentNullException.ThrowIfNull( // Apply the ThrowIfNull guard before using the current inputs.
            EvaluationExecution); // Supply EvaluationExecution as input 1 to ThrowIfNull.

        VariationExecution.Validate(); // Check the preconditions enforced by Validate before continuing.
        EvaluationExecution.Validate(); // Check the preconditions enforced by Validate before continuing.

        _ = CreateAdaptationPolicy(); // Replace the  with the value returned by CreateAdaptationPolicy.
    } // Return normally once the applicable validation checks have passed.

    internal JadeParameterAdaptationPolicy CreateAdaptationPolicy() => // Construct the adaptation policy consumed by the caller.
        new( // Assemble the target-typed result using the ordered inputs below.
            InitialMeanDifferentialWeight, // Supply InitialMeanDifferentialWeight as input 1 to the enclosing constructor.
            InitialMeanCrossoverProbability, // Supply InitialMeanCrossoverProbability as input 2 to the enclosing constructor.
            AdaptationRate, // Use the current adaptation rate for the target-typed constructor.
            DistributionScale); // Supply DistributionScale as input 4 to the enclosing constructor.
} // End the scope of the members that make up JadeParameters.
