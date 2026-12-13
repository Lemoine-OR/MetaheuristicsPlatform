namespace MetaheuristicsPlatform.Algorithms.PSO.Social;

/// <summary>
/// Supplies non-negative relative weights for one particle's topology-defined informers.
/// </summary>
public interface IInformerWeightProvider
{ // Keep the implementation and owned state for IInformerWeightProvider within this type.
    /// <summary>
    /// Writes one relative weight per informer into <paramref name="weights"/>.
    /// The provider does not need to normalize them.
    /// </summary>
    void GetWeights(
        int particle,
        PsoSocialContext context,
        ReadOnlySpan<int> informers,
        Span<double> weights);
} // End the scope of the members that make up IInformerWeightProvider.