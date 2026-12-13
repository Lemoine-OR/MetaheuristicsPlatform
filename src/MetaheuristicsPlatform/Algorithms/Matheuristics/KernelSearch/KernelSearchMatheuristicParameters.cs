using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.KernelSearch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Matheuristics.KernelSearch namespace.

/// <summary>Defines the settings passed to the Kernel Search Matheuristic implementation.</summary>
public sealed class KernelSearchMatheuristicParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through KernelSearchMatheuristicParameters.
{ // Keep the implementation and owned state for KernelSearchMatheuristicParameters within this type.
    /// <summary>Gets the configured kernel size for the search.</summary>
    /// <remarks>The property initializer supplies <c>2</c>.</remarks>
    public int KernelSize { get; init; } = 2; // Gets the configured kernel size for the search.
    /// <summary>Gets the configured bucket size for the search.</summary>
    /// <remarks>The property initializer supplies <c>2</c>.</remarks>
    public int BucketSize { get; init; } = 2; // Gets the configured bucket size for the search.
    /// <summary>Configured node limit for the delegated subproblem solve.</summary>
    public int NodeLimit { get; init; } = 1000; // Configured node limit for the delegated subproblem solve.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (KernelSize <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(KernelSize)); // Stop this path and report the exception instead of returning a partial result.
        if (BucketSize <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(BucketSize)); // Stop this path and report the exception instead of returning a partial result.
        if (NodeLimit <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(NodeLimit)); // Stop this path and report the exception instead of returning a partial result.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up KernelSearchMatheuristicParameters.
