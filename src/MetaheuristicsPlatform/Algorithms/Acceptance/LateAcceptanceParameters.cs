using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Acceptance; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Acceptance namespace.

/// <summary>Defines the settings passed to the Late Acceptance implementation.</summary>
public sealed class LateAcceptanceParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through LateAcceptanceParameters.
{ // Keep the implementation and owned state for LateAcceptanceParameters within this type.
    /// <summary>
    /// Number of objective values retained in the circular late-acceptance history.
    /// The default is a library convenience, not a universal value prescribed by the paper.
    /// </summary>
    public int HistoryLength { get; init; } = 100; // Expose the history length through this member.

    /// <summary>Limit on consecutive samples that produce no move.</summary>
    public int MaximumConsecutiveSamplingFailures { get; init; } = 64; // Limit on consecutive samples that produce no move.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (HistoryLength <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(HistoryLength)); // Stop this path and report the exception instead of returning a partial result.

        if (MaximumConsecutiveSamplingFailures <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(MaximumConsecutiveSamplingFailures)); // Stop this path and report the exception instead of returning a partial result.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up LateAcceptanceParameters.
