namespace MetaheuristicsPlatform.Algorithms.PSO.Social; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Social namespace.

/// <summary>
/// Supplies non-negative relative weights for one particle's topology-defined informers.
/// </summary>
public interface IInformerWeightProvider // Define the contract that implementations of IInformerWeightProvider must supply.
{ // Keep the implementation and owned state for IInformerWeightProvider within this type.
    /// <summary>
    /// Writes one relative weight per informer into <paramref name="weights"/>.
    /// The provider does not need to normalize them.
    /// </summary>
    void GetWeights( // Perform get weights using the supplied inputs.
        int particle, // Use the index of the particle being processed supplied by the caller.
        PsoSocialContext context, // Use the context carrying run state and services supplied by the caller.
        ReadOnlySpan<int> informers, // Receive the informers through the ReadOnlySpan<int> contract.
        Span<double> weights); // Use the configured weight data supplied by the caller.
} // End the scope of the members that make up IInformerWeightProvider.