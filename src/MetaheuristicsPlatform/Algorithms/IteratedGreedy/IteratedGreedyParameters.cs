using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.IteratedGreedy; // Keep the following types in the MetaheuristicsPlatform.Algorithms.IteratedGreedy namespace.

/// <summary>Defines the settings passed to the Iterated Greedy implementation.</summary>
public sealed class IteratedGreedyParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through IteratedGreedyParameters.
{ // Keep the implementation and owned state for IteratedGreedyParameters within this type.
    /// <summary>
    /// Number of solution components requested from the destruction operator.
    /// The default 4 is a practical library default inspired by the classical
    /// permutation-flowshop literature, not a universal prescription.
    /// </summary>
    public int DestructionSize { get; init; } = 4; // Expose the destruction size through this member.

    /// <summary>Maximum number of destroy-reconstruct-accept cycles.</summary>
    public int MaximumIterations { get; init; } = 1000; // Maximum number of destroy-reconstruct-accept cycles.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (DestructionSize <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(DestructionSize)); // Stop this path and report the exception instead of returning a partial result.

        if (MaximumIterations <= 0) // Reject configurations that permit no search iteration.
            throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Identify the invalid iteration limit in the validation error.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up IteratedGreedyParameters.
