using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Acceptance; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Acceptance namespace.

/// <summary>Defines the settings passed to the Record To Record Travel implementation.</summary>
public sealed class RecordToRecordTravelParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through RecordToRecordTravelParameters.
{ // Keep the implementation and owned state for RecordToRecordTravelParameters within this type.
    /// <summary>Gets the configured deviation for the search.</summary>
    /// <remarks>The property initializer supplies <c>1.0</c>.</remarks>
    public double Deviation { get; init; } = 1.0; // Gets the configured deviation for the search.
    /// <summary>Limit on consecutive samples that produce no move.</summary>
    public int MaximumConsecutiveSamplingFailures { get; init; } = 64; // Limit on consecutive samples that produce no move.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (!double.IsFinite(Deviation) || Deviation < 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(Deviation)); // Stop this path and report the exception instead of returning a partial result.

        if (MaximumConsecutiveSamplingFailures <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(MaximumConsecutiveSamplingFailures)); // Stop this path and report the exception instead of returning a partial result.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up RecordToRecordTravelParameters.
