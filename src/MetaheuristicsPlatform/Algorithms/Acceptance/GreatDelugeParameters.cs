using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Acceptance;

/// <summary>Defines the settings passed to the Great Deluge implementation.</summary>
public sealed class GreatDelugeParameters : IMetaheuristicParameters
{ // Keep the implementation and owned state for GreatDelugeParameters within this type.
    /// <summary>Positive absolute level change after each attempted transition.</summary>
    public double RainSpeed { get; init; } = 0.01; // Positive absolute level change after each attempted transition.

    /// <summary>Limit on consecutive samples that produce no move.</summary>
    public int MaximumConsecutiveSamplingFailures { get; init; } = 64; // Limit on consecutive samples that produce no move.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (!double.IsFinite(RainSpeed) || RainSpeed <= 0.0)
            throw new ArgumentOutOfRangeException(nameof(RainSpeed));

        if (MaximumConsecutiveSamplingFailures <= 0)
            throw new ArgumentOutOfRangeException(nameof(MaximumConsecutiveSamplingFailures));
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up GreatDelugeParameters.
