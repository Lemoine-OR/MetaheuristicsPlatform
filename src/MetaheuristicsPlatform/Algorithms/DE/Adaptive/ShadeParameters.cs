using MetaheuristicsPlatform.Algorithms.DE.Execution; // Bring the MetaheuristicsPlatform.Algorithms.DE.Execution contracts into scope for this file.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.
using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>
/// Canonical SHADE configuration.
/// </summary>
public sealed class ShadeParameters : // Keep the state and operations for ShadeParameters together.
    IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through this implementation.
{ // Keep the implementation and owned state for ShadeParameters within this type.
    /// <summary>Gets the configured population size for the search.</summary>
    public int PopulationSize { get; init; } = // Pass the configured population budget to the algorithm.
        100; // Expose the population size through the property's declared accessors.

    /// <summary>
    /// Canonical SHADE p-best fraction.
    /// </summary>
    public double PBestFraction { get; init; } = // Expose the pbest fraction through this member.
        0.2; // Expose the pbest fraction through the property's declared accessors.

    /// <summary>
    /// Number H of historical F/CR memory entries.
    /// </summary>
    public int MemorySize { get; init; } = // Expose the memory size through this member.
        100; // Expose the memory size through the property's declared accessors.

    /// <summary>Value assigned to the adaptation memory at initialization.</summary>
    public double InitialMemoryValue { get; init; } = // Expose the initial memory value through this member.
        0.5; // Expose the initial memory value through the property's declared accessors.

    /// <summary>Gets the configured distribution scale for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.1</c>.</remarks>
    public double DistributionScale { get; init; } = // Expose the distribution scale through this member.
        0.1; // Expose the distribution scale through the property's declared accessors.

    /// <summary>
    /// SHADE uses the external archive in its canonical configuration.
    /// This switch exists for controlled ablation experiments.
    /// </summary>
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

        if (MemorySize <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MemorySize)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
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

    internal ShadeParameterAdaptationPolicy // Construct the adaptation policy consumed by the caller.
        CreateAdaptationPolicy() => // Expose the result of create adaptation policy through the ShadeParameterAdaptationPolicy contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            MemorySize, // Use the current memory size for the target-typed constructor.
            InitialMemoryValue, // Supply InitialMemoryValue as input 2 to the enclosing constructor.
            DistributionScale); // Supply DistributionScale as input 3 to the enclosing constructor.
} // End the scope of the members that make up ShadeParameters.
