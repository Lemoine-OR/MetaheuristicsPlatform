using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.
namespace MetaheuristicsPlatform.Algorithms.SineCosine; // Keep the following types in the MetaheuristicsPlatform.Algorithms.SineCosine namespace.
/// <summary>Defines the settings passed to the Sine Cosine Algorithm implementation.</summary>
public sealed class SineCosineAlgorithmParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through SineCosineAlgorithmParameters.
{ // Keep the implementation and owned state for SineCosineAlgorithmParameters within this type.
    /// <summary>Gets the configured population size for the search.</summary>
    public int PopulationSize { get; init; } = 30; // Pass the configured population budget to the algorithm.
    /// <summary>Gets the configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; } = 200; // Expose the iteration budget used by the search loop.
    /// <summary>Gets the configured initial amplitude for the search.</summary>
    /// <remarks>The property initializer supplies <c>2.0</c>.</remarks>
    public double InitialAmplitude { get; init; } = 2.0; // Gets the configured initial amplitude for the search.
    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (PopulationSize < 2) throw new ArgumentOutOfRangeException(nameof(PopulationSize)); // Reject the invalid input or state before the remaining operation can use it.
        if (MaximumIterations <= 0) throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(InitialAmplitude) || InitialAmplitude <= 0.0) throw new ArgumentOutOfRangeException(nameof(InitialAmplitude)); // Reject the invalid input or state before the remaining operation can use it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up SineCosineAlgorithmParameters.
