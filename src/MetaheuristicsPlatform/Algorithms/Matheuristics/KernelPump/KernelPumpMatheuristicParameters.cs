using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.KernelPump; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Matheuristics.KernelPump namespace.

/// <summary>Defines the settings passed to the Kernel Pump Matheuristic implementation.</summary>
public sealed class KernelPumpMatheuristicParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through KernelPumpMatheuristicParameters.
{ // Keep the implementation and owned state for KernelPumpMatheuristicParameters within this type.
    /// <summary>Gets the configured bucket count for the search.</summary>
    /// <remarks>The property initializer supplies <c>3</c>.</remarks>
    public int BucketCount { get; init; } = 3; // Gets the configured bucket count for the search.
    /// <summary>Gets the configured maximum pump iterations for the search.</summary>
    /// <remarks>The property initializer supplies <c>8</c>.</remarks>
    public int MaximumPumpIterations { get; init; } = 8; // Gets the configured maximum pump iterations for the search.
    /// <summary>Configured node limit for the delegated subproblem solve.</summary>
    public int NodeLimit { get; init; } = 1000; // Configured node limit for the delegated subproblem solve.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (BucketCount <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(BucketCount)); // Stop this path and report the exception instead of returning a partial result.
        if (MaximumPumpIterations <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(MaximumPumpIterations)); // Stop this path and report the exception instead of returning a partial result.
        if (NodeLimit <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(NodeLimit)); // Stop this path and report the exception instead of returning a partial result.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up KernelPumpMatheuristicParameters.
