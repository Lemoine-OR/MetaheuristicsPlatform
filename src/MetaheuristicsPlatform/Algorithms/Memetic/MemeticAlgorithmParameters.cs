using MetaheuristicsPlatform.Algorithms.GeneticAlgorithm; // Bring the MetaheuristicsPlatform.Algorithms.GeneticAlgorithm contracts into scope for this file.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Memetic; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Memetic namespace.

/// <summary>Parameters of the canonical GA-backed memetic algorithm.</summary>
public sealed class MemeticAlgorithmParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through MemeticAlgorithmParameters.
{ // Keep the implementation and owned state for MemeticAlgorithmParameters within this type.
    /// <summary>
    /// Canonical generational GA parameters. The evolutionary engine is shared with
    /// <see cref="GenerationalGeneticAlgorithmOptimizer{TSolution}"/>.
    /// </summary>
    public GeneticAlgorithmParameters GeneticAlgorithm { get; init; } = new(); // Expose the genetic algorithm through this member.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        ArgumentNullException.ThrowIfNull(GeneticAlgorithm); // Apply the ThrowIfNull guard before using the current inputs.
        GeneticAlgorithm.Validate(); // Check the preconditions enforced by Validate before continuing.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up MemeticAlgorithmParameters.
