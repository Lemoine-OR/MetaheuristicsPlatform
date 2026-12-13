using MetaheuristicsPlatform.Algorithms.GeneticAlgorithm;
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Memetic;

/// <summary>Parameters of the canonical GA-backed memetic algorithm.</summary>
public sealed class MemeticAlgorithmParameters : IMetaheuristicParameters
{
    /// <summary>
    /// Canonical generational GA parameters. The evolutionary engine is shared with
    /// <see cref="GenerationalGeneticAlgorithmOptimizer{TSolution}"/>.
    /// </summary>
    public GeneticAlgorithmParameters GeneticAlgorithm { get; init; } = new();

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        ArgumentNullException.ThrowIfNull(GeneticAlgorithm);
        GeneticAlgorithm.Validate();
    } // Return normally once the applicable validation checks have passed.
}
