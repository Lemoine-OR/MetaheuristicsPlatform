using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.PSO.Cooperative; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Cooperative namespace.

/// <summary>Defines the settings passed to the Cooperative Pso implementation.</summary>
public sealed class CooperativePsoParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through CooperativePsoParameters.
{ // Keep the implementation and owned state for CooperativePsoParameters within this type.
    /// <summary>Gets the configured subswarm count for the search.</summary>
    /// <remarks>The property initializer supplies <c>6</c>.</remarks>
    public int SubswarmCount { get; init; } = 6; // Gets the configured subswarm count for the search.
    /// <summary>Gets the configured subswarm size for the search.</summary>
    /// <remarks>The property initializer supplies <c>20</c>.</remarks>
    public int SubswarmSize { get; init; } = 20; // Gets the configured subswarm size for the search.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 1000; // Expose the iteration budget used by the search loop.
    /// <summary>Multiplier applied to the particle's previous velocity.</summary>
    public double InertiaWeight { get; init; } = 0.729844; // Multiplier applied to the particle's previous velocity.
    /// <summary>Coefficient weighting attraction toward a particle's own best position.</summary>
    public double CognitiveCoefficient { get; init; } = 1.49618; // Coefficient weighting attraction toward a particle's own best position.
    /// <summary>Coefficient weighting attraction toward the social guide.</summary>
    public double SocialCoefficient { get; init; } = 1.49618; // Coefficient weighting attraction toward the social guide.
    /// <summary>Fraction of the coordinate range used to initialize particle velocities.</summary>
    public double InitialVelocityRangeFraction { get; init; } = 0.5; // Fraction of the coordinate range used to initialize particle velocities.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (SubswarmCount <= 0) throw new ArgumentOutOfRangeException(nameof(SubswarmCount)); // Reject the invalid input or state before the remaining operation can use it.
        if (SubswarmSize <= 1) throw new ArgumentOutOfRangeException(nameof(SubswarmSize)); // Reject the invalid input or state before the remaining operation can use it.
        if (MaximumIterations <= 0) throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Reject the invalid input or state before the remaining operation can use it.
        RequireFiniteNonNegative(InertiaWeight, nameof(InertiaWeight)); // Enforce the constraint checked by RequireFiniteNonNegative before using the value below.
        RequireFiniteNonNegative(CognitiveCoefficient, nameof(CognitiveCoefficient)); // Enforce the constraint checked by RequireFiniteNonNegative before using the value below.
        RequireFiniteNonNegative(SocialCoefficient, nameof(SocialCoefficient)); // Enforce the constraint checked by RequireFiniteNonNegative before using the value below.
        RequireFiniteNonNegative(InitialVelocityRangeFraction, nameof(InitialVelocityRangeFraction)); // Enforce the constraint checked by RequireFiniteNonNegative before using the value below.
    } // Return normally once the applicable validation checks have passed.

    private static void RequireFiniteNonNegative(double value, string name) // Perform require finite non negative using the supplied inputs.
    { // Limit intermediate state for RequireFiniteNonNegative to the current operation.
        if (!double.IsFinite(value) || value < 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(name); // Stop this path and report the exception instead of returning a partial result.
    } // Return control to the caller after RequireFiniteNonNegative completes.
} // End the scope of the members that make up CooperativePsoParameters.
