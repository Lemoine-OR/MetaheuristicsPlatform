using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Mopso; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multiobjective.Mopso namespace.
/// <summary>Defines the settings passed to the Mopso implementation.</summary>
public sealed class MopsoParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through MopsoParameters.
{ // Keep the implementation and owned state for MopsoParameters within this type.
    /// <summary>Gets the configured number of particles in the swarm.</summary>
    public int SwarmSize { get; init; } = 100; // Expose the particle count used when the swarm is initialized.
    /// <summary>Gets the configured size of the algorithm archive.</summary>
    public int ArchiveSize { get; init; } = 100; // Expose the archive size used by the algorithm.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 100; // Expose the iteration budget used by the search loop.
    /// <summary>Number of intervals used to partition each objective-space grid dimension.</summary>
    public int GridDivisions { get; init; } = 30; // Number of intervals used to partition each objective-space grid dimension.
    /// <summary>Multiplier applied to the particle's previous velocity.</summary>
    public double InertiaWeight { get; init; } = 0.4; // Multiplier applied to the particle's previous velocity.
    /// <summary>Gets the configured mutation rate for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.5</c>.</remarks>
    public double MutationRate { get; init; } = 0.5; // Gets the configured mutation rate for the search.
    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (SwarmSize < 4) throw new ArgumentOutOfRangeException(nameof(SwarmSize)); // Reject the invalid input or state before the remaining operation can use it.
        if (ArchiveSize < 2) throw new ArgumentOutOfRangeException(nameof(ArchiveSize)); // Reject the invalid input or state before the remaining operation can use it.
        if (MaximumIterations <= 0) throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Reject the invalid input or state before the remaining operation can use it.
        if (GridDivisions < 2) throw new ArgumentOutOfRangeException(nameof(GridDivisions)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(InertiaWeight) || InertiaWeight < 0) throw new ArgumentOutOfRangeException(nameof(InertiaWeight)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(MutationRate) || MutationRate <= 0) throw new ArgumentOutOfRangeException(nameof(MutationRate)); // Reject the invalid input or state before the remaining operation can use it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up MopsoParameters.
