using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Smpso; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multiobjective.Smpso namespace.
/// <summary>Defines the settings passed to the Smpso implementation.</summary>
public sealed class SmpsoParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through SmpsoParameters.
{ // Keep the implementation and owned state for SmpsoParameters within this type.
    /// <summary>Gets the configured number of particles in the swarm.</summary>
    public int SwarmSize { get; init; } = 100; // Expose the particle count used when the swarm is initialized.
    /// <summary>Gets the configured size of the algorithm archive.</summary>
    public int ArchiveSize { get; init; } = 100; // Expose the archive size used by the algorithm.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 250; // Expose the iteration budget used by the search loop.
    /// <summary>Multiplier applied to the particle's previous velocity.</summary>
    public double InertiaWeight { get; init; } = 0.2; // Multiplier applied to the particle's previous velocity.
    /// <summary>Gets the configured min acceleration for the search.</summary>
    /// <remarks>The property initializer supplies <c>1.0</c>.</remarks>
    public double MinAcceleration { get; init; } = 1.0; // Gets the configured min acceleration for the search.
    /// <summary>Gets the configured max acceleration for the search.</summary>
    /// <remarks>The property initializer supplies <c>2.5</c>.</remarks>
    public double MaxAcceleration { get; init; } = 2.5; // Gets the configured max acceleration for the search.
    /// <summary>Distribution index controlling the spread of polynomial mutation.</summary>
    public double MutationDistributionIndex { get; init; } = 20.0; // Distribution index controlling the spread of polynomial mutation.
    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (SwarmSize < 4) throw new ArgumentOutOfRangeException(nameof(SwarmSize)); // Reject the invalid input or state before the remaining operation can use it.
        if (ArchiveSize < 2) throw new ArgumentOutOfRangeException(nameof(ArchiveSize)); // Reject the invalid input or state before the remaining operation can use it.
        if (MaximumIterations <= 0) throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(InertiaWeight) || InertiaWeight < 0) throw new ArgumentOutOfRangeException(nameof(InertiaWeight)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(MinAcceleration) || !double.IsFinite(MaxAcceleration) || // Reject the invalid input or state before the remaining operation can use it.
            MinAcceleration <= 0 || MaxAcceleration < MinAcceleration) throw new ArgumentOutOfRangeException(nameof(MinAcceleration)); // Report the diagnostic that identifies why this path cannot proceed.
        if (!double.IsFinite(MutationDistributionIndex) || MutationDistributionIndex <= 0) throw new ArgumentOutOfRangeException(nameof(MutationDistributionIndex)); // Reject the invalid input or state before the remaining operation can use it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up SmpsoParameters.
