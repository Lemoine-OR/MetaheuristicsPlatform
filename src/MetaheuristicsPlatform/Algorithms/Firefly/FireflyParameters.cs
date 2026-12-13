using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Firefly; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Firefly namespace.

/// <summary>Parameters of the canonical continuous Firefly Algorithm.</summary>
public sealed class FireflyParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through FireflyParameters.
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
    public double RandomizationAmplitude { get; init; } = 0.2; // Expose the randomization amplitude through this member.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (PopulationSize < 2) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(PopulationSize)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (MaximumIterations <= 0) // Reject configurations that permit no search iteration.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Identify the invalid iteration limit in the validation error.
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(BaseAttractiveness) || // Reject the invalid input or state before the remaining operation can use it.
            BaseAttractiveness < 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(BaseAttractiveness)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(LightAbsorptionCoefficient) || // Reject the invalid input or state before the remaining operation can use it.
            LightAbsorptionCoefficient < 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(LightAbsorptionCoefficient)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(RandomizationAmplitude) || // Reject the invalid input or state before the remaining operation can use it.
            RandomizationAmplitude < 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(RandomizationAmplitude)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up FireflyParameters.
