using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Multimodal.LocallyInformedPso; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multimodal.LocallyInformedPso namespace.

/// <summary>Defines the settings passed to the Locally Informed Pso implementation.</summary>
public sealed class LocallyInformedPsoParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through LocallyInformedPsoParameters.
{ // Keep the implementation and owned state for LocallyInformedPsoParameters within this type.
    /// <summary>Gets the configured number of particles in the swarm.</summary>
    public int SwarmSize { get; init; } = 80; // Expose the particle count used when the swarm is initialized.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 180; // Expose the iteration budget used by the search loop.
    /// <summary>Weight on the particle's current velocity.</summary>
    public double Inertia { get; init; } = 0.7; // Weight on the particle's current velocity.
    /// <summary>Multiplier for attraction toward the particle's personal best.</summary>
    public double Cognitive { get; init; } = 1.5; // Multiplier for attraction toward the particle's personal best.
    /// <summary>Multiplier for attraction toward the particle's social guide.</summary>
    public double Social { get; init; } = 1.5; // Multiplier for attraction toward the particle's social guide.
    /// <summary>Gets the configured radius used by the niching policy.</summary>
    public double NicheRadius { get; init; } = 0.1; // Pass the configured distance threshold to niching decisions.
    /// <summary>Configured upper bound on the number of optima retained.</summary>
    public int MaximumOptima { get; init; } = 20; // Configured upper bound on the number of optima retained.
    /// <summary>Configured number of entries considered in the neighborhood.</summary>
    public int NeighborhoodSize { get; init; } = 5; // Configured number of entries considered in the neighborhood.
    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (SwarmSize < 4) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(SwarmSize)); // Stop this path and report the exception instead of returning a partial result.
        if (MaximumIterations <= 0) // Reject configurations that permit no search iteration.
            throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Identify the invalid iteration limit in the validation error.
        if (!double.IsFinite(Inertia) || Inertia < 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(Inertia)); // Stop this path and report the exception instead of returning a partial result.
        if (!double.IsFinite(Cognitive) || Cognitive < 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(Cognitive)); // Stop this path and report the exception instead of returning a partial result.
        if (!double.IsFinite(Social) || Social < 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(Social)); // Stop this path and report the exception instead of returning a partial result.
        if (!double.IsFinite(NicheRadius) || NicheRadius <= 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(NicheRadius)); // Stop this path and report the exception instead of returning a partial result.
        if (MaximumOptima <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(MaximumOptima)); // Stop this path and report the exception instead of returning a partial result.
        if (NeighborhoodSize < 2) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(NeighborhoodSize)); // Stop this path and report the exception instead of returning a partial result.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up LocallyInformedPsoParameters.
