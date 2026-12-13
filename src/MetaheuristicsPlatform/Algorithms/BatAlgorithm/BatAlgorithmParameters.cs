using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.BatAlgorithm; // Keep the following types in the MetaheuristicsPlatform.Algorithms.BatAlgorithm namespace.

/// <summary>Defines the settings passed to the Bat Algorithm implementation.</summary>
public sealed class BatAlgorithmParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through BatAlgorithmParameters.
{ // Keep the implementation and owned state for BatAlgorithmParameters within this type.
    /// <summary>Gets the configured population size for the search.</summary>
    public int PopulationSize { get; init; } = 25; // Pass the configured population budget to the algorithm.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 200; // Expose the iteration budget used by the search loop.
    /// <summary>Lower endpoint of the bat frequency range.</summary>
    public double MinimumFrequency { get; init; } = 0.0; // Lower endpoint of the bat frequency range.
    /// <summary>Upper endpoint of the bat frequency range.</summary>
    public double MaximumFrequency { get; init; } = 2.0; // Upper endpoint of the bat frequency range.
    /// <summary>Gets the configured initial loudness for the search.</summary>
    /// <remarks>The property initializer supplies <c>1.0</c>.</remarks>
    public double InitialLoudness { get; init; } = 1.0; // Gets the configured initial loudness for the search.
    /// <summary>Gets the configured initial pulse rate for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.5</c>.</remarks>
    public double InitialPulseRate { get; init; } = 0.5; // Gets the configured initial pulse rate for the search.
    /// <summary>Gets the configured loudness decay for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.9</c>.</remarks>
    public double LoudnessDecay { get; init; } = 0.9; // Gets the configured loudness decay for the search.
    /// <summary>Gets the configured pulse growth for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.9</c>.</remarks>
    public double PulseGrowth { get; init; } = 0.9; // Gets the configured pulse growth for the search.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (PopulationSize < 2) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(PopulationSize)); // Stop this path and report the exception instead of returning a partial result.
        if (MaximumIterations <= 0) // Reject configurations that permit no search iteration.
            throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Identify the invalid iteration limit in the validation error.
        if (!double.IsFinite(MinimumFrequency) || MinimumFrequency < 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(MinimumFrequency)); // Stop this path and report the exception instead of returning a partial result.
        if (!double.IsFinite(MaximumFrequency) || MaximumFrequency < MinimumFrequency) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(MaximumFrequency)); // Stop this path and report the exception instead of returning a partial result.
        if (!double.IsFinite(InitialLoudness) || InitialLoudness <= 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(InitialLoudness)); // Stop this path and report the exception instead of returning a partial result.
        if (!double.IsFinite(InitialPulseRate) || InitialPulseRate < 0.0 || InitialPulseRate > 1.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(InitialPulseRate)); // Stop this path and report the exception instead of returning a partial result.
        if (!double.IsFinite(LoudnessDecay) || LoudnessDecay <= 0.0 || LoudnessDecay >= 1.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(LoudnessDecay)); // Stop this path and report the exception instead of returning a partial result.
        if (!double.IsFinite(PulseGrowth) || PulseGrowth <= 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(PulseGrowth)); // Stop this path and report the exception instead of returning a partial result.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up BatAlgorithmParameters.
