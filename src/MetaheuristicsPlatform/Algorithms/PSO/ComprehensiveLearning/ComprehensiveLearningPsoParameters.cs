using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.PSO.ComprehensiveLearning; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.ComprehensiveLearning namespace.

/// <summary>Defines the settings passed to the Comprehensive Learning Pso implementation.</summary>
public sealed class ComprehensiveLearningPsoParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through ComprehensiveLearningPsoParameters.
{ // Keep the implementation and owned state for ComprehensiveLearningPsoParameters within this type.
    /// <summary>Gets the configured number of particles in the swarm.</summary>
    public int SwarmSize { get; init; } = 40; // Expose the particle count used when the swarm is initialized.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 1000; // Expose the iteration budget used by the search loop.
    /// <summary>Gets the configured initial inertia weight for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.9</c>.</remarks>
    public double InitialInertiaWeight { get; init; } = 0.9; // Gets the configured initial inertia weight for the search.
    /// <summary>Gets the configured final inertia weight for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.4</c>.</remarks>
    public double FinalInertiaWeight { get; init; } = 0.4; // Gets the configured final inertia weight for the search.
    /// <summary>Gets the configured acceleration coefficient for the search.</summary>
    /// <remarks>The property initializer supplies <c>1.49445</c>.</remarks>
    public double AccelerationCoefficient { get; init; } = 1.49445; // Gets the configured acceleration coefficient for the search.
    /// <summary>Gets the configured refreshing gap for the search.</summary>
    /// <remarks>The property initializer supplies <c>7</c>.</remarks>
    public int RefreshingGap { get; init; } = 7; // Gets the configured refreshing gap for the search.
    /// <summary>Fraction of the coordinate range used to initialize particle velocities.</summary>
    public double InitialVelocityRangeFraction { get; init; } = 0.2; // Fraction of the coordinate range used to initialize particle velocities.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (SwarmSize < 3) throw new ArgumentOutOfRangeException(nameof(SwarmSize)); // Reject the invalid input or state before the remaining operation can use it.
        if (MaximumIterations <= 0) throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Reject the invalid input or state before the remaining operation can use it.
        RequirePositive(InitialInertiaWeight, nameof(InitialInertiaWeight)); // Enforce the constraint checked by RequirePositive before using the value below.
        RequirePositive(FinalInertiaWeight, nameof(FinalInertiaWeight)); // Enforce the constraint checked by RequirePositive before using the value below.
        RequirePositive(AccelerationCoefficient, nameof(AccelerationCoefficient)); // Enforce the constraint checked by RequirePositive before using the value below.
        if (RefreshingGap <= 0) throw new ArgumentOutOfRangeException(nameof(RefreshingGap)); // Reject the invalid input or state before the remaining operation can use it.
        RequirePositive(InitialVelocityRangeFraction, nameof(InitialVelocityRangeFraction)); // Enforce the constraint checked by RequirePositive before using the value below.
    } // Return normally once the applicable validation checks have passed.

    private static void RequirePositive(double value, string name) // Perform require positive using the supplied inputs.
    { // Limit intermediate state for RequirePositive to the current operation.
        if (!double.IsFinite(value) || value <= 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(name); // Stop this path and report the exception instead of returning a partial result.
    } // Return control to the caller after RequirePositive completes.
} // End the scope of the members that make up ComprehensiveLearningPsoParameters.
