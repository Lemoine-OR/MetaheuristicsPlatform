using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.PSO.Social;

/// <summary>
/// Computes the stochastic attraction contribution for one particle.
/// The caller owns and reuses the destination buffer.
/// </summary>
public interface IPsoInfluencePolicy
{
    /// <summary>Metadata used to identify and classify the implementation.</summary>
    PsoInfluenceDescriptor Descriptor { get; } // Metadata used to identify and classify the implementation.

    /// <summary>
    /// Overwrites <paramref name="destination"/> with the attraction vector for
    /// <paramref name="particle"/>.
    /// </summary>
    void ComputeAttraction(
        int particle,
        PsoSocialContext context,
        IRandomSource random,
        Span<double> destination);
}