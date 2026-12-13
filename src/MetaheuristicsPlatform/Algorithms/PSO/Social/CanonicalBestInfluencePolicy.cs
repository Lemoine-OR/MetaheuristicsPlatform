using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.PSO.Social;

/// <summary>
/// Classical stochastic cognitive + best-neighborhood attraction.
/// </summary>
public sealed class CanonicalBestInfluencePolicy : IPsoInfluencePolicy
{
    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="cognitiveCoefficient">Acceleration coefficient toward the particle&apos;s personal best.</param>
    /// <param name="socialCoefficient">Acceleration coefficient toward the social guide.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public CanonicalBestInfluencePolicy(
        double cognitiveCoefficient,
        double socialCoefficient)
    { // Establish the initial state of CanonicalBestInfluencePolicy.
        if (!double.IsFinite(cognitiveCoefficient) ||
            cognitiveCoefficient < 0.0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(cognitiveCoefficient));
        }

        if (!double.IsFinite(socialCoefficient) ||
            socialCoefficient < 0.0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(socialCoefficient));
        }

        CognitiveCoefficient = cognitiveCoefficient;
        SocialCoefficient = socialCoefficient;
    } // Complete CanonicalBestInfluencePolicy construction after its initialization steps.

    /// <summary>The weight of a particle&apos;s attraction to its own best position.</summary>
    public double CognitiveCoefficient { get; }
    /// <summary>Weight applied to the social contribution in a particle&apos;s update.</summary>
    public double SocialCoefficient { get; }

    /// <summary>Metadata used to identify and classify the implementation.</summary>
    public PsoInfluenceDescriptor Descriptor { get; } = new()
    {
        Id = "canonical-best-neighborhood",
        Name = "Canonical Cognitive + Best-Neighborhood Influence",
        UsesOwnPersonalBest = true,
        UsesSingleNeighborhoodGuide = true,
        UsesAllInformers = false,
        IsPublishedExactStructure = true,
        References = new[]
        {
            PsoSocialReferences.KennedyEberhart1995,
            PsoSocialReferences.ClercKennedy2002
        }
    };

    /// <summary>Writes the social attraction contribution for a particle into caller-supplied storage.</summary>
    /// <param name="particle">Index of the particle being processed.</param>
    /// <param name="context">Search state used by this operation.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <param name="destination">Caller-owned buffer receiving the computed values.</param>
    public void ComputeAttraction(
        int particle,
        PsoSocialContext context,
        IRandomSource random,
        Span<double> destination)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (destination.Length != context.Dimension)
        {
            throw new ArgumentException(
                $"Expected destination dimension {context.Dimension}, " +
                $"received {destination.Length}.",
                nameof(destination));
        }

        ReadOnlySpan<double> current =
            context.GetPosition(particle);

        ReadOnlySpan<double> personalBest =
            context.GetPersonalBestPosition(particle);

        int guide =
            BestNeighborhoodGuideSelector.Select(
                particle,
                context);

        ReadOnlySpan<double> guideBest =
            context.GetPersonalBestPosition(guide);

        for (int d = 0; d < destination.Length; d++)
        {
            double cognitive =
                CognitiveCoefficient *
                random.NextDouble() *
                (personalBest[d] - current[d]);

            double social =
                SocialCoefficient *
                random.NextDouble() *
                (guideBest[d] - current[d]);

            destination[d] = cognitive + social;
        }
    }
}