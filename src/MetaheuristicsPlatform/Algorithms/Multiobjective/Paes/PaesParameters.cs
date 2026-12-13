using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Paes; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multiobjective.Paes namespace.
/// <summary>Defines the settings passed to the Paes implementation.</summary>
public sealed class PaesParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through PaesParameters.
{ // Keep the implementation and owned state for PaesParameters within this type.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 1000; // Expose the iteration budget used by the search loop.
    /// <summary>Gets the configured size of the algorithm archive.</summary>
    public int ArchiveSize { get; init; } = 100; // Expose the archive size used by the algorithm.
    /// <summary>Number of intervals used to partition each objective-space grid dimension.</summary>
    public int GridDivisions { get; init; } = 10; // Number of intervals used to partition each objective-space grid dimension.
    /// <summary>Gets the configured probability of attempting mutation.</summary>
    public double MutationProbability { get; init; } = -1.0; // Supply the probability used by the mutation decision.
    /// <summary>Distribution index controlling the spread of polynomial mutation.</summary>
    public double MutationDistributionIndex { get; init; } = 20.0; // Distribution index controlling the spread of polynomial mutation.
    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (MaximumIterations <= 0) throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Reject the invalid input or state before the remaining operation can use it.
        if (ArchiveSize < 2) throw new ArgumentOutOfRangeException(nameof(ArchiveSize)); // Reject the invalid input or state before the remaining operation can use it.
        if (GridDivisions < 2) throw new ArgumentOutOfRangeException(nameof(GridDivisions)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(MutationProbability) || MutationProbability > 1.0) throw new ArgumentOutOfRangeException(nameof(MutationProbability)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(MutationDistributionIndex) || MutationDistributionIndex <= 0.0) throw new ArgumentOutOfRangeException(nameof(MutationDistributionIndex)); // Reject the invalid input or state before the remaining operation can use it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up PaesParameters.
