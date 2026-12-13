namespace MetaheuristicsPlatform.Algorithms.PSO.Social;

/// <summary>Representative PSO influence-policy factory catalog.</summary>
public static class PsoInfluenceCatalog // Representative PSO influence-policy factory catalog.
{ // Keep the implementation and owned state for PsoInfluenceCatalog within this type.
    /// <summary>Builds representative configurations for the available influence policies.</summary>
    /// <returns>The collection of default influence configurations.</returns>
    public static IReadOnlyList<IPsoInfluencePolicy> CreateRepresentativeDefaults() => // Builds representative configurations for the available influence policies.
        new IPsoInfluencePolicy[]
        { // List the values in the order expected by the receiving operation.
            new CanonicalBestInfluencePolicy(
                cognitiveCoefficient: 2.05,
                socialCoefficient: 2.05),

            new FullyInformedInfluencePolicy(
                totalAccelerationCoefficient: 4.10),

            new WeightedFullyInformedInfluencePolicy(
                totalAccelerationCoefficient: 4.10,
                EqualInformerWeightProvider.Instance)
        };
} // End the scope of the members that make up PsoInfluenceCatalog.