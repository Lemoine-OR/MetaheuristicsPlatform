using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.PSO.Social; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Social namespace.

/// <summary>
/// Computes the stochastic attraction contribution for one particle.
/// The caller owns and reuses the destination buffer.
/// </summary>
public interface IPsoInfluencePolicy // Define the contract that implementations of IPsoInfluencePolicy must supply.
{ // Keep the implementation and owned state for IPsoInfluencePolicy within this type.
    /// <summary>Metadata used to identify and classify the implementation.</summary>
    PsoInfluenceDescriptor Descriptor { get; } // Metadata used to identify and classify the implementation.

    /// <summary>
    /// Overwrites <paramref name="destination"/> with the attraction vector for
    /// <paramref name="particle"/>.
    /// </summary>
    void ComputeAttraction( // Calculate the attraction from the supplied inputs.
        int particle, // Use the index of the particle being processed supplied by the caller.
        PsoSocialContext context, // Use the context carrying run state and services supplied by the caller.
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        Span<double> destination); // Receive the destination through the Span<double> contract.
} // End the scope of the members that make up IPsoInfluencePolicy.