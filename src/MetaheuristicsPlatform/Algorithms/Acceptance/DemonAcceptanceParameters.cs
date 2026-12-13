using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Acceptance; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Acceptance namespace.

/// <summary>Defines the settings passed to the Demon Acceptance implementation.</summary>
public sealed class DemonAcceptanceParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through DemonAcceptanceParameters.
{ // Keep the implementation and owned state for DemonAcceptanceParameters within this type.
    /// <summary>
    /// Initial non-negative Demon credit/energy. The default is a library convenience;
    /// the meaningful scale is problem dependent.
    /// </summary>
    public double InitialCredit { get; init; } = 1.0; // Expose the initial credit through this member.

    /// <summary>Limit on consecutive samples that produce no move.</summary>
    public int MaximumConsecutiveSamplingFailures { get; init; } = 64; // Limit on consecutive samples that produce no move.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (!double.IsFinite(InitialCredit) || InitialCredit < 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(InitialCredit)); // Stop this path and report the exception instead of returning a partial result.

        if (MaximumConsecutiveSamplingFailures <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(MaximumConsecutiveSamplingFailures)); // Stop this path and report the exception instead of returning a partial result.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up DemonAcceptanceParameters.
