using MetaheuristicsPlatform.Algorithms.DE.Execution; // Bring the MetaheuristicsPlatform.Algorithms.DE.Execution contracts into scope for this file.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.
using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>
/// Parameters of the Brest et al. self-adaptive Differential Evolution algorithm.
/// </summary>
public sealed class JdeParameters : // Keep the state and operations for JdeParameters together.
    IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through this implementation.
{ // Keep the implementation and owned state for JdeParameters within this type.
    /// <summary>Gets the configured population size for the search.</summary>
    public int PopulationSize { get; init; } = // Pass the configured population budget to the algorithm.
        100; // Expose the population size through the property's declared accessors.

    /// <summary>Gets the configured initial differential weight for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.5</c>.</remarks>
    public double InitialDifferentialWeight { get; init; } = // Expose the initial differential weight through this member.
        0.5; // Expose the initial differential weight through the property's declared accessors.

    /// <summary>Gets the configured initial crossover probability for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.9</c>.</remarks>
    public double InitialCrossoverProbability { get; init; } = // Expose the initial crossover probability through this member.
        0.9; // Expose the initial crossover probability through the property's declared accessors.

    /// <summary>F_l in the canonical update.</summary>
    public double DifferentialWeightLowerBound { get; init; } = // Expose the differential weight lower bound through this member.
        0.1; // Expose the differential weight lower bound through the property's declared accessors.

    /// <summary>
    /// Width multiplied by U(0,1) in the canonical update.
    /// The Brest et al. defaults 0.1 + U * 0.9 generate F in [0.1, 1.0).
    /// </summary>
    public double DifferentialWeightRange { get; init; } = // Expose the differential weight range through this member.
        0.9; // Expose the differential weight range through the property's declared accessors.

    /// <summary>tau1.</summary>
    public double DifferentialWeightAdaptationProbability { get; init; } = // Expose the differential weight adaptation probability through this member.
        0.1; // Expose the differential weight adaptation probability through the property's declared accessors.

    /// <summary>tau2.</summary>
    public double CrossoverAdaptationProbability { get; init; } = // Expose the crossover adaptation probability through this member.
        0.1; // Expose the crossover adaptation probability through the property's declared accessors.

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
        if (PopulationSize < 4) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(PopulationSize), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                "Canonical jDE uses DE/rand/1/bin and therefore requires at least four individuals."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        ArgumentNullException.ThrowIfNull( // Apply the ThrowIfNull guard before using the current inputs.
            VariationExecution); // Supply VariationExecution as input 1 to ThrowIfNull.

        ArgumentNullException.ThrowIfNull( // Apply the ThrowIfNull guard before using the current inputs.
            EvaluationExecution); // Supply EvaluationExecution as input 1 to ThrowIfNull.

        VariationExecution.Validate(); // Check the preconditions enforced by Validate before continuing.
        EvaluationExecution.Validate(); // Check the preconditions enforced by Validate before continuing.

        _ = // Replace the  with the value returned by CreateAdaptationPolicy.
            CreateAdaptationPolicy(); // Use the result of CreateAdaptationPolicy to refresh the .
    } // Return normally once the applicable validation checks have passed.

    internal JdeParameterAdaptationPolicy CreateAdaptationPolicy() => // Construct the adaptation policy consumed by the caller.
        new( // Assemble the target-typed result using the ordered inputs below.
            InitialDifferentialWeight, // Supply InitialDifferentialWeight as input 1 to the enclosing constructor.
            InitialCrossoverProbability, // Supply InitialCrossoverProbability as input 2 to the enclosing constructor.
            DifferentialWeightLowerBound, // Supply DifferentialWeightLowerBound as input 3 to the enclosing constructor.
            DifferentialWeightRange, // Supply DifferentialWeightRange as input 4 to the enclosing constructor.
            DifferentialWeightAdaptationProbability, // Supply DifferentialWeightAdaptationProbability as input 5 to the enclosing constructor.
            CrossoverAdaptationProbability); // Supply CrossoverAdaptationProbability as input 6 to the enclosing constructor.
} // End the scope of the members that make up JdeParameters.
