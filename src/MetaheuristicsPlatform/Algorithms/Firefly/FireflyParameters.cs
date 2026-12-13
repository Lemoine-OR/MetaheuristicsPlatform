using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Firefly;

/// <summary>Parameters of the canonical continuous Firefly Algorithm.</summary>
public sealed class FireflyParameters : IMetaheuristicParameters
{ // Keep the implementation and owned state for FireflyParameters within this type.
    /// <summary>Number of fireflies in the population.</summary>
    public int PopulationSize { get; init; } = 20; // Number of fireflies in the population.

    /// <summary>Maximum number of complete pairwise-attraction iterations.</summary>
    public int MaximumIterations { get; init; } = 500; // Maximum number of complete pairwise-attraction iterations.

    /// <summary>Attractiveness beta_0 at zero distance.</summary>
    public double BaseAttractiveness { get; init; } = 1.0; // Attractiveness beta_0 at zero distance.

    /// <summary>Light absorption coefficient gamma.</summary>
    public double LightAbsorptionCoefficient { get; init; } = 1.0; // Light absorption coefficient gamma.

    /// <summary>
    /// Additive randomization amplitude alpha in the original movement equation.
    /// The random term is alpha * (U(0,1) - 1/2) per coordinate.
    /// </summary>
    public double RandomizationAmplitude { get; init; } = 0.2;

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (PopulationSize < 2)
        {
            throw new ArgumentOutOfRangeException(nameof(PopulationSize));
        }

        if (MaximumIterations <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(MaximumIterations));
        }

        if (!double.IsFinite(BaseAttractiveness) ||
            BaseAttractiveness < 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(BaseAttractiveness));
        }

        if (!double.IsFinite(LightAbsorptionCoefficient) ||
            LightAbsorptionCoefficient < 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(LightAbsorptionCoefficient));
        }

        if (!double.IsFinite(RandomizationAmplitude) ||
            RandomizationAmplitude < 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(RandomizationAmplitude));
        }
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up FireflyParameters.
